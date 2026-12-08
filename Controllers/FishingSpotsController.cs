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
    private static readonly List<FishingSpot> _spots = new();

    // Henter/leser data fra API-et uten å endre noe
    [HttpGet]
    public List<FishingSpot> GetAll()
    {
        return _spots;
    }

    [HttpGet("{id}")]
    public ActionResult<FishingSpot> GetById(int id)
    {
        //Søker gjennom _spots og finner første FishingSpot med samme ID som den vi etterspør.
        var foundSpot = _spots.Find(spot => spot.Id == id);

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
    public ActionResult<FishingSpot> Create(FishingSpot spot)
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

        // Ny fishing spot ID property (=) assigner value - sjekker antall spots allerede stored - +1 gir neste tilgjengelig nummer
        spot.Id = _spots.Count +1;
        _spots.Add(spot);

        //Returnerer respons fra metoden - lager HTTP 201 Created respons - URL som peker til ny FishingSpot - selve FishingSpot objektet vi lagret
        return Created($"/api/FishingSpots/{spot.Id}", spot);
    }
}

