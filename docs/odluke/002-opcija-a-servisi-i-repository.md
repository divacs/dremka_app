# 002 – Opcija A: servisi i specifični repository-ji po funkciji

**Datum:** 2026-12-27 · **Status:** prihvaćeno · **Zamenjuje:** [001](001-arhitektura.md)

## Kontekst
Odluka 001 je predviđala posebnu klasu (handler) za svaku radnju i `IAppDbContext` u Application-u. Projekat služi i za učenje, a servisi, DTO-ovi i repository-ji su poznatiji paterni i lakše ih je objasniti. Nijedna poslovna funkcija još nije napisana, pa je promena sada jeftina.

## Odluka
Iz odluke 001 ostaju: modularni monolit, slojevi i zavisnosti ka unutra, Result pattern, bogat domen, Minimal API, Strategy, Inbox, Options i `IClock`.

Menja se:
- Kod je složen po funkcijama, sa istim imenom foldera u Domain, Application i Infrastructure.
- Svaka funkcija ima jedan servis (`I<Funkcija>Service`), čije metode vraćaju `Result<T>`.
- Svaka funkcija ima specifičan repository sa konkretnim metodama. Interfejs je u Application-u, a implementacija u Infrastructure-u.
- Izmene čuva servis preko `IUnitOfWork`, koji implementira `AppDbContext`.
- `Result` i `Error` ostaju u `Domain/Common`, jer ih vraćaju i entiteti.

## Alternative
- Handleri (klasa po radnji) – odloženo: manje klase, ali mnogo više fajlova i teže praćenje celine.
- Generički `IRepository<T>` – odbačeno: ponavlja ono što EF Core već ima, a `GetAll` učitava celu tabelu.
- `DbContext` direktno u servisu – odbačeno: manje koda, ali Application zavisi od EF Core-a.
- MediatR – odbačeno: komercijalna licenca od 2025. i nije potreban kad endpoint direktno poziva servis.
- Folderi po vrsti (`Services/`, `DTOs/`…) – odbačeno: nepregledno sa 60+ funkcija.

## Posledice
- Tok je kratak i vidljiv: endpoint → servis → repository.
- Application ne zavisi od EF Core-a, a servisi se testiraju bez baze.
- Za svaki nov upit dodaje se metoda u interfejs i u repository.
- Servis može da naraste. Kad pređe oko 300 redova, predlaže se podela.
- Registracija je ručna, po funkciji (npr. `AddSleepFeature()`), pa nov servis mora da se doda i tamo.
- `ArchitectureTests` proverava da u Application-u nema handlera ni generičkog repository-ja.
- Detaljno objašnjenje: `docs/ucenje/00-arhitektura.md`.
