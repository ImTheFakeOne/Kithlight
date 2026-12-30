using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices; using Dalamud.Hooking; using Dalamud.Plugin.Services;
/// <summary>Stands in for Dalamud's hook maker, so that the real detours can be called without FFXIV.</summary>
public class FakeInterop : IGameInteropProvider
{
    public readonly Dictionary<Type, (Delegate Detour, object Hook)> Made = new(); public HashSet<Type> Broken = new(); public Dictionary<Type, Delegate> Originals = new();
    public Hook<T> HookFromAddress<T>(nint at, T detour, IGameInteropProvider.HookBackend b = 0) where T : Delegate { if (Broken.Contains(typeof(T))) throw new InvalidOperationException("no room for a hook"); var h = (Hook<T>)Hooks.Make(typeof(T), Originals[typeof(T)]); Made[typeof(T)] = (detour, h); return h; }
    static Exception No => new NotSupportedException(); public void InitializeFromAttributes(object self) => throw No; public Hook<T> HookFromFunctionPointerVariable<T>(nint a, T d) where T : Delegate => throw No; public Hook<T> HookFromImport<T>(System.Diagnostics.ProcessModule? m, string n, string f, uint o, T d) where T : Delegate => throw No; public Hook<T> HookFromSymbol<T>(string m, string e, T d, IGameInteropProvider.HookBackend b = 0) where T : Delegate => throw No;
    public Hook<T> HookFromAddress<T>(nuint a, T d, IGameInteropProvider.HookBackend b = 0) where T : Delegate => throw No; public unsafe Hook<T> HookFromAddress<T>(void* a, T d, IGameInteropProvider.HookBackend b = 0) where T : Delegate => throw No; public Hook<T> HookFromSignature<T>(string s, T d, IGameInteropProvider.HookBackend b = 0) where T : Delegate => throw No;
}
static class Hooks
{
    static readonly ModuleBuilder mod = AssemblyBuilder.DefineDynamicAssembly(new("FakeHooks"), AssemblyBuilderAccess.Run).DefineDynamicModule("m"); static readonly Dictionary<Type, Type> types = new();
    /// <summary>A Hook&lt;T&gt; that only remembers whether it is on. Dalamud's own can't be built outside of it, so this one skips the constructor.</summary>
    public static object Make(Type t, Delegate original)
    {
        if (!types.TryGetValue(t, out var made))
        {
            var b = typeof(Hook<>).MakeGenericType(t); var c = mod.DefineType("Fake" + types.Count, TypeAttributes.Public, b); c.DefineConstructor(MethodAttributes.Private, CallingConventions.Standard, Type.EmptyTypes).GetILGenerator().Emit(OpCodes.Ret); /* never run */ var orig = c.DefineField("Orig", t, FieldAttributes.Public); var on = c.DefineField("On", typeof(bool), FieldAttributes.Public); var gone = c.DefineField("Gone", typeof(int), FieldAttributes.Public);
            void Over(string name, Type ret, Action<ILGenerator> body) { var m = c.DefineMethod(name, MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.HideBySig, ret, Type.EmptyTypes); body(m.GetILGenerator()); m.GetILGenerator().Emit(OpCodes.Ret); c.DefineMethodOverride(m, b.GetMethod(name)!); }
            void Set(ILGenerator g, bool v) { g.Emit(OpCodes.Ldarg_0); g.Emit(v ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0); g.Emit(OpCodes.Stfld, on); }
            Over("get_Original", t, g => { g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ldfld, orig); }); Over("get_IsEnabled", typeof(bool), g => { g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ldfld, on); }); Over("get_BackendName", typeof(string), g => g.Emit(OpCodes.Ldstr, "fake")); Over("Enable", typeof(void), g => Set(g, true)); Over("Disable", typeof(void), g => Set(g, false));
            Over("Dispose", typeof(void), g => { Set(g, false); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ldfld, gone); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Add); g.Emit(OpCodes.Stfld, gone); }); types[t] = made = c.CreateType();
        }
        var h = RuntimeHelpers.GetUninitializedObject(made); GC.SuppressFinalize(h); made.GetField("Orig")!.SetValue(h, original); return h;
    }
    public static bool On(object h) => (bool)h.GetType().GetField("On")!.GetValue(h)!; public static int Gone(object h) => (int)h.GetType().GetField("Gone")!.GetValue(h)!;
}
