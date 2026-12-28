# Dremka – svi promptovi za Claude agenta

**Kako koristiš ovaj fajl:** jedan task = jedna nova sesija (ili `/clear`) = jedan prompt. Ne šalji više promptova odjednom. Sledeći task počinješ tek kad je prethodni pregledan, testiran i commitovan.

Ako je agent negde zastao ili ti nešto nije jasno, piši mu slobodno u istoj sesiji („objasni mi…“, „promeni…“). Promptovi su početak razgovora, ne jedina poruka.

Promptovi su poređani po fazama A–E, isto kao u `docs/TASKS.md`. Brojevi zato ne idu redom: **prati redosled u fajlu, a ne brojeve.**

**Univerzalni prompt** (za bilo koji task, ako ti ne treba ovaj spisak):
```
Uradi task XX iz docs/TASKS.md. Pročitaj pravila koja task navodi u docs/spec.pdf. Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo plan, pa čekaj odobrenje. Na kraju testovi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Korak 0 – priprema (radiš ti, jednom)

1. Instaliraj: .NET 10 SDK, Docker Desktop, Git, VS Code i Claude Code ekstenziju.
2. Napravi prazan folder `dremka`, pa `git init` i prazan repo na GitHubu.
3. Ubaci fajlove u repo:
   - `AGENTS.md` u koren
   - `docs/TASKS.md`, `docs/DEVLOG.md`, `docs/INTERVJU.md`, `docs/odluke/000-sablon.md`
   - `docs/ucenje/README.md`, `docs/ucenje/000-sablon.md` i `docs/ucenje/00-arhitektura.md`
   - `docs/odluke/001-arhitektura.md`
   - specifikaciju kao `docs/spec.pdf`
4. Prvi commit: `git commit -m "docs: add agent rules and specification"`.
5. Otvori folder u VS Code, pokreni Claude i pošalji: `/context all`. Proveri da se `AGENTS.md` vidi pod **Memory files**.

**Pravilo za svaki task:** nova sesija (ili `/clear`), nova grana (`git checkout -b task-01-solution-structure`), pošalji prompt, pročitaj plan, odobri, pregledaj diff, pokreni testove, proveri da je lekcija napisana, pa reci agentu „commituj“ (poruke su na engleskom, pravila su u AGENTS.md) i uradi merge.

---

# FAZA A – BACKEND (bez push-a i plaćanja)

## Task 01 – Struktura rešenja

```
Uradi task 01 iz docs/TASKS.md. Pravila su u AGENTS.md, specifikacija u docs/spec.pdf. Pre svega pročitaj docs/ucenje/00-arhitektura.md i prati te paterne.

Napravi .NET 10 rešenje Dremka sa projektima: Dremka.Api (ASP.NET Core Web API), Dremka.Application, Dremka.Domain, Dremka.Infrastructure i Dremka.Tests (xUnit). Reference: Api → Application, Infrastructure; Infrastructure → Application; Application → Domain.
Dodaj docker-compose.yml sa PostgreSQL 17 i Mailpit (SMTP 1025, UI 8025). Konekcioni string i lozinke idu u user-secrets / .env (dodaj .env.example, a .env u .gitignore), nikad u appsettings.
U Application dodaj osnovu: Result i Error, IClock i IUnitOfWork, kao i registraciju servisa i repository-ja po funkciji u DI. Dodaj endpoint GET /health koji vraća 200 i proverava bazu. Dodaj .gitignore, .editorconfig i Directory.Build.props (nullable, TreatWarningsAsErrors).
U README.md upiši kako se pokreće lokalno.

Prvo mi pokaži plan (struktura foldera i fajlovi), pa sačekaj moje odobrenje. Na kraju pokreni build, proveri /health i dopiši unos u docs/DEVLOG.md i napiši lekciju u docs/ucenje/ po šablonu.
```

## Task 02 – EF Core i PostgreSQL

```
Uradi task 02 iz docs/TASKS.md (pravilo OP-02 u docs/spec.pdf).

U Infrastructure dodaj AppDbContext sa Npgsql i EF Core. Napravi apstraktni BaseEntity (Guid Id, DateTimeOffset CreatedAt, UpdatedAt) i interceptor koji sam popunjava datume. Koristi snake_case imena tabela i kolona (EFCore.NamingConventions). Sve vreme u bazi čuvaj u UTC.
Dodaj prvu migraciju "Init" i da se migracije primenjuju pri pokretanju samo u Development okruženju.

Prvo plan, pa čekaj odobrenje. Na kraju: migracija mora da prođe na praznu bazu iz docker-compose, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 03 – Greške, logovanje, OpenAPI

