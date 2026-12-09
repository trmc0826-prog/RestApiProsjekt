
using Microsoft.EntityFrameworkCore;
using FishingSpotAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Legger til tjenestene API-et trenger.
builder.Services.AddControllers();

// Registrerer DbContext i appen - lambda (options =>) setter opp SQL Server og henter tilkoblingsinfo fra appsettings.
builder.Services.AddDbContext<FishingSpotDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FishingSpotDb")));

// Aktiverer OpenAPI (beskrivelse av API-et).
builder.Services.AddOpenApi();

var app = builder.Build();

// Bestemmer hvordan API-et håndterer HTTP-forespørsler.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
