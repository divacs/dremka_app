# Dremka – lista taskova

Svaki korak = jedan task za Claude agenta = jedan PR.
Šifre u zagradama (npr. BE-03) su pravila iz `docs/spec.pdf`.
🖐 = ručni korak (radim ja, ne agent). Na kraju svakog koraka Claude dopisuje unos u `docs/DEVLOG.md`.

Status: `[ ]` nije počelo · `[~]` u radu · `[x]` gotovo

## Faze i zašto ovim redom

| Faza | Šta dobijamo |
|---|---|
| **A – Backend** | ceo API bez push-a i plaćanja; notifikacije idu mejlom i u aplikaciju |
| **B – Web frontend** | Angular PWA i admin panel |
| **C – Deploy 1** | web verzija na serveru, dostupna za probu |
| **D – Mobilno, push i plaćanje** | iOS i Android, lokalni podsetnici, push, pretplate |
| **E – Deploy 2 i objava** | produkcioni ključevi i objava u prodavnicama |

- **Web pre mobilnog:** mobilna aplikacija je isti Angular kod u Capacitor-u, pa se greške prvo ispravljaju tamo gde je to najbrže.
- **Deploy pre plaćanja:** webhook-ovi traže javnu adresu, a aplikacija može da se proba i pre firme i naloga u prodavnicama.
- **Push tek uz mobilno:** Firebase i uređaji za probu su potrebni tek kad postoji mobilna aplikacija.
- **Dok plaćanje ne proradi, svi imaju Plus** (`Beta.AllUsersPlus`, task 40), pa se sve funkcije probaju bez plaćanja.

Brojevi taskova su ostali stari zbog DEVLOG-a i lekcija, pa **ne idu redom: prati redosled u ovom fajlu.** Obrazloženje: [odluka 003](odluke/003-faze-projekta.md).

---

## FAZA A – BACKEND (bez push-a i plaćanja)

.NET 10, EF Core, PostgreSQL, Identity, MailKit, Hangfire.

### Osnova
- [x] **01 Struktura rešenja** – Api/Application/Domain/Infrastructure/Tests, docker-compose sa PostgreSQL i Mailpit, `/health`. *Gotovo kad:* `docker compose up` + `dotnet run` rade, `/health` vraća 200.
- [ ] **02 EF Core i PostgreSQL** – AppDbContext, bazni entitet (Id, CreatedAt, UpdatedAt), snake_case, prva migracija (OP-02). *Gotovo kad:* migracija prolazi na praznu bazu.
- [ ] **03 Greške, logovanje, OpenAPI** – ProblemDetails, FluentValidation, Serilog, OpenAPI + Swagger UI. *Gotovo kad:* loš zahtev vraća 400 sa listom grešaka.
- [ ] **04 Lokalizacija SR/EN** (UN-07, OP-03). *Gotovo kad:* ista greška stiže na SR ili EN.
- [ ] **05 Testna infrastruktura** – xUnit, Testcontainers, WebApplicationFactory. *Gotovo kad:* primer integracionog testa prolazi.
- [ ] **06 Hangfire** – PostgreSQL storage, dashboard samo za admina. *Gotovo kad:* probni posao se izvrši.
- [ ] **07 AppSetting** – podesive vrednosti sa kešom (OP-01). *Gotovo kad:* promena u bazi deluje bez restarta.