```
Uradi task 03 iz docs/TASKS.md.

Dodaj globalno rukovanje greškama kroz ProblemDetails (RFC 9457), sa traceId u odgovoru. Dodaj FluentValidation tako da neispravan zahtev vraća 400 sa listom grešaka po poljima. Dodaj Serilog (konzola + fajl, strukturisani logovi, bez ličnih podataka u logu). Dodaj Swagger: OpenAPI dokument pravi ugrađeni Microsoft.AspNetCore.OpenApi (/openapi/v1.json), a prikazuje ga Swagger UI iz paketa Swashbuckle.AspNetCore.SwaggerUI na /swagger. Samo u Development. Dodaj XML komentare da se opisi endpointa vide u Swaggeru.
Napravi jedan probni endpoint sa validacijom da pokažeš da radi.

Prvo plan, pa čekaj odobrenje. Napiši test za 400 odgovor. Na kraju unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 04 – Lokalizacija SR/EN

```
Uradi task 04 iz docs/TASKS.md (pravila UN-07 i OP-03 u docs/spec.pdf).

Podrži jezike sr-Latn (podrazumevani) i en. Jezik se bira iz Accept-Language zaglavlja, a kasnije i iz podešavanja korisnice. Poruke grešaka i validacije idu kroz resurse (.resx ili IStringLocalizer), ne kao tekst u kodu.

Prvo plan, pa čekaj odobrenje. Test: ista greška stiže na srpskom i na engleskom. Na kraju unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 05 – Testna infrastruktura

```
Uradi task 05 iz docs/TASKS.md.

U Dremka.Tests podesi WebApplicationFactory i Testcontainers za PostgreSQL, tako da svaki test radi sa pravom bazom i čistim stanjem (Respawn ili nova baza po klasi). Dodaj pomoćne metode za pravljenje HTTP klijenta i seed podataka. Razdvoji unit i integracione testove po folderima.

Prvo plan, pa čekaj odobrenje. Primer integracionog testa za /health mora da prođe sa `dotnet test`. Na kraju unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 06 – Hangfire

```
Uradi task 06 iz docs/TASKS.md.

Dodaj Hangfire sa PostgreSQL storage-om (ista baza, posebna šema hangfire). Dashboard na /admin/jobs, dostupan samo ulozi Admin (za sada privremena zaštita koju ćemo zameniti posle taska 08, ostavi TODO). Dodaj jedan probni recurring posao koji samo upisuje u log.

Prvo plan, pa čekaj odobrenje. Test ili ručna provera da se probni posao izvrši. Na kraju unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 07 – AppSetting

```
Uradi task 07 iz docs/TASKS.md (pravilo OP-01 u docs/spec.pdf).

Napravi entitet AppSetting (Key, Value, Type, Description) i servis IAppSettings koji čita vrednosti sa keširanjem u memoriji. Promena u bazi mora da deluje bez restarta (kratak TTL ili invalidacija keša pri izmeni). Dodaj seed za vrednosti koje spec pominje kao podesive.

Prvo plan, pa čekaj odobrenje. Test: promena vrednosti u bazi se vidi bez restarta. Na kraju unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 08 – Identity i prijava

```
Uradi task 08 iz docs/TASKS.md (pravilo UN-01 u docs/spec.pdf).

Dodaj ASP.NET Core Identity sa Guid ključevima. Endpointi: registracija, prijava, osvežavanje tokena, odjava, odjava sa svih uređaja. JWT access token kratkog trajanja (15 min) i refresh token sa rotacijom: refresh token se čuva kao heš, a ponovna upotreba starog tokena poništava celu porodicu tokena. JWT ključ ide u user-secrets. Dodaj rate limiting na prijavu i registraciju. Zameni privremenu zaštitu Hangfire dashboarda ulogom Admin. U Swagger dodaj Bearer šemu (dugme Authorize) da mogu da testiram zaštićene endpointe.

Ovo je bezbednosno važan task: prvo mi detaljno objasni plan i tok tokena, pa čekaj odobrenje. Ceo tok pokrij integracionim testovima. Na kraju unos u DEVLOG, lekcija u docs/ucenje/ i predlog za docs/odluke/001-jwt-refresh.md.
```

## Task 09 – Mejlovi (MailKit)

```
Uradi task 09 iz docs/TASKS.md (pravila ML-01 – ML-03 u docs/spec.pdf).

Dodaj slanje mejlova preko MailKit, uvek kroz Hangfire posao (nikad direktno iz zahteva). Šabloni na srpskom i engleskom (HTML + tekst verzija). Tabela EmailLog (kome, šablon, status, vreme, greška, bez sadržaja mejla). Tokovi: potvrda mejl adrese i reset lozinke, sa tokenima Identity-ja. SMTP podešavanja idu u user-secrets; lokalno koristi Mailpit iz docker-compose.

Prvo plan, pa čekaj odobrenje. Test ili ručna provera: mejl stiže u Mailpit na oba jezika. Na kraju unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 10 – Pristanci

