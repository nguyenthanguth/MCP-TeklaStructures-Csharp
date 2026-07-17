using System.ComponentModel;
using MCPServerConsole.Services.Interfaces;
using ModelContextProtocol.Server;

namespace MCPServerConsole.Mcp.Tools
{
    /// <summary>MCP tools for reading geometric properties of model objects.</summary>
    [McpServerToolType]
    public sealed class GeometryTools
    {
        private readonly IToolExecutor _executor;
        private readonly IGeometryService _geometry;

        public GeometryTools(IToolExecutor executor, IGeometryService geometry)
        {
            _executor = executor;
            _geometry = geometry;
        }

        [McpServerTool, Description("Get a part's solid summary: bounding box plus face/edge counts.")]
        public string GetSolid([Description("Numeric ID of the part.")] int identifierId) =>
            _executor.Execute(nameof(GetSolid), new { identifierId }, () => _geometry.GetSolid(identifierId));

        [McpServerTool, Description("Get a part's axis-aligned bounding box.")]
        public string GetBoundingBox([Description("Numeric ID of the part.")] int identifierId) =>
            _executor.Execute(nameof(GetBoundingBox), new { identifierId }, () => _geometry.GetBoundingBox(identifierId));

        [McpServerTool, Description("Get a model object's local coordinate system (origin, X axis, Y axis).")]
        public string GetCoordinateSystem([Description("Numeric ID of the object.")] int identifierId) =>
            _executor.Execute(nameof(GetCoordinateSystem), new { identifierId }, () => _geometry.GetCoordinateSystem(identifierId));

        [McpServerTool, Description("Get the polyline that approximates a part's center line.")]
        public string GetCenterLine(
            [Description("Numeric ID of the part.")] int identifierId,
            [Description("Compute the line from a solid with cuts/fittings applied (default: true).")] bool withCutsFittings = true) =>
            _executor.Execute(nameof(GetCenterLine), new { identifierId, withCutsFittings }, () => _geometry.GetCenterLine(identifierId, withCutsFittings));
    }
}