### Nalog, privatnost, beba
- [ ] **08 Identity i prijava** – registracija, prijava, JWT + refresh rotacija, odjava sa svih uređaja, rate limiting (UN-01). *Gotovo kad:* ceo tok pokriven testovima.
- [ ] **09 Mejlovi (MailKit)** – šabloni SR/EN, slanje kroz Hangfire, EmailLog, potvrda mejla, reset lozinke (ML-01 – ML-03). *Gotovo kad:* mejl stiže u Mailpit.
- [ ] **10 Pristanci** – LegalDocument, Consent (samo dodavanje), C1–C5 (PR-01 – PR-06). *Gotovo kad:* nova verzija uslova traži ponovni pristanak.
- [ ] **11 Profil bebe i uzrast** – hronološki i korigovani uzrast (UZ-01 – UZ-07, PR-07). *Gotovo kad:* granični slučajevi pokriveni testovima.
- [ ] **12 Staratelji** – pozivi, uloge, prenos vlasništva (UN-02 – UN-06). *Gotovo kad:* tuđa beba vraća 404.
- [ ] **13 Izvoz podataka** (PR-08). *Gotovo kad:* JSON sadrži sve podatke korisnice.
- [ ] **14 Brisanje naloga i bebe** – 7 dana, trajno brisanje, neaktivni nalozi (BR-01 – BR-06). *Gotovo kad:* posle brisanja ništa ne ostaje osim anonimnog zapisa.

### Beleženje
- [ ] **15 Norme po uzrastu** – AgeNorm + seed (NO-01 – NO-05). *Gotovo kad:* svaki dan 0–36 m ima tačno jednu normu.
- [ ] **16 Beleženje sna** – SleepEntry, NightWaking (BE-01 – BE-06, BE-09). *Gotovo kad:* svako pravilo ima test.
- [ ] **17 Podoji i flašica** (BE-07, PO-04, PO-05). *Gotovo kad:* posle leve se predlaže desna.
- [ ] **18 Katalog namirnica i obroci** – Food (seed SR/EN), MealEntry, BabyFood (HR-05, HR-09). *Gotovo kad:* 3 obroka bez reakcije = „uvedena“.
- [ ] **19 Dnevnik i beleške** – JournalEntry, CustomTag, „Za pedijatra“, bez fajlova (DN-01 – DN-14). *Gotovo kad:* pretraga i filteri rade.
- [ ] **20 Ekran „Danas“** – vremenska linija „dana bebe“. *Gotovo kad:* dan počinje jutarnjim buđenjem.
- [ ] **21 Sinhronizacija bez interneta** (BE-08). *Gotovo kad:* kasnija izmena pobeđuje, starija je u istoriji.
- [ ] **22 Statistika** 7/30/90 dana. *Gotovo kad:* brojevi = ručno izračunat primer.

### Predviđanje, saveti, notifikacije
- [ ] **23 Osnovno predviđanje** – čist domenski servis (algoritam 7.1). *Gotovo kad:* tabelarni testovi za sve korake.
- [ ] **24 Lično prilagođavanje** (PD-01 – PD-06, DN-07). *Gotovo kad:* < 5 uzoraka = norma.
- [ ] **25 Noćni san i poslednja dremka** (PD-07 – PD-10).
- [ ] **26 Saveti** – Tip, TipDelivery (SA-01 – SA-04). *Gotovo kad:* bira se savet višeg prioriteta.
- [ ] **28a Serverske notifikacije: mejl i u aplikaciji** – N-03, N-05 – N-11 i N-13 – N-16 kao Hangfire poslovi, preko interfejsa `INotificationSender` sa kanalima „mejl“ i „u aplikaciji“; tabela `Notification`, endpoint za listu i označavanje pročitanog. N-12 je u tasku 45, N-04 u D-LN, push kanal u 28c. *Gotovo kad:* svaka ima test okidanja, a nov kanal može da se doda bez izmene poslova.
- [ ] **28b Beleženje kad zatreba i nedeljni pregled** – aktivno beleženje (24 h), prikaz sadržaja bez unosa, „dani sa podacima“ u učenju ritma, WeekContent + seed, N-16 ponedeljkom u 10:00 (BZ-01 – BZ-07, NV-01 – NV-05). *Gotovo kad:* bez zapisa nema predviđanja ni N-01 – N-03, dani bez podataka ne spuštaju prosek, prvi zapis posle pauze odmah pali predviđanje.

### Predaja smene
- [ ] **29 Deljeni link** (PS-01 – PS-10, DN-04, OD-10, VA-06). *Gotovo kad:* istekao link ne vraća podatke.