```
Uradi task 10 iz docs/TASKS.md (pravila PR-01 – PR-06 u docs/spec.pdf).

Napravi LegalDocument (vrsta, jezik, verzija, tekst, datum važenja) i Consent (korisnica, vrsta C1–C5, verzija dokumenta, prihvaćeno/povučeno, vreme). Consent je samo za dodavanje: nikad se ne menja ni briše, povlačenje je novi zapis. Endpointi: trenutni dokumenti, davanje i povlačenje pristanka, moji pristanci. Kad se objavi nova verzija uslova, korisnica mora ponovo da prihvati pre nastavka (middleware ili filter koji vraća 403 sa jasnim kodom).

Prvo plan, pa čekaj odobrenje. Test: nova verzija uslova traži ponovni pristanak. Na kraju unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 11 – Profil bebe i uzrast

```
Uradi task 11 iz docs/TASKS.md: Profil bebe i uzrast.
Šta treba: hronološki i korigovani uzrast.
Pre plana pročitaj u docs/spec.pdf pravila UZ-01 – UZ-07, PR-07.
Gotovo kad: granični slučajevi pokriveni testovima.
Uzrast računaj u čistom domenskom servisu koji prima datum i IClock. Korigovani uzrast važi do 24 meseca. Tabelarni testovi za granice: rođendan, 29. februar, kraj meseca, prevremeno rođena beba.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 12 – Staratelji

```
Uradi task 12 iz docs/TASKS.md: Staratelji.
Šta treba: pozivi, uloge, prenos vlasništva.
Pre plana pročitaj u docs/spec.pdf pravila UN-02 – UN-06.
Gotovo kad: tuđa beba vraća 404.
Svaka metoda servisa mora da proveri da korisnica ima pravo na tu bebu. Tuđa beba vraća 404, ne 403, da se ne otkrije da postoji. Napravi jedno zajedničko mesto za tu proveru.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 13 – Izvoz podataka

```
Uradi task 13 iz docs/TASKS.md: Izvoz podataka.
Pre plana pročitaj u docs/spec.pdf pravila PR-08.
Gotovo kad: JSON sadrži sve podatke korisnice.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 14 – Brisanje naloga i bebe

```
Uradi task 14 iz docs/TASKS.md: Brisanje naloga i bebe.
Šta treba: 7 dana, trajno brisanje, neaktivni nalozi.
Pre plana pročitaj u docs/spec.pdf pravila BR-01 – BR-06.
Gotovo kad: posle brisanja ništa ne ostaje osim anonimnog zapisa.
Brisanje kroz Hangfire posle 7 dana. Napiši test koji posle brisanja prolazi kroz sve tabele i proverava da nema podataka te korisnice.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 15 – Norme po uzrastu

```
Uradi task 15 iz docs/TASKS.md: Norme po uzrastu.
Šta treba: AgeNorm + seed.
Pre plana pročitaj u docs/spec.pdf pravila NO-01 – NO-05.
Gotovo kad: svaki dan 0–36 m ima tačno jednu normu.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 16 – Beleženje sna

```
Uradi task 16 iz docs/TASKS.md: Beleženje sna.
Šta treba: SleepEntry, NightWaking.
Pre plana pročitaj u docs/spec.pdf pravila BE-01 – BE-06, BE-09.
Gotovo kad: svako pravilo ima test.
Pravila preklapanja i validacije idu u entitet (bogat domen) i vraćaju Result sa šifrom.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 17 – Podoji i flašica

```
Uradi task 17 iz docs/TASKS.md: Podoji i flašica.
Pre plana pročitaj u docs/spec.pdf pravila BE-07, PO-04, PO-05.
Gotovo kad: posle leve se predlaže desna.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 18 – Katalog namirnica i obroci

```
Uradi task 18 iz docs/TASKS.md: Katalog namirnica i obroci.
Šta treba: Food (seed SR/EN), MealEntry, BabyFood.
Pre plana pročitaj u docs/spec.pdf pravila HR-05, HR-09.
Gotovo kad: 3 obroka bez reakcije = „uvedena“.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 19 – Dnevnik i beleške

```
Uradi task 19 iz docs/TASKS.md: Dnevnik i beleške.
Šta treba: JournalEntry, CustomTag, „Za pedijatra“, bez fajlova.
Pre plana pročitaj u docs/spec.pdf pravila DN-01 – DN-14.
Gotovo kad: pretraga i filteri rade.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 20 – Ekran „Danas“

```
Uradi task 20 iz docs/TASKS.md: Ekran „Danas“.
Šta treba: vremenska linija „dana bebe“.
Pre plana pročitaj u docs/spec.pdf deo specifikacije koji se odnosi na ovo.
Gotovo kad: dan počinje jutarnjim buđenjem.
„Dan bebe“ počinje jutarnjim buđenjem, ne u ponoć. Pazi na vremensku zonu korisnice i promenu letnjeg računanja vremena; dodaj test za oba prelaza.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 21 – Sinhronizacija bez interneta

```
Uradi task 21 iz docs/TASKS.md: Sinhronizacija bez interneta.
Pre plana pročitaj u docs/spec.pdf pravila BE-08.
Gotovo kad: kasnija izmena pobeđuje, starija je u istoriji.
Id zapisa pravi klijent (Guid). Objasni mi u planu kako rešavaš sukob kad dva staratelja menjaju isti zapis bez interneta.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 22 – Statistika

