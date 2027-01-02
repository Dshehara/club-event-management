# Project Notes

# How a request travels 
```
browser type(asks) - GET
http://localhost:5112/weatherforecast 

        |

program.cs pipeline (https redirect -> authorization -> MapControllers)
        |

MapControllers finds "/weatherforecast " belongs to WeatherForecastController class
        |        
Get() runs and returns the 5 weatherforecast objects 
        |
asp.net converts the objects to json
        |
browser shows json

```
## Club model and controller

- The Club class describes what a club looks like(its data shape). It has the properties Id , Name and Description.

- I put it in the Models folder because its describe what club class looks like , not how web requests works.

- ClubsController handles clubs' web requests. Its route is /api/clubs.

- GET /api/clubs returns list of 2 clubs (status 200).

- GET /api/clubs/1 returns Code club. GET /api/clubs/99 returns not found (status 404) because FirstOrDefault returns null when no club has Id 99, so the code returns NotFound()

- The _clubs list is static because a normal list would be lost after each request. static keeps one shared list.

## POST endpoint: create a club

### What I built

- `CreateClubDto` (in the `DTOs` folder) describes the data a client sends when creating a club: `Name` (required, 3 to 100 characters) and `Description` (up to 500 characters). It has no `Id`, because the server decides the Id.
- `ClubsController.Create` handles `POST /api/clubs`.

### How a POST request travels

1. The client sends `POST /api/clubs` with a JSON body, for example `{"name": "Chess Club", "description": "Weekly chess games"}`.
2. ASP.NET turns the JSON into a `CreateClubDto` object (model binding) and checks the validation attributes.
3. If the data is valid, `Create` builds a new `Club` with `Id = _nextId++`, adds it to the `_clubs` list, and returns `201 Created` with the new club and a `Location` header (`/api/Clubs/3`).
4. If the data is invalid, `[ApiController]` returns `400 Bad Request` before `Create` even runs, with messages such as "The Name field is required."

### What I tested

| Request | Result |
|---|---|
| GET /api/clubs | 200, 2 clubs |
| POST Chess Club | 201, `id: 3`, Location header |
| GET /api/clubs again | 200, 3 clubs (4 after I sent the POST twice) |
| POST with empty name | 400, validation errors from `[Required]` and `[StringLength]` |
| Restart the app, then GET | back to 2 clubs, because the data was only in memory |

### Things I learned
- **DTO**: describes the data coming from the client. I do not use `Club` directly because the client must not choose the `Id` (this is called over-posting).
- **GET vs POST**: GET sends data in the URL and only reads, so it is safe to repeat. POST sends data in the body and creates something new every time.
- **200 vs 201**: 200 means the request worked. 201 means it worked and a new resource was created.
- **`_nextId++`**: uses the current value first and then adds 1, so every new club gets a unique Id.
- **Client vs server**: the client asks (browser, JavaScript, `.http` file), the server answers (my `ClubEventApi`).
- **Endpoint**: an HTTP method plus a URL that does one job. The same URL with a different method is a different endpoint.
- **Why data disappears**: `_clubs` lives in memory. A database (MySQL) stores data on disk, so I need one next.

## PUT and DELETE endpoints

### What I built

- `UpdateClubDto` describes the data a client sends to change a club (`Name` required, 3 to 100 characters; `Description` up to 500). There is no `Id` in it, because the Id comes from the URL.
- `ClubsController.Update` handles `PUT /api/clubs/{id}` and `ClubsController.Delete` handles `DELETE /api/clubs/{id}`.

### What I tested

| Request | Result |
|---|---|
| PUT /api/clubs/1 with valid data | 204 No Content |
| PUT /api/clubs/99 | 404 Not Found |
| PUT /api/clubs/1 with an empty name | 400 Bad Request (validation) |
| DELETE /api/clubs/2 | 204 No Content |
| DELETE /api/clubs/2 again | 404 Not Found |

### Things I learned

