# Dnevnik razvoja – Dremka

Najnoviji unos je uvek na vrhu. Claude dodaje unos posle svakog taska, a ja posle toga dopišem deo „Moje beleške“.

---

### Korak 01e – Plan rada u fazama A–E
**Datum:** 2026-12-28
**Pravila iz specifikacije:** nema (plan rada)

**Šta je urađeno**
- `TASKS.md` i `PROMPTOVI.md` su preuređeni u pet faza; brojevi taskova su ostali isti.
- Podeljeni su taskovi 28 (28a, 28c), 54 (54a, 54b) i 57 (57a, 57b), a nov je D-LN za lokalne podsetnike.
- Task 40 dobija `Beta.AllUsersPlus`: dok plaćanje ne proradi, svi imaju Plus.
- `AGENTS.md` ima odeljak „Faze projekta“ i pravilo da se faze ne preskaču.

**Kako radi (jednostavno objašnjeno)**
Prvo nastaje web verzija i ide na server, a zatim se dodaju mobilna aplikacija, push i plaćanje. Task se bira po redosledu u `TASKS.md`, a ne po broju.

**Važni fajlovi**
- `docs/TASKS.md` – faze i redosled
- `docs/PROMPTOVI.md` – promptovi istim redom
- `docs/odluke/003-faze-projekta.md` – obrazloženje

**Tehničke odluke i zašto**
- Notifikacije idu preko `INotificationSender`, da se push kasnije doda kao nov kanal, bez izmene poslova.
- N-12 je samo u tasku 45, jer proba postoji tek uz plaćanje. Budilnik N-04 nije bio ni u jednom tasku, pa je dodat u D-LN.

**Kako se proverava**
- Testovi: kod nije menjan
- Ručno: uporedi redosled u `TASKS.md` i `PROMPTOVI.md`

**Detaljna lekcija:** nema nove, jer nema novog koda; obrazloženje je u [odluci 003](odluke/003-faze-projekta.md)

**Moje beleške** *(popunjavam ja)*
-

---

### Korak 01d – Objašnjenja klasa i katalog koda
**Datum:** 2026-12-28
**Pravila iz specifikacije:** nema (dokumentacija)

**Šta je urađeno**
- Lekcija 01 ima deo 3a „Svaka klasa i metoda“ za sav postojeći kod, a isti deo je dodat i u šablon.
- Novi `KATALOG-KODA.md` daje kratak pregled svih klasa po slojevima i tabelu „Ko koga zove“.
- `AGENTS.md` traži oba dokumenta na kraju svakog taska.
- Dodato je 16 XML komentara u `src/`; logika nije menjana.
- PDF skripta uključuje katalog između lekcija i intervjua.

**Kako radi (jednostavno objašnjeno)**
Katalog služi za brzu pretragu po imenu klase, a lekcija za detalje: ko klasu koristi, kako se registruje i kada vraća grešku.

**Važni fajlovi**
- `docs/ucenje/KATALOG-KODA.md` – pregled svih klasa (samo lokalno)
- `docs/ucenje/01-struktura-resenja.md` – detaljni opisi (samo lokalno)
- `tools/lessons-pdf.ps1` – redosled dokumenata u PDF-u

**Tehničke odluke i zašto**
- Novi deo ima broj 3a, da se brojevi ostalih delova i postojeća upućivanja ne promene.
- Skripta izričito dodaje katalog i prijavljuje grešku ako ga nema, umesto da se oslanja na abecedni red.

**Kako se proverava**
- Testovi: `dotnet test` (12 testova)
- Ručno: `powershell -ExecutionPolicy Bypass -File tools/lessons-pdf.ps1`; katalog je u PDF-u posle lekcije 01, a pre intervjua

**Detaljna lekcija:** [01-struktura-resenja.md](ucenje/01-struktura-resenja.md) (deo 3a), [KATALOG-KODA.md](ucenje/KATALOG-KODA.md)

**Moje beleške** *(popunjavam ja)*
-

---

### Korak 01c – Sitne popravke posle pregleda
**Datum:** 2026-12-27
**Pravila iz specifikacije:** nema (tehnička osnova)

**Šta je urađeno**
- Dodat je `Result` bez vrednosti, za radnje koje nemaju šta da vrate, sa tri testa.
- Mailpit u `docker-compose.yml` je fiksiran na `v1.35.1` umesto `latest`.
- Lekcija 01, deo 4.6, sada opisuje registraciju po funkciji i `IUnitOfWork`; `Result` je objašnjen u lekcijama 00 (4.4) i 01 (4.7).
- `AGENTS.md` dozvoljava da metoda servisa vrati i `Result`.

**Kako radi (jednostavno objašnjeno)**
Radnja koja vraća podatak koristi `Result<T>`, a radnja kao što je brisanje koristi `Result`: uspeh ili greška sa šifrom.

