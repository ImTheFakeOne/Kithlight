using Dalamud.Hooking; using Dalamud.Plugin.Services; using FFXIVClientStructs.FFXIV.Client.Game; using FFXIVClientStructs.FFXIV.Client.Game.Control; using FFXIVClientStructs.FFXIV.Client.Game.UI; using FFXIVClientStructs.FFXIV.Client.System.Input; using FFXIVClientStructs.FFXIV.Client.UI; using Kithlight.Core; using ActionType = FFXIVClientStructs.FFXIV.Client.Game.ActionType;
namespace Kithlight;

/// <summary>
/// Travelling on foot. While the story keeps a way of travelling closed, the press that would start it goes no further than this PC.
///
/// What it touches: five of FFXIV's own functions, at the moment they are called.
///   UseAction, UseActionLocation: mounts, both mount roulettes, Teleport, Return, items that are aetheryte tickets
///   Telepo.Teleport, TeleportWithTickets: choosing a place in the Teleport window or on the map
///   Control.GetFlightAllowedStatus: FFXIV asks itself "may I take off here?", and we answer as it does in lands without flying
/// What it doesn't: nothing is sent, no memory of the game is written, no key is swallowed. A refused call returns "no", as FFXIV's own does when an action isn't possible.
/// It isn't asked about, and so never stops: jumping, sprint, getting off, city aethernet, ferries, airships, lifts, zone borders, a raise, Return from the "knocked out" window, duties, a second seat, and a party member's offer to teleport.
/// If a function can't be found, or anything here goes wrong, FFXIV does what it always does.
/// </summary>
public sealed unsafe class OnFoot : IDisposable
{
    /// <summary>One hook and how it is doing. Heard counts what it was asked about, Stopped what it refused.</summary>
    sealed class Ear(string name) { public readonly string Name = name; public IDalamudHook? Hook; public string Trouble = ""; public int Heard, Stopped; public bool Alive => Hook is { IsDisposed: false, IsEnabled: true }; }

    readonly Func<TravelState> state; readonly Func<uint, bool> ticket; readonly Action<string, Exception?> warn; readonly HashSet<string> warned = new(); readonly Ear use = new("actions"), direct = new("actions, last step"), tele = new("teleport"), paid = new("teleport with tickets"), fly = new("take-off"); readonly Ear[] ears;
    Hook<ActionManager.Delegates.UseAction>? useHook; Hook<ActionManager.Delegates.UseActionLocation>? directHook; Hook<Telepo.Delegates.Teleport>? teleHook; Hook<Telepo.SelectUseTicketInvoker.Delegates.TeleportWithTickets>? paidHook; Hook<Control.Delegates.GetFlightAllowedStatus>? flyHook;
    int inside, queued; bool airborne, told; long flyAt = long.MinValue / 2, lastAt; Travel refused; (Press Press, uint Id, Travel Stopped) last;

    /// <summary>Ways open right now. Everything until somebody says otherwise.</summary>
    public Travel Allowed { get; set; } = Travel.All;
    public TravelIds Ids { get; }

    /// <param name="interop">Makes the hooks. One that can't be made is noted and left out.</param>
    /// <param name="state">How things stand. Asked at each press that matters. If it throws, the press goes through.</param>
    public OnFoot(IGameInteropProvider interop, TravelIds ids, Func<TravelState> state, Func<uint, bool> ticket, Action<string, Exception?> warn)
    {
        this.state = state; this.ticket = ticket; this.warn = warn; Ids = ids; ears = [use, direct, tele, paid, fly]; if (!ids.Complete) warn("Some travel actions weren't found in FFXIV's tables, so they stay as they are.", null);
        void Listen<T>(Ear ear, Func<nint> at, T heard, Action<Hook<T>> keep) where T : Delegate
        {
            try { nint a = at(); if (a == 0) { ear.Trouble = "not found in this version of FFXIV"; warn($"Travel: {ear.Name} {ear.Trouble}, so it stays as it is.", null); return; } var h = interop.HookFromAddress(a, heard); ear.Hook = h; keep(h); h.Enable(); }
            catch (Exception e) { ear.Trouble = e.GetType().Name; warn($"Travel: {ear.Name} can't be watched, so it stays as it is.", e); try { ear.Hook?.Dispose(); } catch { } ear.Hook = null; }
        }
        Listen<ActionManager.Delegates.UseAction>(use, () => ActionManager.Addresses.UseAction.Value, UseAction, h => useHook = h);
        Listen<ActionManager.Delegates.UseActionLocation>(direct, () => ActionManager.Addresses.UseActionLocation.Value, UseActionLocation, h => directHook = h);
        Listen<Telepo.Delegates.Teleport>(tele, () => Telepo.Addresses.Teleport.Value, Teleport, h => teleHook = h);
        Listen<Telepo.SelectUseTicketInvoker.Delegates.TeleportWithTickets>(paid, () => Telepo.SelectUseTicketInvoker.Addresses.TeleportWithTickets.Value, TeleportWithTickets, h => paidHook = h);
        Listen<Control.Delegates.GetFlightAllowedStatus>(fly, () => Control.Addresses.GetFlightAllowedStatus.Value, MayFly, h => flyHook = h);
    }

