# Repsol Service Stations

En este proyecto consulto surtidores y registro despachos de combustible mediante una API REST.

## Estructura

```text
Repsol.ServiceStations.u202417747/
├── Shared/
├── Stations/
│   ├── Domain/
│   ├── Application/
│   ├── Infrastructure/
│   └── Interfaces/
├── Dispensing/
│   ├── Domain/
│   ├── Application/
│   ├── Infrastructure/
│   └── Interfaces/
└── Program.cs
```

El directorio `Shared/` de la raíz conserva el código original como referencia.

## Ejecución

Configurar la conexión MySQL en `appsettings.json` o con una variable de entorno local. Ejecutar `dotnet run --project Repsol.ServiceStations.u202417747` y abrir `/swagger`.

- GET `/api/v1/fuel-pump-stations`
- POST `/api/v1/fuel-dispense-events`
