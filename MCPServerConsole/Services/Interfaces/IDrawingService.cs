using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>Creates and manages Tekla drawings (GA, assembly, single-part, cast-unit) and their views/marks/dimensions.</summary>
    public interface IDrawingService
    {
        IReadOnlyList<DrawingDto> GetDrawings();
        DrawingDto CreateGaDrawing(string name, string? attributeFile);
        DrawingDto CreateAssemblyDrawing(int assemblyPartId, string? attributeFile);
        DrawingDto CreateSinglePartDrawing(int partId, string? attributeFile);
        DrawingDto CreateCastUnitDrawing(int castUnitPartId, string? attributeFile);

        bool OpenDrawing(string drawingName, bool showDrawing);
        bool CloseDrawing(bool save);

        /// <summary>Adds a standard orthographic view ("Front", "Top", "Back", or "Bottom") to the active drawing.</summary>
        ViewDto CreateView(string viewType, Point3dDto insertionPoint);

        /// <summary>Adds a straight dimension set spanning <paramref name="points"/> to the first view on the active drawing's sheet.</summary>
        DimensionSetResultDto CreateDimension(IReadOnlyList<Point3dDto> points, double distance);

        /// <summary>Adds a mark/note for a model object visible in the active drawing's first view.</summary>
        MarkResultDto CreateMark(int modelObjectId, Point3dDto insertionPoint);
    }
}
