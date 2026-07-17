using System.Collections;
using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;

namespace MCPServerConsole.Infrastructure
{
    /// <summary>
    /// Translates raw Tekla Open API objects into immutable DTOs. This is the only place
    /// in the codebase allowed to read Tekla model-object properties directly, so the rest
    /// of the application never depends on Tekla API shapes.
    /// </summary>
    public static class TeklaObjectMapper
    {
        public static Point3dDto ToDto(Point p) => new Point3dDto(p.X, p.Y, p.Z);

        public static VectorDto ToDto(Vector v) => new VectorDto(v.X, v.Y, v.Z);

        public static CoordinateSystemDto ToDto(CoordinateSystem cs) =>
            new CoordinateSystemDto(ToDto(cs.Origin), ToDto(cs.AxisX), ToDto(cs.AxisY));

        public static BoundingBoxDto ToDto(Solid solid) =>
            new BoundingBoxDto(ToDto(solid.MinimumPoint), ToDto(solid.MaximumPoint));

        public static PositionDto ToDto(Position position) => new PositionDto(
            position.Plane.ToString(),
            position.PlaneOffset,
            position.Depth.ToString(),
            position.DepthOffset,
            position.Rotation.ToString(),
            position.RotationOffset);

        public static BeamDto ToDto(Beam b) => new BeamDto(
            b.Identifier.ID,
            b.Name,
            b.Type.ToString(),
            b.Profile.ProfileString,
            b.Material.MaterialString,
            b.Class,
            b.Finish,
            ToDto(b.StartPoint),
            ToDto(b.EndPoint),
            ToDto(b.Position));

        public static PlateDto ToDto(ContourPlate p)
        {
            var points = new List<Point3dDto>();
            foreach (ContourPoint cp in p.Contour.ContourPoints)
                points.Add(new Point3dDto(cp.X, cp.Y, cp.Z));

            return new PlateDto(p.Identifier.ID, p.Name, p.Profile.ProfileString, p.Material.MaterialString, p.Class, p.Finish, points);
        }

        public static BoltArrayDto ToDto(BoltArray ba) => new BoltArrayDto(
            ba.Identifier.ID,
            ba.BoltStandard,
            ba.BoltSize,
            ba.Tolerance,
            ba.PartToBoltTo is Part primary ? primary.Identifier.ID : 0,
            ba.PartToBeBolted is Part secondary ? secondary.Identifier.ID : 0,
            ToDto(ba.FirstPosition),
            ToDto(ba.SecondPosition));

        public static RebarDto ToDto(SingleRebar r)
        {
            Point3dDto? start = null, end = null;
            if (r.Polygon?.Points is IEnumerable pts)
            {
                Point? first = null, last = null;
                foreach (Point pt in pts)
                {
                    first ??= pt;
                    last = pt;
                }
                if (first != null) start = ToDto(first);
                if (last != null) end = ToDto(last);
            }
            return new RebarDto(r.Identifier.ID, "SingleRebar", r.Name, r.Size, r.Grade, r.Class.ToString(), start, end);
        }

        public static RebarDto ToDto(RebarGroup g) => new RebarDto(
            g.Identifier.ID,
            "RebarGroup",
            g.Name,
            g.Size,
            g.Grade,
            g.Class.ToString(),
            ToDto(g.StartPoint),
            ToDto(g.EndPoint));

        public static RebarDto ToDto(RebarSet s) => new RebarDto(
            s.Identifier.ID,
            "RebarSet",
            null,
            s.RebarProperties?.Size ?? string.Empty,
            s.RebarProperties?.Grade ?? string.Empty,
            string.Empty,
            null,
            null);

        public static PolyBeamDto ToDto(PolyBeam pb)
        {
            var points = new List<Point3dDto>();
            foreach (ContourPoint cp in pb.Contour.ContourPoints)
                points.Add(new Point3dDto(cp.X, cp.Y, cp.Z));

            return new PolyBeamDto(pb.Identifier.ID, pb.Name, pb.Type.ToString(), pb.Profile.ProfileString, pb.Material.MaterialString, pb.Class, pb.Finish, points);
        }

        public static ObjectRefDto ToObjectRefDto(ModelObject obj)
        {
            string? name = obj switch
            {
                Beam b => b.Name,
                ContourPlate p => p.Name,
                SingleRebar r => r.Name,
                RebarGroup g => g.Name,
                _ => null
            };
            return new ObjectRefDto(obj.Identifier.ID, obj.GetType().Name, name);
        }

        /// <summary>Maps any model object to its richest known DTO, falling back to <see cref="ObjectRefDto"/>.</summary>
        public static object ToDynamicDto(ModelObject obj) => obj switch
        {
            Beam b => ToDto(b),
            ContourPlate p => ToDto(p),
            BoltArray ba => ToDto(ba),
            SingleRebar r => ToDto(r),
            RebarGroup g => ToDto(g),
            RebarSet s => ToDto(s),
            _ => ToObjectRefDto(obj)
        };
    }
}