### Dohrana, podoji, zdravlje
- [ ] **30 Faze dohrane** (HR-01 – HR-04, HR-06, HR-08, HR-10). *Gotovo kad:* med se ne može uvesti pre 12 m bez potvrde.
- [ ] **31 Hrana i san** (HR-07). *Gotovo kad:* razlika < 20 % se ne prikazuje.
- [ ] **32 Plan odvikavanja od podoja** – WeaningPlan, WeaningStep (OD-01 – OD-10). *Gotovo kad:* tempo brži od 3 dana se odbija, „bolno“ pauzira plan.
- [ ] **33 Vakcine i režim bolesti** – VaccineSchedule, VaccineEvent, DayMode (VA-01 – VA-07, DN-06). *Gotovo kad:* dani u režimu ne ulaze u učenje.

### Napredne funkcije sna
- [ ] **34 Signali umora** (SU-01 – SU-08). *Gotovo kad:* „pouzdan“ tek posle 5 pojavljivanja i 60 %.
- [ ] **35 Kratke dremke i prepoznavanje prelaza** (KD-01 – KD-04, PZ-01 – PZ-03).
- [ ] **36 Režim prelaza** – mašina stanja (PZ-04 – PZ-09). *Gotovo kad:* svaki prelaz stanja ima test.
- [ ] **37 Režim vrtića** – KindergartenPlan (VR-01 – VR-10). *Gotovo kad:* plan pomeranja tačno izračunat za primer vrtića 11:30–13:30.
- [ ] **38 Plan dana unazad** (PU-01 – PU-05). *Gotovo kad:* pokriven i slučaj bez izvodljivog plana.

### Razvoj
- [ ] **39 Miljokazi razvoja** – Milestone, BabyMilestone, seed primera (MR-01 – MR-11). *Gotovo kad:* nigde se ne vraća „kasni“, kartica za pedijatra se pravi samo jednom.
- [ ] **39b Skokovi i nemirni periodi** – DevPeriod, seed 6 perioda, kartica „Nemirniji dani?“ iz podataka, oznaka „Nemiran period“ (SK-01 – SK-06). *Gotovo kad:* nema notifikacija koje najavljuju period, test pokriva prag od 30 %.

### Paketi i prava
- [ ] **40 Paketi i prava** – Plan, Entitlement, policy `Tier.*`, ograničenja besplatnog paketa, AppSetting `Beta.AllUsersPlus` (podrazumevano `true`): dok je uključen, svi korisnici imaju Plus (PL-01 – PL-03, TN-01, TN-02). *Gotovo kad:* uz isključen `Beta.AllUsersPlus` besplatna dobija 403, a Plus 200; uz uključen svi dobijaju 200, a prekidač se menja bez izmene koda.

### Admin (backend)
- [ ] **49 Admin prijava, 2FA, AuditLog** (AD-01 – AD-03).
- [ ] **50 Admin: korisnici** (AD-04 – AD-08).
- [ ] **52 Admin: sadržaj** – norme, saveti, namirnice, vakcine, miljokazi, nemirni periodi, nedeljni pregled, pravni tekstovi, šabloni (AD-14, AD-15, MR-11).
- [ ] **54a Admin: slanje poruka mejlom i u aplikaciji** – grupe primalaca, SR/EN, test poruka, zakazivanje, ograničenje, odjava, statistika (AD-16 – AD-19, AD-21 – AD-23, bez push delova). *Gotovo kad:* poruka stiže izabranoj grupi mejlom i u aplikaciju, a odjavljene ne dobijaju novosti.
- [ ] **55 Admin: pregled brojki** (18.2). Brojke o plaćanju se popunjavaju tek od faze D.

### Izveštaji
- [ ] **56 PDF izveštaji** – za pedijatra i „Prvi put…“ uspomena (QuestPDF, proveriti licencu).

---

## FAZA B – WEB FRONTEND (Angular PWA + admin)

