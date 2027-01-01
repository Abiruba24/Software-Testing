# Lab 01 – JWT authentication and role authorization

Create a Web API with:
1. `POST /api/auth/login` accepting a username and password.
2. Issue a signed JWT with user id and role claims.
3. Protect `GET /api/profile` with `[Authorize]`.
4. Protect `GET /api/admin` with `[Authorize(Roles = "Admin")]`.
5. Test missing, invalid, expired and valid tokens.

For this exercise use the clearly marked demo accounts only. Do not store plaintext passwords or commit signing keys.
