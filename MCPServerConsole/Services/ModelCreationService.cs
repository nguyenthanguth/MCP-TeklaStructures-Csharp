using System;
using System.Collections;
using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Infrastructure;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="IModelCreationService"/>
    public sealed class ModelCreationService : IModelCreationService
    {
        private readonly ITeklaConnectionService _connection;
        private readonly ICatalogService _catalog;

        public ModelCreationService(ITeklaConnectionService connection, ICatalogService catalog)
        {
            _connection = connection;
            _catalog = catalog;
        }

        public BeamDto CreateBeam(Point3dDto start, Point3dDto end, string profile, string material, string @class, string name)
        {
            var model = _connection.GetConnectedModel();
            var beam = new Beam(Beam.BeamTypeEnum.BEAM)
            {
                StartPoint = ToPoint(start),
                EndPoint = ToPoint(end),
                Name = name,
                Class = @class
            };
            beam.Profile.ProfileString = profile;
            beam.Material.MaterialString = material;
            InsertOrThrow(beam, model, "beam", profile, material);
            return TeklaObjectMapper.ToDto(beam);
        }

        public BeamDto CreateColumn(Point3dDto basePoint, double height, string profile, string material, string @class, string name)
        {
            var model = _connection.GetConnectedModel();
            var column = new Beam(Beam.BeamTypeEnum.COLUMN)
            {
                StartPoint = ToPoint(basePoint),
                EndPoint = new Point(basePoint.X, basePoint.Y, basePoint.Z + height),
                Name = name,
                Class = @class
            };
            column.Profile.ProfileString = profile;
            column.Material.MaterialString = material;
            InsertOrThrow(column, model, "column", profile, material);
            return TeklaObjectMapper.ToDto(column);
        }

        public PolyBeamDto CreatePolyBeam(IReadOnlyList<Point3dDto> points, string profile, string material, string @class, string name)
        {
            if (points.Count < 2)
                throw new ArgumentException("A poly beam needs at least 2 points.");

            var model = _connection.GetConnectedModel();
            var polyBeam = new PolyBeam(PolyBeam.PolyBeamTypeEnum.BEAM) { Name = name, Class = @class };
            polyBeam.Profile.ProfileString = profile;
            polyBeam.Material.MaterialString = material;
            foreach (var p in points)
                polyBeam.Contour.ContourPoints.Add(new ContourPoint(ToPoint(p), null));
            InsertOrThrow(polyBeam, model, "poly beam", profile, material);
            return TeklaObjectMapper.ToDto(polyBeam);
        }

        public PlateDto CreateRectangularPlate(Point3dDto origin, double width, double length, string profile, string material, string @class, string name)
        {
            var corners = new[]
            {
                origin,
                origin with { X = origin.X + width },
                origin with { X = origin.X + width, Y = origin.Y + length },
                origin with { Y = origin.Y + length }
            };
            return CreatePolygonPlate(corners, profile, material, @class, name);
        }

        public PlateDto CreatePolygonPlate(IReadOnlyList<Point3dDto> corners, string profile, string material, string @class, string name)
        {
            if (corners.Count < 3)
                throw new ArgumentException("A plate needs at least 3 corner points.");

            var model = _connection.GetConnectedModel();
            var plate = new ContourPlate { Name = name, Class = @class };
            plate.Profile.ProfileString = profile;
            plate.Material.MaterialString = material;
            var contourPoints = new ArrayList();
            foreach (var c in corners)
                contourPoints.Add(new ContourPoint(ToPoint(c), null));
            plate.Contour.ContourPoints = contourPoints;
            InsertOrThrow(plate, model, "plate", profile, material);
            return TeklaObjectMapper.ToDto(plate);
        }

        public BoltArrayDto CreateBoltArray(
            int primaryPartId,
            int secondaryPartId,
            Point3dDto firstBoltPosition,
            int boltsX,
            int boltsY,
            double spacingX,
            double spacingY,
            string standard,
            double size)
        {
            var model = _connection.GetConnectedModel();
            var primary = (Part)_connection.GetObjectOrThrow(model, primaryPartId);
            var secondary = (Part)_connection.GetObjectOrThrow(model, secondaryPartId);

            var first = ToPoint(firstBoltPosition);
            var boltArray = new BoltArray
            {
                PartToBoltTo = primary,
                PartToBeBolted = secondary,
                FirstPosition = first,
                SecondPosition = new Point(first.X + spacingX, first.Y, first.Z),
                BoltStandard = standard,
                BoltSize = size,
                Tolerance = Infrastructure.ModelDefaults.BoltTolerance,
                ThreadInMaterial = BoltGroup.BoltThreadInMaterialEnum.THREAD_IN_MATERIAL_YES
            };
            for (int i = 0; i < boltsX - 1; i++) boltArray.AddBoltDistX(spacingX);
            for (int i = 0; i < boltsY - 1; i++) boltArray.AddBoltDistY(spacingY);
            InsertOrThrow(boltArray, model, "bolt array");
            return TeklaObjectMapper.ToDto(boltArray);
        }

        public RebarDto CreateRebar(int fatherPartId, IReadOnlyList<Point3dDto> polygonPoints, string size, string grade, int @class)
        {
            if (polygonPoints.Count < 2)
                throw new ArgumentException("A rebar needs at least 2 polygon points.");

            var model = _connection.GetConnectedModel();
            var father = _connection.GetObjectOrThrow(model, fatherPartId);

            var polygon = new Polygon { Points = new ArrayList() };
            foreach (var p in polygonPoints)
                polygon.Points.Add(ToPoint(p));

            var rebar = new SingleRebar
            {
                Father = father,
                Polygon = polygon,
                Size = size,
                Grade = grade,
                Class = @class,
                StartHook = new RebarHookData { Shape = RebarHookData.RebarHookShapeEnum.NO_HOOK },
                EndHook = new RebarHookData { Shape = RebarHookData.RebarHookShapeEnum.NO_HOOK }
            };
            InsertOrThrow(rebar, model, "rebar");
            return TeklaObjectMapper.ToDto(rebar);
        }

        public BatchCreateResultDto<BeamDto> CreateBeamsBatch(IReadOnlyList<BeamSegmentDto> segments, string profile, string material, string @class, string namePrefix)
        {
            if (segments.Count == 0)
                throw new ArgumentException("segments must not be empty.");

            var model = _connection.GetConnectedModel();
            var created = new List<BeamDto>();
            var failed = new List<int>();

            for (int i = 0; i < segments.Count; i++)
            {
                var beam = new Beam(Beam.BeamTypeEnum.BEAM)
                {
                    StartPoint = ToPoint(segments[i].Start),
                    EndPoint = ToPoint(segments[i].End),
                    Name = $"{namePrefix}-{i + 1}",
                    Class = @class
                };
                beam.Profile.ProfileString = profile;
                beam.Material.MaterialString = material;
                if (beam.Insert()) created.Add(TeklaObjectMapper.ToDto(beam));
                else failed.Add(i);
            }

            CommitBatch(model, created.Count, failed, profile, material, "beam");
            return new BatchCreateResultDto<BeamDto>(segments.Count, created.Count, created, failed);
        }

        public BatchCreateResultDto<BeamDto> CreateColumnsBatch(IReadOnlyList<Point3dDto> basePoints, double height, string profile, string material, string @class, string namePrefix)
        {
            if (basePoints.Count == 0)
                throw new ArgumentException("basePoints must not be empty.");

            var model = _connection.GetConnectedModel();
            var created = new List<BeamDto>();
            var failed = new List<int>();

            for (int i = 0; i < basePoints.Count; i++)
            {
                var p = basePoints[i];
                var column = new Beam(Beam.BeamTypeEnum.COLUMN)
                {
                    StartPoint = ToPoint(p),
                    EndPoint = new Point(p.X, p.Y, p.Z + height),
                    Name = $"{namePrefix}-{i + 1}",
                    Class = @class
                };
                column.Profile.ProfileString = profile;
                column.Material.MaterialString = material;
                if (column.Insert()) created.Add(TeklaObjectMapper.ToDto(column));
                else failed.Add(i);
            }

            CommitBatch(model, created.Count, failed, profile, material, "column");
            return new BatchCreateResultDto<BeamDto>(basePoints.Count, created.Count, created, failed);
        }

        private static Point ToPoint(Point3dDto p) => new Point(p.X, p.Y, p.Z);

        /// <summary>Commits successful batch inserts; throws (nothing to commit) only when every item failed.</summary>
        private void CommitBatch(Model model, int createdCount, List<int> failed, string profile, string material, string kind)
        {
            if (createdCount > 0)
                model.CommitChanges();
            if (createdCount == 0 && failed.Count > 0)
                throw new InvalidOperationException($"All {failed.Count} {kind} inserts were rejected.{CatalogHint(profile, material)}");
        }

        private void InsertOrThrow(ModelObject obj, Model model, string kind, string? profile = null, string? material = null)
        {
            if (!obj.Insert())
                throw new InvalidOperationException($"Tekla rejected the {kind} insert (Insert() returned false).{CatalogHint(profile, material)}");
            model.CommitChanges();
        }

        /// <summary>
        /// Builds a diagnostic suffix for a failed insert: Insert() itself reports nothing,
        /// so probe the catalog for the two most common causes (unknown profile/material).
        /// </summary>
        private string CatalogHint(string? profile, string? material)
        {
            var hints = new List<string>();
            try
            {
                if (profile != null && !_catalog.ValidateProfile(profile).IsValid)
                    hints.Add($"profile '{profile}' was not found in this model's catalog — use get_profiles/validate_profile, or a parametric profile such as '300*150' or 'PL20'");
                // Material is a weaker signal: Tekla routinely accepts material names missing
                // from the catalog, so only point at it when the profile checked out.
                else if (material != null && !_catalog.ValidateMaterial(material).IsValid)
                    hints.Add($"material '{material}' is not in the material catalog (sometimes tolerated by Tekla — check get_materials)");
            }
            catch { /* Hint is best-effort; never mask the original failure */ }
            return hints.Count > 0 ? " Likely cause: " + string.Join("; ", hints) + "." : "";
        }
    }
}
