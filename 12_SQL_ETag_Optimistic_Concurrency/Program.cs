var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var entity = new { Id = 1, Name = "Item 1", Version = Guid.NewGuid().ToString() };
app.MapGet("/api/item", (HttpContext ctx) => {
    var etag = $""{entity.Version}"";
    if (ctx.Request.Headers.IfNoneMatch == etag) return Results.StatusCode(304);
    ctx.Response.Headers.ETag = etag;
    return Results.Ok(entity);
});
app.Run();
