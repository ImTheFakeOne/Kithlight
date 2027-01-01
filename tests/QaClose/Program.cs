using System.Collections; using System.Diagnostics; using System.Numerics; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime.Loader;
// Loads the plugin the way Dalamud does, in a context that can be unloaded, lets the real worker build the real renderer on a pretend Direct3D, and takes the plugin away at random moments.
unsafe class P
{
    const string Lib = "d3dcompiler_47"; [DllImport(Lib)] static extern nint mock_device(); [DllImport(Lib)] static extern nint mock_context(); [DllImport(Lib)] static extern int mock_bad(); [DllImport(Lib)] static extern int mock_alive(); [DllImport(Lib)] static extern int mock_calls(); [DllImport(Lib)] static extern int mock_inflight(); [DllImport(Lib)] static extern void mock_pace(int p); [DllImport(Lib)] static extern void mock_fail(int n); [DllImport(Lib)] static extern void mock_reset();
    const BindingFlags All = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    public static int Gone, LogsAfter; public static volatile bool Closed;
    public class Proxy : DispatchProxy { public object? Ui; protected override object? Invoke(MethodInfo? m, object?[]? a) { if (Closed && m!.DeclaringType!.Name.Contains("Log")) Interlocked.Increment(ref LogsAfter); if (m!.Name == "get_UiBuilder") return Ui; var r = m.ReturnType; return r == typeof(void) || !r.IsValueType ? null : Activator.CreateInstance(r); } }
    static object Fake(Type t) => typeof(DispatchProxy).GetMethods().First(m => m.Name == "Create" && m.IsGenericMethod).MakeGenericMethod(t, typeof(Proxy)).Invoke(null, null)!;
    sealed class Alc(string dir) : AssemblyLoadContext("plugin", true) { protected override Assembly? Load(AssemblyName n) { if (n.Name is "Kithlight" or "Kithlight.Core") { using var f = File.OpenRead(Path.Combine(dir, n.Name + ".dll")); return LoadFromStream(f); } return null; } }
    static string why = ""; static long afterwards; static double slowest;
    [MethodImpl(MethodImplOptions.NoInlining)] static (WeakReference Alc, Task Work) Once(string dir, string kind, Random rnd)
    {
        var alc = new Alc(dir); var a = alc.LoadFromAssemblyName(new("Kithlight")); var core = alc.LoadFromAssemblyName(new("Kithlight.Core")); var svc = a.GetType("Kithlight.Svc")!; foreach (var q in svc.GetProperties(All)) if (q.Name is "Pi" or "Log") q.SetValue(null, Fake(q.PropertyType)); var pi = (Proxy)svc.GetProperty("Pi", All)!.GetValue(null)!; pi.Ui = Fake(svc.GetProperty("Pi", All)!.PropertyType.GetProperty("UiBuilder")!.PropertyType);
        var tl = a.GetType("Kithlight.Render.WorldLayer")!; var ts = a.GetType("Kithlight.Render.FirstSteps")!; var steps = Activator.CreateInstance(ts, "1", "", (Action<string>)(_ => { })); var layer = Activator.CreateInstance(tl, (Func<bool>)(() => true), steps)!; object? G(string n) => tl.GetField(n, All)!.GetValue(layer);
        nint dev = mock_device(), ctx = mock_context(); tl.GetField("real", All)!.SetValue(layer, Pointer.Box((void*)ctx, tl.GetField("real", All)!.FieldType));
        MethodInfo? work = null; Type? shut = null; foreach (var t in tl.GetNestedTypes(All).Append(tl)) foreach (var m in t.GetMethods(All | BindingFlags.DeclaredOnly)) if (m.Name.Contains("g__Work|")) { work = m; shut = t; } var c = RuntimeHelpers.GetUninitializedObject(shut!); foreach (var f in shut!.GetFields(All)) f.SetValue(c, f.FieldType == typeof(nint) ? dev : f.FieldType == tl ? layer : f.GetValue(c)); var go = work!.CreateDelegate<Action>(c);
        var task = Task.Run(go); tl.GetField("making", All)!.SetValue(layer, task); var all = task;
        if (kind is "warm" or "ready")
        {
            task.Wait(); if (!(bool)G("ready")!) why += " never ready;"; if (kind == "warm")
            {
                var tf = a.GetType("Kithlight.Render.WorldFrame")!; var td = a.GetType("Kithlight.Render.KithDraw")!; var w = Activator.CreateInstance(tf)!; var list = (IList)tf.GetField("Kith")!.GetValue(w)!; var get = core.GetType("Kithlight.Core.Models.KithModels")!.GetMethod("Get")!; for (int i = 0; i < 12; i++) { var k = Activator.CreateInstance(td)!; td.GetField("Mesh")!.SetValue(k, get.Invoke(null, [1 + rnd.Next(51)])); list.Add(k); }
                mock_pace(3000); tl.GetMethod("Warm", All)!.Invoke(layer, [w]); all = (Task)G("making")!;
            }
        }
        Thread.Sleep(rnd.Next(kind == "warm" ? 60 : 250)); var sw = Stopwatch.StartNew(); ((IDisposable)layer).Dispose(); slowest = Math.Max(slowest, sw.Elapsed.TotalMilliseconds); Closed = true; afterwards -= mock_calls(); if (kind == "control") Marshal.Release(dev); svc.GetProperty("Pi", All)!.SetValue(null, null); alc.Unload(); return (new WeakReference(alc), all);
    }
    static int Main(string[] args)
    {
        string home = Environment.GetEnvironmentVariable("DALAMUD_HOME")!, dir = args[0]; AssemblyLoadContext.Default.Resolving += (c, n) => File.Exists(Path.Combine(home, n.Name + ".dll")) ? c.LoadFromAssemblyPath(Path.Combine(home, n.Name + ".dll")) : null; int fails = 0; var all = Stopwatch.StartNew();
        foreach (string kind in new[] { "making", "warm", "ready", "lost", "control" })
        {
            int n = int.Parse(args[1]), early = 0, kept = 0, leaks = 0, touched = 0, threw = 0; slowest = 0; afterwards = 0; LogsAfter = 0; why = ""; var rnd = new Random(7); for (int i = 0; i < n; i++)
            {
                mock_reset(); Closed = false; if (kind == "control") n = Math.Min(n, 4); mock_pace(kind is "warm" or "ready" ? 0 : 3000); mock_fail(kind == "lost" ? rnd.Next(90) : 1 << 30); var (w, t) = Once(dir, kind, rnd); if (!t.IsCompleted) early++; // the worker goes on while its code is being given up
                for (int k = 0; k < 400 && (!t.IsCompleted || mock_alive() > 0); k++) { GC.Collect(); GC.WaitForPendingFinalizers(); Thread.Sleep(5); } afterwards += mock_calls(); if (t.IsFaulted) { threw++; if (why.Length < 400) why += " " + t.Exception!.InnerException; } t = null!; if (mock_alive() != 0) { leaks++; why += $" {mock_alive()} left;"; } if (mock_bad() != 0) { touched++; why += $" {mock_bad()} touched dead;"; } for (int k = 0; k < 60 && w.IsAlive; k++) { GC.Collect(); GC.WaitForPendingFinalizers(); Thread.Sleep(5); } if (w.IsAlive) kept++;
            }
            bool ok = kind == "control" ? touched > 0 : leaks + touched + threw == 0 && slowest < 400; if (!ok) fails++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {kind}: {n} times, {early} while the worker was still at it; dead things touched in {touched}, left over in {leaks}, worker threw in {threw}; code still loaded afterwards in {kept}; Dispose took {slowest:0} ms at most; {afterwards} calls to Direct3D by the worker once Dispose had returned; {LogsAfter} log lines after closing{(why == "" ? "" : ";" + why[..Math.Min(700, why.Length)])} [{all.Elapsed.TotalSeconds:0} s]");
        }
        return fails;
    }
}
