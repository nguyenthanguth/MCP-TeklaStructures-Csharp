using System.ComponentModel;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Infrastructure;
using MCPServerConsole.Services.Interfaces;
using MCPServerConsole.Utilities;
using ModelContextProtocol.Server;

namespace MCPServerConsole.Mcp.Tools
{
    /// <summary>MCP tools that create new objects in the open Tekla model.</summary>
    [McpServerToolType]
    public sealed class ModelCreationTools
    {
        private readonly IToolExecutor _executor;
        private readonly IModelCreationService _creation;

        public ModelCreationTools(IToolExecutor executor, IModelCreationService creation)
        {
            _executor = executor;
            _creation = creation;
        }

        [McpServerTool, Description("Create a beam between two 3D points.")]
        public string CreateBeam(
            [Description("Start X (mm).")] double x1,
            [Description("Start Y (mm).")] double y1,
            [Description("Start Z (mm).")] double z1,
            [Description("End X (mm).")] double x2,
            [Description("End Y (mm).")] double y2,
            [Description("End Z (mm).")] double z2,
            [Description("Profile, e.g. IPE200.")] string profile = ModelDefaults.Profile,
            [Description("Material, e.g. S235.")] string material = ModelDefaults.Material,
            [Description("Class (color).")] string @class = ModelDefaults.Class,
            [Description("Name label.")] string name = "BEAM") =>
            _executor.Execute(nameof(CreateBeam), new { x1, y1, z1, x2, y2, z2, profile, material, @class, name }, () =>
                _creation.CreateBeam(new Point3dDto(x1, y1, z1), new Point3dDto(x2, y2, z2), profile, material, @class, name));

        [McpServerTool, Description("Create a column at a base point with given height.")]
        public string CreateColumn(
            [Description("Base X (mm).")] double x,
            [Description("Base Y (mm).")] double y,
            [Description("Base Z (mm).")] double z,
            [Description("Height (mm).")] double height,
            [Description("Profile, e.g. HEA200.")] string profile = ModelDefaults.ColumnProfile,
            [Description("Material, e.g. S235.")] string material = ModelDefaults.Material,
            [Description("Class (color).")] string @class = ModelDefaults.Class,
            [Description("Name label.")] string name = "COLUMN") =>
            _executor.Execute(nameof(CreateColumn), new { x, y, z, height, profile, material, @class, name }, () =>
                _creation.CreateColumn(new Point3dDto(x, y, z), height, profile, material, @class, name));

        [McpServerTool, Description("Create a poly beam (multi-segment beam) from flat XYZ coordinates: [x1,y1,z1, x2,y2,z2, ...]. Min 2 points.")]
        public string CreatePolyBeam(
            [Description("Flat XYZ coords: [x1,y1,z1, x2,y2,z2, ...].")] double[] coordinates,
            [Description("Profile, e.g. IPE200.")] string profile = ModelDefaults.Profile,
            [Description("Material, e.g. S235.")] string material = ModelDefaults.Material,
            [Description("Class (color).")] string @class = ModelDefaults.Class,
            [Description("Name label.")] string name = "POLYBEAM") =>
            _executor.Execute(nameof(CreatePolyBeam), new { coordinates, profile, material, @class, name }, () =>
                _creation.CreatePolyBeam(FlatCoordinates.ToPoints(coordinates, minPoints: 2), profile, material, @class, name));

        [McpServerTool, Description("Create a rectangular plate defined by origin (x,y,z), width (X axis), and length (Y axis).")]
        public string CreateRectangularPlate(
            [Description("Origin X (mm).")] double x,
            [Description("Origin Y (mm).")] double y,
            [Description("Elevation Z (mm).")] double z,
            [Description("Width along X (mm).")] double width,
            [Description("Length along Y (mm).")] double length,
            [Description("Thickness profile, e.g. PL20.")] string profile = ModelDefaults.PlateProfile,
            [Description("Material, e.g. S235.")] string material = ModelDefaults.Material,
            [Description("Class (color).")] string @class = ModelDefaults.Class,
            [Description("Name label.")] string name = "PLATE") =>
            _executor.Execute(nameof(CreateRectangularPlate), new { x, y, z, width, length, profile, material, @class, name }, () =>
                _creation.CreateRectangularPlate(new Point3dDto(x, y, z), width, length, profile, material, @class, name));

        [McpServerTool, Description("Create a polygon plate from flat XYZ coordinates: [x1,y1,z1, x2,y2,z2, ...]. Min 3 corners.")]
        public string CreatePolygonPlate(
            [Description("Flat XYZ coords: [x1,y1,z1, x2,y2,z2, ...].")] double[] coordinates,
            [Description("Thickness profile, e.g. PL20.")] string profile = ModelDefaults.PlateProfile,
            [Description("Material, e.g. S235.")] string material = ModelDefaults.Material,
            [Description("Class (color).")] string @class = ModelDefaults.Class,
            [Description("Name label.")] string name = "PLATE") =>
            _executor.Execute(nameof(CreatePolygonPlate), new { coordinates, profile, material, @class, name }, () =>
                _creation.CreatePolygonPlate(FlatCoordinates.ToPoints(coordinates, minPoints: 3), profile, material, @class, name));