- **HTTP message**: a first line (method and URL), headers (details about the message) and a body (the actual data). GET and DELETE have no request body. POST and PUT do, and it is JSON here.
- **Body**: the data inside the message. In `Update(int id, UpdateClubDto dto)`, `id` comes from the URL and `dto` comes from the body (model binding).
- **API**: the set of rules that lets other programs ask my server to do things. The client does not need to know how the server works inside, so I can replace the in-memory list with MySQL later without changing the client.
- **PUT vs POST**: POST creates a new resource, PUT changes an existing one.
- **204 No Content**: the request worked and there is no body to send back.
- **IActionResult**: used when the method returns only a status code and no data.
- **Reference**: `club.Name = dto.Name;` changes the club in the list too, because both point to the same object.
- **Idempotent**: sending the same request many times leaves the server in the same final state. PUT and DELETE are idempotent, POST is not.
- **Order of checks**: validation runs before the method body, so an invalid body gives 400 even if the club does not exist.

## MySQL database

### What I built
- Database `club_event_db` (utf8mb4, so Sinhala and emoji work) with a `Clubs` table: `Id` (INT, AUTO_INCREMENT, primary key), `Name` (VARCHAR(100), NOT NULL, UNIQUE), `Description` (VARCHAR(500), NOT NULL, default empty).
- The scripts are saved in the `database` folder (`01-create-schema.sql`, `02-seed-data.sql`) so anyone can rebuild the database. They use `IF NOT EXISTS`, so running them twice is safe.

### What I tested
| Statement | Result |
|---|---|
| INSERT two clubs | 2 rows affected |
| SELECT * FROM Clubs WHERE Id = 1 | 1 row |
| UPDATE ... WHERE Id = 1 (first time) | Changed: 1 |
| Same UPDATE again | Changed: 0 (idempotent) |
| DELETE ... WHERE Id = 2, then again | 1 row affected, then 0 |
| INSERT a duplicate name | Error 1062 Duplicate entry (the UNIQUE rule) |
| INSERT a new club after those | got Id 5, not 3 |

### Things I learned
- **HTTP and SQL**: POST = INSERT, GET = SELECT, PUT = UPDATE, DELETE = DELETE.
- **AUTO_INCREMENT** gives each row the next number. Deleted Ids and Ids used by failed inserts are never reused, so Ids are identifiers, not counters.
- **UNIQUE (Name)** stops duplicate clubs at the database level, which solves the duplicate Chess Club problem I saw in the API.
- **PRIMARY KEY** identifies each row; **WHERE** limits which rows an UPDATE or DELETE touches. Without it, every row changes.
- **Error 1062** means a UNIQUE rule was broken; in C# this will become an exception that I should turn into 409 Conflict.

## EF Core and MySQL

### What I built
- Installed `Pomelo.EntityFrameworkCore.MySql` 9.0.0 (the EF Core provider for MySQL).
- `AppDbContext` (in the `Data` folder) is the door to the database. Its `DbSet<Club> Clubs` represents the `Clubs` table.
- `Program.cs` registers it with `AddDbContext`, so ASP.NET gives every controller a fresh `AppDbContext` (dependency injection).
- `ClubsController` now uses `_context` and `async/await`. The in-memory `_clubs` list and `_nextId` are gone.
- The connection string is stored with `dotnet user-secrets`, not in the repo. The app connects as `club_app`, a MySQL user that can only SELECT, INSERT, UPDATE and DELETE in `club_event_db`.

### What I saw
- EF Core turned my C# into SQL: `ToListAsync()` became `SELECT ... FROM Clubs`, `SaveChangesAsync()` after a change became `UPDATE ... WHERE Id = @p2`, and `Remove` became `DELETE FROM Clubs WHERE Id = @p0`.
- The values are sent as parameters (`@p0`, `@p1`), which protects against SQL injection.
- A DELETE for an Id that does not exist returns 404 after only a SELECT. No DELETE statement is sent.
- After restarting the app the clubs are still there, because they are stored in MySQL, not in memory.
- A duplicate club name first gave 500 (an unhandled `DbUpdateException` caused by MySQL error 1062). Now `Create` and `Update` catch it and return 409 Conflict.