    // --- The detours. Each asks Stops, which never throws, and otherwise hands on exactly what it was given. ---
    bool UseAction(ActionManager* self, ActionType type, uint id, ulong target, uint extra, ActionManager.UseActionMode mode, uint combo, bool* area)
    {
        Interlocked.Increment(ref inside); bool late = mode == ActionManager.UseActionMode.Queue;
        try { if (!late && Stops(use, Kind(type), id)) { if (area != null) *area = false; return false; } if (late) queued++; /* judged when it was pressed */ return useHook!.OriginalDisposeSafe(self, type, id, target, extra, mode, combo, area); } finally { if (late) queued--; Interlocked.Decrement(ref inside); }
    }
    bool UseActionLocation(ActionManager* self, ActionType type, uint id, ulong target, System.Numerics.Vector3* at, uint extra, byte a7)
    {
        Interlocked.Increment(ref inside); try { return !(queued == 0 && Stops(direct, Kind(type), id)) && directHook!.OriginalDisposeSafe(self, type, id, target, at, extra, a7); } finally { Interlocked.Decrement(ref inside); }
    }
    bool Teleport(Telepo* self, uint aetheryte, byte sub) { Interlocked.Increment(ref inside); try { return !Stops(tele, Press.Aetheryte, aetheryte) && teleHook!.OriginalDisposeSafe(self, aetheryte, sub); } finally { Interlocked.Decrement(ref inside); } }
    bool TeleportWithTickets(Telepo.SelectUseTicketInvoker* self, uint aetheryte, byte sub) { Interlocked.Increment(ref inside); try { return !Stops(paid, Press.Aetheryte, aetheryte) && paidHook!.OriginalDisposeSafe(self, aetheryte, sub); } finally { Interlocked.Decrement(ref inside); } }
    /// <summary>FFXIV decides first. Only its "yes" can become a "no", and never in the air, so nobody falls out of the sky.</summary>
    Control.FlightAllowedStatus MayFly()
    {
        Interlocked.Increment(ref inside); try { var real = flyHook!.OriginalDisposeSafe(); return real == Control.FlightAllowedStatus.CanFly && Stops(fly, Press.TakeOff, 0) ? Control.FlightAllowedStatus.MountedButCannotFly : real; } finally { Interlocked.Decrement(ref inside); }
    }
    static Press Kind(ActionType t) => t switch { ActionType.Mount => Press.Mount, ActionType.GeneralAction => Press.General, ActionType.Action => Press.Action, ActionType.Item => Press.Item, _ => Press.Other };

    bool Stops(Ear ear, Press press, uint id)
    {
        try { ear.Heard++; if (!Judge(press, id)) return false; ear.Stopped++; return true; } catch (Exception e) { Trouble(ear.Name, e); return false; }
    }
    /// <summary>Whether this press is refused, and remembers it so that the player can be told why. Throws only if `state` does.</summary>
    public bool Judge(Press press, uint id)
    {
        if (press == Press.Other || Allowed == Travel.All) return false; var no = TravelRules.Refuse(press, id, state(), Allowed, Ids, ticket); if (press == Press.TakeOff) { if (no != Travel.None) flyAt = Environment.TickCount64; return no != Travel.None; } // This one may be asked on every frame, so it isn't an attempt yet. See Tick.
        if (no == Travel.None) return false; last = (press, id, no); lastAt = Environment.TickCount64; refused |= no; return true;
    }
    void Trouble(string where, Exception e) { try { if (warned.Add(where)) warn($"Travel: {where} had a problem and lets everything through while it lasts.", e); } catch { } }

