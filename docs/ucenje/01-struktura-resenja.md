# Task 01 – Struktura rešenja

**Datum:** 2026-12-26 · **Grana:** `task-01-solution-structure` · **Pravila iz specifikacije:** nema (tehnička osnova)
**Pre ovoga pročitaj:** [Lekcija 00 – Arhitektura i paterni](00-arhitektura.md)

---

## 1. Ukratko
Dremka sada postoji kao aplikacija koja može da se pokrene. Ima bazu i lažni mejl server u Dockeru, a na adresi `/health` može da se proveri da li API i baza rade. Još nema nijednu funkciju za korisnicu, ali su postavljeni temelji na koje se oslanja svaki sledeći task: slojevi, `Result`, handleri i sat.

## 2. Velika slika
Task dodiruje sva četiri sloja, svaki sa malo koda:

```
GET /health
   │
   ▼
Api              HealthEndpoints        mapira adresu
   │
   ▼
ASP.NET Core     HealthCheckService     pokreće sve registrovane provere
   │
   ▼
Infrastructure   DatabaseHealthCheck    šalje SELECT 1
   │
   ▼
PostgreSQL (Docker, port 5434)
   │
   ├─ odgovorio     → 200 Healthy
   └─ nije odgovorio → 503 Unhealthy
```

`/health` ne prolazi kroz Application i Domain. To je namerno: provera baze nije poslovna radnja, pa nema ni komandu ni upit.

## 3. Mapa fajlova
| Fajl | Sloj | Čemu služi |
|---|---|---|
| `src/Dremka.Domain/Common/Error.cs` | Domain | šifra i poruka očekivane greške |
| `src/Dremka.Domain/Common/Result.cs` | Domain | ishod radnje: vrednost ili greška |
| `src/Dremka.Application/Abstractions/ICommandHandler.cs` | Application | ugovor za radnje koje menjaju stanje |
| `src/Dremka.Application/Abstractions/IQueryHandler.cs` | Application | ugovor za radnje koje samo čitaju |
| `src/Dremka.Application/Abstractions/IClock.cs` | Application | ugovor za „koliko je sada sati“ |
| `src/Dremka.Application/DependencyInjection.cs` | Application | pronalazi i registruje handlere |
| `src/Dremka.Infrastructure/Time/SystemClock.cs` | Infrastructure | pravi sat |
| `src/Dremka.Infrastructure/Health/DatabaseHealthCheck.cs` | Infrastructure | provera baze |
| `src/Dremka.Infrastructure/DependencyInjection.cs` | Infrastructure | čita konekcioni string, registruje bazu, sat i proveru |
| `src/Dremka.Api/Health/HealthEndpoints.cs` | Api | adresa `/health` |
| `src/Dremka.Api/Program.cs` | Api | sastavlja aplikaciju |
| `tests/Dremka.Tests/Unit/*` | testovi | `Result`, registracija handlera, reference projekata |
| `docker-compose.yml`, `.env.example` | koren | PostgreSQL 17 i Mailpit |
| `Directory.Build.props`, `global.json`, `.editorconfig` | koren | zajednička podešavanja, verzija SDK-a, stil koda |

## 4. Prolaz kroz kod, korak po korak

### 4.1 Aplikacija se sastavlja: `Program.cs`
```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.MapHealthEndpoints();

app.Run();
```
- `CreateBuilder` učitava konfiguraciju: `appsettings.json`, zatim user-secrets (samo u Development okruženju), pa promenljive okruženja. Kasniji izvor pobeđuje raniji.
- `AddApplication` i `AddInfrastructure` su naše metode. Svaki sloj sam zna šta treba da registruje, pa `Program.cs` ostaje kratak i kad projekat poraste.
- `Build()` je granica: pre njega se registruju servisi, posle njega se mapiraju adrese.

### 4.2 Aplikacija proverava konfiguraciju odmah
```csharp
var connectionString = configuration.GetConnectionString(ConnectionStringName);

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(/* ... vidi README.md */);
}
```
Ovo je pristup *fail fast*: bolje da aplikacija stane pri pokretanju sa jasnom porukom nego da pukne tek na prvom zahtevu. Ovde je izuzetak ispravan izbor, a ne `Result`, jer je pogrešna konfiguracija kvar, a ne poslovni ishod.

