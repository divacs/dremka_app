# Dremka

Aplikacija za san, podoje i ishranu bebe (SR/EN). Backend: .NET 10, ASP.NET Core, PostgreSQL.

## Šta treba da bude instalirano
- .NET SDK 10
- Docker Desktop (pokrenut)

## Prvo pokretanje

Komande se pokreću iz korena repozitorijuma, u PowerShell-u.

1. Napravi `.env` i u njemu promeni `POSTGRES_PASSWORD`:
   ```powershell
   Copy-Item .env.example .env
   ```
2. Upiši konekcioni string u user-secrets, sa **istom lozinkom** kao u `.env`:
   ```powershell
   dotnet user-secrets set "ConnectionStrings:Database" "Host=localhost;Port=5434;Database=dremka;Username=dremka;Password=TVOJA_LOZINKA" --project src/Dremka.Api
   ```
3. Pokreni bazu i Mailpit, pa API:
   ```powershell
   docker compose up -d --wait
   dotnet run --project src/Dremka.Api
   ```
4. Proveri u drugom terminalu (očekuje se `Healthy`):
   ```powershell
   curl.exe -i http://localhost:5217/health
   ```

## Adrese

| Šta | Adresa |
|---|---|
| API | http://localhost:5217 |
| Provera rada | http://localhost:5217/health |
| Mailpit (uhvaćeni mejlovi) | http://localhost:8025 |
| Mailpit SMTP | localhost:1025 |
| PostgreSQL | localhost:5434 |

## Testovi

```powershell
dotnet test
```

## Gašenje

```powershell
docker compose down
```
Podaci u bazi ostaju. `docker compose down -v` briše i bazu.

## Česti problemi
- **„Nedostaje konekcioni string“:** nije urađen korak 2.
- **`/health` vraća 503:** baza nije pokrenuta (`docker compose ps`) ili se lozinke u `.env` i user-secrets razlikuju.
- **Promena lozinke u `.env` nema efekta:** PostgreSQL je postavlja samo pri prvom pravljenju baze. Ako ti lokalni podaci ne trebaju, pokreni `docker compose down -v`, pa ponovo `up`.
- **Port je zauzet:** promeni `POSTGRES_PORT` u `.env` i `Port` u konekcionom stringu.

## Dokumentacija
- [Pravila rada](AGENTS.md)
- [Lista taskova](docs/TASKS.md)
- [Lekcije](docs/ucenje/README.md)
- [Dnevnik razvoja](docs/DEVLOG.md)
