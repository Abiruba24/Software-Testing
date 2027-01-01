# Lab 03 – Safe CORS example

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendOnly", policy =>
        policy.WithOrigins("https://localhost:4200")
              .WithMethods("GET", "POST", "PUT", "DELETE")
              .WithHeaders("Content-Type", "Authorization"));
});

var app = builder.Build();
app.UseCors("FrontendOnly");
```

Place CORS middleware in the appropriate position in the pipeline, before endpoint execution. Do not combine `AllowAnyOrigin()` with credentials. CORS controls which browser origins can read responses; it does not stop non-browser clients or replace authentication/authorization.

For cookie-authenticated state-changing requests, use anti-forgery tokens and appropriate SameSite/Secure/HttpOnly cookie settings.
