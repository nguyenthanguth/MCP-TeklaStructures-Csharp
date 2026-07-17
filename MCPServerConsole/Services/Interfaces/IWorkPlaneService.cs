using MCPServerConsole.Domain.Dto;

namespace MCPServerConsole.Services.Interfaces
{
    /// <summary>
    /// Reads and changes the current work plane (transformation plane). All coordinates the
    /// other tools accept and return are expressed in this plane, so callers must know it.
    /// </summary>
    public interface IWorkPlaneService
    {
        /// <summary>The current work plane expressed in global coordinates.</summary>
        CoordinateSystemDto GetWorkPlane();

        bool SetWorkPlane(Point3dDto origin, VectorDto axisX, VectorDto axisY);

        /// <summary>Restores the global coordinate system as the work plane.</summary>
        bool ResetWorkPlaneToGlobal();
    }
}
