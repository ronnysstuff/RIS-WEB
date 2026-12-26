using backend.Data;
using backend.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Строка подключения ConnectionStrings:Default не настроена. Выполните dotnet user-secrets set ...");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ITicketService, TicketService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.MapGet("/health", () => Results.Text("Healthy", "text/plain"));

app.MapGet("/info", () => Results.Ok(new
{
    name = "CableFaultTickets API (RIS-WEB)",
    environment = app.Environment.EnvironmentName,
    version = "ЛР10 (EF Core + PostgreSQL)"
}));

app.Run();