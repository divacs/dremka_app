# Lekcija 00 – Arhitektura i paterni

**Datum:** 2026-12-21 · **Pre ovoga pročitaj:** ništa, ovo je prva lekcija
**Odluka:** `docs/odluke/001-arhitektura.md`

> Ovu lekciju pročitaj pre taska 01. Sve ostale lekcije se pozivaju na pojmove odavde.

---

## 1. Ukratko
Dremka je **modularni monolit** građen po **Clean Architecture**: jedna aplikacija (jedan API, jedna baza), podeljena na slojeve i na funkcije (san, hrana, dnevnik, plaćanja…). Svaka funkcija ima svoj folder, a slojevi imaju jasna pravila ko koga sme da zove.

## 2. Velika slika

```
          ┌──────────────────────────────┐
          │  Api  (endpointi, Swagger,   │
          │        autorizacija)         │
          └──────────────┬───────────────┘
                         │ zove
          ┌──────────────▼───────────────┐      ┌──────────────────────────┐
          │  Application                 │◄─────│  Infrastructure          │
          │  (komande, upiti, validacija,│ implementira│ (EF Core, mejl, push,│
          │   interfejsi)                │ interfejse  │  plaćanja, Hangfire) │
          └──────────────┬───────────────┘      └──────────────────────────┘
                         │ koristi
          ┌──────────────▼───────────────┐
          │  Domain  (entiteti, pravila) │
          └──────────────────────────────┘
```

**Glavno pravilo:** zavisnosti idu samo ka unutra. Domain ne zna ni za koga. Application zna samo za Domain. Infrastructure i Api znaju za Application.

**Zašto je to važno:** poslovna pravila (npr. „san se ne sme preklapati“, BE-03) mogu da se testiraju bez baze, bez HTTP-a i bez mejla, u milisekundama.

### Tok jednog zahteva (primer: „zabeleži san“)
```
POST /sleep
  → Api: endpoint prima JSON, proverava da je korisnica prijavljena
  → Application: LogSleepCommand + validator (FluentValidation)
  → LogSleepHandler: učita bebu, pozove pravilo iz Domain-a
  → Domain: Baby.AddSleep(...) proveri preklapanje → Result
  → Handler: sačuva preko IAppDbContext
  → Api: Result uspeh → 201 Created, greška → 400/409 ProblemDetails
```

## 3. Mapa projekata
| Projekat | Sloj | Šta sme da sadrži | Šta NE sme |
|---|---|---|---|
| `Dremka.Domain` | Domain | entitete, value objekte, poslovna pravila, šifre grešaka | EF Core, HTTP, `DateTime.Now` |
| `Dremka.Application` | Application | komande, upite, handlere, validatore, DTO-ove, interfejse (`IAppDbContext`, `IEmailSender`, `IClock`) | Npgsql, MailKit, kontrolere |
| `Dremka.Infrastructure` | Infrastructure | `AppDbContext`, migracije, MailKit, Firebase, RevenueCat, Paddle, Hangfire poslove | endpointe |
| `Dremka.Api` | Api | Minimal API endpointe, autentifikaciju, Swagger, `Program.cs` | poslovnu logiku |
| `Dremka.Tests` | — | unit i integracione testove | — |

## 4. Paterni, jedan po jedan

### 4.1 Folderi po funkciji (feature folders)
Umesto `Services/`, `Dtos/`, `Validators/` razbacanih po projektu, sve o jednoj radnji je na jednom mestu:

```
Dremka.Application/
  Sleep/
    LogSleep/
      LogSleepCommand.cs
      LogSleepHandler.cs
      LogSleepValidator.cs
    GetToday/
      GetTodayQuery.cs
      GetTodayHandler.cs
      TodayDto.cs
```
**Zašto:** kad menjaš „beleženje sna“, otvaraš jedan folder, ne pet.

