# Projects Relationship Graph

[← Back to the assessment index](../assessment.md)

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;InventSys.csproj</b><br/><small>net10.0</small>"]
    P2["<b>📦&nbsp;InventSys.AccesoDatos.csproj</b><br/><small>net10.0</small>"]
    P3["<b>📦&nbsp;InventSys.Modelos.csproj</b><br/><small>net10.0</small>"]
    P4["<b>📦&nbsp;InventSys.Utilerias.csproj</b><br/><small>net10.0</small>"]
    P1 --> P4
    P1 --> P2
    P1 --> P3
    P2 --> P4
    P2 --> P3
    P3 --> P4
    click P1 "projects/InventSys.md"
    click P2 "projects/InventSys.AccesoDatos.md"
    click P3 "projects/InventSys.Modelos.md"
    click P4 "projects/InventSys.Utilerias.md"

```

