# MCP Tekla Structures Server (C#)

MCP (Model Context Protocol) server exposing **Tekla Structures 2025** as tools for AI assistants
(Claude Desktop, Claude Code, or any MCP client). Query, create, modify and delete model objects,
manage drawings, read catalogs, and drive the Tekla UI — over stdio.

## Requirements

- Windows with **Tekla Structures 2025.0** installed and a model open
- **.NET SDK** (builds with the .NET 10 SDK; the server itself targets **.NET Framework 4.8.1** —
  required because the Tekla Open API uses `System.Runtime.Remoting`)

## Build

```powershell
dotnet build MCPServerConsole/MCPServerConsole.csproj -c Release
```

The build looks for the Tekla Open API DLLs at the standard install location
(`C:\Program Files\Tekla Structures\2025.0\bin`). If your Tekla lives elsewhere, pick one:

```powershell
# Recommended: per-machine file, gitignored — copy the example and edit the path
Copy-Item MCPServerConsole/Tekla.props.user.example MCPServerConsole/Tekla.props.user

# or an MSBuild property
dotnet build MCPServerConsole/MCPServerConsole.csproj -c Release -p:TeklaBinPath="X:\path\to\Tekla\bin"

# or an environment variable
$env:TEKLA_BIN_PATH = "X:\path\to\Tekla\bin"
dotnet build MCPServerConsole/MCPServerConsole.csproj -c Release
```

If the DLLs can't be found, the build fails immediately with a message telling you exactly this.

Output: `MCPServerConsole/bin/Release/net481/MCPServerConsole.exe` (Tekla DLLs are copied next to it).

## Configure an MCP client

Claude Desktop (`claude_desktop_config.json`) or Claude Code (`.mcp.json`):

```json
{
  "mcpServers": {
    "tekla": {
      "command": "C:\\path\\to\\MCPServerConsole\\bin\\Release\\net481\\MCPServerConsole.exe"
    }
  }
}
```

The server speaks MCP over **stdio**. All diagnostics go to **stderr** and `logs/mcp_server.log`
next to the exe (stdout is reserved for the protocol). Every tool logs name, parameters, duration
and outcome.

## Architecture

```
MCPServerConsole
├── Program.cs            DI wiring + host startup
├── Mcp/Tools             Thin MCP tool coordinators (no business logic)
├── Services              One interface + implementation per domain area
│   └── Interfaces
├── Domain
│   ├── Dto               Immutable records returned to the client
│   └── Results           ToolResult envelope { success, data, error, elapsedMilliseconds }
├── Infrastructure        TeklaObjectMapper (only place touching Tekla object properties)
└── Utilities             Small shared helpers
```

Every tool returns the same JSON envelope, camelCase:

```json
{ "success": true, "data": { ... }, "elapsedMilliseconds": 12 }
{ "success": false, "error": "Object 123 not found.", "elapsedMilliseconds": 3 }
```

Exceptions never crash the server — `ToolExecutor` catches, logs, and returns them as errors.

## Tools (68)

| Group | Tools |
|---|---|
| Connection | `is_connected`, `connect_model`, `disconnect_model` |
| Selection | `get_selected_objects`, `select_objects`, `clear_selection` |
| Query | `get_model_info`, `get_model_statistics`, `get_object`, `get_objects`, `get_part`, `get_beam`, `get_plate`, `get_bolt`, `get_rebar`, `get_beams`, `get_columns`, `get_plates`, `get_bolt_arrays`, `get_rebars`, `get_objects_by_bounding_box`, `get_objects_by_filter_name`, `get_assembly` |
| Creation | `create_beam`, `create_column`, `create_poly_beam`, `create_rectangular_plate`, `create_polygon_plate`, `create_bolt_array`, `create_rebar`, `create_beams_batch`, `create_columns_batch` |
| Modification | `modify_part`, `move_object`, `rotate_object`, `copy_object`, `delete_object` |
| Properties | `get_property`, `get_properties`, `set_property`, `set_property_double`, `get_user_property`, `set_user_property`, `get_material_take_off` |
| Geometry | `get_solid`, `get_bounding_box`, `get_coordinate_system`, `get_center_line` |
| Work plane | `get_work_plane`, `set_work_plane`, `reset_work_plane_to_global` |
| Drawings | `get_drawings`, `create_ga_drawing`, `create_assembly_drawing`, `create_single_part_drawing`, `create_cast_unit_drawing`, `open_drawing`, `close_drawing`, `create_view`, `create_dimension`, `create_mark` |
| UI | `pick_object`, `pick_point`, `highlight_object`, `zoom_to_object` |
| Catalog | `get_profiles`, `get_materials`, `get_bolt_catalog`, `validate_profile`, `validate_material` |

## Gotchas learned the hard way

- **`Insert()` returns `false` with no reason.** The most common cause is a profile or material
  name missing from the model's catalog. Creation tools automatically probe the catalog on
  failure and append a hint; you can also call `validate_profile` / `validate_material` first.
- **Parametric profiles** (`300*150`, `PL20`) work in any model; **library names** (`HEA200`,
  `IPE240`) only work if that catalog is loaded in the model's environment.
- **Coordinates follow the current work plane**, not necessarily global. Check
  `get_work_plane` / `reset_work_plane_to_global` when coordinates look wrong.
- Inserting a part makes Tekla auto-create an `Assembly` and `ControlPoint`s — expect object
  counts to grow by more than 1.
- Prefer `create_beams_batch` / `create_columns_batch` for bulk work: one `CommitChanges()`
  for the whole batch instead of one per object.