N-01 i N-02 na webu postoje samo u otvorenoj aplikaciji, bez push-a.

- [ ] **F01** Struktura Angular projekta, PWA, Transloco SR/EN, tema (stil iz Instagram objava: Nunito, noć/zora/sumrak/krem)
- [ ] **F02** Prijava, registracija, pristanci, profil bebe
- [ ] **F03** Ekran „Danas“: linija dana, predviđanje, brza dugmad, noćni režim; lista obaveštenja iz 28a, a N-01 i N-02 se prikazuju u otvorenoj aplikaciji
- [ ] **F04** Beleženje sna, podoja, obroka, signala, beleški
- [ ] **F05** Ekran „Uzrast“: norme, saveti, kratke dremke
- [ ] **F06** Dnevnik, „Za pedijatra“, „Prvi put…“
- [ ] **F07** Hrana: faze, katalog, dnevnik namirnica, plan odvikavanja
- [ ] **F08** Režim prelaza, režim vrtića, plan dana unazad, signali umora
- [ ] **F09** Vakcine, režim bolesti, miljokazi, skokovi
- [ ] **F09b** „Danas“ bez beleženja i kartica „Ova nedelja“, prečica „Za pedijatra“ sa „+ Pitanje“ i dugme „Pitaj pedijatra“ na sadržaju (DN-14)
- [ ] **F10** Predaja smene: pravljenje linka + javna stranica za baku
- [ ] **F11** Podešavanja, privatnost, izvoz, brisanje naloga
- [ ] **F14** Admin panel (posebna Angular aplikacija); ekrani za 51, 53 i 54b dodaju se u fazi D

---

## FAZA C – DEPLOY 1

API, web i admin panel na serveru u EU. Pre prvih pravih korisnica moraju biti gotovi P14 i P15.

- [ ] **57a Deploy 1: API i web** – Docker, GitHub Actions, test i produkciono okruženje u EU za API, web i admin panel, dnevni backup (BR-03), HTTPS, praćenje grešaka. *Gotovo kad:* merge u `master` objavljuje na test, produkcija ide uz ručnu potvrdu, a vraćanje baze iz backup-a je isprobano.

---

## FAZA D – MOBILNO, PUSH I PLAĆANJE

Pre početka pokreni P01 – P12: nalozi i ugovori traju nedeljama, a potrebni su za iOS build, push i probu plaćanja.

### Mobilna aplikacija
- [ ] **F13** Capacitor: iOS i Android build (lokalni podsetnici su u D-LN, push u 27). *Gotovo kad:* aplikacija radi na iPhone-u i Androidu.
- [ ] **D-LN Lokalni podsetnici za san** – Capacitor Local Notifications: N-01 i N-02, budilnik N-04, i N-03 i N-05 koje na telefonu preuzima od servera (NT-01, NT-03, NT-04, PD-10). Zakazuje ih telefon. *Gotovo kad:* podsetnik stiže bez interneta, a novi zapis sna poništava stari i zakazuje sledeći.

### Push
- [ ] **27 Push notifikacije** – DeviceToken, FirebaseAdmin (FCM), tihi sati, limit, i registracija uređaja u Capacitor aplikaciji (PN-01 – PN-04, NT-01 – NT-04). *Gotovo kad:* probna poruka stiže na iPhone i Android, a u tihim satima se ne šalje.
- [ ] **28c Push kanal za serverske notifikacije** – nova implementacija `INotificationSender` preko push servisa iz taska 27 (NT-01 – NT-04, PN-03, PN-04). N-03 i N-05 ne idu kao push, jer ih na telefonu zakazuje D-LN. *Gotovo kad:* push stiže, a nijedan posao iz 28a nije menjan.
- [ ] **54b Admin: slanje push poruka** – push kao treći kanal, tihi sati, statistika za push, otvaranje ekrana na dodir (AD-18, AD-20, AD-21, AD-23, AD-24), i izbor kanala na ekranu u admin panelu. *Gotovo kad:* poruka zakazana u tihim satima stiže posle njih.