```
Uradi task 22 iz docs/TASKS.md: Statistika.
Šta treba: 7/30/90 dana.
Pre plana pročitaj u docs/spec.pdf deo specifikacije koji se odnosi na ovo.
Gotovo kad: brojevi = ručno izračunat primer.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 23 – Osnovno predviđanje

```
Uradi task 23 iz docs/TASKS.md: Osnovno predviđanje.
Šta treba: čist domenski servis (algoritam 7.1).
Pre plana pročitaj u docs/spec.pdf deo specifikacije koji se odnosi na ovo.
Gotovo kad: tabelarni testovi za sve korake.
Algoritam je čist domenski servis bez baze i bez IClock zavisnosti od sistema (sve ulaze prima kao parametre). Tabelarni testovi za svaki korak iz poglavlja 7.1.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 24 – Lično prilagođavanje

```
Uradi task 24 iz docs/TASKS.md: Lično prilagođavanje.
Pre plana pročitaj u docs/spec.pdf pravila PD-01 – PD-06, DN-07.
Gotovo kad: < 5 uzoraka = norma.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 25 – Noćni san i poslednja dremka

```
Uradi task 25 iz docs/TASKS.md: Noćni san i poslednja dremka.
Pre plana pročitaj u docs/spec.pdf pravila PD-07 – PD-10.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 26 – Saveti

```
Uradi task 26 iz docs/TASKS.md: Saveti.
Šta treba: Tip, TipDelivery.
Pre plana pročitaj u docs/spec.pdf pravila SA-01 – SA-04.
Gotovo kad: bira se savet višeg prioriteta.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 28a – Serverske notifikacije: mejl i u aplikaciji

```
Uradi task 28a iz docs/TASKS.md: Serverske notifikacije: mejl i u aplikaciji.
Šta treba: N-03, N-05 – N-11 i N-13 – N-16 kao Hangfire poslovi, interfejs INotificationSender sa kanalima „mejl“ i „u aplikaciji“, tabela Notification, endpoint za listu i označavanje pročitanog.
Pre plana pročitaj u docs/spec.pdf poglavlje 16.2 i pravila na koja se notifikacije pozivaju.
Gotovo kad: svaka ima test okidanja, a nov kanal može da se doda bez izmene poslova.
Posao samo odlučuje šta se šalje i kome, a kanali su odvojeni. U planu mi predloži koje notifikacije idu i mejlom, a koje samo u aplikaciju. Ne radi push (28c), N-12 (45) ni N-01, N-02 i N-04 (D-LN).

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 28b – Beleženje kad zatreba i nedeljni pregled

```
Uradi task 28b iz docs/TASKS.md: Beleženje kad zatreba i nedeljni pregled.
Šta treba: aktivno beleženje (24 h), prikaz sadržaja bez unosa, „dani sa podacima“ u učenju ritma, WeekContent + seed, N-16 ponedeljkom u 10:00.
Pre plana pročitaj u docs/spec.pdf pravila BZ-01 – BZ-07, NV-01 – NV-05.
Gotovo kad: bez zapisa nema predviđanja ni N-01 – N-03, dani bez podataka ne spuštaju prosek, prvi zapis posle pauze odmah pali predviđanje.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 29 – Deljeni link

```
Uradi task 29 iz docs/TASKS.md: Deljeni link.
Pre plana pročitaj u docs/spec.pdf pravila PS-01 – PS-10, DN-04, OD-10, VA-06.
Gotovo kad: istekao link ne vraća podatke.
Token se u bazi čuva samo kao heš. Dodaj rate limiting na javni endpoint. Javni odgovor ne sme da sadrži ništa van onoga što pravila dozvoljavaju.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 30 – Faze dohrane

```
Uradi task 30 iz docs/TASKS.md: Faze dohrane.
Pre plana pročitaj u docs/spec.pdf pravila HR-01 – HR-04, HR-06, HR-08, HR-10.
Gotovo kad: med se ne može uvesti pre 12 m bez potvrde.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 31 – Hrana i san

```
Uradi task 31 iz docs/TASKS.md: Hrana i san.
Pre plana pročitaj u docs/spec.pdf pravila HR-07.
Gotovo kad: razlika < 20 % se ne prikazuje.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 32 – Plan odvikavanja od podoja

