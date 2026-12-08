
var builder = WebApplication.CreateBuilder(args);

// Legger til tjenestene API-et trenger.
builder.Services.AddControllers();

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
