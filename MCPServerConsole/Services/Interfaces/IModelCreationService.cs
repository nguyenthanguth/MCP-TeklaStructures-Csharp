using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>Creates new objects in the open Tekla model.</summary>
    public interface IModelCreationService
    {
        BeamDto CreateBeam(Point3dDto start, Point3dDto end, string profile, string material, string @class, string name);
        BeamDto CreateColumn(Point3dDto basePoint, double height, string profile, string material, string @class, string name);
        PolyBeamDto CreatePolyBeam(IReadOnlyList<Point3dDto> points, string profile, string material, string @class, string name);
        PlateDto CreateRectangularPlate(Point3dDto origin, double width, double length, string profile, string material, string @class, string name);
        PlateDto CreatePolygonPlate(IReadOnlyList<Point3dDto> corners, string profile, string material, string @class, string name);

        BoltArrayDto CreateBoltArray(
            int primaryPartId,
            int secondaryPartId,
            Point3dDto firstBoltPosition,
            int boltsX,
            int boltsY,
            double spacingX,
            double spacingY,
            string standard,
            double size);

        RebarDto CreateRebar(int fatherPartId, IReadOnlyList<Point3dDto> polygonPoints, string size, string grade, int @class);

        /// <summary>Inserts many beams and commits once; rejected segments are reported, not thrown.</summary>
        BatchCreateResultDto<BeamDto> CreateBeamsBatch(IReadOnlyList<BeamSegmentDto> segments, string profile, string material, string @class, string namePrefix);

        /// <summary>Inserts many equal-height columns (one per base point) and commits once.</summary>
        BatchCreateResultDto<BeamDto> CreateColumnsBatch(IReadOnlyList<Point3dDto> basePoints, double height, string profile, string material, string @class, string namePrefix);
    }
}
