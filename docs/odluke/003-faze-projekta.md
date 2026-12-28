# 003 – Faze projekta: web i deploy pre mobilnog i plaćanja

**Datum:** 2026-12-28 · **Status:** prihvaćeno

## Problem
Stari plan je bio: ceo backend, pa ceo frontend, a deploy tek na kraju backenda. Push i plaćanje su bili usred backenda, iako se bez mobilne aplikacije, firme i naloga u prodavnicama ne mogu do kraja isprobati.

## Razmatrane opcije
1. **Ceo backend, pa ceo frontend (stari plan)** – backend se radi u jednom dahu, ali se push i plaćanje pišu mnogo pre prve prave probe.
2. **Web i deploy, pa mobilno i plaćanje** – upotrebljiva verzija postoji ranije, ali se neki taskovi dele na dva dela.
3. **Funkcija po funkcija, backend i frontend zajedno** – najbrža povratna informacija, ali stalno prebacivanje između .NET-a i Angulara.

## Odluka
Opcija 2, u pet faza: A – backend, B – web frontend, C – deploy 1, D – mobilno, push i plaćanje, E – deploy 2 i objava. Raspored taskova je u `docs/TASKS.md`.

- Taskovi 28, 54 i 57 su podeljeni, a brojevi ostalih se ne menjaju.
- Notifikacije idu preko `INotificationSender`. U fazi A kanali su mejl i aplikacija, a push se dodaje u 28c bez izmene poslova.
- `Beta.AllUsersPlus` (podrazumevano `true`) svima daje Plus. U fazi D se gasi na test okruženju, a na produkciji uz 57b, kad kupovina stvarno radi. Gašenje ne traži izmenu koda.
- Web Push iz pravila NT-04 odložen je najranije za fazu D. Do tada su N-01 i N-02 na webu samo u otvorenoj aplikaciji.
- N-01 – N-05 na telefonu zakazuje sam telefon (D-LN).

## Zašto
Mobilna aplikacija je isti Angular kod u Capacitor-u, pa je jeftinije prvo ga ispraviti na webu. Webhook-ovi za plaćanje traže javnu adresu, koju daje deploy 1. Firma i nalozi u prodavnicama traju nedeljama i ne smeju da zaustave ostatak posla.

## Posledice
- Prava verzija za probu postoji već posle faze C.
- Deploy se uvežba pre nego što od njega zavise plaćanja.
- Do faze D nema prihoda ni podsetnika kad je aplikacija zatvorena, pa web nije puna zamena za mobilnu aplikaciju.
- Stručni i pravni pregled (P14, P15) moraju biti gotovi pre prvih pravih korisnica, dakle možda već posle faze C.
- P01 – P12 treba pokrenuti pre faze D.
- Pre gašenja `Beta.AllUsersPlus` korisnicama treba najaviti promenu. Podaci se tada ne brišu (PL-15).