```
Uradi task 32 iz docs/TASKS.md: Plan odvikavanja od podoja.
Šta treba: WeaningPlan, WeaningStep.
Pre plana pročitaj u docs/spec.pdf pravila OD-01 – OD-10.
Gotovo kad: tempo brži od 3 dana se odbija, „bolno“ pauzira plan.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 33 – Vakcine i režim bolesti

```
Uradi task 33 iz docs/TASKS.md: Vakcine i režim bolesti.
Šta treba: VaccineSchedule, VaccineEvent, DayMode.
Pre plana pročitaj u docs/spec.pdf pravila VA-01 – VA-07, DN-06.
Gotovo kad: dani u režimu ne ulaze u učenje.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 34 – Signali umora

```
Uradi task 34 iz docs/TASKS.md: Signali umora.
Pre plana pročitaj u docs/spec.pdf pravila SU-01 – SU-08.
Gotovo kad: „pouzdan“ tek posle 5 pojavljivanja i 60 %.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 35 – Kratke dremke i prepoznavanje prelaza

```
Uradi task 35 iz docs/TASKS.md: Kratke dremke i prepoznavanje prelaza.
Pre plana pročitaj u docs/spec.pdf pravila KD-01 – KD-04, PZ-01 – PZ-03.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 36 – Režim prelaza

```
Uradi task 36 iz docs/TASKS.md: Režim prelaza.
Šta treba: mašina stanja.
Pre plana pročitaj u docs/spec.pdf pravila PZ-04 – PZ-09.
Gotovo kad: svaki prelaz stanja ima test.
Režim prelaza napravi kao eksplicitnu mašinu stanja u Domain-u. U planu mi nacrtaj stanja i prelaze (Mermaid).

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 37 – Režim vrtića

```
Uradi task 37 iz docs/TASKS.md: Režim vrtića.
Šta treba: KindergartenPlan.
Pre plana pročitaj u docs/spec.pdf pravila VR-01 – VR-10.
Gotovo kad: plan pomeranja tačno izračunat za primer vrtića 11:30–13:30.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 38 – Plan dana unazad

```
Uradi task 38 iz docs/TASKS.md: Plan dana unazad.
Pre plana pročitaj u docs/spec.pdf pravila PU-01 – PU-05.
Gotovo kad: pokriven i slučaj bez izvodljivog plana.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 39 – Miljokazi razvoja

```
Uradi task 39 iz docs/TASKS.md: Miljokazi razvoja.
Šta treba: Milestone, BabyMilestone, seed primera.
Pre plana pročitaj u docs/spec.pdf pravila MR-01 – MR-11.
Gotovo kad: nigde se ne vraća „kasni“, kartica za pedijatra se pravi samo jednom.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 39b – Skokovi i nemirni periodi

```
Uradi task 39b iz docs/TASKS.md: Skokovi i nemirni periodi.
Šta treba: DevPeriod, seed 6 perioda, kartica „Nemirniji dani?“ iz podataka, oznaka „Nemiran period“.
Pre plana pročitaj u docs/spec.pdf pravila SK-01 – SK-06.
Gotovo kad: nema notifikacija koje najavljuju period, test pokriva prag od 30 %.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 40 – Paketi i prava

```
Uradi task 40 iz docs/TASKS.md: Paketi i prava.
Šta treba: Plan, Entitlement, policy `Tier.*`, ograničenja besplatnog paketa, AppSetting Beta.AllUsersPlus (podrazumevano true).
Pre plana pročitaj u docs/spec.pdf pravila PL-01 – PL-03, TN-01, TN-02.
Gotovo kad: uz isključen Beta.AllUsersPlus besplatna dobija 403, a Plus 200; uz uključen svi dobijaju 200.
Prava paketa proveravaj preko policy autorizacije Tier.Basic / Tier.Plus. Jedini izvor istine je tabela Entitlement, osim dok je Beta.AllUsersPlus uključen: tada svi korisnici imaju Plus. Prekidač proveravaj na jednom mestu i ne upisuj Plus u Entitlement, da gašenje u fazi D ne traži izmenu koda ni podataka. Testiraj oba stanja. Kupovina i RevenueCat nisu deo ovog taska.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 49 – Admin prijava, 2FA, AuditLog

```
Uradi task 49 iz docs/TASKS.md: Admin prijava, 2FA, AuditLog.
Pre plana pročitaj u docs/spec.pdf pravila AD-01 – AD-03.
Admin nalozi su odvojeni od korisničkih uloga. 2FA (TOTP) je obavezan. Svaka admin radnja upisuje se u AuditLog.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 50 – Admin: korisnici

```
Uradi task 50 iz docs/TASKS.md: Admin: korisnici.
Pre plana pročitaj u docs/spec.pdf pravila AD-04 – AD-08.
Admin ne sme da vidi podatke o bebama ni beleške, samo podatke o nalogu i pretplati. Dodaj test koji to proverava.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 52 – Admin: sadržaj

