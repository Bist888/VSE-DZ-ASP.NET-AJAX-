var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "Hello World! Базовый проект ASP.NET Core успешно создан и запущен.");
app.Run();
