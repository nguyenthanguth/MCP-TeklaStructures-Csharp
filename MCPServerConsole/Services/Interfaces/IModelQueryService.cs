using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>Read-only queries against the open Tekla model.</summary>
    public interface IModelQueryService
    {
        ModelInfoDto GetModelInfo();
        ModelStatisticsDto GetModelStatistics();

        /// <summary>Looks up any model object by id, mapped to its richest known DTO.</summary>
        object GetObject(int identifierId);

        /// <summary>Lists the first <paramref name="maxCount"/> objects in the model, mapped to their richest known DTO.</summary>
        IReadOnlyList<object> GetObjects(int maxCount);

        /// <summary>Looks up a structural part (beam, column, or plate) by id.</summary>
        object GetPart(int identifierId);

        BeamDto GetBeam(int identifierId);
        PlateDto GetPlate(int identifierId);
        BoltArrayDto GetBolt(int identifierId);
        RebarDto GetRebar(int identifierId);

        IReadOnlyList<BeamDto> GetBeams(int maxCount);
        IReadOnlyList<BeamDto> GetColumns(int maxCount);
        IReadOnlyList<PlateDto> GetPlates(int maxCount);
        IReadOnlyList<BoltArrayDto> GetBoltArrays(int maxCount);
        IReadOnlyList<RebarDto> GetRebars(int maxCount);

        /// <summary>Lists objects intersecting the axis-aligned box spanned by two corner points.</summary>
        IReadOnlyList<object> GetObjectsByBoundingBox(Point3dDto minPoint, Point3dDto maxPoint, int maxCount);

        /// <summary>Lists objects matching a selection filter saved in the model (name as shown in Tekla's filter dialog).</summary>
        IReadOnlyList<object> GetObjectsByFilterName(string filterName, int maxCount);

        /// <summary>Returns the assembly a part belongs to: assembly id plus main-part and secondary-part summaries.</summary>
        object GetAssembly(int partId);
    }
}
