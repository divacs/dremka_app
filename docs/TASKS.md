# Dremka – lista taskova

Redosled: **prvo ceo backend, pa ceo frontend.** Svaki korak = jedan task za Claude agenta = jedan PR.
Šifre u zagradama (npr. BE-03) su pravila iz `docs/spec.pdf`.
🖐 = ručni korak (radim ja, ne agent). Na kraju svakog koraka Claude dopisuje unos u `docs/DEVLOG.md`.

Status: `[ ]` nije počelo · `[~]` u radu · `[x]` gotovo

---

## DEO 1 – BACKEND (.NET 10, EF Core, PostgreSQL, Identity, MailKit, Hangfire)

### Faza 0 – Osnova
- [x] **01 Struktura rešenja** – Api/Application/Domain/Infrastructure/Tests, docker-compose sa PostgreSQL i Mailpit, `/health`. *Gotovo kad:* `docker compose up` + `dotnet run` rade, `/health` vraća 200.
- [ ] **02 EF Core i PostgreSQL** – AppDbContext, bazni entitet (Id, CreatedAt, UpdatedAt), snake_case, prva migracija (OP-02). *Gotovo kad:* migracija prolazi na praznu bazu.
- [ ] **03 Greške, logovanje, OpenAPI** – ProblemDetails, FluentValidation, Serilog, OpenAPI + Swagger UI. *Gotovo kad:* loš zahtev vraća 400 sa listom grešaka.
- [ ] **04 Lokalizacija SR/EN** (UN-07, OP-03). *Gotovo kad:* ista greška stiže na SR ili EN.
- [ ] **05 Testna infrastruktura** – xUnit, Testcontainers, WebApplicationFactory. *Gotovo kad:* primer integracionog testa prolazi.
- [ ] **06 Hangfire** – PostgreSQL storage, dashboard samo za admina. *Gotovo kad:* probni posao se izvrši.
- [ ] **07 AppSetting** – podesive vrednosti sa kešom (OP-01). *Gotovo kad:* promena u bazi deluje bez restarta.

### Faza 1 – Nalog, privatnost, beba
- [ ] **08 Identity i prijava** – registracija, prijava, JWT + refresh rotacija, odjava sa svih uređaja, rate limiting (UN-01). *Gotovo kad:* ceo tok pokriven testovima.
- [ ] **09 Mejlovi (MailKit)** – šabloni SR/EN, slanje kroz Hangfire, EmailLog, potvrda mejla, reset lozinke (ML-01 – ML-03). *Gotovo kad:* mejl stiže u Mailpit.
- [ ] **10 Pristanci** – LegalDocument, Consent (samo dodavanje), C1–C5 (PR-01 – PR-06). *Gotovo kad:* nova verzija uslova traži ponovni pristanak.
- [ ] **11 Profil bebe i uzrast** – hronološki i korigovani uzrast (UZ-01 – UZ-07, PR-07). *Gotovo kad:* granični slučajevi pokriveni testovima.
- [ ] **12 Staratelji** – pozivi, uloge, prenos vlasništva (UN-02 – UN-06). *Gotovo kad:* tuđa beba vraća 404.
- [ ] **13 Izvoz podataka** (PR-08). *Gotovo kad:* JSON sadrži sve podatke korisnice.
- [ ] **14 Brisanje naloga i bebe** – 7 dana, trajno brisanje, neaktivni nalozi (BR-01 – BR-06). *Gotovo kad:* posle brisanja ništa ne ostaje osim anonimnog zapisa.

### Faza 2 – Beleženje
- [ ] **15 Norme po uzrastu** – AgeNorm + seed (NO-01 – NO-05). *Gotovo kad:* svaki dan 0–36 m ima tačno jednu normu.
- [ ] **16 Beleženje sna** – SleepEntry, NightWaking (BE-01 – BE-06, BE-09). *Gotovo kad:* svako pravilo ima test.
- [ ] **17 Podoji i flašica** (BE-07, PO-04, PO-05). *Gotovo kad:* posle leve se predlaže desna.
- [ ] **18 Katalog namirnica i obroci** – Food (seed SR/EN), MealEntry, BabyFood (HR-05, HR-09). *Gotovo kad:* 3 obroka bez reakcije = „uvedena“.
- [ ] **19 Dnevnik i beleške** – JournalEntry, CustomTag, „Za pedijatra“, bez fajlova (DN-01 – DN-14). *Gotovo kad:* pretraga i filteri rade.
- [ ] **20 Ekran „Danas“** – vremenska linija „dana bebe“. *Gotovo kad:* dan počinje jutarnjim buđenjem.
- [ ] **21 Sinhronizacija bez interneta** (BE-08). *Gotovo kad:* kasnija izmena pobeđuje, starija je u istoriji.
- [ ] **22 Statistika** 7/30/90 dana. *Gotovo kad:* brojevi = ručno izračunat primer.