### Things I learned
- **ORM**: maps C# objects to database rows so I do not write SQL by hand.
- **Add vs SaveChangesAsync**: Add only marks the change in memory; SaveChangesAsync sends everything to the database.
- **async/await**: while the database works, the thread is free to serve other requests.
- **user-secrets**: keeps passwords out of Git. It is for development only and is not encrypted.
- **500 vs 409**: 500 is a server fault; 409 means the request conflicts with the current data, which is the client's problem. A 500 in Development also shows a full stack trace, which must never happen in production.
- **UNIQUE and PUT**: a club may keep its own name when updated, but not take another club's name.

## Events and foreign keys

### What I built
- `Events` table with `ClubId` as a foreign key to `Clubs.Id` and `ON DELETE RESTRICT` (script: `database/03-create-events-table.sql`).
- `Event` model with a `ClubId` and a `Club` navigation property; `Club` has a `List<Event> Events`. Both navigation properties have `[JsonIgnore]` to avoid an infinite loop in JSON.
- `AppDbContext.OnModelCreating` describes the one-to-many relationship with `HasOne`, `WithMany`, `HasForeignKey` and `OnDelete(Restrict)`.
- `EventsController`: `GET /api/clubs/{clubId}/events`, `GET /api/events/{id}`, `POST /api/clubs/{clubId}/events` (and later PUT and DELETE).

### What I saw
- The database refuses an event for a club that does not exist (error 1452) and refuses to delete a club that still has events (error 1451).
- A JOIN on `Clubs.Id = Events.ClubId` returns club names together with their events.
- `.Where` and `.OrderBy` became one SQL query with `WHERE` and `ORDER BY`, so the filtering happens in MySQL.
- A failed INSERT still uses an AUTO_INCREMENT number, so my first event got Id 2, not 1.
- Deleting a club with events first gave 500; catching the MySQL foreign key error (1451 or 1217) now returns 409 Conflict.

### Things I learned
- **Foreign key**: a column that must match a primary key in another table. **Referential integrity**: the database enforces that rule itself.
- **RESTRICT vs CASCADE**: RESTRICT blocks deleting a parent that still has children; CASCADE deletes the children too, which can destroy data by accident.
- **Nested routes**: `/api/clubs/{clubId}/events` shows that events belong to a club.
- **DTO without ClubId**: the club comes from the URL so there is only one source of truth.
- **`[JsonIgnore]`**: stops Club to Events to Club loops when the objects become JSON.
- **Same error, two numbers**: deleting a club that still has events gives MySQL error 1451 in Workbench (as `root`) but 1217 in my app (as `club_app`). Both mean "a foreign key constraint fails". I found the real number by temporarily returning `mysqlEx.Number` from the catch block. The final filter is `MySqlException { Number: 1451 or 1217 }`. Lesson: measure the value in the running app instead of assuming it from another tool.

## Users and password hashing

### What I built
- `Users` table with `Email` as UNIQUE (case-insensitive because of the `utf8mb4_unicode_ci` collation), `PasswordHash` (60 characters from BCrypt), `Role` (default `Student`) and `CreatedAt` (script: `database/04-create-users-table.sql`).
- `AppUser` model (named `AppUser` because `ControllerBase` already has a `User` property), `RegisterDto` (input) and `UserResponseDto` (output).
- `POST /api/auth/register` in `AuthController`. It trims and lowercases the email, checks if it is taken, hashes the password with `BCrypt.Net.BCrypt.HashPassword`, saves the user with `Role = "Student"` and returns 201 with a `UserResponseDto`.
- Package: `BCrypt.Net-Next` 4.2.0 (the stable version; I avoided the 5.0.0 beta).

### What I saw
| Request | Result |
|---|---|
| Register with a valid body | 201, email in lowercase, role Student, no `passwordHash` |
| Same email with different letter case | 409 Conflict |
| Password `abc` | 400 (length 8 to 72) |
| Email `not-an-email` | 400 |
| Duplicate email in Workbench | Error 1062 |

