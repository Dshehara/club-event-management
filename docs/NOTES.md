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