**Važni fajlovi**
- `src/Dremka.Domain/Common/Result.cs` – obe klase
- `tests/Dremka.Tests/Unit/ResultTests.cs` – testovi za obe
- `docker-compose.yml` – verzija Mailpit-a

**Tehničke odluke i zašto**
- **Mailpit ima tačnu verziju** jer `latest` nije verzija, nego oznaka koja se pomera. Dva računara bi mogla da imaju različit Mailpit, a okruženje da se promeni bez ijedne izmene u Gitu. Sada se nova verzija vidi u diff-u i lako se vraća. Mana: podižemo je ručno.
- `Result<T>` ne nasleđuje `Result`, da se vrednost ne bi greškom izgubila.

**Kako se proverava**
- Testovi: `dotnet test` (12 testova)
- Ručno: `docker compose up -d mailpit`, pa otvori http://localhost:8025

**Problemi i kako su rešeni**
- PDF skripta je pala: u konzoli sa UTF-8 PowerShell u „prazan“ ulaz upiše BOM, pa je `md-to-pdf` pretvorio njega umesto lekcija. Ulaz je sada `NUL`.

**Detaljna lekcija:** [00-arhitektura.md](ucenje/00-arhitektura.md) (deo 4.4), [01-struktura-resenja.md](ucenje/01-struktura-resenja.md) (delovi 4.6 i 4.7), [00c-pdf-lekcija.md](ucenje/00c-pdf-lekcija.md) (deo o problemima)

**Moje beleške** *(popunjavam ja)*
-

---

### Korak 01b – Prelazak na Opciju A
**Datum:** 2026-12-27
**Pravila iz specifikacije:** nema (tehnička osnova)

**Šta je urađeno**
- Umesto handlera koristimo jedan servis po funkciji i specifične repository-je, složene po funkcijama.
- Obrisani su `ICommandHandler`, `IQueryHandler` i njihova automatska registracija; dodat je `IUnitOfWork`.
- `IClock` je premešten u `Application/Common`, a `HealthEndpoints` u `Api/Endpoints`.
- Usklađeni su `AGENTS.md`, `PROMPTOVI.md`, lekcije 00 i 01 i odgovori za intervju.

**Kako radi (jednostavno objašnjeno)**
Endpoint poziva servis, servis proverava pravila i koristi repository, a izmene čuva preko `IUnitOfWork`. Za sada postoji samo osnova; prvi servis dolazi sa prvom funkcijom. `/health` radi kao i pre.

**Važni fajlovi**
- `src/Dremka.Application/Common/IUnitOfWork.cs` – čuvanje izmena jedne radnje
- `src/Dremka.Application/DependencyInjection.cs` – mesto gde se dodaju funkcije
- `tests/Dremka.Tests/Unit/ArchitectureTests.cs` – čuva pravila arhitekture

**Tehničke odluke i zašto**
- Odluka [002](odluke/002-opcija-a-servisi-i-repository.md) zamenjuje 001: poznatiji paterni i manje fajlova.
- `Result` i `Error` ostaju u Domain-u, jer ih vraćaju i entiteti.
- Repository se registruje u Infrastructure-u, jer Application ne sme da vidi njegovu klasu.

**Kako se proverava**
- Testovi: `dotnet test` (9 testova; dva za handlere su obrisana, jedan za arhitekturu je dodat)
- Ručno: `curl.exe -i http://localhost:5217/health` vraća 200

**Problemi i kako su rešeni**
- Prelazak na `master` je zamenio lokalne lekcije i `INTERVJU.md` starijim verzijama, jer ih `master` još prati, a nova grana ignoriše. Vraćeni su iz commita `291486d`. Dok se ovo ne spoji u `master`, pre prelaska na njega treba napraviti kopiju.

**Detaljna lekcija:** [00-arhitektura.md](ucenje/00-arhitektura.md), [01-struktura-resenja.md](ucenje/01-struktura-resenja.md) (deo 11a)

**Moje beleške** *(popunjavam ja)*
-

---

### Dopuna – Lekcije, odgovori za intervju i PDF
**Datum:** 2026-12-26
**Pravila iz specifikacije:** nema (dokumentacija)

**Šta je urađeno**
- Nova lekcija o radu sa granama (00a) i kratka lekcija o PDF skripti (00c).
- Lekcija 00 poredi Minimal API i kontrolere na istom primeru.
- Pitanja u `INTERVJU.md` imaju odgovore, sa oznakom šta je urađeno, a šta je plan.
- Skripta `tools/lessons-pdf.ps1` pravi PDF od svih lekcija i poseban PDF za intervju.
- Lekcije, intervju i PDF-ovi su samo lokalni i Git ih ignoriše.
- Ispravljeni brojevi koraka u delu 3 dokumenta `INTERVJU.md`.

