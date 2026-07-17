using System.Collections.Generic;

namespace MCPServerConsole.Domain.Dto
{
    public sealed record ModelInfoDto(string ModelName, string ModelPath, string CurrentPhase);

    public sealed record ModelStatisticsDto(int Beams, int Columns, int Plates, int Bolts, int Rebars, int Other, int Total);

    public sealed record BeamDto(
        int Id,
        string Name,
        string Type,
        string Profile,
        string Material,
        string Class,
        string Finish,
        Point3dDto StartPoint,
        Point3dDto EndPoint,
        PositionDto Position);

    public sealed record PlateDto(
        int Id,
        string Name,
        string Profile,
        string Material,
        string Class,
        string Finish,
        IReadOnlyList<Point3dDto> ContourPoints);

    public sealed record BoltArrayDto(
        int Id,
        string Standard,
        double Size,
        double Tolerance,
        int PrimaryPartId,
        int SecondaryPartId,
        Point3dDto FirstPosition,
        Point3dDto SecondPosition);

    /// <summary>Covers the three Tekla reinforcement kinds (SingleRebar, RebarGroup, RebarSet) with a shared shape.</summary>
    public sealed record RebarDto(
        int Id,
        string ReinforcementKind,
        string? Name,
        string Size,
        string Grade,
        string Class,
        Point3dDto? StartPoint,
        Point3dDto? EndPoint);

    public sealed record TakeOffItemDto(int Id, string Type, string Name, string Profile, string Material, string Class, double LengthMm);

    public sealed record TakeOffSummaryDto(string ProfileMaterial, int Count, double TotalLengthMm);

    public sealed record MaterialTakeOffDto(int TotalItems, IReadOnlyList<TakeOffItemDto> Items, IReadOnlyList<TakeOffSummaryDto> Summary);

    /// <summary>One straight segment of a batch beam-creation request.</summary>
    public sealed record BeamSegmentDto(Point3dDto Start, Point3dDto End);

    /// <summary>
    /// Outcome of a batch creation: all successful inserts are committed in one
    /// CommitChanges; <paramref name="FailedIndices"/> lists the 0-based positions
    /// of the requested items Tekla rejected.
    /// </summary>
    public sealed record BatchCreateResultDto<T>(int Requested, int Created, IReadOnlyList<T> Items, IReadOnlyList<int> FailedIndices);
}
