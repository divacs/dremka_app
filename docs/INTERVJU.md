# Dremka – priprema za intervju

Popunjavam postepeno, posle svake faze. Cilj: da za 2 minuta ispričam projekat i da imam spremne odgovore na teža tehnička pitanja.

## 1. Predstavljanje za 30 sekundi
> Napravila sam Dremku, aplikaciju za praćenje sna i ishrane bebe na srpskom i engleskom. Radila sam ceo backend u .NET-u 10 sa PostgreSQL-om: od prijave i zaštite podataka o zdravlju, preko algoritma koji predviđa kada je beba spremna za san, do pretplata preko App Store-a, Google Play-a i web plaćanja.

*(prilagodi kad završiš)*

## 2. Arhitektura (nacrtaj na papiru za 1 minut)
- Klijenti: Angular PWA i mobilna aplikacija (Capacitor)
- .NET 10 API → PostgreSQL
- Hangfire za pozadinske poslove (mejlovi, notifikacije, brisanje naloga)
- Spoljni servisi: Firebase (push), MailKit/SMTP (mejl), RevenueCat + Apple/Google/Paddle (plaćanje)
- Admin panel kao posebna Angular aplikacija na istom API-ju

## 3. Najzanimljiviji tehnički izazovi (priče po STAR modelu)
Za svaku: **Situacija – Zadatak – Akcija – Rezultat**

| Tema | Šta da ispričam | Korak |
|---|---|---|
| Algoritam predviđanja dremke | Kako se iz norme i ličnih podataka bebe računa prozor; zašto je čist servis bez baze; testovi | 23–25 |
| Plaćanje na tri platforme | Jedan izvor istine (tabela Entitlement), webhook kao okidač, idempotentnost, noćna provera | 40–48 |
| Privatnost i GDPR | Odvojeni pristanci, log pristanaka, brisanje u 7 dana, admin ne vidi podatke o bebama | 10, 14, 50 |
| Rad bez interneta | ID sa klijenta, rešavanje sukoba dva staratelja | 21 |
| Deljeni link bez naloga | Heš tokena, istek, rate limiting | 29 |
| Vremenske zone i „dan bebe“ | Zašto dan ne počinje u ponoć | 20 |

*(posle svakog koraka dopiši 2–3 rečenice u odgovarajući red)*

## 4. Pitanja koja će verovatno postaviti

> Odgovori su napisani po planu i dopunjuju se stvarnim detaljima iz koda kako taskovi budu gotovi. Oznaka **Urađeno** znači da kod postoji, a **Plan** da tek dolazi. Na intervjuu kao gotovo predstavi samo ono što jeste gotovo.

<details><summary>Zašto modularni monolit, a ne mikroservisi?</summary>

**Urađeno (task 01), detalji u lekciji 00.** Projekat razvija jedna osoba, sa jednom bazom i jednim deploy-em. Mikroservisi bi doneli mrežne pozive, više baza i teže traženje grešaka, a njihova glavna prednost, nezavisan rad više timova, ovde ne postoji.

Granice ipak postoje: slojevi su `Dremka.Domain`, `Dremka.Application`, `Dremka.Infrastructure` i `Dremka.Api`, a funkcije se odvajaju folderima. `ArchitectureTests` proverava da zavisnosti idu samo ka unutra. Ako neki deo jednog dana mora da se izdvoji, to je lakše nego iz neuređenog koda.

</details>

<details><summary>Zašto bez MediatR-a i bez generičkog repository-ja?</summary>

**MediatR, urađeno (task 01).** Od 2025. ima komercijalnu licencu, a meni treba mali deo onoga što nudi. Imam dva interfejsa, `ICommandHandler<,>` i `IQueryHandler<,>`, a metoda `AddHandlersFrom` pronalazi handlere i registruje ih kao `Scoped`. Endpoint traži tačno određen handler, pa se u kodu vidi ko koga zove. Cena: zajedničko ponašanje, npr. logovanje oko svakog handlera, moram sama da dodam.

**Repository, plan (task 02).** EF Core `DbContext` već jeste unit of work, a `DbSet<T>` repository. Generički sloj preko njega sakrio bi `Include` i projekcije. Application će koristiti interfejs `IAppDbContext`, pa neće zavisiti od Infrastructure-a.

</details>

<details><summary>Zašto Minimal API, a ne kontroleri?</summary>

**Urađeno za `/health` (task 01), ostalo po planu. Detalji u lekciji 00, deo 4.6.** Endpoint treba samo da primi zahtev, pozove handler i pretvori `Result` u HTTP odgovor. Za to je Minimal API dovoljan, sa manje koda, a Microsoft ga preporučuje za nove projekte. Svaka funkcija ima svoj fajl, kao `HealthEndpoints` sa metodom `MapHealthEndpoints()`.

Autorizacija, DI, OpenAPI i middleware rade u oba pristupa. Kontrolere bih izabrala u timu koji ih već koristi ili kad su potrebni MVC filteri i napredno vezivanje modela. Pošto je logika u handlerima, prelazak bi promenio samo tanak spoljni sloj.

</details>

<details><summary>Kako sprečavaš da se isti webhook obradi dvaput?</summary>

**Plan (taskovi 42–44).** Polazim od toga da će isti događaj sigurno stići više puta, jer pošiljalac ponavlja slanje kad ne dobije odgovor.

