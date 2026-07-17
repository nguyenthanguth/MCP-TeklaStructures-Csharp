using System.Collections;
using System.Collections.Generic;
using MCPServerConsole.Infrastructure;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Model;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="ISelectionService"/>
    public sealed class SelectionService : ISelectionService
    {
        private readonly ITeklaConnectionService _connection;

        public SelectionService(ITeklaConnectionService connection)
        {
            _connection = connection;
        }

        public IReadOnlyList<object> GetSelectedObjects()
        {
            _connection.GetConnectedModel();
            var selector = new Tekla.Structures.Model.UI.ModelObjectSelector();
            var enumerator = selector.GetSelectedObjects();
            var result = new List<object>();
            while (enumerator.MoveNext())
                if (enumerator.Current is ModelObject obj)
                    result.Add(TeklaObjectMapper.ToDynamicDto(obj));
            return result;
        }

        public bool SelectObjects(IEnumerable<int> identifierIds)
        {
            var model = _connection.GetConnectedModel();
            var objects = new ArrayList();
            foreach (var id in identifierIds)
                objects.Add(_connection.GetObjectOrThrow(model, id));
            return new Tekla.Structures.Model.UI.ModelObjectSelector().Select(objects);
        }

        public bool ClearSelection() => new Tekla.Structures.Model.UI.ModelObjectSelector().Select(new ArrayList());

        public object GetObjectById(int identifierId)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            return TeklaObjectMapper.ToDynamicDto(obj);
        }
    }
}
