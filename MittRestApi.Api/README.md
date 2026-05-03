# MittRestApi - Task Manager REST API

Et REST API for å håndtere oppgaver (tasks), bygget med ASP.NET Core 10 og Entity Framework Core med SQLite-database.

## Om prosjektet

API-et lar brukre opprette, hente, oppdatere og slette tasks (oppgaver). Hver task har en tittel, beskrivelse, forfallsdato og en status (ferdig/ikke ferdig).

## Teknologier

- **.NET 10** (ASP.NET Core)
- **Entity Framework Core** med SQLite
- **REST API** med Controllers
- **OpenAPI** for API-dokumentasjon

## Prosjektstruktur
MittRestApi.Api/
├── Controllers/
│   └── TaskController.cs       # API-endepunkter
├── Model/
│   └── UserTask.cs             # Datamodellen
├── Services/
│   └── TaskContext.cs          # EF Core DbContext
├── Migrations/                 # Database-migrasjoner (auto-generert)
├── Program.cs                  # Oppstartskonfigurasjon
└── Tasks.db                    # SQLite-databasefil (genereres ved første kjøring)

## Hvordan kjøre prosjektet

### Krav
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Et IDE eller editor (anbefalt: Visual Studio Code med C# Dev Kit)

### Steg-for-steg

1. **Klon prosjektet**
```bash
   git clone <repo-url>
   cd RestApiProsjekt/MittRestApi.Api
```

2. **Installer EF Core CLI-verktøy** (hvis du ikke har dett)
```bash
   dotnet tool install --global dotnet-ef
```

3. **Opprett databasen**
```bash
   dotnet ef database update
```

4. **Start serveren**
```bash
   dotnet watch run
```

5. API-et kjører nå på `http://localhost:5126`

## API-endepunkter

| Metode | Endepunkt | Beskrivelse | Statuskode |

| GET | `/task` | Hent ale tasks | 200 OK |
| GET | `/task/{id}` | Hent en task ved Id | 200 OK / 404 Not Found |
| POST | `/task` | Opprett ny task | 201 Created / 400 Bad Request |
| PATCH | `/task/complete/{id}` | Marker task som ferdig | 200 OK / 404 Not Found |
| DELETE | `/task/{id}` | Slett task | 204 No Content / 404 Not Found |

### Datamodell (UserTask)

```json
{
  "id": 1,
  "title": "Kjøpe melk",
  "description": "Ikke glem brød også",
  "isCompleted": false,
  "dueDate": "2026-12-01T00:00:00"
}
```

### POST-eksempel

**Forespørsel:**
```http
POST http://localhost:5126/task
Content-Type: application/json

{
  "title": "Kjøpe melk",
  "description": "Ikke glem brød også",
  "dueDate": "2026-12-01"
}
```

**Svar:**
```json
{
  "id": 1,
  "title": "Kjøpe melk",
  "description": "Ikke glem brød også",
  "isCompleted": false,
  "dueDate": "2026-12-01T00:00:00"
}
```

## Validering

API-et validerer input ved POST og returnerer **400 Bad Request** med en tydelig feilmelding hvis:

- `title` er tom eller bare mellomrom
- `title` er lengre enn 100 tegn
- `dueDate` er i fortiden

## Hvordan teste API-et

### Alternativ 1: Med `.http`-fil i VS Code

Prosjektet inneholder en `MittRestApi.Api.http`-fil med ferdige test-forespørsler. 

1. Installer VS Code-utvidelsen **REST Client** (av Huachao Mao)
2. Åpne `MittRestApi.Api.http`
3. Klikk "Send Request" over hver forespørsel

### Alternativ 2: Med cURL

```bash
# Hent alle tasks
curl http://localhost:5126/task

# Opprett ny task
curl -X POST http://localhost:5126/task \
  -H "Content-Type: application/json" \
  -d '{"title":"Test","description":"En testoppgave","dueDate":"2026-12-01"}'

# Marker som ferdig
curl -X PATCH http://localhost:5126/task/complete/1

# Slett task
curl -X DELETE http://localhost:5126/task/1
```

### Alternativ 3: Med Postman

Importer endepunktene manuelt eller bruk OpenAPI-spesifikasjonen på `http://localhost:5126/openapi/v1.json`.

## Database

Prosjektet bruker **SQLite** med Entity Framework Core. Databasefilen (`Tasks.db`) opprettes automatisk i prosjektmappa ved første migrering.

### Nyttige EF Core-kommandoer

```bash
# Lag ny migrering
dotnet ef migrations add <NavnPaaMigrering>

# Oppdater databasen
dotnet ef database update

# Fjern siste miggrering (hvis ikke kjørt mot db enda)
dotnet ef migrations remove
```

## Arkitektur

API-et er bygget med klar **Separation of Concerns**:

- **Controller-laget** håndterer HTTP-forespørsler og validering
- **Service-laget** (`TaskContext`) håndterer forretningslogikk og databasetilgang
- **Model-laget** definerer datastrukturer

Alle metoder er **asynkrone** for bedre ytelse og skalerbarhet.

## Læringsressurser

- [ASP.NET Core dokumentasjon](https://learn.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core dokumentasjon](https://learn.microsoft.com/en-us/ef/core/)
- [REST API best practices](https://restfulapi.net/)