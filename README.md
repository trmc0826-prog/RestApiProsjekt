# REST API prosjekt

## Om prosjektet

Håper alle // kommentarene mine over kode ikke skaper for mye kaos, fin måte for meg å lære/terpe inn på kode som jeg stusser litt på i ny og ne.

Dette er et enkelt REST API laget i C# med ASP.NET Core.

API-et lar oss registrere og hente fiskeplasser med navn, ID og GPS-koordinater.

Prosjektet er laget som en skoleoppgave for å lære hvordan REST API fungerer, hvordan å bruke Controllers, og hvordan en sender og mottar data gjennom HTTP.

Prosjektet ble først laget med lagring i minnet, men er senere videreutviklet med Entity Framework Core og SQL Server.

## Opprettelse av prosjektet

Ble opprettet i VS Code med Git Bash og .NET 10.

Kommandoen:

```bash
dotnet new webapi --use-controllers -n FishingSpotAPI -f net10.0 -o .
```

Brukte denne kommandoen for å opprette et nytt REST API-prosjekt i C# med .NET 10 og Controllers, direkte i den eksisterende prosjektmappen.

## Hvordan det fungerer

Bruker en `FishingSpot`-modell som inneholder:

- `Id` – Unik ID for fiskeplassen.
- `Name` – Navnet på fiskeplassen.
- `Latitude` – GPS breddegrad.
- `Longitude` – GPS lengdegrad.

Fiskeplassene lagres nå i en SQL Server-database kalt `FishingSpotApiDb`.

Vi bruker Entity Framework Core (EF Core) for å kommunisere mellom C# og SQL-databasen.

Dette betyr at informasjonen ikke forsvinner når API-et stoppes eller restartes, slik det gjorde når vi brukte `List<FishingSpot>`.

Vi bruker også `async` og `await` når vi henter og lagrer informasjon i databasen, slik at vi ikke blokkerer tråden mens vi venter på databaseoperasjoner.

## Endepunkter

API-et har tre endepunkter:

**GET /api/FishingSpots**

Henter alle fiskeplassene som er blitt registrert i databasen.

**GET /api/FishingSpots/{id}**

Henter én bestemt fiskeplass basert på ID. Returnerer HTTP 404 hvis fiskeplassen ikke finnes.

**POST /api/FishingSpots**

Lar oss registrere en ny fiskeplass med navn og GPS-koordinater.

API-et sjekker at:

- Navnet ikke er tomt.
- Latitude er mellom -90 og 90.
- Longitude er mellom -180 og 180.

Hvis informasjonen er ugyldig, returneres HTTP 400 Bad Request.

Hvis alt er riktig, lagres fiskeplassen i SQL-databasen, hvor den automatisk får en unik ID. HTTP 201 Created returneres.

## SQL Server og Entity Framework Core

Som videreutvikling av prosjektet har jeg lagt til SQL Server med Entity Framework Core 10 (EF Core).

Vi har brukt SQL Server Management Studio 22 (SSMS) for å se databasen, tabellene og informasjonen som lagres.

Opprettet en egen database kalt `FishingSpotApiDb`, helt separat fra andre SQL-prosjekter.

Fiskeplassene lagres nå permanent i SQL-databasen istedenfor i minnet, og forsvinner derfor ikke når API-et restartes.

### Hvordan det fungerer

- `FishingSpotDbContext` – Håndterer kommunikasjonen mellom C# og databasen.
- `DbSet<FishingSpot>` – Representerer fiskeplassene i SQL-databasen.
- `Migrations` – Brukes til å opprette og oppdatere databasestrukturen.
- `SaveChangesAsync()` – Lagrer endringer i SQL-databasen asynkront.
- `ToListAsync()` / `FindAsync()` – Henter informasjon fra SQL asynkront.

Vi brukte EF Core sin første migrasjon, `InitialCreate`, for å opprette tabellen `FishingSpots`.

Tabellen inneholder `Id`, `Name`, `Latitude` og `Longitude`.

`Id` er Primary Key og genereres automatisk av SQL Server.

EF Core opprettet også `__EFMigrationsHistory`, som holder oversikt over migrasjonene som er kjørt.

### SQL-støtte og lokalt oppsett

For å kjøre prosjektet med SQL må SQL Server være installert og kjøre lokalt.

Vi bruker `localhost` og Windows Authentication for å koble til databasen.

Tilkoblingen er konfigurert i `appsettings.json` under `ConnectionStrings`:

