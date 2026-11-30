# EventFlow

## Uruchomienie (Aspire)

Wymagania: .NET 11 SDK, Node.js 22+, Docker Desktop.

```powershell
dotnet run --project EventFlowAPI/EventFlowAPI.AppHost
```

W konsoli pojawi się link do dashboardu Aspire. Uruchamiane zasoby:

| Zasób | Opis | Adres |
| --- | --- | --- |
| `sqlserver` / `MSSQLEventFlowDB` | SQL Server, baza używana przez API | link w dashboardzie |
| `postgres` / `PostgresEventFlowDB` | PostgreSQL (implementacja w bloku B) | link w dashboardzie |
| `mongodb` / `MongoEventFlowDB` | MongoDB (implementacja w bloku B) | link w dashboardzie |
| `dbgate` | UI do zarządzania wszystkimi trzema bazami | http://localhost:3000 |
| `api` | EventFlowAPI (Swagger) | https://localhost:7229/swagger |
| `client` | Front (Vite) | http://localhost:5173 |

Kontenery baz i DbGate są trwałe (`Persistent`) i mają wolumeny, więc dane zostają między uruchomieniami.
API przy starcie stosuje migracje EF Core, więc pusta baza dostaje schemat i dane startowe.

Administrator z danych startowych: `admin@gmail.com` (hasło w `ModelBuilderSeedUserExtensions.cs`).