### 4.2 Lagani CQRS – komande i upiti
- **Komanda** menja stanje i vraća malo podataka (npr. Id): `LogSleepCommand`.
- **Upit** samo čita i nikad ne menja: `GetTodayQuery`. Upiti smeju da koriste `AsNoTracking()` i projekcije direktno u DTO, što je brže.

Ne koristimo MediatR (od 2025. ima komercijalnu licencu). Imamo dva mala sopstvena interfejsa:

```csharp
public interface ICommandHandler<TCommand, TResult>
{
    Task<Result<TResult>> Handle(TCommand command, CancellationToken ct);
}

public interface IQueryHandler<TQuery, TResult>
{
    Task<Result<TResult>> Handle(TQuery query, CancellationToken ct);
}
```
Handleri se registruju u DI kontejner, a endpoint ih dobija kao parametar. **Zašto:** nema „magije“, uvek vidiš tačno ko koga zove.

### 4.3 Bez generičkog Repository-ja
EF Core `DbContext` je već repository (`DbSet<T>`) i unit of work (`SaveChangesAsync`). Generički `IRepository<T>` bi samo sakrio mogućnosti EF-a (Include, projekcije). Application koristi interfejs:

```csharp
public interface IAppDbContext
{
    DbSet<Baby> Babies { get; }
    DbSet<SleepEntry> SleepEntries { get; }
    Task<int> SaveChangesAsync(CancellationToken ct);
}
```
**Zašto interfejs:** Application ne zavisi od Infrastructure, a u integracionim testovima koristimo pravu bazu (Testcontainers).

### 4.4 Result pattern
„San se preklapa“ nije kvar, to je očekivan odgovor. Zato ga ne bacamo kao izuzetak:

```csharp
public sealed record Error(string Code, string Message);   // npr. "BE03.Overlap"

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public Error? Error { get; }
    // Result<T>.Success(value), Result<T>.Failure(error)
}
```
Api pretvara grešku u ProblemDetails sa odgovarajućim statusom (400, 404, 409). Izuzeci ostaju za prave kvarove (baza nedostupna), i njih hvata globalni handler iz taska 03.
**Zašto:** kod je čitljiviji, a izuzeci su skupi i sakrivaju tok programa.

### 4.5 Bogat domen za važna pravila
Pravilo živi u entitetu, ne u servisu:

```csharp
public Result<SleepEntry> AddSleep(DateTimeOffset start, DateTimeOffset? end)
{
    if (_sleeps.Any(s => s.Overlaps(start, end)))
        return Result<SleepEntry>.Failure(DomainErrors.Sleep.Overlap); // BE-03
    ...
}
```
**Zašto:** nijedan deo koda ne može „zaobići“ pravilo, i testira se bez baze.
**Granica:** jednostavni CRUD (npr. podešavanja) ne treba da glumi bogat domen.

### 4.6 Minimal API endpointi grupisani po funkciji

**Šta je šta**
- **Kontroler** je klasa koja nasleđuje `ControllerBase`. Njene metode (akcije) obrađuju zahteve, a adrese se zadaju atributima.
- **Minimal API** povezuje adresu direktno sa funkcijom, npr. `MapPost("/sleep", LogSleep)`. Klasa kontrolera nije potrebna.

**Isti endpoint na dva načina**

`POST /sleep` dolazi u tasku 16, pa je ovo plan, a ne postojeći kod. Oba primera pozivaju isti handler.

Minimal API, kako radimo u Dremki:
```csharp
public static class SleepEndpoints
{
    public static IEndpointRouteBuilder MapSleepEndpoints(this IEndpointRouteBuilder app)
    {
        var sleep = app.MapGroup("/sleep").RequireAuthorization().WithTags("Sleep");
        sleep.MapPost("/", LogSleep);
        return app;
    }

    private static async Task<IResult> LogSleep(
        LogSleepCommand command,
        ICommandHandler<LogSleepCommand, Guid> handler,
        CancellationToken ct)
    {
        var result = await handler.Handle(command, ct);

        return result.IsSuccess
            ? Results.Created($"/sleep/{result.Value}", result.Value)
            : Results.Problem(title: result.Error.Code, detail: result.Error.Message, statusCode: 409);
    }
}
```