```
Uradi task 52 iz docs/TASKS.md: Admin: sadržaj.
Šta treba: norme, saveti, namirnice, vakcine, miljokazi, nemirni periodi, nedeljni pregled, pravni tekstovi, šabloni.
Pre plana pročitaj u docs/spec.pdf pravila AD-14, AD-15, MR-11.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 54a – Admin: slanje poruka mejlom i u aplikaciji

```
Uradi task 54a iz docs/TASKS.md: Admin: slanje poruka mejlom i u aplikaciji.
Šta treba: grupe primalaca, tekst SR/EN, pregled i test poruka, zakazivanje, ograničenje broja poruka, odjava, statistika.
Pre plana pročitaj u docs/spec.pdf pravila AD-16 – AD-19, AD-21 – AD-23. Delove o push-u preskoči, oni su u 54b.
Gotovo kad: poruka stiže izabranoj grupi mejlom i u aplikaciju, a odjavljene ne dobijaju novosti.
Koristi INotificationSender i tabelu Notification iz taska 28a. Slanje ide kroz Hangfire, u grupama.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 55 – Admin: pregled brojki

```
Uradi task 55 iz docs/TASKS.md: Admin: pregled brojki.
Pre plana pročitaj u docs/spec.pdf deo specifikacije koji se odnosi na ovo.
Plaćanje još ne postoji: brojke o pretplatama računaj iz tabele Entitlement, a ono što traži naplatu ostavi za fazu D i navedi u planu.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 56 – PDF izveštaji

```
Uradi task 56 iz docs/TASKS.md: PDF izveštaji.
Šta treba: za pedijatra i „Prvi put…“ uspomena (QuestPDF, proveriti licencu).
Pre plana pročitaj u docs/spec.pdf deo specifikacije koji se odnosi na ovo.
Pre početka proveri licencu QuestPDF i napiši mi šta piše, pa tek onda nastavi. Ako licenca ne odgovara, predloži alternativu.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

---

# FAZA B – WEB FRONTEND (Angular PWA + admin)

Počinje kad je faza A gotova.

## Task F01

```
Uradi task F01 iz docs/TASKS.md: Struktura Angular projekta, PWA, Transloco SR/EN, tema (stil iz Instagram objava: Nunito, noć/zora/sumrak/krem).
Napravi Angular aplikaciju u folderu web/ (najnovija stabilna verzija Angulara, standalone komponente, signals, strogi TypeScript). PWA, Transloco SR (podrazumevano) i EN, tema iz dizajna: font Nunito, boje noć/zora/sumrak/krem. Struktura po funkcijama (features/sleep, features/food...), core/ za auth i HTTP interceptor (JWT + refresh), shared/ za komponente. Dizajn je na platnu „Dremka – dizajn aplikacije“; ja ću ti opisati ili poslati sliku ekrana koji praviš.
Pre svega dopiši u AGENTS.md kratka pravila za frontend (struktura, nazivi, testovi) i napiši lekciju docs/ucenje/F00-frontend-arhitektura.md po šablonu.

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F02

```
Uradi task F02 iz docs/TASKS.md: Prijava, registracija, pristanci, profil bebe.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F03

```
Uradi task F03 iz docs/TASKS.md: Ekran „Danas“: linija dana, predviđanje, brza dugmad, noćni režim.
Dodaj i listu obaveštenja iz taska 28a (pročitano/nepročitano). N-01 i N-02 prikazuj samo u otvorenoj aplikaciji, na osnovu predviđanja; bez web push-a.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F04

```
Uradi task F04 iz docs/TASKS.md: Beleženje sna, podoja, obroka, signala, beleški.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F05

```
Uradi task F05 iz docs/TASKS.md: Ekran „Uzrast“: norme, saveti, kratke dremke.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F06

```
Uradi task F06 iz docs/TASKS.md: Dnevnik, „Za pedijatra“, „Prvi put…“.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F07

```
Uradi task F07 iz docs/TASKS.md: Hrana: faze, katalog, dnevnik namirnica, plan odvikavanja.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F08

```
Uradi task F08 iz docs/TASKS.md: Režim prelaza, režim vrtića, plan dana unazad, signali umora.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F09

```
Uradi task F09 iz docs/TASKS.md: Vakcine, režim bolesti, miljokazi, skokovi.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F09b

```
Uradi task F09b iz docs/TASKS.md: „Danas“ bez beleženja i kartica „Ova nedelja“, prečica „Za pedijatra“ sa „+ Pitanje“ i dugme „Pitaj pedijatra“ na sadržaju (DN-14).
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F10

```
Uradi task F10 iz docs/TASKS.md: Predaja smene: pravljenje linka + javna stranica za baku.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F11

```
Uradi task F11 iz docs/TASKS.md: Podešavanja, privatnost, izvoz, brisanje naloga.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F14

