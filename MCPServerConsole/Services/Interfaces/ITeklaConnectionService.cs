using Tekla.Structures.Model;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>Provides access to the running Tekla Structures model.</summary>
    public interface ITeklaConnectionService
    {
        /// <summary>Returns a freshly connected <see cref="Model"/>. Throws if Tekla is not running or has no open model.</summary>
        Model GetConnectedModel();

        /// <summary>Checks connectivity without throwing.</summary>
        bool IsConnected();

        /// <summary>Resolves a model object by its numeric identifier, throwing if it can't be found.</summary>
        ModelObject GetObjectOrThrow(Model model, int identifierId);
    }
}
