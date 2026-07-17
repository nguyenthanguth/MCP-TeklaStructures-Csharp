using System;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Model;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="ITeklaConnectionService"/>
    public sealed class TeklaConnectionService : ITeklaConnectionService
    {
        public Model GetConnectedModel()
        {
            var model = new Model();
            if (!model.GetConnectionStatus())
                throw new InvalidOperationException(
                    "Tekla Structures is not running or no model is open. Please open a model in Tekla Structures first.");
            return model;
        }

        public bool IsConnected()
        {
            try { return new Model().GetConnectionStatus(); }
            catch { return false; }
        }

        public ModelObject GetObjectOrThrow(Model model, int identifierId)
        {
            var obj = model.SelectModelObject(new Tekla.Structures.Identifier(identifierId));
            if (obj == null)
                throw new InvalidOperationException($"Object {identifierId} not found.");
            return obj;
        }
    }
}
