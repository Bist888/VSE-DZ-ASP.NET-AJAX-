var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", (HttpContext ctx) => {
    ctx.Response.ContentType = "text/html; charset=utf-8";
    return ctx.Response.WriteAsync("""
        <!DOCTYPE html>
        <html>
        <head><title>HTML элементы</title></head>
        <body style="font-family: Arial; padding: 25px;">
            <h1>Знакомство с ASP.NET Core: Добавленные элементы</h1>
            <p>Параграф текста с разметкой и стилями.</p>
            <input type="text" placeholder="Поле ввода..." style="padding: 5px;" />
            <button onclick="alert('Кнопка нажата!')" style="padding: 5px 10px;">Тестовая кнопка</button>
        </body>
        </html>
    """);
});
app.Run();
