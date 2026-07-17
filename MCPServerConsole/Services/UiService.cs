using System;
using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Infrastructure;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Geometry3d;
using Tekla.Structures.Model;
using Tekla.Structures.Model.Operations;
using Tekla.Structures.Model.UI;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="IUiService"/>
    public sealed class UiService : IUiService
    {
        private readonly ITeklaConnectionService _connection;

        public UiService(ITeklaConnectionService connection)
        {
            _connection = connection;
        }

        public object PickObject(string prompt)
        {
            _connection.GetConnectedModel();
            var picked = new Picker().PickObject(Picker.PickObjectEnum.PICK_ONE_OBJECT, prompt)
                         ?? throw new InvalidOperationException("Pick was cancelled.");
            return TeklaObjectMapper.ToDynamicDto(picked);
        }

        public Point3dDto PickPoint(string prompt)
        {
            _connection.GetConnectedModel();
            var point = new Picker().PickPoint(prompt);
            return TeklaObjectMapper.ToDto(point);
        }

        public bool HighlightObject(int identifierId)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            return Operation.Highlight(new List<ModelObject> { obj });
        }

        public bool ZoomToObject(int identifierId)
        {
            var model = _connection.GetConnectedModel();
            var obj = _connection.GetObjectOrThrow(model, identifierId);
            if (obj is not Part part)
                throw new InvalidOperationException($"Object {identifierId} is a {obj.GetType().Name}, not a part — zoom requires a Part.");

            var solid = part.GetSolid();
            var box = new AABB(solid.MinimumPoint, solid.MaximumPoint);
            return ViewHandler.ZoomToBoundingBox(box);
        }
    }
}