**Kako radi (jednostavno objašnjeno)**
Skripta spoji lekcije u privremeni fajl, otvori sve odgovore i preko `md-to-pdf` i Chrome-a ili Edge-a napravi PDF-ove. Nova lekcija se uključuje sama.

**Važni fajlovi**
- `tools/lessons-pdf.ps1` – pravi PDF
- `docs/ucenje/Dremka-lekcije.pdf` i `docs/Dremka-intervju.pdf` – rezultat

**Tehničke odluke i zašto**
- Verzija `md-to-pdf` je fiksirana na 5.2.5, da nova verzija ne pokvari PDF.
- Koristi se već instaliran pregledač, da se ne preuzima još jedan.
- Lekcije i intervju nisu u Gitu jer su lične beleške. Mana: GitHub ih ne čuva, pa im treba posebna kopija.

**Kako se proverava**
- Ručno: `powershell -ExecutionPolicy Bypass -File tools/lessons-pdf.ps1`; otvaraju se oba PDF-a i odgovori se vide

**Problemi i kako su rešeni**
- `md-to-pdf` je čekao ulaz sa tastature kad skriptu pokreće drugi program, pa se zaglavio. Skripta mu sada prosleđuje prazan ulaz.

**Detaljna lekcija:** [00a-git-grane.md](ucenje/00a-git-grane.md), [00c-pdf-lekcija.md](ucenje/00c-pdf-lekcija.md)

**Moje beleške** *(popunjavam ja)*
-

---

### Korak 01 – Struktura rešenja
**Datum:** 2026-12-26
**Pravila iz specifikacije:** nema (tehnička osnova)

**Šta je urađeno**
- .NET 10 rešenje sa slojevima Api, Application, Domain i Infrastructure i projektom za testove.
- PostgreSQL 17 i Mailpit u `docker-compose.yml`, a tajne u `.env` i user-secrets.
- Osnova za sledeće taskove: `Result`, `Error`, `ICommandHandler`, `IQueryHandler`, `IClock` i automatska registracija handlera.
- `GET /health` koji proverava bazu.

**Kako radi (jednostavno objašnjeno)**
Kad stigne `GET /health`, API pokreće `DatabaseHealthCheck`, koji bazi šalje `SELECT 1`. Ako baza odgovori, vraća se 200, a ako ne, 503. Detalji greške idu samo u log.

**Važni fajlovi**
- `src/Dremka.Api/Program.cs` – sastavlja aplikaciju
- `src/Dremka.Application/DependencyInjection.cs` – pronalazi i registruje handlere
- `src/Dremka.Infrastructure/DependencyInjection.cs` – baza, sat i provera baze
- `src/Dremka.Domain/Common/Result.cs` – uspeh ili očekivana greška

**Tehničke odluke i zašto**
- `Result` i `Error` su u Domain-u, a ne u Application-u, jer će ih vraćati entiteti, a Domain ne sme da zavisi od spoljnih slojeva.
- Bez konekcionog stringa aplikacija staje odmah pri pokretanju, sa jasnom porukom.
- PostgreSQL je na lokalnom portu 5434, jer su 5432 i 5433 zauzeti.

**Kako se proverava**
- Testovi: `dotnet test` (10 testova: `Result`, registracija handlera, reference projekata)
- Ručno: `curl.exe -i http://localhost:5217/health` vraća 200; posle `docker compose stop postgres` vraća 503

**Problemi i kako su rešeni**
- NuGet je povukao Microsoft pakete verzije 11; vraćeni su na 10.0.16.

**Detaljna lekcija:** [01-struktura-resenja.md](ucenje/01-struktura-resenja.md)

**Moje beleške** *(popunjavam ja)*
-

---

## Šablon (kopiraj za novi unos)

### Korak XX – Naziv taska
**Datum:** GGGG-MM-DD
**Pravila iz specifikacije:** npr. BE-01 – BE-06

**Šta je urađeno**
- Kratko, u 3–5 tačaka.

**Kako radi (jednostavno objašnjeno)**
Dve-tri rečenice: šta se dešava kada korisnica uradi X, kroz koje delove koda prolazi zahtev.

**Važni fajlovi**
- `src/...` – čemu služi

**Tehničke odluke i zašto**
- Npr. „Webhook samo upisuje događaj, a obrada je u Hangfire-u, da bi odgovor bio brz i da se ništa ne izgubi ako obrada pukne.“

**Kako se proverava**
- Testovi: koji
- Ručno: koji zahtev poslati i šta treba da se vrati

**Problemi i kako su rešeni**
- Šta nije radilo iz prve i zašto.

**Detaljna lekcija:** `docs/ucenje/XX-naziv-taska.md`

**Moje beleške** *(popunjavam ja)*
- Šta sam naučila, šta mi nije bilo jasno, šta bih pitala ili uradila drugačije.

---
