# Lab 02 – Reference snippets

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanManageProducts", policy =>
        policy.RequireAssertion(context =>
            context.User.IsInRole("Admin") ||
            context.User.HasClaim("permission", "products.manage")));
});
```

```csharp
[Authorize(Policy = "CanManageProducts")]
[HttpPost("products")]
public IActionResult CreateProduct() => Ok("Allowed");
```
In a real system, issue claims only after server-side permission checks. Never trust role or permission values sent directly by a client.
