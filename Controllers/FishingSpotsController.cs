using FishingSpotAPI.Data;
using Microsoft.EntityFrameworkCore;

// Gir tilgang til ASP.NET Core sine Controller-funksjoner.
using Microsoft.AspNetCore.Mvc;
// Gir tilgang til FishingSpot-modellen vår.
using FishingSpotAPI.Model;
// Forteller hvilken namespace (gruppe) denne Controller-klassen tilhører.
namespace FishingSpotAPI.Controllers;


// Forteller ASP.NET Core at dette er en API controller og enabler automatisk input validation
[ApiController]
// Setter URL Path [Controller] - blir automatisk FishingSpots - /api/Fishingspots
[Route("api/[controller]")]


// : = Inherit, gir klassen tilgang til ASP.NET Core's Controller funksjon
public class FishingSpotsController : ControllerBase
{

    // Holder tilgang til databasen gjennom FishingSpotDbContext.
    private readonly FishingSpotDbContext _context;

    // Konstruktør - mottar DbContext fra ASP.NET Core og lagrer den i _context.
    public FishingSpotsController(FishingSpotDbContext context)
    {
        _context = context;
    }


    // Henter/leser data fra API-et uten å endre noe
    [HttpGet]
    public async Task<List<FishingSpot>> GetAll()
    {
        //// Henter alle fiskeplasser fra SQL-databasen asynkront og returnerer dem som en liste.
        return await _context.FishingSpots.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FishingSpot>> GetById(int id)
    {
        //Søker etter en fiskeplass med valgt ID i SQL-databasen, uten å blokkere tråden.
        var foundSpot = await _context.FishingSpots.FindAsync(id);

        if (foundSpot == null)
        {
            return NotFound("Not found");
        }
        return foundSpot;
    }

    // Mottar data og brukes til å opprette noe nytt i API-et
    [HttpPost]

    // ActionResult = ASP.NET Core return type -  lar metoden returnere enten et FishingSpot-objekt
    // eller en HTTP-respons, f.eks. 201 Created eller 400 Bad Request.
    public async Task<ActionResult<FishingSpot>> Create(FishingSpot spot)
    {
        if (string.IsNullOrWhiteSpace(spot.Name))
        {
            return BadRequest("Fishing spot must have a name");
        }
        //
        if (spot.Latitude < -90 || spot.Latitude > 90)
        {
            return BadRequest("Latitude is invalid");
        }
        //
        if (spot.Longitude < -180 || spot.Longitude > 180)
        {
            return BadRequest("Longitude is invalid");
        }

        // Legger til ny fiskeplass i EF Core - lagrer endringene i SQL-databasen asynkront.
        _context.FishingSpots.Add(spot);
        await _context.SaveChangesAsync();

        //Returnerer respons fra metoden - lager HTTP 201 Created respons - URL som peker til ny FishingSpot - selve FishingSpot objektet vi lagret
        return Created($"/api/FishingSpots/{spot.Id}", spot);
    }
}

