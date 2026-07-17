using System.ComponentModel;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Services.Interfaces;
using MCPServerConsole.Utilities;
using ModelContextProtocol.Server;

namespace MCPServerConsole.Mcp.Tools
{
    /// <summary>MCP tools for creating and managing Tekla drawings.</summary>
    [McpServerToolType]
    public sealed class DrawingTools
    {
        private readonly IToolExecutor _executor;
        private readonly IDrawingService _drawings;

        public DrawingTools(IToolExecutor executor, IDrawingService drawings)
        {
            _executor = executor;
            _drawings = drawings;
        }

        [McpServerTool, Description("List all drawings in the model.")]
        public string GetDrawings() =>
            _executor.Execute(nameof(GetDrawings), null, () =>
            {
                var drawings = _drawings.GetDrawings();
                return new { count = drawings.Count, drawings };
            });

        [McpServerTool, Description("Create a new GA (general arrangement) drawing.")]
        public string CreateGaDrawing(
            [Description("Drawing name.")] string name,
            [Description("Drawing attribute file name, or omit for the default ('standard').")] string? attributeFile = null) =>
            _executor.Execute(nameof(CreateGaDrawing), new { name, attributeFile }, () => _drawings.CreateGaDrawing(name, attributeFile));

        [McpServerTool, Description("Create a new assembly drawing for the assembly containing the given part.")]
        public string CreateAssemblyDrawing(
            [Description("ID of a part belonging to the assembly.")] int assemblyPartId,
            [Description("Drawing attribute file name, or omit for the default.")] string? attributeFile = null) =>
            _executor.Execute(nameof(CreateAssemblyDrawing), new { assemblyPartId, attributeFile }, () => _drawings.CreateAssemblyDrawing(assemblyPartId, attributeFile));

        [McpServerTool, Description("Create a new single-part drawing for the given part.")]
        public string CreateSinglePartDrawing(
            [Description("ID of the part.")] int partId,
            [Description("Drawing attribute file name, or omit for the default.")] string? attributeFile = null) =>
            _executor.Execute(nameof(CreateSinglePartDrawing), new { partId, attributeFile }, () => _drawings.CreateSinglePartDrawing(partId, attributeFile));

        [McpServerTool, Description("Create a new cast-unit drawing for the given part's cast unit.")]
        public string CreateCastUnitDrawing(
            [Description("ID of a part belonging to the cast unit.")] int castUnitPartId,
            [Description("Drawing attribute file name, or omit for the default.")] string? attributeFile = null) =>
            _executor.Execute(nameof(CreateCastUnitDrawing), new { castUnitPartId, attributeFile }, () => _drawings.CreateCastUnitDrawing(castUnitPartId, attributeFile));

        [McpServerTool, Description("Open (activate) a drawing by name.")]
        public string OpenDrawing(
            [Description("Drawing name.")] string drawingName,
            [Description("Show the drawing window (default: true).")] bool showDrawing = true) =>
            _executor.Execute(nameof(OpenDrawing), new { drawingName, showDrawing }, () => new { opened = _drawings.OpenDrawing(drawingName, showDrawing) });

        [McpServerTool, Description("Close the currently active drawing.")]
        public string CloseDrawing([Description("Save changes before closing (default: true).")] bool save = true) =>
            _executor.Execute(nameof(CloseDrawing), new { save }, () => new { closed = _drawings.CloseDrawing(save) });

        [McpServerTool, Description("Add a standard orthographic view to the active drawing.")]
        public string CreateView(
            [Description("View type: Front, Top, Back, or Bottom.")] string viewType,
            [Description("View insertion point X on the sheet.")] double x,
            [Description("View insertion point Y on the sheet.")] double y,
            [Description("View insertion point Z on the sheet.")] double z = 0) =>
            _executor.Execute(nameof(CreateView), new { viewType, x, y, z }, () => _drawings.CreateView(viewType, new Point3dDto(x, y, z)));

        [McpServerTool, Description("Add a straight dimension set spanning flat XYZ coordinates: [x1,y1,z1, x2,y2,z2, ...] to the active drawing's first view. Min 2 points.")]
        public string CreateDimension(
            [Description("Flat XYZ coords: [x1,y1,z1, x2,y2,z2, ...].")] double[] coordinates,
            [Description("Offset distance of the dimension line from the points (mm).")] double distance = 50) =>
            _executor.Execute(nameof(CreateDimension), new { coordinates, distance }, () =>
                _drawings.CreateDimension(FlatCoordinates.ToPoints(coordinates, minPoints: 2), distance));

        [McpServerTool, Description("Add a mark/note for a model object visible in the active drawing's first view.")]
        public string CreateMark(
            [Description("ID of the model object to mark.")] int modelObjectId,
            [Description("Mark insertion point X on the sheet.")] double x,
            [Description("Mark insertion point Y on the sheet.")] double y,
            [Description("Mark insertion point Z on the sheet.")] double z = 0) =>
            _executor.Execute(nameof(CreateMark), new { modelObjectId, x, y, z }, () => _drawings.CreateMark(modelObjectId, new Point3dDto(x, y, z)));
    }
}
