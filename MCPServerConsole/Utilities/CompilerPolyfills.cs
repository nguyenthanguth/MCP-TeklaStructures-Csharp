namespace System.Runtime.CompilerServices
{
    /// <summary>
    /// net481 predates C# 9 init-only setters/records at the runtime level.
    /// The compiler only needs this marker type to exist to allow the syntax;
    /// its presence here (instead of net5+) is what unlocks immutable DTOs on net481.
    /// </summary>
    internal static class IsExternalInit
    {
    }
}
