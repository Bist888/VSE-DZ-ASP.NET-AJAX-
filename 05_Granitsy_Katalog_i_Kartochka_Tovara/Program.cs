var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var items = new List<Product> { new(1, "Ноутбук", 55000), new(2, "Мышь", 1500) };

app.MapGet("/", (HttpContext ctx) => {
    ctx.Response.ContentType = "text/html; charset=utf-8";
    var rows = string.Join("", items.Select(i => $"<li>{i.Name} - {i.Price} руб. <a href='/product/{i.Id}'>[Открыть страницу товара]</a></li>"));
    return ctx.Response.WriteAsync($"""
        <html><body style="font-family: Arial; padding: 20px;">
            <h2>Добавить товар</h2>
            <form method="POST" action="/add">
                Название: <input name="name" required> Цена: <input name="price" type="number" required>
                <button type="submit">Добавить</button>
            </form>
            <hr>
            <h3>Список товаров:</h3>
            <ul>{rows}</ul>
        </body></html>
    """);
});
app.MapGet("/product/{id:int}", (int id, HttpContext ctx) => {
    var p = items.FirstOrDefault(x => x.Id == id);
    ctx.Response.ContentType = "text/html; charset=utf-8";
    if (p == null) return ctx.Response.WriteAsync("Товар не найден");
    return ctx.Response.WriteAsync($"<h2>Товар #{p.Id}: {p.Name}</h2><p>Цена: {p.Price} руб.</p><a href='/'>В каталог</a>");
});
app.MapPost("/add", async (HttpContext ctx) => {
    var f = await ctx.Request.ReadFormAsync();
    items.Add(new Product(items.Count + 1, f["name"], decimal.Parse(f["price"])));
    ctx.Response.Redirect("/");
});
app.Run();
record Product(int Id, string Name, decimal Price);