```json
"ConnectionStrings": {
  "FishingSpotDb": "Server=localhost;Database=FishingSpotApiDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Denne tilkoblingen er ment for lokal utvikling. Ved andre oppsett må serveradresse eller innlogging eventuelt endres.

**Kommandoer for å sette opp databasen:**

Kjør følgende i prosjektmappen:

```bash
dotnet restore
dotnet tool restore
dotnet dotnet-ef database update
```

- `dotnet restore` – Henter NuGet-pakkene prosjektet trenger.
- `dotnet tool restore` – Installerer EF Core-verktøyet fra prosjektets konfigurasjon.
- `dotnet dotnet-ef database update` – Oppretter databasen og tabellene ved hjelp av migrasjonene.

Etter dette kan API-et startes med `dotnet run`.

Databasen og fiskeplassene lagres lokalt og følger ikke automatisk med GitHub-repoet. Ved oppsett på en annen PC må databasen opprettes gjennom migrasjonene, og fiskeplasser registreres på nytt via POST.

Vi har testet at fiskeplassene fortsatt eksisterer etter at API-et er stoppet og startet på nytt.

### Sette opp databasen

For å kjøre prosjektet med SQL må du ha en lokal SQL Server-instans tilgjengelig.

Vi brukte `localhost` og Windows Authentication.

Tilkoblingsinformasjonen ligger i `appsettings.json`:

```json
"ConnectionStrings": {
  "FishingSpotDb": "Server=localhost;Database=FishingSpotApiDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Denne tilkoblingen er ment for lokal utvikling.

**Kommandoer for å sette opp databasen:**

```bash
dotnet restore
dotnet tool restore
dotnet dotnet-ef database update
```

- `dotnet restore` – Henter pakkene prosjektet trenger.
- `dotnet tool restore` – Installerer EF Core-verktøyet vi bruker til migrasjoner.
- `dotnet dotnet-ef database update` – Oppretter databasen og kjører migrasjonene.

Når dette er gjort, kan vi starte API-et med `dotnet run`.

Selve databasen og fiskeplassene ligger lokalt og følger ikke automatisk med GitHub-repoet. Ved oppsett på en ny PC må databasen opprettes og fiskeplasser legges inn på nytt.

## Kjøre prosjektet

Prosjektet krever .NET 10.

Åpne prosjektet i VS Code og kjør følgende kommandoer i terminalen:

`dotnet build` – Kompilerer prosjektet og sjekker for feil.

`dotnet run` – Starter API-et lokalt.

Under testing kjører API-et på:

`http://localhost:5018`

Ikke sikkert det er samme port på andre oppsett, men portnummeret blir oppgitt etter `dotnet run`.

Mitt tilfelle: `Now listening on: http://localhost:5018`

SQL Server må være tilgjengelig, og databasen må være opprettet før vi kan hente og lagre fiskeplasser.

## Testing

Har testet API-et manuelt ved hjelp av Git Bash og `curl`.

`curl` er et kommandolinjeverktøy som lar oss sende HTTP-requests direkte til API-et, uten å lage en egen nettside.

Eksempel på POST-request:

```bash
curl -i -X POST http://localhost:5018/api/FishingSpots \
  -H "Content-Type: application/json" \
  -d '{"name":"Hordnes","latitude":60.269224,"longitude":5.325843}'
```

Denne forespørselen legger til Hordnes i SQL-databasen.

Hvis alt er riktig, får vi HTTP 201 Created og informasjon om fiskeplassen tilbake i JSON-format.

For å hente alle fiskeplassene kan du åpne:

`http://localhost:5018/api/FishingSpots`

For å hente en bestemt fiskeplass med ID 1:

`http://localhost:5018/api/FishingSpots/1`

ID 1 finnes bare dersom en fiskeplass faktisk har fått denne ID-en i databasen.

### Resultater fra testing

Testet at:

- GET returnerer registrerte fiskeplasser fra SQL.
- GET med ukjent ID returnerer HTTP 404.
- POST med gyldig informasjon returnerer HTTP 201.
- POST med tomt navn returnerer HTTP 400.
- POST med ugyldige GPS-koordinater returnerer HTTP 400.
- SQL Server genererer ID automatisk.
- Fiskeplassene fortsatt eksisterer etter at API-et er stoppet og startet på nytt.

Alle disse testene fungerte som forventet.

Har også kontrollert informasjonen direkte i SSMS ved å kjøre:

```sql
USE FishingSpotApiDb;

SELECT * FROM dbo.FishingSpots;
```

Her kunne jeg se fiskeplassene som ble registrert gjennom API-et.

## Oppsummering

Gjennom prosjektet har jeg fått mer forståelse for hvordan REST API fungerer i C#.

Jeg har jobbet med Controllers, GET og POST, HTTP-statuskoder, datamodeller og enkel validering av informasjon.

Videre har jeg jobbet med Entity Framework Core og SQL Server, og fått mer forståelse for hvordan vi kan koble et C#-prosjekt til en database.

Vi startet med å lagre fiskeplasser i minnet, men har nå flyttet lagringen over til SQL. Gjorde dette pga det var mer tid til dette prosjektet
denne uken ettersom det andre ble endret/flyttet.

Har også fått brukt `async` og `await` i forbindelse med databaseoperasjoner, og lært mer om hvordan migrasjoner brukes for å opprette og oppdatere databasetabeller.
