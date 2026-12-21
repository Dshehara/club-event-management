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