```
Uradi task F14 iz docs/TASKS.md: Admin panel (posebna Angular aplikacija).
Ekrani za poklon pretplatu (51), pakete i cene (53) i push poruke (54b) dolaze u fazi D.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

---

# FAZA C – DEPLOY 1

Počinje kad je faza B gotova. Pre prvih pravih korisnica završi P14 i P15.

## Task 57a – Deploy 1: API i web

```
Uradi task 57a iz docs/TASKS.md: Deploy 1: API i web.
Šta treba: Docker, GitHub Actions, test i produkciono okruženje u EU za API, web i admin panel, dnevni backup, HTTPS, praćenje grešaka.
Pre plana pročitaj u docs/spec.pdf pravila BR-03.
Gotovo kad: merge u master objavljuje na test, produkcija ide uz ručnu potvrdu, a vraćanje baze iz backup-a je isprobano.
Tajne idu u GitHub Secrets i promenljive okruženja. U planu mi objasni ceo tok: build, testovi, Docker image, migracije, deploy, backup. Predloži hosting i alat za praćenje grešaka, sa cenama. U logove i alat za greške ne smeju da idu podaci o bebama. Ne otvaraj naloge i ne objavljuj ništa bez moje potvrde.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

---

# FAZA D – MOBILNO, PUSH I PLAĆANJE

Počinje kad je faza C gotova. Pre toga pokreni ručne korake P01 – P12.

## Task F13

```
Uradi task F13 iz docs/TASKS.md: Capacitor: iOS i Android build.
Lokalne podsetnike (D-LN) i push (27) ne radi u ovom tasku.
Gotovo kad: aplikacija radi na iPhone-u i Androidu.
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task D-LN – Lokalni podsetnici za san

```
Uradi task D-LN iz docs/TASKS.md: Lokalni podsetnici za san.
Šta treba: Capacitor Local Notifications za N-01, N-02 i budilnik N-04, i za N-03 i N-05 koje na telefonu preuzima od servera. Podsetnike zakazuje telefon i rade bez interneta.
Pre plana pročitaj u docs/spec.pdf poglavlje 16.2 i pravila NT-01, NT-03, NT-04, PD-08, PD-10, PZ-06, BE-04, PN-01.
Gotovo kad: podsetnik stiže bez interneta, a novi zapis sna poništava stari i zakazuje sledeći.
Tihi sati važe za sve osim N-04 i N-05. U planu objasni ograničenja iOS-a i Androida (broj zakazanih notifikacija, dozvola za tačno vreme, zvuk budilnika) i šta se dešava kad drugi staratelj zabeleži san dok telefon nema internet. Na webu sve ostaje u aplikaciji. Tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 27 – Push notifikacije

```
Uradi task 27 iz docs/TASKS.md: Push notifikacije.
Šta treba: DeviceToken, FirebaseAdmin (FCM), tihi sati, limit, i registracija uređaja u Capacitor aplikaciji.
Pre plana pročitaj u docs/spec.pdf pravila PN-01 – PN-04, NT-01 – NT-04.
Gotovo kad: probna poruka stiže na iPhone i Android, a u tihim satima se ne šalje.
FirebaseAdmin ključ ide u user-secrets. U testovima koristi lažni push sender.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 28c – Push kanal za serverske notifikacije

```
Uradi task 28c iz docs/TASKS.md: Push kanal za serverske notifikacije.
Šta treba: nova implementacija INotificationSender preko push servisa iz taska 27, registrovana kao treći kanal.
Pre plana pročitaj u docs/spec.pdf pravila NT-01 – NT-04, PN-03, PN-04.
Gotovo kad: push stiže, a nijedan posao iz 28a nije menjan.
N-03 i N-05 ne šalji kao push, jer ih na telefonu zakazuje D-LN. Ako moraš da menjaš neki posao iz 28a, stani i objasni mi zašto. U testovima koristi lažni push sender.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 54b – Admin: slanje push poruka

```
Uradi task 54b iz docs/TASKS.md: Admin: slanje push poruka.
Šta treba: push kao treći kanal za admin poruke, tihi sati, statistika za push, otvaranje ekrana na dodir, i izbor kanala na ekranu u admin panelu (Angular).
Pre plana pročitaj u docs/spec.pdf pravila AD-18, AD-20, AD-21, AD-23, AD-24, NT-01, PN-04.
Gotovo kad: poruka zakazana u tihim satima stiže posle njih.
Nadogradi 54a i push kanal iz 28c, bez drugog toka slanja. U testovima koristi lažni push sender.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 41 – RevenueCat API klijent

```
Uradi task 41 iz docs/TASKS.md: RevenueCat API klijent.
Pre plana pročitaj u docs/spec.pdf pravila TN-04.
Gotovo kad: test sa mock serverom prolazi.
Koristi typed HttpClient i Strategy pattern (IBillingProvider). API ključ u user-secrets. Testovi sa lažnim HTTP serverom, bez pravih poziva.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 42 – Webhook prijemnik

