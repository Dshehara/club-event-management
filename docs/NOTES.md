# Project Notes

# How a request travels 
```
browser type(asks) - GET
http://localhost:5112/weatherforecast 

    |

program.cs pipeline (https redirect -> authorization -> mapControllers)
        |

mapcontrollers finds "/weatherforecast " belongs to weatherForecastController class
        |        
Get() runs and returns the 5 weatherforecast objects 
        |
asp.net converts the objects to json
        |
browser shows json

```