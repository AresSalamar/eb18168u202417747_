# Guía Git en Rider

Utilizar este material únicamente si las reglas de la evaluación lo permiten. Hacer commits de cambios reales.

## Clonar y revisar

```bash
git clone https://github.com/AresSalamar/eb18168u202417747_.git
cd eb18168u202417747_
git config user.name "Kevin Salazar Marquina"
git config user.email "ares.salamar21@gmail.com"
git status
git remote -v
```

## Shared

```bash
git add Repsol.ServiceStations.u202417747/Shared/
git commit -m "feat(shared): update shared components"
```

## Stations

```bash
git add Repsol.ServiceStations.u202417747/Stations/
git commit -m "feat(stations): update fuel pump stations"
```

## Dispensing

```bash
git add Repsol.ServiceStations.u202417747/Dispensing/
git commit -m "feat(dispensing): update fuel dispense events"
```

## Integración y documentación

```bash
git add Repsol.ServiceStations.u202417747/Program.cs Repsol.ServiceStations.u202417747/Practica.http
git commit -m "feat: integrate bounded contexts"
git add README.md GIT-GUIDE.md
git commit -m "docs: update API usage and Git guide"
```

## Comprobar y publicar

```bash
dotnet build eb8168u202417747.API.slnx
git status
git log --oneline -6
git push
```

El proyecto ya contiene los commits iniciales. Usar estos comandos para cambios posteriores. No subir credenciales reales de MySQL.