    /// <summary>What was refused since this was last asked.</summary>
    public Travel Refused() { var r = refused; refused = Travel.None; return r; }

    /// <summary>Once per game tick. `say` tells the player something, once.</summary>
    public void Tick(bool playing, bool jumping, Action<string> say)
    {
        try
        {
            if (!playing) { Allowed = Travel.All; refused = Travel.None; told = airborne = false; return; } if (Allowed == Travel.All) { airborne = jumping; return; } long now = Environment.TickCount64, since = now - flyAt; var s = state();
            if (!told && s.Mounted && !Allowed.HasFlag(Travel.Mount) && TravelRules.Holds(s)) { told = true; say("Ride on to where you were going. Once you get down, the journey goes on foot."); }
            if (since < 1000 && TravelRules.TriedToFly(s.Mounted, airborne, JumpPressed(), since)) { last = (Press.TakeOff, 0, Travel.Fly); lastAt = now; refused |= Travel.Fly; } airborne = jumping;
        }
        catch (Exception e) { Trouble("the notice", e); }
    }
    static bool JumpPressed() { var i = UIInputData.Instance(); return i != null && (i->IsInputIdPressed(InputId.JUMP) || i->IsInputIdPressed(InputId.PAD_JUMPANDCANCELCAST)); }

    /// <summary>For /kith travel.</summary>
    public IEnumerable<string> Report()
    {
        TravelState s = default; string trouble = ""; try { s = state(); } catch (Exception e) { trouble = $" (couldn't look: {e.GetType().Name})"; }
        yield return $"Open: {Allowed}. The rules {(TravelRules.Holds(s) ? "hold" : "don't hold")} here and now{trouble}: on {Yes(s.Playing)}, setting {Yes(s.Setting)}, ordinary place {Yes(s.OrdinaryPlace)}, stepping aside {Yes(s.Suspended)}, duty {Yes(s.Duty)}, combat {Yes(s.Combat)}, knocked out {Yes(s.Down)}, mounted {Yes(s.Mounted)}, carried {Yes(s.Carried)}, flying {Yes(s.Flying)}.";
        yield return last.Stopped == Travel.None ? "Nothing refused yet." : $"Last refused: {last.Stopped}, by {last.Press} {last.Id}, {(Environment.TickCount64 - lastAt) / 1000} seconds ago.";
        foreach (var e in ears) yield return $"{e.Name}: {(e.Alive ? "listening" : "NOT listening" + (e.Trouble == "" ? "" : ", " + e.Trouble))}, asked {e.Heard} times, refused {e.Stopped}.";
        yield return $"Numbers found: teleport {Ids.Teleport} and {Ids.TeleportButton} (5 and 7 expected), return {Ids.Return} and {Ids.ReturnButton} (6 and 8), roulettes {Ids.MountRoulette} and {Ids.FlyingRoulette} (9 and 24)."; static string Yes(bool b) => b ? "yes" : "no";
    }

    public void Dispose()
    {
        Allowed = Travel.All; foreach (var e in ears) try { if (e.Alive && e.Hook is { } h) Off(h); } catch (Exception x) { Trouble("switching off " + e.Name, x); }
        if (Volatile.Read(ref inside) > 0) SpinWait.SpinUntil(() => Volatile.Read(ref inside) == 0, 250); // Only when unloaded from another thread, in the middle of a press.
        foreach (var e in ears) try { e.Hook?.Dispose(); } catch (Exception x) { Trouble("letting go of " + e.Name, x); }
    }
    void Off(IDalamudHook h) { if (h == useHook) useHook!.Disable(); else if (h == directHook) directHook!.Disable(); else if (h == teleHook) teleHook!.Disable(); else if (h == paidHook) paidHook!.Disable(); else if (h == flyHook) flyHook!.Disable(); }
}