        [McpServerTool, Description("Create a bolt array between two Tekla model parts.")]
        public string CreateBoltArray(
            [Description("ID of primary part (bolt receiver).")] int primaryId,
            [Description("ID of secondary part (bolted part).")] int secondaryId,
            [Description("First bolt X (mm).")] double x,
            [Description("First bolt Y (mm).")] double y,
            [Description("First bolt Z (mm).")] double z,
            [Description("Bolts in X direction (default: 2).")] int boltsX = 2,
            [Description("Bolts in Y direction (default: 1).")] int boltsY = 1,
            [Description("Spacing X (mm) (default: 100).")] double spacingX = 100,
            [Description("Spacing Y (mm) (default: 100).")] double spacingY = 100,
            [Description("Bolt standard, e.g. 8.8.")] string standard = ModelDefaults.BoltStandard,
            [Description("Bolt diameter (mm) (default: 20).")] double size = ModelDefaults.BoltSize) =>
            _executor.Execute(nameof(CreateBoltArray), new { primaryId, secondaryId, x, y, z, boltsX, boltsY, spacingX, spacingY, standard, size }, () =>
                _creation.CreateBoltArray(primaryId, secondaryId, new Point3dDto(x, y, z), boltsX, boltsY, spacingX, spacingY, standard, size));

        [McpServerTool, Description("Create a straight reinforcing bar (SingleRebar) along flat XYZ coordinates: [x1,y1,z1, x2,y2,z2, ...]. Min 2 points.")]
        public string CreateRebar(
            [Description("ID of the part the rebar belongs to.")] int fatherPartId,
            [Description("Flat XYZ coords: [x1,y1,z1, x2,y2,z2, ...].")] double[] coordinates,
            [Description("Rebar size, e.g. 12.")] string size = "12",
            [Description("Rebar grade, e.g. A500HW.")] string grade = "A500HW",
            [Description("Class (color).")] int @class = 1) =>
            _executor.Execute(nameof(CreateRebar), new { fatherPartId, coordinates, size, grade, @class }, () =>
                _creation.CreateRebar(fatherPartId, FlatCoordinates.ToPoints(coordinates, minPoints: 2), size, grade, @class));

        [McpServerTool, Description("Create many beams in one call and commit once. Coordinates are flat XYZ pairs per beam: [x1,y1,z1,x2,y2,z2, x1,y1,z1,x2,y2,z2, ...] (6 values per beam). Much faster than repeated create_beam.")]
        public string CreateBeamsBatch(
            [Description("Flat coords, 6 values per beam: [startXYZ, endXYZ, ...].")] double[] coordinates,
            [Description("Profile for all beams.")] string profile = ModelDefaults.Profile,
            [Description("Material for all beams.")] string material = ModelDefaults.Material,
            [Description("Class (color).")] string @class = ModelDefaults.Class,
            [Description("Name prefix; beams are named PREFIX-1, PREFIX-2, ...")] string namePrefix = "BEAM") =>
            _executor.Execute(nameof(CreateBeamsBatch), new { coordinates, profile, material, @class, namePrefix }, () =>
            {
                if (coordinates.Length % 6 != 0 || coordinates.Length == 0)
                    throw new System.ArgumentException("coordinates must contain 6 values (two XYZ points) per beam.");
                var segments = new System.Collections.Generic.List<BeamSegmentDto>();
                for (int i = 0; i < coordinates.Length; i += 6)
                    segments.Add(new BeamSegmentDto(
                        new Point3dDto(coordinates[i], coordinates[i + 1], coordinates[i + 2]),
                        new Point3dDto(coordinates[i + 3], coordinates[i + 4], coordinates[i + 5])));
                return _creation.CreateBeamsBatch(segments, profile, material, @class, namePrefix);
            });

        [McpServerTool, Description("Create many equal-height columns in one call and commit once. Coordinates are flat XYZ base points: [x1,y1,z1, x2,y2,z2, ...] (3 values per column).")]
        public string CreateColumnsBatch(
            [Description("Flat base points, 3 values per column.")] double[] basePoints,
            [Description("Height of every column (mm).")] double height,
            [Description("Profile for all columns.")] string profile = ModelDefaults.ColumnProfile,
            [Description("Material for all columns.")] string material = ModelDefaults.Material,
            [Description("Class (color).")] string @class = ModelDefaults.Class,
            [Description("Name prefix; columns are named PREFIX-1, PREFIX-2, ...")] string namePrefix = "COLUMN") =>
            _executor.Execute(nameof(CreateColumnsBatch), new { basePoints, height, profile, material, @class, namePrefix }, () =>
                _creation.CreateColumnsBatch(FlatCoordinates.ToPoints(basePoints, minPoints: 1), height, profile, material, @class, namePrefix));
    }
}