- Two users with the same password got different hashes (`$2a$11$NwE...` and `$2a$11$Ub7...`) because each hash has its own salt. Both are 60 characters long.
- `createdAt` ends with `Z`, which means UTC.
- The registration that failed in Workbench still used an Id, so the first API user got Id 3.

### Things I learned
- **Hashing vs encryption**: hashing cannot be reversed. For passwords I only need to check that a password is correct (hash it again and compare), so I never need the original.
- **Salt**: a random value per password, stored inside the hash string. Same password gives different hashes, and rainbow tables do not work.
- **Work factor**: 11 means 2^11 rounds, and each +1 doubles the time. It is slow on purpose: a login is one hash, but a guessing attack needs billions.
- **No `Role` in `RegisterDto`**: otherwise anyone could register as Admin.
- **No `PasswordHash` in `UserResponseDto`**: even the hash must not leave the server.
- **Two email checks**: `AnyAsync` returns 409 early and saves the BCrypt time; the catch handles the race condition when two requests register the same email at the same moment.
- **Response time**: the REST Client shows it in the response tab title and the status bar. The first request after starting the app is slower, so repeat a request before comparing.

## Event registrations

### What I built
- `EventRegistrations` junction table (Users many-to-many Events) with `UNIQUE (UserId, EventId)` and foreign keys with `ON DELETE RESTRICT` (script: `database/05-registrations.sql`).
- `Events.RegisteredCount`, a copy of the number of registrations, used to reserve seats.
- `RegistrationsController` (`/api/events/{eventId}/registrations`): POST registers a user, GET lists the registered users with a JOIN, DELETE cancels a registration.
- Registering checks the event, the user, the event date and a duplicate registration. Then, inside a transaction, it runs `UPDATE Events SET RegisteredCount = RegisteredCount + 1 WHERE Id = @id AND RegisteredCount < Capacity`. If 0 rows are affected the event is full (409). If the INSERT fails the transaction is rolled back and the seat is released.
- `EventsController`: deleting an event that has registrations returns 409, and `Capacity` cannot be set below `RegisteredCount`.

### What I saw
- Duplicate registration in Workbench: error 1062; unknown user: error 1452; deleting a registered user: error 1451.
- A failed registration still uses an AUTO_INCREMENT number, so my first API registration got Id 4.
- When the event is full there is an UPDATE with 0 rows affected and no INSERT.
- The same `registeredAt` looks different in POST (`...29.634Z`) and GET (`...:30`) because the `DATETIME` column rounds to the second and keeps no time zone.
- I first tested with the wrong event id (4 instead of 5), so the "event is full" case did not run until I corrected `@eventId`.

### Things I learned
- **Race condition**: two requests check and then act at the same time. The fix is to put the check and the change into one atomic statement.
- **Transaction**: all or nothing. Without `CommitAsync` the transaction is rolled back when it is disposed (`await using`).
- **Interpolated SQL**: `ExecuteSqlInterpolatedAsync` sends `{eventId}` as a parameter, which protects against SQL injection.
- **Copy column trade-off**: `RegisteredCount` is fast but can drift from the real rows, so every code path must update it inside a transaction.
- **Security gap**: `userId` comes from the request body, so anyone can act as anyone. JWT login will fix this.

## JWT login

### What I built
- `TokenService` creates a signed JWT (claims `sub`, `email`, `role`, plus `iss`, `aud`, `iat`, `exp`) with `JsonWebTokenHandler`. It is registered with `AddScoped`.
- `POST /api/auth/login` finds the user by email, checks the password with `BCrypt.Net.BCrypt.Verify`, and returns the token, its expiry and a `UserResponseDto`. Wrong email and wrong password give the same 401 message.
- `GET /api/auth/me` is protected with `[Authorize]` and returns the user id, email and role read from the token.
- `Program.cs`: `AddAuthentication` + `AddJwtBearer` (validates issuer, audience, lifetime and the signing key, `MapInboundClaims = false`, `RoleClaimType = "role"`, `ClockSkew = 0`), and `UseAuthentication` before `UseAuthorization`.
- Package: `Microsoft.AspNetCore.Authentication.JwtBearer` 9.0.16. Issuer, audience and expiry are in `appsettings.json`; the signing key `Jwt:Key` is in user-secrets.

