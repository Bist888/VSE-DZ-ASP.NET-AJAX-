var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", (HttpContext ctx) => {
    ctx.Response.ContentType = "text/html; charset=utf-8";
    return ctx.Response.WriteAsync("""
        <html><body style="font-family: Arial; padding: 20px;">
            <h2>Анкета / Заявка соискателя</h2>
            <form method="POST" action="/submit">
                <p>ФИО: <input type="text" name="fio" required></p>
                <p>Email: <input type="email" name="email" required></p>
                <p>Телефон: <input type="text" name="phone" required></p>
                <button type="submit">Подать заявку</button>
            </form>
        </body></html>
    """);
});
app.MapPost("/submit", async (HttpContext ctx) => {
    var f = await ctx.Request.ReadFormAsync();
    ctx.Response.ContentType = "text/html; charset=utf-8";
    await ctx.Response.WriteAsync($"""
        <html><body style="font-family: Arial; padding: 20px;">
            <h3 style="color: green;">Заявка успешно зарегистрирована!</h3>
            <p><strong>ФИО:</strong> {f["fio"]}</p>
            <p><strong>Email:</strong> {f["email"]}</p>
            <p><strong>Телефон:</strong> {f["phone"]}</p>
            <a href="/">Назад</a>
        </body></html>
    """);
});
app.Run();
