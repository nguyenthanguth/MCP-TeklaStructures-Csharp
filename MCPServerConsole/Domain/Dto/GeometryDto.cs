using System.Collections.Generic;

namespace MCPServerConsole.Domain.Dto
{
    /// <summary>A point in model coordinates (mm).</summary>
    public sealed record Point3dDto(double X, double Y, double Z);

    /// <summary>A direction/magnitude vector in model coordinates (mm).</summary>
    public sealed record VectorDto(double X, double Y, double Z);

    /// <summary>A local coordinate system: origin plus X/Y axis directions.</summary>
    public sealed record CoordinateSystemDto(Point3dDto Origin, VectorDto AxisX, VectorDto AxisY);

    /// <summary>An axis-aligned bounding box.</summary>
    public sealed record BoundingBoxDto(Point3dDto MinPoint, Point3dDto MaxPoint)
    {
        public double Dx => MaxPoint.X - MinPoint.X;
        public double Dy => MaxPoint.Y - MinPoint.Y;
        public double Dz => MaxPoint.Z - MinPoint.Z;
    }

    /// <summary>The polyline that approximates a part's center line.</summary>
    public sealed record CenterLineDto(IReadOnlyList<Point3dDto> Points);

    /// <summary>A lightweight summary of a part's solid — full B-rep geometry is not JSON-friendly, so face/edge counts stand in for it.</summary>
    public sealed record SolidSummaryDto(BoundingBoxDto BoundingBox, int FaceCount, int EdgeCount);
}
