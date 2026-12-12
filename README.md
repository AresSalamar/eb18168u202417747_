# Repsol Service Stations

Post-exam comparison, prepared with ChatGPT for Kevin Salazar Marquina. This is a study reference, not the submitted exam.

I use this project to review how a REST API lists fuel pump stations and records fuel dispense events using C#, .NET 10 and MySQL.

## Structure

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

The root Shared folder preserves the original Learning Center reference and is not compiled into the API.

## Run locally

Configure MySQL with the Repsol database and supply the local connection string through user secrets or the ConnectionStrings__DefaultConnection environment variable. Open the solution in Rider, restore packages, run the project and open /swagger.

- GET /api/v1/fuel-pump-stations
- POST /api/v1/fuel-dispense-events

See COMPARISON.md for changes and verification limits.
