var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
var app = builder.Build();
app.MapGet("/", () => Results.Ok(new { service="CustomerAPI", version="1.0" }));
app.MapGet("/health/live", () => Results.Ok(new { status="alive" }));
app.MapGet("/health/ready", () => Results.Ok(new { status="ready" }));
app.MapHealthChecks("/health");
app.Run();
