var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.Use(async (ctx, next) => {
    var sw = System.Diagnostics.Stopwatch.StartNew();
    Console.WriteLine($"[LIFECYCLE START] {ctx.Request.Method} {ctx.Request.Path}");
    await next();
    sw.Stop();
    Console.WriteLine($"[LIFECYCLE END] {ctx.Response.StatusCode} за {sw.ElapsedMilliseconds} ms");
});
app.MapGet("/", (HttpContext ctx) => {
    ctx.Response.ContentType = "text/html; charset=utf-8";
    return ctx.Response.WriteAsync("""
        <html><body style="font-family: Arial; padding: 20px;">
            <h2>Тестирование Middleware</h2>
            <form method="POST" action="/check">
                <input type="text" name="msg" required placeholder="Текст запроса">
                <button type="submit">Отправить сквозь конвейер</button>
            </form>
        </body></html>
    """);
});
app.MapPost("/check", async (HttpContext ctx) => {
    var f = await ctx.Request.ReadFormAsync();
    ctx.Response.ContentType = "text/html; charset=utf-8";
    await ctx.Response.WriteAsync($"<h3>Данные успешно обработаны Middleware: {f["msg"]}</h3><a href='/'>Назад</a>");
});
app.Run();
