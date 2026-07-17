using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Infrastructure;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="IWorkPlaneService"/>
    public sealed class WorkPlaneService : IWorkPlaneService
    {
        private readonly ITeklaConnectionService _connection;

        public WorkPlaneService(ITeklaConnectionService connection)
        {
            _connection = connection;
        }

        public CoordinateSystemDto GetWorkPlane()
        {
            var model = _connection.GetConnectedModel();
            var plane = model.GetWorkPlaneHandler().GetCurrentTransformationPlane();

            // TransformationPlane exposes only matrices, so recover origin/axes by
            // transforming the local basis into global coordinates.
            var toGlobal = plane.TransformationMatrixToGlobal;
            var origin = toGlobal.Transform(new Point(0, 0, 0));
            var xTip = toGlobal.Transform(new Point(1, 0, 0));
            var yTip = toGlobal.Transform(new Point(0, 1, 0));

            return new CoordinateSystemDto(
                TeklaObjectMapper.ToDto(origin),
                new VectorDto(xTip.X - origin.X, xTip.Y - origin.Y, xTip.Z - origin.Z),
                new VectorDto(yTip.X - origin.X, yTip.Y - origin.Y, yTip.Z - origin.Z));
        }

        public bool SetWorkPlane(Point3dDto origin, VectorDto axisX, VectorDto axisY)
        {
            var model = _connection.GetConnectedModel();
            var plane = new TransformationPlane(
                new Point(origin.X, origin.Y, origin.Z),
                new Vector(axisX.X, axisX.Y, axisX.Z),
                new Vector(axisY.X, axisY.Y, axisY.Z));
            return model.GetWorkPlaneHandler().SetCurrentTransformationPlane(plane);
        }

        public bool ResetWorkPlaneToGlobal()
        {
            var model = _connection.GetConnectedModel();
            return model.GetWorkPlaneHandler().SetCurrentTransformationPlane(new TransformationPlane());
        }
    }
}
