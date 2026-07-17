using System;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Infrastructure;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;
using Tekla.Structures.Model.Operations;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="IModificationService"/>
    public sealed class ModificationService : IModificationService
    {
        private readonly ITeklaConnectionService _connection;

        public ModificationService(ITeklaConnectionService connection)
        {
            _connection = connection;
        }

        public object ModifyPart(int identifierId, string? name, string? profile, string? material, string? @class)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);

            switch (obj)
            {
                case Beam b:
                    if (name != null) b.Name = name;
                    if (profile != null) b.Profile.ProfileString = profile;
                    if (material != null) b.Material.MaterialString = material;
                    if (@class != null) b.Class = @class;
                    ModifyOrThrow(b, model);
                    return TeklaObjectMapper.ToDto(b);

                case ContourPlate p:
                    if (name != null) p.Name = name;
                    if (profile != null) p.Profile.ProfileString = profile;
                    if (material != null) p.Material.MaterialString = material;
                    if (@class != null) p.Class = @class;
                    ModifyOrThrow(p, model);
                    return TeklaObjectMapper.ToDto(p);

                case PolyBeam pb:
                    if (name != null) pb.Name = name;
                    if (profile != null) pb.Profile.ProfileString = profile;
                    if (material != null) pb.Material.MaterialString = material;
                    if (@class != null) pb.Class = @class;
                    ModifyOrThrow(pb, model);
                    return TeklaObjectMapper.ToDto(pb);

                default:
                    throw new InvalidOperationException($"Object {identifierId} is a {obj.GetType().Name}, which modify_part does not support.");
            }
        }

        public bool MoveObject(int identifierId, VectorDto translation)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            var moved = Operation.MoveObject(obj, new Vector(translation.X, translation.Y, translation.Z));
            if (moved) model.CommitChanges();
            return moved;
        }

        public bool RotateObject(int identifierId, Point3dDto pivot, VectorDto axis, double angleDegrees)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);

            var pivotPoint = new Point(pivot.X, pivot.Y, pivot.Z);
            var rotation = MatrixFactory.Rotate(angleDegrees * Math.PI / 180.0, new Vector(axis.X, axis.Y, axis.Z));
            var rotatedX = rotation.Transform(new Point(1, 0, 0));
            var rotatedY = rotation.Transform(new Point(0, 1, 0));

            var startCoordinateSystem = new CoordinateSystem(pivotPoint, new Vector(1, 0, 0), new Vector(0, 1, 0));
            var endCoordinateSystem = new CoordinateSystem(pivotPoint, new Vector(rotatedX.X, rotatedX.Y, rotatedX.Z), new Vector(rotatedY.X, rotatedY.Y, rotatedY.Z));

            var rotated = Operation.MoveObject(obj, startCoordinateSystem, endCoordinateSystem);
            if (rotated) model.CommitChanges();
            return rotated;
        }

        public object CopyObject(int identifierId, VectorDto translation)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            var copy = Operation.CopyObject(obj, new Vector(translation.X, translation.Y, translation.Z))
                       ?? throw new InvalidOperationException($"Tekla could not copy object {identifierId}.");
            model.CommitChanges();
            return TeklaObjectMapper.ToDynamicDto(copy);
        }

        public bool DeleteObject(int identifierId)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            var deleted = obj.Delete();
            if (deleted) model.CommitChanges();
            return deleted;
        }

        private static void ModifyOrThrow(ModelObject obj, Model model)
        {
            if (!obj.Modify())
                throw new InvalidOperationException("Tekla rejected the modification (Modify() returned false).");
            model.CommitChanges();
        }
    }
}
