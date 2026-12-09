var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/orders/{id:int}", (int id) => {
    var res = GetOrder(id);
    return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
});

app.Run();

Result<Order> GetOrder(int id) => id > 0 ? Result<Order>.Success(new Order(id, "Оплачен")) : Result<Order>.Failure("Заказ не найден");

public record Order(int Id, string Status);
public class Result<T> {
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    private Result(bool success, T? val, string? err) { IsSuccess = success; Value = val; Error = err; }
    public static Result<T> Success(T val) => new(true, val, null);
    public static Result<T> Failure(string err) => new(false, default, err);
}