```
Uradi task 42 iz docs/TASKS.md: Webhook prijemnik.
Šta treba: BillingEvent, idempotentnost.
Pre plana pročitaj u docs/spec.pdf pravila TN-07.
Gotovo kad: isti događaj 2× = jedna obrada.
Inbox pattern: webhook samo proveri potpis, upiše događaj i odmah vrati 200; obrada ide kroz Hangfire. Isti događaj dvaput mora da bude obrađen tačno jednom.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 43 – Ažuriranje prava

```
Uradi task 43 iz docs/TASKS.md: Ažuriranje prava.
Šta treba: stanja trial/active/grace/canceled/expired/lifetime.
Pre plana pročitaj u docs/spec.pdf pravila TN-09, PL-12, PL-12a, PL-14.
Stanja pretplate napravi kao mašinu stanja sa testom za svaki prelaz.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 44 – Noćna provera

```
Uradi task 44 iz docs/TASKS.md: Noćna provera.
Pre plana pročitaj u docs/spec.pdf pravila TN-08.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 45 – Proba ističe

```
Uradi task 45 iz docs/TASKS.md: Proba ističe.
Šta treba: N-12 + mejl.
Pre plana pročitaj u docs/spec.pdf pravila PL-07.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 46 – Upravljanje pretplatom

```
Uradi task 46 iz docs/TASKS.md: Upravljanje pretplatom.
Šta treba: link ka prodavnici / Paddle portalu.
Pre plana pročitaj u docs/spec.pdf pravila PL-13.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 47 – Brisanje naloga i pretplata

```
Uradi task 47 iz docs/TASKS.md: Brisanje naloga i pretplata.
Pre plana pročitaj u docs/spec.pdf pravila PL-18, AD-07.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 48 – Istek i vraćanje na besplatno

```
Uradi task 48 iz docs/TASKS.md: Istek i vraćanje na besplatno.
Pre plana pročitaj u docs/spec.pdf pravila PL-15, PL-16.
Gotovo kad: ništa se ne briše.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 51 – Admin: poklon pretplata

```
Uradi task 51 iz docs/TASKS.md: Admin: poklon pretplata.
Šta treba: preko RevenueCat promotivnog prava.
Pre plana pročitaj u docs/spec.pdf pravila AD-05.
Napravi i ekran u admin panelu (Angular, iz taska F14). Tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task 53 – Admin: paketi, cene, promo kodovi

```
Uradi task 53 iz docs/TASKS.md: Admin: paketi, cene, promo kodovi.
Pre plana pročitaj u docs/spec.pdf pravila AD-09 – AD-13.
Napravi i ekran u admin panelu (Angular, iz taska F14). Tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Task F12

```
Uradi task F12 iz docs/TASKS.md: Pretplate: RevenueCat (Capacitor + web/Paddle), ekran sa paketima, `*ifTier` (F1–F7 iz plana plaćanja).
Ekrane pravi prema dizajnu (poslaću ti sliku ili opis ekrana). Backend endpointi već postoje; proveri ih u Swaggeru i koristi postojeće DTO-ove. Svi tekstovi idu kroz Transloco (SR i EN).

Prati AGENTS.md. Prvo plan (komponente, servisi, rute), pa čekaj odobrenje. Na kraju: ng build i testovi prolaze, unos u DEVLOG i lekcija u docs/ucenje/.
```

---

# FAZA E – DEPLOY 2 I OBJAVA

Počinje kad je faza D gotova.

## Task 57b – Deploy 2: mobilno i plaćanje

```
Uradi task 57b iz docs/TASKS.md: Deploy 2: mobilno i plaćanje.
Šta treba: potpisani iOS i Android build kroz GitHub Actions, produkcioni ključevi (Firebase, RevenueCat, Paddle), webhook na produkciji, gašenje Beta.AllUsersPlus na produkciji (na testu se gasi već u fazi D).
Pre plana pročitaj u docs/spec.pdf pravila TN-04 – TN-08, PN-03 i odluku docs/odluke/003-faze-projekta.md.
Gotovo kad: build stiže u TestFlight i Google Play interno testiranje, a probni događaj iz RevenueCat-a obrađen je na produkciji.
Nadogradi tok iz 57a. Ključevi za potpisivanje idu samo u GitHub Secrets. Beta.AllUsersPlus se gasi promenom u bazi, bez izmene koda; u planu napiši kada se gasi i šta tada vide postojeće korisnice. Ništa ne objavljuj bez moje potvrde.

Prati AGENTS.md i docs/ucenje/00-arhitektura.md. Prvo mi pokaži plan (entiteti, endpointi, fajlovi, testovi), pa sačekaj moje odobrenje. Svako pravilo iz specifikacije mora imati test sa šifrom u nazivu. Na kraju: dotnet test prolazi, unos u DEVLOG i lekcija u docs/ucenje/.
```

## Ručni koraci P01–P16

Ovo radiš ručno, bez agenta (spisak P01–P16 je u docs/TASKS.md). Agent ti može pomoći da proveriš podešavanja, ali naloge i ugovore otvaraš ti.
