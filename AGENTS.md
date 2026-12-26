# AGENTS.md – pravila za AI agenta (Claude u VS Code)

## Projekat
Dremka – aplikacija za san, podoje i ishranu bebe (SR/EN).
Backend: .NET 10, ASP.NET Core Web API, EF Core, PostgreSQL (Npgsql), ASP.NET Identity, MailKit, Hangfire.
Specifikacija: `docs/spec.pdf`. Pravila imaju šifre (npr. BE-03, PL-12) i na njih se pozivaj u kodu i testovima.

## Struktura
- `src/Dremka.Domain` – entiteti i čista poslovna logika (bez EF-a i HTTP-a)
- `src/Dremka.Application` – slučajevi korišćenja, validacija, interfejsi
- `src/Dremka.Infrastructure` – EF Core, mejl, push, spoljni servisi
- `src/Dremka.Api` – endpointi, autorizacija, konfiguracija
- `tests/Dremka.Tests` – unit i integracioni testovi (Testcontainers)

## Arhitektura i paterni
Detaljno objašnjenje: `docs/ucenje/00-arhitektura.md`, odluka: `docs/odluke/001-arhitektura.md`. Obavezno:
- Zavisnosti samo ka unutra: Api → Application → Domain; Infrastructure implementira interfejse iz Application-a. Domain nema nijednu referencu.
- Feature folderi: `Application/<Funkcija>/<Radnja>/` sa komandom ili upitom, handlerom i validatorom.
- Komande i upiti preko sopstvenih `ICommandHandler<,>` i `IQueryHandler<,>`. **Ne koristi MediatR.**
- **Bez generičkog repository-ja**; pristup bazi preko `IAppDbContext`. Upiti koriste `AsNoTracking()` i projekciju u DTO.
- Poslovne greške vraćaj kao `Result` sa šifrom (npr. `BE03.Overlap`), ne kao izuzetak. Api ih pretvara u ProblemDetails.
- Važna pravila žive u entitetima (bogat domen), ne u endpointima.
- Minimal API endpointi grupisani po funkciji (`MapGroup`), jedan `<Funkcija>Endpoints.cs` po funkciji. Iz API-ja nikad ne vraćaj entitet, uvek DTO.
- Vreme samo preko `IClock`, nikad `DateTime.Now` / `DateTimeOffset.UtcNow` direktno.
- Strategy za plaćanja (`IBillingProvider`), Inbox za webhookove, Options pattern za konfiguraciju.
- Ako task traži odstupanje od ovoga, prvo me pitaj.

## Pravila pisanja koda
- Nazivi u kodu na engleskom, komentari i beleške na srpskom.
- Sva vremena u UTC-u (`DateTimeOffset`), prikaz u zoni korisnika.
- Async svuda, `CancellationToken` u svakom async metodu.
- Svaki broj iz poslovnih pravila čita se iz `AppSetting` ili `AgeNorm`, ne piše se u kod (OP-01).
- Tajne (ključevi, lozinke) nikad u kodu ni u `appsettings.json`, samo u user-secrets ili promenljivim okruženja.
- Svako poslovno pravilo ima bar jedan test čiji naziv sadrži šifru pravila, npr. `BE03_Preklapanje_sna_se_odbija`.
- Ne menjaj ništa van taska koji je zadat.

## Git
- Commit poruke i opis PR-a pišu se **na engleskom**, po Conventional Commits: `feat:`, `fix:`, `test:`, `docs:`, `refactor:`, `chore:`.
- Naslov do 72 karaktera, u imperativu, bez tačke na kraju. Primer: `feat(auth): add refresh token rotation`.
- Ako commit pokriva pravila iz specifikacije, navedi šifre u telu poruke: `Rules: UN-01, PR-03`.
- Grana po tasku: `task-01-solution-structure`. Manji, logični commitovi umesto jednog velikog.
- Ne radi `git push` ni merge bez moje potvrde.

## Obavezno na kraju svakog taska
1. Svi testovi prolaze (`dotnet test`).
2. Dodaj kratak unos na VRH fajla `docs/DEVLOG.md` po šablonu iz tog fajla, sa linkom na lekciju iz tačke 3.
3. **Lekcija za mene:** napravi `docs/ucenje/XX-naziv-taska.md` (XX = broj taska) tačno po šablonu `docs/ucenje/000-sablon.md`, popuni sve delove osim „Moje beleške“ i dodaj red u tabelu u `docs/ucenje/README.md`. Ovo je najvažniji deo taska posle koda: piši detaljno i jednostavno, kao mentor, objasni stvaran kod iz ovog taska (sa isečcima), zašto je urađeno baš tako i koje su bile alternative. Ne prepisuj opšte tekstove sa interneta; sve mora da se odnosi na naš kod. Task nije gotov dok lekcija ne postoji.
4. Posle svake nove ili izmenjene lekcije pokreni `powershell -ExecutionPolicy Bypass -File tools/lessons-pdf.ps1`, da se docs/ucenje/Dremka-lekcije.pdf i docs/Dremka-intervju.pdf ažuriraju i otvore. Isto važi i posle izmene `docs/INTERVJU.md`. Lekcije, `docs/INTERVJU.md` i oba PDF-a su samo lokalni: ne dodaj ih u Git. Ako skripta padne, popravi je pre završetka taska.
5. Ako je doneta važna tehnička odluka (izbor biblioteke, način rešavanja problema), dodaj kratak zapis u `docs/odluke/` po šablonu `docs/odluke/000-sablon.md`.
6. U opisu PR-a (na engleskom) napiši: šta je urađeno, koje šifre pravila su pokrivene i kako se ručno proverava.