1. **Inbox:** endpoint proveri potpis, upiše događaj u tabelu `BillingEvent` i odmah vrati 200.
2. **Jedinstveni indeks** na ID-u događaja: drugi upis baza odbija, čak i kad dva zahteva stignu istovremeno. Provera „da li već postoji“ u kodu za to nije dovoljna. I za duplikat se vraća 200, da pošiljalac prestane da ponavlja.
3. **Hangfire i transakcija:** Hangfire može ponovo da pokrene isti posao. Zato se promena prava i oznaka „obrađeno“ čuvaju u istoj transakciji: uspeju obe ili nijedna.
4. **Test:** isti događaj pošaljem dva puta i proverim da postoji jedan zapis i jedna obrada.
5. **Noćna provera:** ako događaj ipak ne stigne, noćni posao uporedi stanje sa RevenueCat-om i ispravi razliku.

</details>

<details><summary>Kako testiraš kod koji zavisi od vremena (npr. „proba ističe za 2 dana“)?</summary>

**Osnova urađena (task 01), testovi po planu.** Kod nikad ne čita sistemsko vreme direktno, već traži `IClock`. U aplikaciji je to `SystemClock`, jedino mesto koje koristi `DateTimeOffset.UtcNow`. U testu ću proslediti lažni sat, postaviti „danas“, pomeriti ga za dva dana i proveriti da li je obaveštenje poslato. Test ne čeka i uvek daje isti rezultat.

.NET ima i ugrađeni `TimeProvider`, sa gotovim `FakeTimeProvider` za testove. Izabrala sam `IClock` jer mi treba samo trenutno vreme, pa je jedno svojstvo dovoljno. `TimeProvider` bih koristila kad bih testirala i tajmere i čekanje.

Posebno se testiraju granice: ponoć, 29. februar i letnje računanje vremena. Vreme se čuva u UTC-u, a prikazuje u zoni korisnice.

</details>

<details><summary>Kako štitiš podatke o zdravlju deteta?</summary>

**Plan (taskovi 08–14, 29, 49, 50 i 57); tajne van koda su urađene u tasku 01.**

- **Pristanak:** traži se odvojeno od uslova korišćenja. Zapisi se samo dodaju, pa se zna ko je, kada i na koju verziju pristao, i kada je pristanak povukao.
- **Pristup:** svaki upit proverava pravo na bebu. Tuđa beba vraća **404, ne 403**, da se ne otkrije ni da postoji.
- **Manje podataka:** nema fotografija ni drugih fajlova. Što ne čuvam, ne može ni da procuri.
- **Admin:** ne vidi podatke o bebama ni beleške. Obavezna je 2FA, a svaka radnja ide u `AuditLog`.
- **Deljeni link:** u bazi je samo heš tokena, link ima rok, a javna adresa rate limiting.
- **Brisanje:** trajno, posle 7 dana. Test prolazi kroz sve tabele i proverava da podataka više nema.
- **Tajne:** lokalno su u user-secrets i `.env`, a na serveru u promenljivim okruženja.
- **Server:** u EU, zbog GDPR-a.

</details>

<details><summary>Šta bi uradila drugačije da počinješ ispočetka?</summary>

*Ovo popunjavam ja, na kraju projekta. Uputstvo:*

- Izaberi **jednu ili dve stvarne odluke**, ne opšte mesto poput „pisala bih više testova“.
- Ispričaj redom: šta sam odlučila → šta se pokazalo → šta bih sada uradila → šta sam naučila.
- Ideje traži u „Moje beleške“ i „Problemi tokom rada“.
- Izbegni i „ništa ne bih menjala“ i kritiku celog projekta.

**Moj odgovor:**

</details>

<details><summary>Kako si koristila AI agenta (Claude Code u VS Code) i kako si proveravala njegov kod?</summary>

Agent je pisao kod, a ja sam određivala šta se radi i šta se prihvata. Pravila su u `AGENTS.md`: arhitektura, stil, testovi i zabrane. Za svaki task agent prvo daje plan i čeka moje odobrenje.

Kod proveravam kroz diff cele grane, testove i ručno pokretanje. Za svaki task postoji i lekcija, jer ne želim u projektu kod koji ne umem da objasnim.

**Primer iz taska 01:** moj zahtev je smeštao `Result` u Application. U planu se pokazalo da bi to prekršilo arhitekturu, jer `Result` vraćaju i entiteti, a Domain ne sme da zavisi od Application-a. Zato je u Domain-u. Greška je uhvaćena pre pisanja koda, i to je razlog što plan uvek ide prvi.

*(Pre intervjua prilagodi svojim rečima i dodaj primer greške koju si sama našla.)*

</details>

<details><summary>Zašto svaki task radiš na posebnoj grani?</summary>

**Primenjuje se od taska 01, detalji u lekciji 00a.** `master` je uvek ispravna verzija. Na grani mogu bezbedno da probam rešenje, a ako nije dobro, obrišem je. Ceo task pregledam na jednom mestu, kroz `git diff master` ili Pull Request, i spajam tek kad testovi prođu.

To je isti tok kao u timu: grana → PR → review → merge. Git Flow nisam uzela jer održavam samo jednu verziju, pa bi dodatne grane bile bez koristi.

</details>

## 5. Brojevi koje vredi znati napamet
- Broj endpointa, tabela, testova, pokrivenost testovima
- Broj poslovnih pravila iz specifikacije
- Koliko korisnica je probalo betu (ako je bilo bete)

## 6. Šta sam naučila
*(lista koju dopunjavam iz „Moje beleške“ u DEVLOG-u)*
