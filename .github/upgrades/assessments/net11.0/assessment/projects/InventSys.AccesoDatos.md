# InventSys.AccesoDatos\InventSys.AccesoDatos.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net10.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 2
- **Dependants**: 1
- **Number of Files**: 21
- **Number of Files with Incidents**: 2
- **Lines of Code**: 1980
- **Estimated LOC to modify**: 3+ (at least 0,2% of the project)

## Related Projects

**Depends on (2)** — projects this one references:

- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys.Modelos\InventSys.Modelos.csproj](../projects/InventSys.Modelos.md)
- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys.Utilerias\InventSys.Utilerias.csproj](../projects/InventSys.Utilerias.md)

**Depended on by (1)** — projects that reference this one:

- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys\InventSys.csproj](../projects/InventSys.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P1["<b>📦&nbsp;InventSys.csproj</b><br/><small>net10.0</small>"]
        click P1 "../projects/InventSys.md"
    end
    subgraph current["InventSys.AccesoDatos.csproj"]
        MAIN["<b>📦&nbsp;InventSys.AccesoDatos.csproj</b><br/><small>net10.0</small>"]
        click MAIN "../projects/InventSys.AccesoDatos.md"
    end
    subgraph downstream["Dependencies (2)"]
        P4["<b>📦&nbsp;InventSys.Utilerias.csproj</b><br/><small>net10.0</small>"]
        P3["<b>📦&nbsp;InventSys.Modelos.csproj</b><br/><small>net10.0</small>"]
        click P4 "../projects/InventSys.Utilerias.md"
        click P3 "../projects/InventSys.Modelos.md"
    end
    P1 --> MAIN
    MAIN --> P4
    MAIN --> P3

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 3 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 3003 |  |
| ***Total APIs Analyzed*** | ***3006*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.0 | 11.0.1 | 🟡 Potential | Se recomienda actualizar el paquete NuGet |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.0 | 11.0.1 | 🔵 Optional | El paquete NuGet contiene una vulnerabilidad de seguridad. |
| Microsoft.EntityFrameworkCore.Relational | 10.0.0 | 11.0.1 | 🟡 Potential | Se recomienda actualizar el paquete NuGet |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.0 | 11.0.1 | 🟡 Potential | Se recomienda actualizar el paquete NuGet |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

