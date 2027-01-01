# Lab 06 – Run

```powershell
dotnet test .\HealthApi.Tests\HealthApi.Tests.csproj
```
`WebApplicationFactory` boots the app in-process for integration testing. For EF Core tests, prefer a separate test database provider or a disposable database. EF Core InMemory is convenient but does not behave exactly like relational SQL databases. Testcontainers can launch disposable real database containers when Docker is available.
