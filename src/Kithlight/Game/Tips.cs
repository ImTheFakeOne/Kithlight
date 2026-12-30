using Kithlight.Core;
namespace Kithlight.Game;

/// <summary>Five things Tallow whispers while you battle, each only once, when it first matters. They are ordinary notes in the corner: nothing waits for them.</summary>
public static class Tips
{
    /// <summary>The tip that fits this moment and hasn't been given yet, most pressing first, or null. Notes hold three short lines, so keep each under about 100 letters.</summary>
    public static (string Key, string Text)? Next(Battle b, SaveData s, bool lanterns)
    {
        if (b.Kind == BattleKind.Duel || b.MustSwap || b.Menu != BattleMenu.Moves) return null; var me = b.At(0, b.Slot); if (!me.On) return null; bool New(string key) => !s.Tips.Contains(key);
        if (New("moves")) return ("moves", "Tallow: Pick a move, 1 to 4. Each one costs stamina, so keep an eye on the blue bar.");
        if (New("lantern") && lanterns && b.Kind == BattleKind.Wild && b.Spots[1].Any(f => f.On && f.HpNow < .5f && f.V.Level <= s.LevelCap + 4)) return ("lantern", "Tallow: It's tiring! Toss a lantern (6). The lower its Vigor, the better your chances.");
        if (New("rest") && !me.V.Spent && (me.StaminaNow < .35f || me.StaminaNow < .6f && b.KithAt(b.Slot)?.Moves.Any(m => GameData.GetMove(m).Stamina > me.V.Stamina) == true)) return ("rest", $"Tallow: {me.V.Name} is low on stamina. Rest (5), or push too hard and pay for it in Vigor.");
        if (New("pair") && b.Spots[0].All(f => f.On)) return ("pair", "Tallow: Two of yours are out, so give them both orders. Then everyone acts, swiftest first.");
        if (New("hold") && me.V.Holds?.Any(h => h > 0) == true) return ("hold", "Tallow: Strong moves need a turn or two to get ready. The card counts down for you.");
        return null;
    }
}
