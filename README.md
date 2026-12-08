# Instana Error Monitor

Aplicación WinForms (.NET 8) para Windows Server que:

1. **Lee** los registros de la tabla `ERRORES` en SQL Server.
2. **Muestra** los errores en una interfaz gráfica.
3. **Envía** eventos a Instana via el Event SDK REST API del agente local.
4. **Permite** insertar errores de prueba directamente desde la GUI.
5. **Monitorea** automáticamente cada 30 segundos (configurable).

## Arquitectura

```
SQL Server (192.168.1.26)
       │
       │  lectura ERRORES
       ▼
InstanaErrorMonitor.exe  (192.168.1.205)
       │
       │  POST http://localhost:42699/com.instana.plugin.generic.event
       ▼
Instana Agent → Instana UI
```

## Configuración

Edita `appsettings.json` antes de compilar o en la carpeta de salida:

```json
{
  "ConnectionStrings": {
    "SqlServer": "Server=192.168.1.26;Database=TuBaseDeDatos;User Id=sinerfin;Password=TU_PASSWORD;TrustServerCertificate=True;"
  },
  "Instana": {
    "AgentUrl": "http://localhost:42699/com.instana.plugin.generic.event"
  },
  "Monitor": {
    "IntervalSeconds": 30
  }
}
```

## Compilar y ejecutar

```bash
# Clonar
git clone https://github.com/JohnXairo/instana-error-monitor.git
cd instana-error-monitor

# Compilar
dotnet build InstanaErrorMonitor/InstanaErrorMonitor.csproj

# Ejecutar
dotnet run --project InstanaErrorMonitor/InstanaErrorMonitor.csproj

# Publicar como ejecutable standalone
dotnet publish InstanaErrorMonitor/InstanaErrorMonitor.csproj -c Release -r win-x64 --self-contained true -o ./publish
```

## Tabla SQL Server requerida

```sql
CREATE TABLE ERRORES (
    CODIGOBANCO   VARCHAR(50)  NOT NULL PRIMARY KEY,
    CCODIGOBANRED VARCHAR(10)  NOT NULL,
    DESCRIPCION   VARCHAR(200) NOT NULL,
    ESTADOBA      VARCHAR(10)  NOT NULL
);
```

## Severidad en Instana

| ESTADOBA | Severidad Instana | Tipo evento |
|----------|-------------------|-------------|
| `ERR`    | 10 (Critical)     | ❌ Critical  |
| `NA`     | 5  (Warning)      | ⚠️ Warning   |
| `OK`     | -1 (Change)       | ℹ️ Change    |