### Faza 3 – Predviđanje, saveti, notifikacije
- [ ] **23 Osnovno predviđanje** – čist domenski servis (algoritam 7.1). *Gotovo kad:* tabelarni testovi za sve korake.
- [ ] **24 Lično prilagođavanje** (PD-01 – PD-06, DN-07). *Gotovo kad:* < 5 uzoraka = norma.
- [ ] **25 Noćni san i poslednja dremka** (PD-07 – PD-10).
- [ ] **26 Saveti** – Tip, TipDelivery (SA-01 – SA-04). *Gotovo kad:* bira se savet višeg prioriteta.
- [ ] **27 Push notifikacije** – DeviceToken, FirebaseAdmin, tihi sati, limit (PN-01 – PN-04, NT-01 – NT-04).
- [ ] **28 Serverske notifikacije** – N-03, N-05 do N-16 kao Hangfire poslovi. *Gotovo kad:* svaka ima test okidanja.
- [ ] **28b Beleženje kad zatreba i nedeljni pregled** – aktivno beleženje (24 h), prikaz sadržaja bez unosa, „dani sa podacima“ u učenju ritma, WeekContent + seed, N-16 ponedeljkom u 10:00 (BZ-01 – BZ-07, NV-01 – NV-05). *Gotovo kad:* bez zapisa nema predviđanja ni N-01 – N-03, dani bez podataka ne spuštaju prosek, prvi zapis posle pauze odmah pali predviđanje.

### Faza 4 – Predaja smene
- [ ] **29 Deljeni link** (PS-01 – PS-10, DN-04, OD-10, VA-06). *Gotovo kad:* istekao link ne vraća podatke.

### Faza 5 – Dohrana, podoji, zdravlje
- [ ] **30 Faze dohrane** (HR-01 – HR-04, HR-06, HR-08, HR-10). *Gotovo kad:* med se ne može uvesti pre 12 m bez potvrde.
- [ ] **31 Hrana i san** (HR-07). *Gotovo kad:* razlika < 20 % se ne prikazuje.
- [ ] **32 Plan odvikavanja od podoja** – WeaningPlan, WeaningStep (OD-01 – OD-10). *Gotovo kad:* tempo brži od 3 dana se odbija, „bolno“ pauzira plan.
- [ ] **33 Vakcine i režim bolesti** – VaccineSchedule, VaccineEvent, DayMode (VA-01 – VA-07, DN-06). *Gotovo kad:* dani u režimu ne ulaze u učenje.

### Faza 6 – Napredne funkcije sna
- [ ] **34 Signali umora** (SU-01 – SU-08). *Gotovo kad:* „pouzdan“ tek posle 5 pojavljivanja i 60 %.
- [ ] **35 Kratke dremke i prepoznavanje prelaza** (KD-01 – KD-04, PZ-01 – PZ-03).
- [ ] **36 Režim prelaza** – mašina stanja (PZ-04 – PZ-09). *Gotovo kad:* svaki prelaz stanja ima test.
- [ ] **37 Režim vrtića** – KindergartenPlan (VR-01 – VR-10). *Gotovo kad:* plan pomeranja tačno izračunat za primer vrtića 11:30–13:30.
- [ ] **38 Plan dana unazad** (PU-01 – PU-05). *Gotovo kad:* pokriven i slučaj bez izvodljivog plana.

### Faza 7 – Razvoj
- [ ] **39 Miljokazi razvoja** – Milestone, BabyMilestone, seed primera (MR-01 – MR-11). *Gotovo kad:* nigde se ne vraća „kasni“, kartica za pedijatra se pravi samo jednom.
- [ ] **39b Skokovi i nemirni periodi** – DevPeriod, seed 6 perioda, kartica „Nemirniji dani?“ iz podataka, oznaka „Nemiran period“ (SK-01 – SK-06). *Gotovo kad:* nema notifikacija koje najavljuju period, test pokriva prag od 30 %.

### Faza 8 – Pretplate (kod se piše i testira u sandbox-u, bez firme)
- [ ] **40 Paketi i prava** – Plan, Entitlement, policy `Tier.*`, ograničenja besplatnog paketa (PL-01 – PL-03, TN-01, TN-02). *Gotovo kad:* besplatna dobija 403, Plus 200.
- [ ] **41 RevenueCat API klijent** (TN-04). *Gotovo kad:* test sa mock serverom prolazi.
- [ ] **42 Webhook prijemnik** – BillingEvent, idempotentnost (TN-07). *Gotovo kad:* isti događaj 2× = jedna obrada.
- [ ] **43 Ažuriranje prava** – stanja trial/active/grace/canceled/expired/lifetime (TN-09, PL-12, PL-12a, PL-14).
- [ ] **44 Noćna provera** (TN-08).
- [ ] **45 Proba ističe** – N-12 + mejl (PL-07).
- [ ] **46 Upravljanje pretplatom** – link ka prodavnici / Paddle portalu (PL-13).
- [ ] **47 Brisanje naloga i pretplata** (PL-18, AD-07).
- [ ] **48 Istek i vraćanje na besplatno** (PL-15, PL-16). *Gotovo kad:* ništa se ne briše.