Kontroler:
```csharp
[ApiController]
[Route("sleep")]
[Authorize]
[Tags("Sleep")]
public sealed class SleepController(ICommandHandler<LogSleepCommand, Guid> handler) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> LogSleep(LogSleepCommand command, CancellationToken ct)
    {
        var result = await handler.Handle(command, ct);

        return result.IsSuccess
            ? Created($"/sleep/{result.Value}", result.Value)
            : Problem(title: result.Error.Code, detail: result.Error.Message, statusCode: 409);
    }
}
```
Radi jednostavnosti, ovde svaka greška vraća 409. U pravom kodu status će zavisiti od vrste greške.

**Šta već postoji:** `src/Dremka.Api/Health/HealthEndpoints.cs` iz taska 01 prati isti patern:
```csharp
public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
{
    app.MapHealthChecks("/health");
    return app;
}
```
Razlika: nema `MapGroup`, jer je to samo jedna adresa, i nema handlera, jer provera baze nije poslovna radnja.

**Šta je isto u oba pristupa**

| Tema | Minimal API | Kontroler |
|---|---|---|
| Autorizacija | `RequireAuthorization()` | `[Authorize]` |
| Validacija | FluentValidation (task 03) | FluentValidation; `[ApiController]` uz to sam vraća 400 za neispravan model |
| DI | parametar funkcije | konstruktor ili parametar akcije |
| OpenAPI/Swagger | podržano | podržano |
| Middleware | isti | isti |

**Zašto Minimal API**
- Manje koda oko same radnje.
- Prirodno se slaže sa feature folderima: jedna funkcija, jedan `<Funkcija>Endpoints.cs`.
- Endpoint ostaje tanak: primi zahtev, pozove handler, vrati odgovor. Tako se lakše primeti kad logika „procuri“ u API. Ni Minimal API to ne sprečava sam, pa pravilo i dalje moramo da poštujemo.
- Microsoft ga preporučuje za nove projekte.

**Kada bi kontroleri bili bolji**
- Tim ili postojeći projekat ih već koristi.
- Potrebni su MVC filteri, napredno vezivanje modela (`IModelBinder`), OData ili JsonPatch.

**Šta reći na intervjuu:** „Izabrala sam Minimal API jer su moji endpointi tanki, a logika je u handlerima. Znam i kontrolere: autorizacija, DI i middleware rade isto, pa bi prelazak promenio samo spoljni sloj.“