### What I saw
- A valid login returned 200 with a token that starts with `eyJ`; `expiresAt` was exactly 60 minutes later.
- `/me` with the token returned 200 (`userId` is a string); without the token it returned 401 with `WWW-Authenticate: Bearer`.
- Wrong password: 401 after 371 ms; unknown email: 401 after 7 ms. The message was the same, but the time was different, which leaks whether an email exists.
- Changing `Jwt:Key` makes every old token fail with 401.

### Things I learned
- **JWT**: header.payload.signature. It is signed, not encrypted, so never put secrets in it.
- **Signature**: stops tampering; only someone with the key can create a valid token.
- **Stateless**: the server checks the signature and expiry, no database lookup.
- **401 vs 403**: 401 means "who are you?", 403 means "I know you, but you are not allowed".
- **Secrets**: a key that appears in a chat, screenshot or commit must be rotated.
- **Timing**: a different response time can reveal information even when the message is the same; always run `Verify`, even for an unknown user.

## Roles and authorization

### What I built
- Roles `Admin`, `Officer` and `Student`. Everyone who registers is a `Student`; roles are changed directly in the `Users` table (`UPDATE Users SET Role = ... WHERE Email = ...`).
- `ClubsController`: create, update and delete need `[Authorize(Roles = "Admin")]`. `EventsController`: create, update and delete need `[Authorize(Roles = "Admin,Officer")]`. Reading clubs and events stays public.
- `RegistrationsController` has a class-level `[Authorize]`. Registering takes the user id from the token (`sub` claim) and has no request body. Listing registrations needs Admin or Officer. Cancelling a registration returns 403 (`Forbid()`) when it is not the caller's own and the caller is not staff.
- I removed `RegisterForEventDto` because the user id no longer comes from the body.

### What I saw
- The terminal log showed no SQL for 401 and 403 responses, because `[Authorize]` stops the request before the action runs.
- Permission matrix: anonymous users can only read; students can register and cancel their own registration; officers manage events and see the registrations; admins also manage clubs.

### Things I learned
- **Authentication vs authorization**: who are you (401) versus what may you do (403).
- **`Roles = "Admin,Officer"`** means Admin OR Officer; two separate attributes mean both.
- **Token role is a snapshot**: after changing a role in the database the user must log in again to get a token with the new role.
- **IDOR (broken access control)**: never trust an id from the URL or body without checking that the caller owns it or is staff.
- **Least privilege**: give each role only what it needs.
- **Folders matter**: `dotnet` commands run in `backend\ClubEventApi`, `git` paths depend on the current folder; I use two terminals.

## Frontend: public clubs page and CORS

### What I built
- `frontend/index.html`, `frontend/styles.css` and `frontend/app.js`: a plain HTML, CSS and JavaScript page that lists the clubs and, with a "Show events" button, the events of each club (date, venue and seats taken).
- `app.js` uses `fetch` with `async/await` and builds the page with `document.createElement` and `textContent`.
- The API now has a CORS policy called `Frontend` for `http://127.0.0.1:5500` and `http://localhost:5500` (`AddCors` + `UseCors`, placed before `UseAuthentication`).

### What I saw
- Without CORS the page said "Could not load clubs" and the browser console showed "blocked by CORS policy: No 'Access-Control-Allow-Origin' header". The API still ran the SQL query, but the browser would not give the response to my JavaScript.
- With CORS the page worked, and the response had the header `Access-Control-Allow-Origin: http://127.0.0.1:5500`.
- The console error pointed to `app.js:8:28`, which is file:line:column.

### Things I learned
- **Origin** = scheme + host + port. `127.0.0.1:5500` and `localhost:5112` are different origins.
- **CORS** is a browser protection for users; it does not protect the API. The API is protected by `[Authorize]`.
- **`textContent` vs `innerHTML`**: `innerHTML` can run injected scripts (XSS), `textContent` cannot.
- **`async/await`**: waiting for the network without freezing the page.
- Hiding buttons in the frontend is only user experience; real security is in the API.