namespace MCPServerConsole.Domain.Dto
{
    /// <summary>Minimal identity + type info for any model or drawing object.</summary>
    public sealed record ObjectRefDto(int Id, string Type, string? Name);

    /// <summary>A single user-defined attribute (UDA) value read from a model object.</summary>
    public sealed record UserPropertyDto(string AttributeName, string? Value, string ValueType, bool Found);

    /// <summary>Placement of a part's profile relative to its reference line (Tekla's Position class).</summary>
    public sealed record PositionDto(
        string Plane,
        double PlaneOffset,
        string Depth,
        double DepthOffset,
        string Rotation,
        double RotationOffset);
}
