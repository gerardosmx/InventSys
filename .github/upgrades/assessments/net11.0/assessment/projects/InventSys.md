# InventSys\InventSys.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net10.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 3
- **Dependants**: 0
- **Number of Files**: 31
- **Number of Files with Incidents**: 2
- **Lines of Code**: 744
- **Estimated LOC to modify**: 11+ (at least 1,5% of the project)

## Related Projects

**Depends on (3)** — projects this one references:

- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys.AccesoDatos\InventSys.AccesoDatos.csproj](../projects/InventSys.AccesoDatos.md)
- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys.Modelos\InventSys.Modelos.csproj](../projects/InventSys.Modelos.md)
- [C:\Proyectos GSD\Inventario\SiteInv\InventSys\InventSys.Utilerias\InventSys.Utilerias.csproj](../projects/InventSys.Utilerias.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["InventSys.csproj"]
        MAIN["<b>📦&nbsp;InventSys.csproj</b><br/><small>net10.0</small>"]
        click MAIN "../projects/InventSys.md"
    end
    subgraph downstream["Dependencies (3)"]
        P4["<b>📦&nbsp;InventSys.Utilerias.csproj</b><br/><small>net10.0</small>"]
        P2["<b>📦&nbsp;InventSys.AccesoDatos.csproj</b><br/><small>net10.0</small>"]
        P3["<b>📦&nbsp;InventSys.Modelos.csproj</b><br/><small>net10.0</small>"]
        click P4 "../projects/InventSys.Utilerias.md"
        click P2 "../projects/InventSys.AccesoDatos.md"
        click P3 "../projects/InventSys.Modelos.md"
    end
    MAIN --> P4
    MAIN --> P2
    MAIN --> P3

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 9 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 2 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 5557 |  |
| ***Total APIs Analyzed*** | ***5568*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore | 10.0.0 | 11.0.1 | 🟡 Potential | Se recomienda actualizar el paquete NuGet |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.0 | 11.0.1 | 🟡 Potential | Se recomienda actualizar el paquete NuGet |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.0 | 11.0.1 | 🔵 Optional | El paquete NuGet contiene una vulnerabilidad de seguridad. |
| Microsoft.AspNetCore.Identity.UI | 10.0.0 | 11.0.1 | 🟡 Potential | Se recomienda actualizar el paquete NuGet |
| Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation | 10.0.0 | 11.0.1 | 🟡 Potential | Se recomienda actualizar el paquete NuGet |
| Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation | 10.0.0 | — | 🔵 Optional | El paquete NuGet está en desuso |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.0 | 11.0.1 | 🟡 Potential | Se recomienda actualizar el paquete NuGet |
| Microsoft.EntityFrameworkCore.Tools | 10.0.0 | 11.0.1 | 🟡 Potential | Se recomienda actualizar el paquete NuGet |
| Microsoft.VisualStudio.Web.CodeGeneration.Design | 10.0.0 | 11.0.0-preview.1.26230.3 | 🟡 Potential | Se recomienda actualizar el paquete NuGet |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

