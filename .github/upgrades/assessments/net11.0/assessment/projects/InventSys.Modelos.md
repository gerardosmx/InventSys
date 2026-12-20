# InventSys.Modelos\InventSys.Modelos.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net10.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 2
- **Number of Files**: 6
- **Number of Files with Incidents**: 1
- **Lines of Code**: 140
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys.Utilerias\InventSys.Utilerias.csproj](../projects/InventSys.Utilerias.md)

**Depended on by (2)** — projects that reference this one:

- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys.AccesoDatos\InventSys.AccesoDatos.csproj](../projects/InventSys.AccesoDatos.md)
- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys\InventSys.csproj](../projects/InventSys.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P1["<b>📦&nbsp;InventSys.csproj</b><br/><small>net10.0</small>"]
        P2["<b>📦&nbsp;InventSys.AccesoDatos.csproj</b><br/><small>net10.0</small>"]
        click P1 "../projects/InventSys.md"
        click P2 "../projects/InventSys.AccesoDatos.md"
    end
    subgraph current["InventSys.Modelos.csproj"]
        MAIN["<b>📦&nbsp;InventSys.Modelos.csproj</b><br/><small>net10.0</small>"]
        click MAIN "../projects/InventSys.Modelos.md"
    end
    subgraph downstream["Dependencies (1)"]
        P4["<b>📦&nbsp;InventSys.Utilerias.csproj</b><br/><small>net10.0</small>"]
        click P4 "../projects/InventSys.Utilerias.md"
    end
    P1 --> MAIN
    P2 --> MAIN
    MAIN --> P4

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 175 |  |
| ***Total APIs Analyzed*** | ***175*** |  |