### 4.3 Registruju se baza, sat i provera
```csharp
services.AddSingleton<IClock, SystemClock>();
services.AddNpgsqlDataSource(connectionString);
services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database", timeout: TimeSpan.FromSeconds(5));
```
- `AddSingleton`: jedan primerak za celu aplikaciju. Sat nema stanje, pa je to bezbedno.
- `NpgsqlDataSource` čuva *connection pool*, tj. otvorene konekcije koje se ponovo koriste. Zato ne otvaramo novu konekciju za svaki zahtev.
- Rok od 5 sekundi sprečava da `/health` visi kad je baza zaglavljena.

### 4.4 Stiže zahtev: `DatabaseHealthCheck`
```csharp
internal sealed class DatabaseHealthCheck(NpgsqlDataSource dataSource) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        await using var command = dataSource.CreateCommand("SELECT 1");
        await command.ExecuteScalarAsync(cancellationToken);

        return HealthCheckResult.Healthy();
    }
}
```
- `(NpgsqlDataSource dataSource)` uz ime klase je *primary constructor*. DI kontejner sam prosleđuje vrednost.
- `SELECT 1` ne čita nijednu tabelu, ali dokazuje da radi ceo put: mreža, lozinka i sama baza.
- `await using` vraća konekciju u pool i kad dođe do greške.
- Nema `try/catch`. Ako upit pukne, ASP.NET Core sam hvata izuzetak, upisuje ga u log i vraća 503.
- Klasa je `internal`, pa ostali projekti ne mogu da je koriste direktno.

### 4.5 `Result<T>`: temelj za poslovna pravila
```csharp
[MemberNotNullWhen(true, nameof(Value))]
[MemberNotNullWhen(false, nameof(Error))]
public bool IsSuccess { get; }
```
Ovi atributi objašnjavaju kompajleru vezu između polja: ako je `IsSuccess` tačno, `Value` nije `null`; ako nije, `Error` nije `null`. Posle `if (result.IsSuccess)` zato ne treba pisati `result.Value!`.

Konstruktor je privatan, pa `Result` može da nastane samo kroz `Success(value)` ili `Failure(error)`. Stanje „i uspeh i greška“ ne može ni da se napravi.

### 4.6 Handleri se registruju sami
```csharp
foreach (var handlerType in handlerTypes)
{
    var contracts = handlerType.GetInterfaces()
        .Where(i => i.IsGenericType && HandlerInterfaces.Contains(i.GetGenericTypeDefinition()));

    foreach (var contract in contracts)
    {
        services.AddScoped(contract, handlerType);
    }
}
```
Kod prolazi kroz sve klase u Application projektu. Ako klasa implementira, na primer, `ICommandHandler<LogSleepCommand, Guid>`, registruje se pod tim interfejsom. `GetGenericTypeDefinition()` od konkretnog tipa pravi „šablon“ `ICommandHandler<,>`, da bismo mogli da ih uporedimo.

Ovo zamenjuje MediatR. Kad u tasku 16 napišeš `LogSleepHandler`, registracija neće tražiti nijednu novu liniju.

`AddScoped` znači jedan primerak po HTTP zahtevu. Isto će se ponašati i `DbContext` iz taska 02, a handler će ga koristiti.

## 5. Zašto ovako (odluke i alternative)

**`Result` i `Error` su u Domain-u**
- **Alternativa:** Application, kako je prvo pisalo u promptu.
- **Zašto ovo:** entiteti će vraćati `Result` (npr. `Baby.AddSleep`). Domain ne sme da zavisi od Application-a, a Application sme da koristi Domain. Ovako ih vide oba sloja.

**Sopstvena provera baze**
- **Alternativa:** gotov paket `AspNetCore.HealthChecks.NpgSql`.
- **Zašto ovo:** potrebno nam je nekoliko linija, pa ne dodajemo zavisnost koju treba ažurirati. Gotovi paketi su bolji kad se proverava mnogo različitih servisa.

