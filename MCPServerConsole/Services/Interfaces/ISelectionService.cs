using System.Collections.Generic;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>Reads and drives the Tekla Structures UI object selection.</summary>
    public interface ISelectionService
    {
        /// <summary>Objects currently selected in the Tekla UI, each mapped to its richest known DTO.</summary>
        IReadOnlyList<object> GetSelectedObjects();

        /// <summary>Selects the given objects in the Tekla UI, replacing the current selection.</summary>
        bool SelectObjects(IEnumerable<int> identifierIds);

        /// <summary>Clears the current UI selection.</summary>
        bool ClearSelection();

        /// <summary>Looks up a single object by id, mapped to its richest known DTO.</summary>
        object GetObjectById(int identifierId);
    }
}
