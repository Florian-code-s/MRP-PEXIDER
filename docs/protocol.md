# MRP – Protocol (Intermediate Hand-in)

**Student:** Florian PEXIDER
**Course:** SWEN1, Media Ratings Platform (MRP)
**Git repository:** https://github.com/Florian-code-s/MRP-PEXIDER

---

## 1. Overview

The MRP is a REST backend (no frontend) written in **C# / .NET**. It is a standalone
console application that listens for HTTP requests on `http://localhost:8080/api`,
exchanges JSON and stores all data in a **PostgreSQL** database that runs in **Docker**.

State of the intermediate hand-in:

| Feature | Status |
|---|---|
| HTTP server (own implementation on `HttpListener`) | done |
| User registration & login | done |
| Token-based authentication (`Authorization: Bearer <token>`) | done |
| Media CRUD (create, read all, read one, update, delete) | done |
| PostgreSQL persistence in Docker | done |
| Model classes `User`, `MediaEntry`, `Rating` | done |
| Postman collection with automated tests | done |
| Ratings, likes, favorites, filtering, recommendations, leaderboard | final hand-in |

## 2. Project structure

```
MRP-PEXIDER/
├── docker-compose.yml          PostgreSQL 17 container (port 5432)
├── db/init.sql                 Database schema, runs on first container start
├── postman/                    Postman collection (all endpoints + tests)
├── docs/protocol.md            This document
└── src/MRP/
    ├── Program.cs              Composition root: creates and wires all objects, starts server
    ├── Http/                   Own HTTP layer (no framework)
    │   ├── HttpServer.cs       Wraps HttpListener, one Task per request, error handling
    │   ├── Router.cs           Matches method + path pattern (e.g. /api/media/{id})
    │   ├── Request.cs          Method, path, headers, query, body, Bearer token, JSON parsing
    │   ├── Response.cs         Status code + body, helpers Ok/Created/NoContent/Error
    │   ├── HttpException.cs    Exception carrying an HTTP status code
    │   └── JsonConfig.cs       Shared JSON settings (camelCase, enums as strings)
    ├── Controllers/            HTTP endpoints, translate Request -> Service call -> Response
    │   ├── UserController.cs   POST /users/register, POST /users/login
    │   └── MediaController.cs  GET/POST /media, GET/PUT/DELETE /media/{id}
    ├── Services/               Business logic and validation
    │   ├── AuthService.cs      Register, login, token creation and validation
    │   ├── PasswordHasher.cs   PBKDF2 password hashing
    │   └── MediaService.cs     Media validation and ownership checks
    ├── Repositories/           Data access (SQL), one interface + implementation each
    │   ├── IUserRepository.cs / UserRepository.cs
    │   ├── ITokenRepository.cs / TokenRepository.cs
    │   └── IMediaRepository.cs / MediaRepository.cs
    ├── Data/Database.cs        Creates PostgreSQL connections (NpgsqlDataSource)
    └── Models/                 User, MediaEntry, Rating, MediaType, request DTOs
```

### Layered architecture

```
HTTP request -> HttpServer -> Router -> Controller -> Service -> Repository -> PostgreSQL
```

- **Controllers** only deal with HTTP: read the request, call a service, build the response.
- **Services** contain the rules (required fields, valid media type, only the creator may edit/delete, password check).
- **Repositories** contain all SQL. Services only know the repository **interfaces**, so they can be unit-tested later with mock repositories.
- **Program.cs** is the only place where concrete classes are created (manual dependency injection).

## 3. Technical decisions

