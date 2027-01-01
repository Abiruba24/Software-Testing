# Lab 01 – Run and test

Set a development-only secret (PowerShell):
```powershell
cd SecurityApi
dotnet user-secrets init
dotnet user-secrets set "Jwt:SigningKey" "replace-this-with-a-random-secret-at-least-32-bytes-long"
dotnet run
```
POST `/api/auth/login` with `{"username":"ruby","password":"DemoOnly!123"}` or the demo admin account. Send the returned token as `Authorization: Bearer <token>` to `/api/profile` and `/api/admin`.

**Important:** demo credentials, no issuer/audience validation and no refresh-token implementation are for practice only. Real apps should use ASP.NET Core Identity, password hashing, issuer/audience validation, key rotation and secure refresh-token storage.
