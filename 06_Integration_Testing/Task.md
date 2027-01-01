# Lab 06 – Integration testing with WebApplicationFactory

Create an ASP.NET Core API with a health endpoint. Add a test project using `Microsoft.AspNetCore.Mvc.Testing`.
Use `WebApplicationFactory<Program>` and `HttpClient` to send a real in-process HTTP request and assert status code and JSON response.
Explore replacing the production database registration with an isolated test database. Learn what Testcontainers provides for tests requiring a real database service.
