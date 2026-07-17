namespace MCPServerConsole.Domain.Dto
{
    /// <summary>
    /// A catalog profile entry. <paramref name="Definition"/> is the profile's raw parameter
    /// string (e.g. the value used to build a Tekla ProfileString like "HEA200") — the
    /// Tekla Open API does not expose a separate display name for catalog profile items.
    /// </summary>
    public sealed record ProfileItemDto(string Definition, string ProfileType, string ProfileSubType, int CrossSectionCount, bool IsParametric);

    public sealed record MaterialItemDto(string Name, string Type, int DesignCode, double ModulusOfElasticity, double ProfileDensity, double PlateDensity);

    public sealed record BoltItemDto(string Standard, double Size, string Type, System.Collections.Generic.IReadOnlyList<double> AvailableLengths);

    /// <summary><paramref name="Source"/> is "library", "parametric", or "notFound".</summary>
    public sealed record ProfileValidationDto(string ProfileName, bool IsValid, string Source);

    public sealed record MaterialValidationDto(string MaterialName, bool IsValid);
}
