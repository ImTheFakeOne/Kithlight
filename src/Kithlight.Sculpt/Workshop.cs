using System.Reflection; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Sculpting;

/// <summary>Marks the method that makes a kith: [Kith(2)] public static void Make(Sculpt s).</summary>
[AttributeUsage(AttributeTargets.Method)] public sealed class KithAttribute(int no) : Attribute { public int No => no; }

/// <summary>Finds every sculpt by its number, so that nobody has to edit a common list.</summary>
public static class Workshop
{
    static readonly SortedDictionary<int, MethodInfo> all = new(typeof(Workshop).Assembly.GetTypes().SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)).Where(m => m.GetCustomAttribute<KithAttribute>() is not null).ToDictionary(m => m.GetCustomAttribute<KithAttribute>()!.No));
    public static IEnumerable<int> All => all.Keys;
    public static Built Make(int no, Care care) { if (!all.TryGetValue(no, out var m)) throw new InvalidOperationException($"Nobody has sculpted kith {no} yet"); var s = new Sculpt(); try { m.Invoke(null, [s]); } catch (TargetInvocationException e) { throw e.InnerException ?? e; } return s.Build(GameData.GetSpecies(no).HeightYalms, care); }
    /// <summary>Where it came from, so that baking can tell what has changed.</summary>
    public static string NameOf(int no) => all[no].DeclaringType!.Name;
}