| Decision | Reason |
|---|---|
| **C# / .NET with `System.Net.HttpListener`** | Built into .NET, pure HTTP, no web framework (ASP.NET is not allowed). |
| **Own `Router` with path patterns** | Routes like `/api/media/{id}` are registered once per method. The router returns 404 for unknown paths and 405 for a known path with the wrong method. |
| **`HttpException` for errors** | Any layer can throw e.g. `HttpException(404, "...")`. `HttpServer` catches it centrally and returns `{"error": "..."}`. Unexpected exceptions become a 500 response and are logged. |
| **System.Text.Json** | Part of .NET. camelCase property names to match the OpenAPI spec, enums serialised as strings (`"movie"`). |
| **Separate DTOs (`UserCredentials`, `MediaInput`, `RatingInput`)** | What the client sends is kept apart from the domain models. `PasswordHash` is marked `[JsonIgnore]` so it never appears in a response. |
| **Npgsql + prepared statements** | Every SQL statement uses named parameters (`@id`, `@title`, ...). User input is never concatenated into SQL, which prevents SQL injection. |
| **PostgreSQL in Docker (`docker-compose.yml`)** | One command (`docker compose up -d`) starts the database. `db/init.sql` creates the schema automatically. Data is kept in a named volume. |
| **Password hashing with PBKDF2 (SHA-256, 100,000 iterations, random salt)** | Passwords are never stored in plain text. Uses .NET's built-in `Rfc2898DeriveBytes.Pbkdf2`, and comparison is constant-time. |
| **Random 256-bit tokens stored in a `tokens` table** | A token is created on every login and sent as `Authorization: Bearer <token>`. The server looks the token up in the DB, so tokens are validated server-side and can be revoked. |
| **Ownership check for media** | Only the user who created an entry may update or delete it (otherwise 403 Forbidden). |
| **`genres` as PostgreSQL `TEXT[]`** | A media entry has several genres. An array column keeps the intermediate schema simple and maps directly to `string[]` in Npgsql. |
| **Graceful shutdown + `MRP_PORT`** | Ctrl+C stops the listener cleanly instead of killing the process. The port can be changed with the `MRP_PORT` environment variable (default 8080). |

### Database schema

- `users` (id, username UNIQUE, password_hash, email, favorite_genre, created_at)
- `tokens` (token PK, user_id -> users)
- `media_entries` (id, title, description, media_type CHECK movie/series/game, release_year, genres TEXT[], age_restriction, creator_id -> users, created_at)
- `ratings` (id, media_id -> media_entries, user_id -> users, stars CHECK 1-5, comment, comment_confirmed, created_at, UNIQUE(media_id, user_id)), already prepared for the final hand-in

## 4. Endpoints (intermediate)

| Method | Path | Auth | Success | Errors |
|---|---|---|---|---|
| POST | /api/users/register | – | 201 `{id, username}` | 400, 409 username exists |
| POST | /api/users/login | – | 200 `{token}` | 400, 401 |
| GET | /api/media | Bearer | 200 list | 401 |
| POST | /api/media | Bearer | 201 entry | 400, 401 |
| GET | /api/media/{id} | Bearer | 200 entry | 401, 404 |
| PUT | /api/media/{id} | Bearer | 200 entry | 400, 401, 403, 404 |
| DELETE | /api/media/{id} | Bearer | 204 | 401, 403, 404 |

## 5. How to run

```powershell
docker compose up -d                 # start PostgreSQL
dotnet run --project src/MRP         # start server on http://localhost:8080
```
Then import `postman/MRP_Intermediate.postman_collection.json` into Postman and run the
whole collection. Every request contains a test for the expected status code.

## 6. Testing

- **Postman collection:** 14 requests covering the happy path and error cases (400, 401, 404, 409). The login request stores the token in a collection variable, and registration uses a unique username so the collection can be run repeatedly.
- Unit tests (20+) follow in the final hand-in. The interfaces on the repositories and the second `Request` constructor are already there so the services and router can be tested without a database or real server.

## 7. Problems and solutions

- **Docker installation failed with exit code 8 (winget).** Retrying the installation worked. After installing, `docker` was not found until a new PowerShell window was opened and Docker Desktop was started.
- **Build error "PasswordHasher not found".** The file existed but was empty (not saved). Found with `Get-ChildItem src/MRP -Recurse -Filter *.cs | Where-Object Length -eq 0`.
- **Sending JSON with `curl` in Windows PowerShell 5.1** is awkward because of quote handling, so I used `Invoke-RestMethod` for manual tests and Postman for the full test run.

## 8. Time tracking

| Date | Task | Hours |
|---|---|---|
| 05.12.2026 | Git setup, solution skeleton, Docker installation, DB schema | 1 |
| 05.12.2026 | HTTP server, router, request/response handling | 3 |
| 05.12.2026 | Registration, login, token auth | 4 |
| 05.12.2026 | Media CRUD, Postman collection, protocol | 3 |
| **Total** | | **11** |

## 9. Next steps (final hand-in)

- Ratings: rate media 1-5 stars with an optional comment, edit and delete own ratings
- Comment moderation: comments become public only after the author confirms them
- Likes on ratings, favorites per user
- Search, filter and sort media (title, genre, type, year, age restriction, rating)
- User profile with statistics, rating history, recommendations, leaderboard
- At least 20 unit tests (services with mocked repositories, router matching)
