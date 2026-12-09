using Microsoft.OpenApi.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Task Planner API", Version = "v1" });
    c.SwaggerDoc("v2", new OpenApiInfo { Title = "Task Planner API", Version = "v2 (with Priority & DueDate)" });
});
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI(c => {
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    c.SwaggerEndpoint("/swagger/v2/swagger.json", "v2");
    c.RoutePrefix = string.Empty;
});
var tasks = new List<TaskItem> { new(Guid.NewGuid(), "Подготовить отчет", "Описание", "High", DateTime.UtcNow.AddDays(2)) };
app.MapGet("/api/v1/tasks", () => tasks.Select(t => new { t.Id, t.Title, t.Description })).WithTags("v1");
app.MapGet("/api/v2/tasks", () => tasks).WithTags("v2");
app.Run();
record TaskItem(Guid Id, string Title, string Description, string Priority, DateTime DueDate);
