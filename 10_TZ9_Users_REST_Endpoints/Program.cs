var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var users = new List<User> { new(1, "Alice"), new(2, "Bob") };
app.MapGet("/api/v1/users", () => users);
app.MapGet("/api/v1/users/{id:int}", (int id) => users.FirstOrDefault(u => u.Id == id) is { } u ? Results.Ok(u) : Results.NotFound());
app.MapPost("/api/v1/users", (User u) => { users.Add(u); return Results.Created($"/api/v1/users/{u.Id}", u); });
app.MapPut("/api/v1/users/{id:int}", (int id, User u) => {
    var idx = users.FindIndex(x => x.Id == id);
    if (idx == -1) return Results.NotFound();
    users[idx] = u;
    return Results.NoContent();
});
app.MapDelete("/api/v1/users/{id:int}", (int id) => {
    users.RemoveAll(x => x.Id == id);
    return Results.NoContent();
});
app.Run();
record User(int Id, string Name);
