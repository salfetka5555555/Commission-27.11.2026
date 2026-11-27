var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();

// Доступ к точке входа нужен тестовой инфраструктуре при интеграционном тестировании.
public partial class Program
{
}
