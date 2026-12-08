# Instana Error Monitor

Solución .NET 8 con dos proyectos:

| Proyecto | Tipo | Descripción |
|----------|------|-------------|
| `InstanaErrorMonitor.Worker` | Windows Service | Lee ERRORES cada 30s y envía eventos a Instana |
| `InstanaErrorMonitor.Web` | ASP.NET Core MVC / IIS | Interfaz web para ver, agregar y eliminar errores |
| `InstanaErrorMonitor.Shared` | Class Library | Modelos y servicios compartidos |

## Arquitectura

```
SQL Server (192.168.1.26)
       │
       ├─ lectura/escritura ─► Web App (IIS)   http://192.168.1.205
       │
       └─ lectura ERR/NA   ─► Worker Service
                                    │
                                    └─ POST http://localhost:42699/...
                                                │
                                           Instana Agent → Instana UI
```

## Configuración

Editar `appsettings.json` en **ambos** proyectos:

```json
{
  "ConnectionStrings": {
    "SqlServer": "Server=192.168.1.26;Database=TuBaseDeDatos;User Id=sinerfin;Password=TU_PASSWORD;TrustServerCertificate=True;"
  },
  "Instana": {
    "AgentUrl": "http://localhost:42699/com.instana.plugin.generic.event"
  }
}
```

## Paso 1 — Base de datos

```sql
-- Ejecutar en SQL Server 192.168.1.26
-- Ver: sql/setup.sql
```

## Paso 2 — Compilar

```powershell
# Desde la raíz del repositorio
dotnet build InstanaErrorMonitor.sln
```

## Paso 3 — Publicar y registrar el Worker Service

```powershell
# Publicar
dotnet publish InstanaErrorMonitor.Worker\InstanaErrorMonitor.Worker.csproj `
    -c Release -r win-x64 --self-contained false `
    -o C:\Services\InstanaErrorMonitor

# Registrar como Windows Service
sc.exe create InstanaErrorMonitor `
    binPath= "C:\Services\InstanaErrorMonitor\InstanaErrorMonitor.Worker.exe" `
    start= auto `
    DisplayName= "Instana Error Monitor"

# Iniciar
sc.exe start InstanaErrorMonitor
```

## Paso 4 — Publicar la Web en IIS

```powershell
# Publicar
dotnet publish InstanaErrorMonitor.Web\InstanaErrorMonitor.Web.csproj `
    -c Release -r win-x64 --self-contained false `
    -o C:\inetpub\wwwroot\instana-monitor
```

Luego en IIS Manager:
1. Crear nuevo **Application Pool** → `.NET CLR Version: No Managed Code`
2. Crear nuevo **Site** o **Application** apuntando a `C:\inetpub\wwwroot\instana-monitor`
3. Asignar el Application Pool creado

## Severidad en Instana

| ESTADOBA | Severidad | Tipo |
|----------|-----------|------|
| `ERR` | 10 (Critical) | ❌ |
| `NA` | 5 (Warning) | ⚠️ |
| `OK` | -1 (Change) | ℹ️ |
