using backend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI: контроллер получит ITicketService через конструктор
builder.Services.AddSingleton<ITicketService, TicketService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

// Служебные адреса (Minimal API): только проверка доступности
app.MapGet("/health", () => Results.Text("Healthy", "text/plain"));

app.MapGet("/info", () => Results.Ok(new
{
    name = "CableFaultTickets API (RIS-WEB)",
    environment = app.Environment.EnvironmentName,
    version = "ЛР7"
}));

app.Run();