# EventFlow

## Uruchomienie (Aspire)

Wymagania: .NET 11 SDK, Node.js 22+, Docker Desktop.

```powershell
dotnet run --project EventFlowAPI/EventFlowAPI.AppHost
```

W konsoli pojawi się link do dashboardu Aspire. Uruchamiane zasoby:

| Zasób | Opis | Adres |
| --- | --- | --- |
| `sqlserver` / `MSSQLEventFlowDB` | SQL Server (relacyjna) | link w dashboardzie |
| `postgres` / `PostgresEventFlowDB` | PostgreSQL (relacyjno-obiektowa) | link w dashboardzie |
| `mongodb` / `MongoEventFlowDB` | MongoDB (NoSQL, replica set z transakcjami) | link w dashboardzie |
| `dbgate` | UI do zarządzania wszystkimi trzema bazami | http://localhost:3000 |
| `api` | EventFlowAPI (Swagger) | https://localhost:7229/swagger |
| `client` | Front (Vite, certyfikat deweloperski .NET) | https://localhost:5173 |

## Wybór bazy

Bazę używaną przez API ustawia `Database:Provider` w `EventFlowAPI/EventFlowAPI.AppHost/appsettings.json` (`SqlServer`, `PostgreSql` albo `MongoDb`). Jednorazowo można ją zmienić argumentem:

```powershell
dotnet run --project EventFlowAPI/EventFlowAPI.AppHost -- --Database:Provider=PostgreSql
```

Testy API uruchamia się na wybranej bazie zmienną `EVENTFLOW_TEST_DB_PROVIDER` (domyślnie `SqlServer`):

```powershell
$env:EVENTFLOW_TEST_DB_PROVIDER = "PostgreSql"; dotnet test EventFlowAPI/EventFlowAPI.Tests
```

Kontenery baz i DbGate są trwałe (`Persistent`) i mają wolumeny, więc dane zostają między uruchomieniami.
API przy starcie inicjalizuje wybraną bazę (migracje EF Core, a w MongoDB kolekcje z walidacją `$jsonSchema` i indeksy), więc pusta baza dostaje schemat i dane startowe.

Administrator z danych startowych: `admin@gmail.com` (hasło w `EventFlowAPI.Data.Seed/Seeds/UserSeed.cs`).
