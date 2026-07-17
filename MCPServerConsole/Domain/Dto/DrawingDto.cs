using System;

namespace MCPServerConsole.Domain.Dto
{
    public sealed record DrawingDto(
        string Name,
        string Type,
        string Mark,
        bool IsFrozen,
        bool IsIssued,
        bool IsLocked,
        DateTime ModificationDate);

    public sealed record ViewDto(string Name, string ViewType, double Width, double Height, Point3dDto Origin);

    public sealed record MarkResultDto(bool Inserted, int TargetObjectId, Point3dDto InsertionPoint);

    public sealed record DimensionSetResultDto(bool Inserted, int PointCount, double Distance);
}
