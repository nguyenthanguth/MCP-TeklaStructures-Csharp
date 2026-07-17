using MCPServerConsole.Domain.Dto;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>Drives interactive Tekla UI operations: picking, highlighting, and zooming.</summary>
    public interface IUiService
    {
        /// <summary>Prompts the user in Tekla to pick a single object; blocks until they do (or cancel).</summary>
        object PickObject(string prompt);

        /// <summary>Prompts the user in Tekla to pick a single point; blocks until they do (or cancel).</summary>
        Point3dDto PickPoint(string prompt);

        bool HighlightObject(int identifierId);

        /// <summary>Zooms the active view to the given object's bounding box.</summary>
        bool ZoomToObject(int identifierId);
    }
}
