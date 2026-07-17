using MCPServerConsole.Domain.Dto;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>Reads geometric properties (solid, bounding box, coordinate system, center line) from model objects.</summary>
    public interface IGeometryService
    {
        SolidSummaryDto GetSolid(int identifierId);
        BoundingBoxDto GetBoundingBox(int identifierId);
        CoordinateSystemDto GetCoordinateSystem(int identifierId);
        CenterLineDto GetCenterLine(int identifierId, bool withCutsFittings);
    }
}
