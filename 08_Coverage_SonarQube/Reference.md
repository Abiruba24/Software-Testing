# Lab 08 – Coverage commands

Add the Coverlet collector package to a test project:
```powershell
dotnet add package coverlet.collector
```
Run:
```powershell
dotnet test --collect:"XPlat Code Coverage"
```
The generated coverage file is usually under `TestResults`. Use a compatible report generator if you need an HTML report.

## SonarQube practice
Use the current SonarQube or SonarCloud .NET scanner instructions for your installed version. Typical analysis includes:
- Begin analysis with project key and server/token settings.
- Build the solution.
- Run tests and collect coverage.
- End analysis and inspect the quality gate.

Never paste an access token into source code or commit it. SonarQube quality gates can detect issues, but developers must review findings and test behaviour.
