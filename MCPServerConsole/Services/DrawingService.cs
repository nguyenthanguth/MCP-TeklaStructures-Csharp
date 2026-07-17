using System;
using System.Collections.Generic;
using MCPServerConsole.Domain.Dto;
using MCPServerConsole.Infrastructure;
using MCPServerConsole.Services.Interfaces;
using Tekla.Structures.Drawing;
using Tekla.Structures.Geometry3d;

namespace MCPServerConsole.Services
{
    /// <inheritdoc cref="IDrawingService"/>
    public sealed class DrawingService : IDrawingService
    {
        private readonly ITeklaConnectionService _connection;

        public DrawingService(ITeklaConnectionService connection)
        {
            _connection = connection;
        }

        public IReadOnlyList<DrawingDto> GetDrawings()
        {
            var handler = new DrawingHandler();
            var e = handler.GetDrawings();
            var list = new List<DrawingDto>();
            while (e.MoveNext())
                if (e.Current is Drawing d)
                    list.Add(Map(d));
            return list;
        }

        public DrawingDto CreateGaDrawing(string name, string? attributeFile)
        {
            var drawing = new GADrawing(name, attributeFile ?? "standard");
            InsertOrThrow(drawing, "GA drawing");
            return Map(drawing);
        }

        public DrawingDto CreateAssemblyDrawing(int assemblyPartId, string? attributeFile)
        {
            var identifier = GetModelIdentifier(assemblyPartId);
            var drawing = attributeFile != null ? new AssemblyDrawing(identifier, attributeFile) : new AssemblyDrawing(identifier);
            InsertOrThrow(drawing, "assembly drawing");
            return Map(drawing);
        }

        public DrawingDto CreateSinglePartDrawing(int partId, string? attributeFile)
        {
            var identifier = GetModelIdentifier(partId);
            var drawing = attributeFile != null ? new SinglePartDrawing(identifier, attributeFile) : new SinglePartDrawing(identifier);
            InsertOrThrow(drawing, "single-part drawing");
            return Map(drawing);
        }

        public DrawingDto CreateCastUnitDrawing(int castUnitPartId, string? attributeFile)
        {
            var identifier = GetModelIdentifier(castUnitPartId);
            var drawing = attributeFile != null ? new CastUnitDrawing(identifier, attributeFile) : new CastUnitDrawing(identifier);
            InsertOrThrow(drawing, "cast-unit drawing");
            return Map(drawing);
        }

        public bool OpenDrawing(string drawingName, bool showDrawing)
        {
            var handler = new DrawingHandler();
            var drawing = FindDrawingByName(handler, drawingName)
                          ?? throw new InvalidOperationException($"Drawing '{drawingName}' not found.");
            return handler.SetActiveDrawing(drawing, showDrawing);
        }

        public bool CloseDrawing(bool save) => new DrawingHandler().CloseActiveDrawing(save);

        public ViewDto CreateView(string viewType, Point3dDto insertionPoint)
        {
            var drawing = GetActiveDrawingOrThrow();
            var point = new Point(insertionPoint.X, insertionPoint.Y, insertionPoint.Z);
            var attributes = new View.ViewAttributes();
            View? created;
            bool ok = viewType.ToLowerInvariant() switch
            {
                "front" => View.CreateFrontView(drawing, point, attributes, out created),
                "top" => View.CreateTopView(drawing, point, attributes, out created),
                "back" => View.CreateBackView(drawing, point, attributes, out created),
                "bottom" => View.CreateBottomView(drawing, point, attributes, out created),
                _ => throw new ArgumentException($"Unsupported view type '{viewType}'. Use Front, Top, Back, or Bottom.")
            };
            if (!ok || created == null)
                throw new InvalidOperationException($"Tekla could not create the {viewType} view.");
            return new ViewDto(created.Name, created.ViewType.ToString(), created.Width, created.Height, TeklaObjectMapper.ToDto(created.Origin));
        }

        public DimensionSetResultDto CreateDimension(IReadOnlyList<Point3dDto> points, double distance)
        {
            if (points.Count < 2)
                throw new ArgumentException("A dimension set needs at least 2 points.");

            var view = GetFirstSheetViewOrThrow();
            var pointList = new PointList();
            foreach (var p in points)
                pointList.Add(new Point(p.X, p.Y, p.Z));

            var dimensionSet = new StraightDimensionSetHandler().CreateDimensionSet(view, pointList, new Vector(0, 0, 1), distance);
            var inserted = dimensionSet != null;
            return new DimensionSetResultDto(inserted, points.Count, distance);
        }

        public MarkResultDto CreateMark(int modelObjectId, Point3dDto insertionPoint)
        {
            var view = GetFirstSheetViewOrThrow();
            var objects = view.GetModelObjects();

            Tekla.Structures.Drawing.ModelObject? target = null;
            while (objects.MoveNext())
                if (objects.Current is Tekla.Structures.Drawing.ModelObject drawingObject && drawingObject.ModelIdentifier.ID == modelObjectId)
                {
                    target = drawingObject;
                    break;
                }

            if (target == null)
                throw new InvalidOperationException($"Model object {modelObjectId} is not visible in the active drawing's first view.");

            var point = new Point(insertionPoint.X, insertionPoint.Y, insertionPoint.Z);
            var mark = new Mark(target) { InsertionPoint = point };
            var inserted = mark.Insert();
            return new MarkResultDto(inserted, modelObjectId, insertionPoint);
        }

        private Tekla.Structures.Identifier GetModelIdentifier(int identifierId)
        {
            var model = _connection.GetConnectedModel();
            return _connection.GetObjectOrThrow(model, identifierId).Identifier;
        }

        private static Drawing GetActiveDrawingOrThrow() =>
            new DrawingHandler().GetActiveDrawing() ?? throw new InvalidOperationException("No drawing is currently open.");

        private static View GetFirstSheetViewOrThrow()
        {
            var drawing = GetActiveDrawingOrThrow();
            var sheet = drawing.GetSheet();
            var views = sheet.GetViews();
            while (views.MoveNext())
                if (views.Current is View v)
                    return v;
            throw new InvalidOperationException("The active drawing's sheet has no views.");
        }

        private static Drawing? FindDrawingByName(DrawingHandler handler, string name)
        {
            var e = handler.GetDrawings();
            while (e.MoveNext())
                if (e.Current is Drawing d && d.Name == name)
                    return d;
            return null;
        }

        private static void InsertOrThrow(Drawing drawing, string kind)
        {
            if (!drawing.Insert())
                throw new InvalidOperationException($"Tekla rejected the {kind} insert (Insert() returned false).");
        }

        private static DrawingDto Map(Drawing d) =>
            new DrawingDto(d.Name, d.DrawingTypeStr, d.Mark, d.IsFrozen, d.IsIssued, d.IsLocked, d.ModificationDate);
    }
}
