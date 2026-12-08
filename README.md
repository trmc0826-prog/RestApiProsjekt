# REST API prosjekt

## Om prosjektet

Dette er et enkelt REST API laget i C# med ASP.NET Core.

API-et lar oss registrere og hente fiskeplasser med navn, ID og GPS-koordinater.

Prosjektet er laget som en skoleoppgave for å lære hvordan REST API fungerer, hvordan jeg bruker Controllers, og hvordan en sender og mottar data gjennom HTTP.

## Opprettelse av prosjektet

Ble opprettet i VS code med git bash og .net 10

kommandoen: dotnet new webapi --use-controllers -n FishingSpotAPI -f net10.0 -o .

brukte denne kommandoen for å opprette et nytt REST API-prosjekt i C# med .NET 10 og Controllers,
direkte i den eksisterende prosjektmappen.

## Hvordan det fungerer

bruker en `FishingSpot`-modell som inneholder:

- `Id` – Unik ID for fiskeplassen.
- `Name` – Navnet på fiskeplassen.
- `Latitude` – GPS breddegrad.
- `Longitude` – GPS lengdegrad.

Fiskeplassene lagres i en `List<FishingSpot>` i minnet. Dette betyr at dataene forsvinner når programmet stoppes eller restartes.

ruker foreløpig ingen database.

## Endepunkter

API-et har tre endepunkter:

**GET /api/FishingSpots**

Henter alle fiskeplassene som er blitt registrert.

**GET /api/FishingSpots/{id}**

Henter én bestemt fiskeplass basert på ID. Returnerer HTTP 404 hvis fiskeplassen ikke finnes.

**POST /api/FishingSpots**

Lar oss registrere en ny fiskeplass med navn og GPS-koordinater.

API-et sjekker at:

- Navnet ikke er tomt.
- Latitude er mellom -90 og 90.
- Longitude er mellom -180 og 180.

Hvis informasjonen er ugyldig, returneres HTTP 400 Bad Request. Hvis alt er riktig, lagres fiskeplassen med en ID og HTTP 201 Created returneres.

## Kjøre prosjektet

Prosjektet krever .NET 10.

Åpne prosjektet i VS Code og kjør følgende kommandoer i terminalen:

`dotnet build` – Kompilerer prosjektet og sjekker for feil.

`dotnet run` – Starter API-et lokalt.

Under testing kjører API-et på:

`http://localhost:5018`

Ikke sikkert det er samme, men portnavn blir oppgitt etter dotnet run. 

Mitt tilfelle: Now listening on: http://localhost:5018

## Testing

Har testet API-et manuelt ved hjelp av Git Bash og `curl`.

Eksempel på POST-request:

```bash
curl -i -X POST http://localhost:5018/api/FishingSpots \
  -H "Content-Type: application/json" \
  -d '{"name":"Hordnes","latitude":60.269224,"longitude":5.325843}'
```

Denne forespørselen legger til Hordnes i listen vår.

For å hente alle fiskeplassene kan du åpne:

`http://localhost:5018/api/FishingSpots`

For å hente Hordnes med ID 1:

`http://localhost:5018/api/FishingSpots/1`

### Resultater fra testing

Testet at:

- GET returnerer registrerte fiskeplasser.
- GET med ukjent ID returnerer HTTP 404.
- POST med gyldig informasjon returnerer HTTP 201.
- POST med tomt navn returnerer HTTP 400.
- POST med ugyldige GPS-koordinater returnerer HTTP 400.

Alle disse testene fungerte som forventet.

## Oppsummering

Gjennom prosjektet har jeg fått mer forståelse for hvordan REST API fungerer i C#.

Jeg har jobbet med Controllers, GET og POST, HTTP-statuskoder, datamodeller og enkel validering av informasjon.

Dataene lagres foreløpig i minnet, men løsningen kan videreutvikles med SQL-database senere.
