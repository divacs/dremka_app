# AGENTS.md – pravila za AI agenta (Claude u VS Code)

## Projekat
Dremka – aplikacija za san, podoje i ishranu bebe (SR/EN).
Backend: .NET 10, ASP.NET Core Web API, EF Core, PostgreSQL (Npgsql), ASP.NET Identity, MailKit, Hangfire.
Specifikacija: `docs/spec.pdf`. Pravila imaju šifre (npr. BE-03, PL-12) i na njih se pozivaj u kodu i testovima.

## Faze projekta
Redosled je u `docs/TASKS.md`, obrazloženje u `docs/odluke/003-faze-projekta.md`. Brojevi taskova ne idu redom.
- **A – Backend** (bez push-a i plaćanja): 01–26, 28a, 28b, 29–39b, 40, 49, 50, 52, 54a, 55, 56
- **B – Web frontend** (Angular PWA + admin): F01–F11, F09b, F14
- **C – Deploy 1:** 57a
- **D – Mobilno, push i plaćanje:** F13, D-LN, 27, 28c, 54b, 41–48, 51, 53, F12
- **E – Deploy 2 i objava:** 57b, P01–P16

**Pravilo:** ne radi task iz kasnije faze dok prethodna nije završena, osim ako ti ja kažem. Ako task traži nešto iz kasnije faze, stani i pitaj me.

## Struktura
- `src/Dremka.Domain` – entiteti i čista poslovna logika (bez EF-a i HTTP-a)
- `src/Dremka.Application` – slučajevi korišćenja, validacija, interfejsi
- `src/Dremka.Infrastructure` – EF Core, mejl, push, spoljni servisi
- `src/Dremka.Api` – endpointi, autorizacija, konfiguracija
- `tests/Dremka.Tests` – unit i integracioni testovi (Testcontainers)

## Arhitektura i paterni
Detaljno objašnjenje: `docs/ucenje/00-arhitektura.md`, odluka: `docs/odluke/002-opcija-a-servisi-i-repository.md`. Obavezno:
- Zavisnosti samo ka unutra: Api → Application → Domain; Infrastructure implementira interfejse iz Application-a. Domain nema nijednu referencu.
- Kod je složen po funkcijama, sa istim imenom foldera u svakom sloju:
  - `Domain/<Funkcija>/` – entiteti i važna poslovna pravila u njima (bogat domen).
  - `Application/<Funkcija>/` – `I<Funkcija>Service` i `<Funkcija>Service`, `<Funkcija>Dtos.cs` (request i response kao `record`), `I<Funkcija>Repository`, validatori (FluentValidation).
  - `Infrastructure/<Funkcija>/` – `<Funkcija>Repository` nad EF Core-om.
  - `Api/Endpoints/<Funkcija>Endpoints.cs` – Minimal API, `MapGroup` po funkciji.
- Zajedničko: `Domain/Common/` sadrži `Result` i `Error` (vraćaju ih i entiteti), a `Application/Common/` `IClock` i `IUnitOfWork`.
- Jedan servis po funkciji; metode vraćaju `Result<T>`, ili `Result` kad nema vrednosti. Ako servis pređe oko 300 redova, predloži mi podelu (npr. `SleepService` i `SleepStatsService`).
- Repository je **specifičan**, sa konkretnim metodama (npr. `GetForDay`, `HasOverlap`), **nikad generički `IRepository<T>`**. Upiti za čitanje koriste `AsNoTracking()` i projekciju u DTO.
- Izmene čuva servis preko `IUnitOfWork.SaveChangesAsync`, ne repository. `AppDbContext` implementira `IUnitOfWork`.
- **Bez MediatR-a i bez handlera** (`ICommandHandler`, `IQueryHandler`).
- DI registracija po funkciji: `Add<Funkcija>Feature()` u Application-u za servis i validatore, a repository se registruje u Infrastructure-u.
- Poslovne greške vraćaj kao `Result` sa šifrom (npr. `BE03.Overlap`), ne kao izuzetak.
- Endpoint samo pozove servis i pretvori `Result` u odgovor (ProblemDetails za greške). Iz API-ja nikad ne vraćaj entitet, uvek DTO.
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
3. **Lekcija za mene:** napravi `docs/ucenje/XX-naziv-taska.md` (XX = broj taska) tačno po šablonu `docs/ucenje/000-sablon.md`, popuni sve delove osim „Moje beleške“ i dodaj red u tabelu u `docs/ucenje/README.md`. Ovo je najvažniji deo taska posle koda: piši detaljno i jednostavno, kao mentor, objasni stvaran kod iz ovog taska (sa isečcima), zašto je urađeno baš tako i koje su bile alternative. Ne prepisuj opšte tekstove sa interneta; sve mora da se odnosi na naš kod. Task nije gotov dok lekcija ne postoji. Lekcija mora imati deo ‚Svaka klasa i metoda' za sve nove i izmenjene klase, interfejse, record-e i enum-e, i javne metode. Posle toga dopuni docs/ucenje/KATALOG-KODA.md. Task nije gotov dok oba nisu ažurirana.
4. Posle svake nove ili izmenjene lekcije pokreni `powershell -ExecutionPolicy Bypass -File tools/lessons-pdf.ps1`, da se docs/ucenje/Dremka-lekcije.pdf i docs/Dremka-intervju.pdf ažuriraju i otvore. Isto važi i posle izmene `docs/INTERVJU.md`. Lekcije, `docs/INTERVJU.md` i oba PDF-a su samo lokalni: ne dodaj ih u Git. Ako skripta padne, popravi je pre završetka taska.
5. Ako je doneta važna tehnička odluka (izbor biblioteke, način rešavanja problema), dodaj kratak zapis u `docs/odluke/` po šablonu `docs/odluke/000-sablon.md`.
6. U opisu PR-a (na engleskom) napiši: šta je urađeno, koje šifre pravila su pokrivene i kako se ručno proverava.
