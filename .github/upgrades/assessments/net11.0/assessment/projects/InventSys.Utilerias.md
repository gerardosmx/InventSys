# InventSys.Utilerias\InventSys.Utilerias.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net10.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 3
- **Number of Files**: 2
- **Number of Files with Incidents**: 1
- **Lines of Code**: 21
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

## Related Projects

**Depended on by (3)** — projects that reference this one:

- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys.AccesoDatos\InventSys.AccesoDatos.csproj](../projects/InventSys.AccesoDatos.md)
- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys.Modelos\InventSys.Modelos.csproj](../projects/InventSys.Modelos.md)
- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys\InventSys.csproj](../projects/InventSys.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (3)"]
        P1["<b>📦&nbsp;InventSys.csproj</b><br/><small>net10.0</small>"]
        P2["<b>📦&nbsp;InventSys.AccesoDatos.csproj</b><br/><small>net10.0</small>"]
        P3["<b>📦&nbsp;InventSys.Modelos.csproj</b><br/><small>net10.0</small>"]
        click P1 "../projects/InventSys.md"
        click P2 "../projects/InventSys.AccesoDatos.md"
        click P3 "../projects/InventSys.Modelos.md"
    end
    subgraph current["InventSys.Utilerias.csproj"]
        MAIN["<b>📦&nbsp;InventSys.Utilerias.csproj</b><br/><small>net10.0</small>"]
        click MAIN "../projects/InventSys.Utilerias.md"
    end
    P1 --> MAIN
    P2 --> MAIN
    P3 --> MAIN

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 2 |  |
| ***Total APIs Analyzed*** | ***2*** |  |

