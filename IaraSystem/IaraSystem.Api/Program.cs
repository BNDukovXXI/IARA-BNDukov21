using IaraSystem.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers().AddJsonOptions(x =>
   x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

builder.Services.AddScoped<IaraSystem.Api.Interfaces.IShipService, IaraSystem.Api.Services.ShipService>();
builder.Services.AddScoped<IaraSystem.Api.Interfaces.IReportService, IaraSystem.Api.Services.ReportService>();
builder.Services.AddScoped<IaraSystem.Api.Interfaces.IPermitService, IaraSystem.Api.Services.PermitService>();
builder.Services.AddScoped<IaraSystem.Api.Interfaces.ITicketService, IaraSystem.Api.Services.TicketService>();
builder.Services.AddScoped<IaraSystem.Api.Interfaces.IFishingTripService, IaraSystem.Api.Services.FishingTripService>();

builder.Services.AddDbContext<IaraContext>(options =>
    options.UseSqlite("Data Source=iara.db"));

var app = builder.Build();

// Seed Database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<IaraContext>();
    IaraSystem.Api.Data.DbInitializer.Initialize(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
