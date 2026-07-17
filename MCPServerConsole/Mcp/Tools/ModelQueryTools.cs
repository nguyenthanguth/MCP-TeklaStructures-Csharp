using System.ComponentModel;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Services.Interfaces;
using ModelContextProtocol.Server;

namespace MCPServerConsole.Mcp.Tools
{
    /// <summary>MCP tools for reading objects out of the open Tekla model.</summary>
    [McpServerToolType]
    public sealed class ModelQueryTools
    {
        private readonly IToolExecutor _executor;
        private readonly IModelQueryService _query;

        public ModelQueryTools(IToolExecutor executor, IModelQueryService query)
        {
            _executor = executor;
            _query = query;
        }

        [McpServerTool, Description("Get the currently open model's name, path, and phase.")]
        public string GetModelInfo() =>
            _executor.Execute(nameof(GetModelInfo), null, () => _query.GetModelInfo());

        [McpServerTool, Description("Count model objects by type (beams, columns, plates, bolts, rebars, etc.).")]
        public string GetModelStatistics() =>
            _executor.Execute(nameof(GetModelStatistics), null, () => _query.GetModelStatistics());

        [McpServerTool, Description("Look up any model object by its numeric ID, mapped to its richest known type.")]
        public string GetObject([Description("Numeric ID of the object.")] int identifierId) =>
            _executor.Execute(nameof(GetObject), new { identifierId }, () => _query.GetObject(identifierId));

        [McpServerTool, Description("List the first N objects in the model, mapped to their richest known type.")]
        public string GetObjects([Description("Max objects to return (default: 50).")] int maxCount = 50) =>
            _executor.Execute(nameof(GetObjects), new { maxCount }, () =>
            {
                var objects = _query.GetObjects(maxCount);
                return new { count = objects.Count, objects };
            });

        [McpServerTool, Description("Look up a structural part (beam, column, or plate) by its numeric ID.")]
        public string GetPart([Description("Numeric ID of the part.")] int identifierId) =>
            _executor.Execute(nameof(GetPart), new { identifierId }, () => _query.GetPart(identifierId));

        [McpServerTool, Description("Look up a single beam by its numeric ID.")]
        public string GetBeam([Description("Numeric ID of the beam.")] int identifierId) =>
            _executor.Execute(nameof(GetBeam), new { identifierId }, () => _query.GetBeam(identifierId));

        [McpServerTool, Description("Look up a single plate (ContourPlate) by its numeric ID.")]
        public string GetPlate([Description("Numeric ID of the plate.")] int identifierId) =>
            _executor.Execute(nameof(GetPlate), new { identifierId }, () => _query.GetPlate(identifierId));

        [McpServerTool, Description("Look up a single bolt array by its numeric ID.")]
        public string GetBolt([Description("Numeric ID of the bolt array.")] int identifierId) =>
            _executor.Execute(nameof(GetBolt), new { identifierId }, () => _query.GetBolt(identifierId));

        [McpServerTool, Description("Look up a single reinforcing bar (SingleRebar, RebarGroup, or RebarSet) by its numeric ID.")]
        public string GetRebar([Description("Numeric ID of the reinforcement.")] int identifierId) =>
            _executor.Execute(nameof(GetRebar), new { identifierId }, () => _query.GetRebar(identifierId));

        [McpServerTool, Description("List all beams in the model.")]
        public string GetBeams([Description("Max beams to return (default: 50).")] int maxCount = 50) =>
            _executor.Execute(nameof(GetBeams), new { maxCount }, () =>
            {
                var beams = _query.GetBeams(maxCount);
                return new { count = beams.Count, beams };
            });

        [McpServerTool, Description("List all columns in the model.")]
        public string GetColumns([Description("Max columns to return (default: 50).")] int maxCount = 50) =>
            _executor.Execute(nameof(GetColumns), new { maxCount }, () =>
            {
                var columns = _query.GetColumns(maxCount);
                return new { count = columns.Count, columns };
            });

        [McpServerTool, Description("List all plates (ContourPlate) in the model.")]
        public string GetPlates([Description("Max plates to return (default: 50).")] int maxCount = 50) =>
            _executor.Execute(nameof(GetPlates), new { maxCount }, () =>
            {
                var plates = _query.GetPlates(maxCount);
                return new { count = plates.Count, plates };
            });

        [McpServerTool, Description("List all bolt arrays in the model.")]
        public string GetBoltArrays([Description("Max bolt arrays to return (default: 50).")] int maxCount = 50) =>
            _executor.Execute(nameof(GetBoltArrays), new { maxCount }, () =>
            {
                var boltArrays = _query.GetBoltArrays(maxCount);
                return new { count = boltArrays.Count, boltArrays };
            });

        [McpServerTool, Description("List all reinforcing bars (SingleRebar, RebarGroup, RebarSet) in the model.")]
        public string GetRebars([Description("Max rebars to return (default: 50).")] int maxCount = 50) =>
            _executor.Execute(nameof(GetRebars), new { maxCount }, () =>
            {
                var rebars = _query.GetRebars(maxCount);
                return new { count = rebars.Count, rebars };
            });

        [McpServerTool, Description("List objects intersecting the axis-aligned box spanned by two corner points (mm).")]
        public string GetObjectsByBoundingBox(
            [Description("Box min corner X (mm).")] double minX,
            [Description("Box min corner Y (mm).")] double minY,
            [Description("Box min corner Z (mm).")] double minZ,
            [Description("Box max corner X (mm).")] double maxX,
            [Description("Box max corner Y (mm).")] double maxY,
            [Description("Box max corner Z (mm).")] double maxZ,
            [Description("Max objects to return (default: 50).")] int maxCount = 50) =>
            _executor.Execute(nameof(GetObjectsByBoundingBox), new { minX, minY, minZ, maxX, maxY, maxZ, maxCount }, () =>
            {
                var objects = _query.GetObjectsByBoundingBox(new Point3dDto(minX, minY, minZ), new Point3dDto(maxX, maxY, maxZ), maxCount);
                return new { count = objects.Count, objects };
            });

        [McpServerTool, Description("List objects matching a selection filter saved in the model (filter name as shown in Tekla's filter dialog).")]
        public string GetObjectsByFilterName(
            [Description("Saved selection filter name.")] string filterName,
            [Description("Max objects to return (default: 50).")] int maxCount = 50) =>
            _executor.Execute(nameof(GetObjectsByFilterName), new { filterName, maxCount }, () =>
            {
                var objects = _query.GetObjectsByFilterName(filterName, maxCount);
                return new { count = objects.Count, objects };
            });

        [McpServerTool, Description("Get the assembly a part belongs to: assembly id, main part, and secondary parts.")]
        public string GetAssembly([Description("Numeric ID of the part.")] int partId) =>
            _executor.Execute(nameof(GetAssembly), new { partId }, () => _query.GetAssembly(partId));
    }
}