### Plaćanje (razvoj i testovi u sandbox-u)
- [ ] **41 RevenueCat API klijent** (TN-04). *Gotovo kad:* test sa mock serverom prolazi.
- [ ] **42 Webhook prijemnik** – BillingEvent, idempotentnost (TN-07). *Gotovo kad:* isti događaj 2× = jedna obrada.
- [ ] **43 Ažuriranje prava** – stanja trial/active/grace/canceled/expired/lifetime (TN-09, PL-12, PL-12a, PL-14).
- [ ] **44 Noćna provera** (TN-08).
- [ ] **45 Proba ističe** – N-12 + mejl (PL-07).
- [ ] **46 Upravljanje pretplatom** – link ka prodavnici / Paddle portalu (PL-13).
- [ ] **47 Brisanje naloga i pretplata** (PL-18, AD-07).
- [ ] **48 Istek i vraćanje na besplatno** (PL-15, PL-16). *Gotovo kad:* ništa se ne briše.
- [ ] **51 Admin: poklon pretplata** – preko RevenueCat promotivnog prava (AD-05). Uključuje i ekran u admin panelu.
- [ ] **53 Admin: paketi, cene, promo kodovi** (AD-09 – AD-13). Uključuje i ekran u admin panelu.
- [ ] **F12** Pretplate: RevenueCat (Capacitor + web/Paddle), ekran sa paketima, `*ifTier` (F1–F7 iz plana plaćanja)

---

## FAZA E – DEPLOY 2 I OBJAVA

### Deploy 2
- [ ] **57b Deploy 2: mobilno i plaćanje** – potpisani iOS i Android build kroz GitHub Actions, produkcioni ključevi (Firebase, RevenueCat, Paddle), webhook na produkciji, gašenje `Beta.AllUsersPlus` na produkciji (na testu se gasi već u fazi D). *Gotovo kad:* build stiže u TestFlight i Google Play interno testiranje, a probni događaj iz RevenueCat-a obrađen je na produkciji.

### Pre objave (ručno)
- [ ] 🖐 **P01** Registracija firme i devizni račun *(traje 1–2 meseca; pokrenuti pre faze D)*
- [ ] 🖐 **P02** Apple Developer nalog (D-U-N-S) + Small Business Program *(pokrenuti pre faze D, treba za F13 i push)*
- [ ] 🖐 **P03** Apple ugovori, banka, porezi *(pokrenuti pre faze D, treba za probu plaćanja)*
- [ ] 🖐 **P04** Google Play Console + platni profil *(pokrenuti pre faze D, treba za probu plaćanja)*
- [ ] 🖐 **P05** Paddle nalog i odobrenje domena *(pokrenuti pre faze D, treba za probu plaćanja)*
- [ ] 🖐 **P06–P08** Proizvodi u App Store-u, Google Play-u i Paddle-u *(pokrenuti pre faze D, treba za probu plaćanja)*
- [ ] 🖐 **P09–P11** RevenueCat: aplikacije, prava, ponude, webhook, ključevi *(pokrenuti pre faze D, treba za probu plaćanja)*
- [ ] 🖐 **P12** Sandbox testeri *(pokrenuti pre faze D, treba za probu plaćanja)*
- [ ] 🖐 **P13** Završni test plaćanja – 9 slučajeva na iPhone-u, Androidu i webu
- [ ] 🖐 **P14** Stručni pregled sadržaja (pedijatar): norme, saveti, dohrana, miljokazi *(obavezno pre prvih pravih korisnica, dakle i pre javnog puštanja weba posle 57a)*
- [ ] 🖐 **P15** Pravni pregled: politika privatnosti, uslovi, pristanak *(obavezno pre prvih pravih korisnica, dakle i pre javnog puštanja weba posle 57a)*
- [ ] 🖐 **P16** Objava u prodavnicama