**Automatska registracija handlera**
- **Alternativa:** ručno `services.AddScoped<...>()` za svaki handler, ili biblioteka Scrutor.
- **Zašto ovo:** ručni red se lako zaboravi, a greška se vidi tek pri pozivu. Cena je malo refleksije pri pokretanju.

**Zajednički `Directory.Build.props`**
- **Alternativa:** ista podešavanja u svakom `.csproj`.
- **Zašto ovo:** jedno mesto za `net10.0`, `Nullable` i `TreatWarningsAsErrors`. Upozorenja su greške od prvog dana, jer ih je kasnije teško počistiti.

**PostgreSQL na portu 5434**
- **Alternativa:** standardni 5432.
- **Zašto ovo:** 5432 i 5433 su na ovom računaru već zauzeti. Unutar kontejnera port je i dalje 5432, a menja se samo „vrata“ na računaru.

## 6. Novi pojmovi
- **Health check** – adresa na kojoj se proverava da li aplikacija radi; koriste je i serveri pri objavljivanju. [Microsoft: Health checks](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks)
- **User-secrets** – lokalne tajne sačuvane u profilu korisnika, van repozitorijuma. Nisu šifrovane i služe samo za razvoj. [Microsoft: Safe storage of app secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets)
- **Životni vek servisa** – `Singleton` (jedan za aplikaciju), `Scoped` (jedan po zahtevu), `Transient` (nov svaki put). [Microsoft: Service lifetimes](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection)
- **Directory.Build.props** – fajl koji MSBuild automatski uključuje u sve projekte ispod njega. [Microsoft: Customize your build](https://learn.microsoft.com/visualstudio/msbuild/customize-by-directory)
- **Nullable reference types** – kompajler upozorava gde vrednost može da bude `null`. [Microsoft: Nullable reference types](https://learn.microsoft.com/dotnet/csharp/nullable-references)
- **Refleksija** – kod koji u toku rada ispituje tipove, kao naša pretraga handlera. [Microsoft: Reflection](https://learn.microsoft.com/dotnet/csharp/advanced-topics/reflection-and-attributes/)
- **Docker volume** – prostor gde podaci baze ostaju i kad se kontejner obriše.
- **Mailpit** – lažni mejl server: hvata poruke i prikazuje ih u pregledaču, a ništa ne šalje stvarnim ljudima.

## 7. Bezbednost i zamke
- **Tajne nisu u repozitorijumu.** `.env` je u `.gitignore`, konekcioni string je u user-secrets, a commituje se samo `.env.example` bez prave lozinke.
- **Portovi su vezani za `127.0.0.1`.** Bez toga bi baza bila vidljiva i drugim uređajima na istoj mreži.
- **`/health` ne otkriva detalje.** Odgovor je samo `Healthy` ili `Unhealthy`, a tekst izuzetka ide u log.
- **Zamka sa lozinkom:** PostgreSQL čita `POSTGRES_PASSWORD` samo kad prvi put pravi bazu. Kasnija izmena u `.env` ne menja lozinku postojeće baze.
- **Zamka sa vremenom:** `DateTimeOffset.UtcNow` sme da se pojavi samo u `SystemClock`. Svuda drugde ide `IClock`.
- **Zamka sa verzijama:** `dotnet add package` uzima najnoviju verziju, pa je povukao Microsoft pakete 11. Vraćeni su na 10.0.16, da prate .NET 10.

## 8. Testovi
Ukupno 10 testova, svi bez baze:
- `ResultTests` – uspeh ima vrednost, neuspeh ima grešku, a uspeh bez vrednosti nije dozvoljen.
- `HandlerRegistrationTests` – handler komande i handler upita se pronalaze i mogu da se pozovu.
- `ArchitectureTests` – svaki projekat ima samo dozvoljene reference, a Domain nema nijedan paket.

`/health` je za sada proveren ručno. Automatski integracioni test dolazi u tasku 05, zajedno sa Testcontainers.

```powershell
dotnet test
```

**Jedan test detaljno:**
```csharp
[Fact]
public async Task Handler_komande_se_pronalazi_i_poziva_preko_interfejsa()
{
    // Arrange: DI kontejner sa handlerima iz test projekta
    using var provider = BuildProvider();
    using var scope = provider.CreateScope();
    var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<TestCommand, int>>();

    // Act
    var result = await handler.Handle(new TestCommand(21), CancellationToken.None);

    // Assert
    Assert.Equal(42, result.Value);
}
```
- **Arrange:** `CreateScope()` glumi jedan HTTP zahtev, jer su handleri `Scoped`. Test traži interfejs, a ne klasu, isto kao što će raditi endpoint.
- **Act:** poziva handler.
- **Assert:** rezultat 42 dokazuje da je pronađen baš naš `TestCommandHandler`, koji broj množi sa 2.

(Komentari Arrange/Act/Assert su dodati ovde radi objašnjenja.)

## 9. Probaj sama
Pokreni aplikaciju prema `README.md`, pa u drugom terminalu:

```powershell
curl.exe -i http://localhost:5217/health     # 200, Healthy
docker compose stop postgres
curl.exe -i http://localhost:5217/health     # 503, Unhealthy
docker compose start postgres
curl.exe -i http://localhost:5217/health     # ponovo 200 kad se baza podigne
```
- U terminalu gde radi API vidi se izuzetak koji odgovor nije otkrio.
- Na http://localhost:8025 je Mailpit, za sada prazan.
- Swagger još ne postoji; dolazi u tasku 03.

**Mala vežba:** proveri da `ArchitectureTests` stvarno čuva arhitekturu. Dodaj u Domain referencu koju ne sme da ima, pokreni testove i vrati izmenu.

<details><summary>Rešenje</summary>

U `src/Dremka.Domain/Dremka.Domain.csproj` dodaj:
```xml
<ItemGroup>
  <PackageReference Include="Npgsql" Version="10.0.4" />
</ItemGroup>
```
`dotnet test` prijavljuje pad testa `Domain_nema_nijedan_NuGet_paket`. Obriši dodati deo i testovi ponovo prolaze.

Zašto paket, a ne referenca na Application? Ta referenca bi napravila krug (Application već zavisi od Domain-a), pa bi pukao već build i test ne bi ni stigao da se pokrene.

</details>

## 10. Pitanja za proveru i intervju
1. Zašto `/health` šalje `SELECT 1` umesto da samo vrati 200?
2. Koja je razlika između `Singleton` i `Scoped`, i zašto su handleri `Scoped`?
3. Zašto je `Result` u Domain-u?
4. Zašto aplikacija baca izuzetak kad nema konekcionog stringa, a preklapanje sna će vratiti `Result`?
5. Gde stoje tajne lokalno, a gde na serveru?

<details><summary>Odgovori</summary>

1. API bez baze ne može da radi svoj posao. `SELECT 1` proverava ceo put do baze, a ne samo da je proces pokrenut.
2. `Singleton` je jedan za celu aplikaciju, `Scoped` jedan po zahtevu. Handleri će koristiti `DbContext`, koji je `Scoped` i ne sme da se deli između zahteva.
3. Koriste ga entiteti, a Domain ne sme da zavisi od spoljnih slojeva.
4. Pogrešna konfiguracija je kvar i aplikacija ne može da nastavi. Preklapanje je očekivan ishod na koji korisnica treba da dobije jasan odgovor.
5. Lokalno u user-secrets i `.env`, a na serveru u promenljivim okruženja. Nikad u `appsettings.json`.

</details>

## 11. Problemi tokom rada
- **Prompt i arhitektura se nisu slagali** oko mesta za `Result`. Rešeno pre pisanja koda, premeštanjem u Domain.
- **Portovi 5432 i 5433 su bili zauzeti.** Dremka koristi 5434, a postojeće baze nisu dirane.
- **NuGet je povukao pakete verzije 11** u .NET 10 projekat. Verzije su ručno postavljene na 10.0.16.

## 12. Moje beleške *(popunjavam ja)*
-
