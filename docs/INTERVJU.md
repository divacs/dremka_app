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
| Plaćanje na tri platforme | Jedan izvor istine (tabela Entitlement), webhook kao okidač, idempotentnost, noćna provera | 37–45 |
| Privatnost i GDPR | Odvojeni pristanci, log pristanaka, brisanje u 7 dana, admin ne vidi podatke o bebama | 9, 13, 47 |
| Rad bez interneta | ID sa klijenta, rešavanje sukoba dva staratelja | 21 |
| Deljeni link bez naloga | Heš tokena, istek, rate limiting | 29 |
| Vremenske zone i „dan bebe“ | Zašto dan ne počinje u ponoć | 20 |

*(posle svakog koraka dopiši 2–3 rečenice u odgovarajući red)*

## 4. Pitanja koja će verovatno postaviti
- Zašto modularni monolit, a ne mikroservisi? *(odgovor: lekcija 00)*
- Zašto bez MediatR-a i bez generičkog repository-ja? *(lekcija 00)*
- Kako sprečavaš da se isti webhook obradi dvaput?
- Kako testiraš kod koji zavisi od vremena (npr. „proba ističe za 2 dana“)?
- Kako štitiš podatke o zdravlju deteta?
- Šta bi uradila drugačije da počinješ ispočetka?
- Kako si koristila AI agenta (Claude Code u VS Code) i kako si proveravala njegov kod?

## 5. Brojevi koje vredi znati napamet
- Broj endpointa, tabela, testova, pokrivenost testovima
- Broj poslovnih pravila iz specifikacije
- Koliko korisnica je probalo betu (ako je bilo bete)

## 6. Šta sam naučila
*(lista koju dopunjavam iz „Moje beleške“ u DEVLOG-u)*
