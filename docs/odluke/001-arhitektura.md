# 001 – Arhitektura: modularni monolit po Clean Architecture

**Datum:** 2026-12-21 · **Status:** zamenjeno odlukom [002](002-opcija-a-servisi-i-repository.md)

## Kontekst
Jedna osoba razvija backend za Dremku (.NET 10, PostgreSQL). Potrebno je da poslovna pravila budu lako testirana, da kod bude razumljiv i da se funkcije ne mešaju.

## Odluka
- Modularni monolit: jedan API i jedna baza, funkcije odvojene folderima.
- Clean Architecture: Domain, Application, Infrastructure i Api; zavisnosti samo ka unutra.
- Feature folderi u Application-u.
- Lagani CQRS sa sopstvenim `ICommandHandler` / `IQueryHandler`, bez MediatR-a.
- Bez generičkog repository-ja; `IAppDbContext` nad EF Core-om.
- Result pattern za poslovne greške, izuzeci samo za kvarove.
- Bogat domen za važna pravila.
- Minimal API endpointi grupisani po funkciji.
- Strategy za plaćanja, Inbox za webhookove, Options za konfiguraciju, `IClock` za vreme.

## Alternative
- Mikroservisi – odbačeno: previše složenosti za jednu osobu i jednu bazu.
- Sve u jednom Api projektu – odbačeno: teže testiranje i mešanje odgovornosti.
- MediatR – odbačeno: komercijalna licenca od 2025. i manje vidljiv tok koda.
- Kontroleri – mogući; izabran Minimal API zbog manje koda.

## Posledice
- Više projekata na početku, ali jasna pravila gde šta ide.
- Registraciju handlera pišemo sami.
- Detaljno objašnjenje: `docs/ucenje/00-arhitektura.md`.
