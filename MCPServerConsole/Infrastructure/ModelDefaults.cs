namespace MCPServerConsole.Infrastructure
{
    /// <summary>Fallback values used when a creation tool's caller omits an optional parameter.</summary>
    public static class ModelDefaults
    {
        public const string Profile = "IPE200";
        public const string ColumnProfile = "HEA200";
        public const string PlateProfile = "PL20";
        public const string Material = "S235";
        public const string Class = "1";
        public const string BoltStandard = "8.8";
        public const double BoltSize = 20.0;
        public const double BoltTolerance = 2.0;
    }
}