Detaljno poređenje: [Microsoft: Choose between controller-based APIs and minimal APIs](https://learn.microsoft.com/aspnet/core/fundamentals/apis)

### 4.7 Posebni paterni tamo gde trebaju
| Patern | Gde | Zašto |
|---|---|---|
| **Strategy** | plaćanja: `IBillingProvider` za App Store, Google Play i Paddle (preko RevenueCat-a) | dodavanje nove platforme ne menja ostatak koda |
| **Inbox** | webhookovi | događaj se prvo upiše u tabelu, pa ga Hangfire obradi **tačno jednom** (idempotentnost) |
| **Options** | podešavanja iz konfiguracije (`IOptions<SmtpOptions>`) | tipizirana i validirana konfiguracija |
| **Pozadinski poslovi** | Hangfire: mejlovi, notifikacije, brisanje naloga | zahtev ostaje brz, a posao se ponavlja ako pukne |
| **`IClock`** | svuda gde treba „sada“ | testovi mogu da „pomere vreme“ (npr. proba ističe za 2 dana) |

## 5. Zašto ovako (odluke i alternative)
- **Modularni monolit umesto mikroservisa.** Jedna osoba, jedna baza, jedan deploy. Mikroservisi donose mrežu, više baza i teže debagovanje, a koristi bi se videle tek sa više timova. Funkcije su ipak odvojene folderima, pa se kasnije mogu izdvojiti.
- **Clean Architecture umesto „sve u Api projektu“.** Više projekata na početku, ali poslovna pravila se testiraju bez baze i jasno je gde šta ide.
- **Bez MediatR-a.** Licenca, i bolje razumevanje toka koda. Cena: sami pišemo registraciju handlera (nekoliko linija).
- **Bez generičkog repository-ja.** EF Core to već jeste; dodatni sloj bi samo smetao.
- **Minimal API umesto kontrolera.** Kontroleri su i dalje česti u firmama; razliku znaš da objasniš, a prelazak je lak.

## 6. Novi pojmovi
- **Clean Architecture** – slojevi gde unutrašnji ne znaju za spoljne; poslovna logika je u centru. [Microsoft: Common web application architectures](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
- **Modularni monolit** – jedna aplikacija podeljena na jasno odvojene module (funkcije).
- **CQRS** – razdvajanje komandi (pišu) i upita (čitaju).
- **Result pattern** – metoda vraća uspeh ili očekivanu grešku umesto da baca izuzetak.
- **Dependency Injection (DI)** – objekti dobijaju zavisnosti spolja (preko konstruktora ili parametra), ne prave ih sami. [Microsoft: Dependency injection](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection)
- **Minimal API** – endpointi definisani funkcijama umesto kontrolerima. [Microsoft: Minimal APIs](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis)
- **Idempotentnost** – ista poruka obrađena dvaput daje isti rezultat kao jednom.

## 7. Bezbednost i zamke
- Ne stavljati poslovnu logiku u endpoint („samo ovaj put“): to je najčešći način da se arhitektura raspadne.
- Ne vraćati entitete direktno iz API-ja, uvek DTO (da se ne iscure polja i da promena baze ne lomi klijente).
- Svaki upit mora da filtrira po korisnici/porodici; to se proverava u handleru, ne samo u endpointu.

## 8. Testovi
- **Unit testovi** za Domain i handlere sa lažnim `IClock`.
- **Integracioni testovi** kroz pravi HTTP i pravu PostgreSQL bazu (Testcontainers).
- Nazivi sadrže šifru pravila: `BE03_Preklapanje_sna_se_odbija`.

## 9. Probaj sama
Posle taska 01, otvori rešenje i proveri reference projekata: `Dremka.Domain` ne sme imati nijednu referencu. Ako vidiš referencu na Infrastructure iz Application-a, nešto nije u redu.

## 10. Pitanja za proveru i intervju
1. Zašto modularni monolit, a ne mikroservisi?
2. Kako Clean Architecture olakšava testiranje?
3. Zašto nisi koristila generički repository?
4. Kada baciti izuzetak, a kada vratiti Result?
5. Zašto nema MediatR-a i šta si napravila umesto njega?
6. Šta je Minimal API i po čemu se razlikuje od kontrolera?

<details><summary>Odgovori</summary>

1. Jedan tim, jedna baza, jednostavan deploy i debagovanje. Moduli su ipak odvojeni, pa se mogu izdvojiti ako zatreba.
2. Pravila su u Domain-u bez zavisnosti, pa se testiraju bez baze i mreže; spoljni servisi su iza interfejsa.
3. DbContext je već repository i unit of work; generički sloj bi sakrio Include i projekcije.
4. Izuzetak za neočekivane kvarove; Result za očekivane poslovne ishode (preklapanje, nema prava pristupa paketu).
5. Licenca i jasnoća: dva mala interfejsa `ICommandHandler` i `IQueryHandler`, registrovana u DI.
6. Minimal API povezuje adresu direktno sa funkcijom, a kontroler grupiše akcije u klasu koja nasleđuje `ControllerBase`. Autorizacija, DI, OpenAPI i middleware rade u oba. Minimal API traži manje koda i odgovara tankim endpointima; kontroleri su bolji kad ih tim već koristi ili kad trebaju MVC filteri i napredno vezivanje modela.

</details>

## 11. Problemi tokom rada
*(dopuniti ako se arhitektura promeni)*

## 12. Moje beleške *(popunjavam ja)*
-