### Faza 9 – Admin (backend)
- [ ] **49 Admin prijava, 2FA, AuditLog** (AD-01 – AD-03).
- [ ] **50 Admin: korisnici** (AD-04 – AD-08).
- [ ] **51 Admin: poklon pretplata** – preko RevenueCat promotivnog prava (AD-05).
- [ ] **52 Admin: sadržaj** – norme, saveti, namirnice, vakcine, miljokazi, nemirni periodi, nedeljni pregled, pravni tekstovi, šabloni (AD-14, AD-15, MR-11).
- [ ] **53 Admin: paketi, cene, promo kodovi** (AD-09 – AD-13).
- [ ] **54 Admin: slanje poruka** (AD-16 – AD-24).
- [ ] **55 Admin: pregled brojki** (18.2).

### Faza 10 – Izveštaji i puštanje
- [ ] **56 PDF izveštaji** – za pedijatra i „Prvi put…“ uspomena (QuestPDF, proveriti licencu).
- [ ] **57 Deploy** – Docker, GitHub Actions, test okruženje u EU, dnevni backup (BR-03). *Savet:* uradi ovo ranije (posle koraka 14), da frontend kolega ima API na kom radi.

---

## DEO 2 – FRONTEND (Angular PWA + Capacitor)

Radi se posle backenda (ili paralelno, ako frontend kolega krene ranije na osnovu OpenAPI dokumentacije).

- [ ] **F01** Struktura Angular projekta, PWA, Transloco SR/EN, tema (stil iz Instagram objava: Nunito, noć/zora/sumrak/krem)
- [ ] **F02** Prijava, registracija, pristanci, profil bebe
- [ ] **F03** Ekran „Danas“: linija dana, predviđanje, brza dugmad, noćni režim
- [ ] **F04** Beleženje sna, podoja, obroka, signala, beleški
- [ ] **F05** Ekran „Uzrast“: norme, saveti, kratke dremke
- [ ] **F06** Dnevnik, „Za pedijatra“, „Prvi put…“
- [ ] **F07** Hrana: faze, katalog, dnevnik namirnica, plan odvikavanja
- [ ] **F08** Režim prelaza, režim vrtića, plan dana unazad, signali umora
- [ ] **F09** Vakcine, režim bolesti, miljokazi, skokovi
- [ ] **F09b** „Danas“ bez beleženja i kartica „Ova nedelja“, prečica „Za pedijatra“ sa „+ Pitanje“ i dugme „Pitaj pedijatra“ na sadržaju (DN-14)
- [ ] **F10** Predaja smene: pravljenje linka + javna stranica za baku
- [ ] **F11** Podešavanja, privatnost, izvoz, brisanje naloga
- [ ] **F12** Pretplate: RevenueCat (Capacitor + web/Paddle), ekran sa paketima, `*ifTier` (F1–F7 iz plana plaćanja)
- [ ] **F13** Capacitor: iOS i Android build, lokalne i push notifikacije
- [ ] **F14** Admin panel (posebna Angular aplikacija)

---

## DEO 3 – PRE OBJAVE (ručno)

- [ ] 🖐 **P01** Registracija firme i devizni račun *(pokrenuti 1–2 meseca pre objave)*
- [ ] 🖐 **P02** Apple Developer nalog (D-U-N-S) + Small Business Program
- [ ] 🖐 **P03** Apple ugovori, banka, porezi
- [ ] 🖐 **P04** Google Play Console + platni profil
- [ ] 🖐 **P05** Paddle nalog i odobrenje domena
- [ ] 🖐 **P06–P08** Proizvodi u App Store-u, Google Play-u i Paddle-u
- [ ] 🖐 **P09–P11** RevenueCat: aplikacije, prava, ponude, webhook, ključevi
- [ ] 🖐 **P12** Sandbox testeri
- [ ] 🖐 **P13** Završni test plaćanja – 9 slučajeva na iPhone-u, Androidu i webu
- [ ] 🖐 **P14** Stručni pregled sadržaja (pedijatar): norme, saveti, dohrana, miljokazi
- [ ] 🖐 **P15** Pravni pregled: politika privatnosti, uslovi, pristanak
- [ ] 🖐 **P16** Objava u prodavnicama
