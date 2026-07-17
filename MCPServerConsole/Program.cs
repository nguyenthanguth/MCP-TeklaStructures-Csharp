using System;
using MCPServerConsole.Services;
using MCPServerConsole.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MCPServerConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            builder.Services.AddSingleton<IToolLogger, ToolLogger>();
            builder.Services.AddSingleton<IToolExecutor, ToolExecutor>();
            builder.Services.AddSingleton<ITeklaConnectionService, TeklaConnectionService>();
            builder.Services.AddSingleton<ISelectionService, SelectionService>();
            builder.Services.AddSingleton<IModelQueryService, ModelQueryService>();
            builder.Services.AddSingleton<IModelCreationService, ModelCreationService>();
            builder.Services.AddSingleton<IModificationService, ModificationService>();
            builder.Services.AddSingleton<IPropertyService, PropertyService>();
            builder.Services.AddSingleton<IGeometryService, GeometryService>();
            builder.Services.AddSingleton<IDrawingService, DrawingService>();
            builder.Services.AddSingleton<IUiService, UiService>();
            builder.Services.AddSingleton<ICatalogService, CatalogService>();
            builder.Services.AddSingleton<IWorkPlaneService, WorkPlaneService>();

            builder.Services
                .AddMcpServer(options =>
                {
                    options.ServerInfo = new()
                    {
                        Name = "Tekla Structures MCP Server",
                        Version = "2.0.0"
                    };
                })
                .WithStdioServerTransport()
                .WithToolsFromAssembly();

            builder.Logging.ClearProviders();

            using var host = builder.Build();

            var logger = host.Services.GetRequiredService<IToolLogger>();
            logger.Log("=== MCP Tekla Structures Server starting ===");

            try
            {
                var connection = host.Services.GetRequiredService<ITeklaConnectionService>();
                var model = connection.GetConnectedModel();
                logger.Log($"Connected to Tekla: '{model.GetInfo().ModelName}'");
            }
            catch (Exception ex)
            {
                logger.Log($"WARNING: {ex.Message}");
            }

            logger.Log("MCP Server is ready. Waiting for requests...");
            host.Run();
        }
    }
}
