# Lekcija 00c – PDF sa svim lekcijama

**Datum:** 2026-12-26 · **Grana:** `docs-learning-notes` · **Pravila iz specifikacije:** nema (alat za učenje)
**Pre ovoga pročitaj:** ništa

---

## 1. Ukratko
Skripta `tools/lessons-pdf.ps1` spaja sve lekcije i pripremu za intervju u jedan fajl: `docs/ucenje/Dremka-lekcije.pdf`. Možeš da ga čitaš na telefonu ili odštampaš. Pokreće se posle svake nove ili izmenjene lekcije.

## 2. Velika slika

```
README.md + lekcije (00, 00a, 00c, 01…) + INTERVJU.md
        │
        ▼
tools/.tmp/lekcije.md       naslovna, sadržaj, prelomi strana, otvoreni odgovori
        │  md-to-pdf + Chrome ili Edge
        ▼
docs/ucenje/Dremka-lekcije.pdf  →  otvara se sam
```

## 3. Mapa fajlova
| Fajl | Čemu služi |
|---|---|
| `tools/lessons-pdf.ps1` | cela skripta |
| `tools/.tmp/` | privremeni fajlovi, brišu se na kraju; Git ih ignoriše |
| `docs/ucenje/Dremka-lekcije.pdf` | rezultat; Git ga prati, kao i lekcije |

## 4. Prolaz kroz skriptu

**Pokretanje**, iz korena repozitorijuma:
```powershell
powershell -ExecutionPolicy Bypass -File tools/lessons-pdf.ps1
```
`-ExecutionPolicy Bypass` dozvoljava skriptu samo za ovo pokretanje i ne menja podešavanja Windowsa. Ako ne želiš da se PDF otvori, dodaj `-NoOpen`.

**Redosled lekcija:**
```powershell
[Array]::Sort($names, [StringComparer]::Ordinal)
```
`Ordinal` poredi znak po znak, pa `00-arhitektura` dolazi pre `00a-git-grane`. Običan `Sort-Object` prati pravila jezika i može da zanemari crticu, pa bi redosled bio pogrešan. Nova lekcija se uključuje sama; dovoljno je da ime počinje brojem.

**Vidljivi odgovori:**
```powershell
$text = $text -replace '(?m)^(\s*)<details>', '$1<details open>'
```
U PDF-u nema klika, pa se sklopljeni delovi otvaraju unapred. Originalne lekcije se ne menjaju.

**Čišćenje:** brisanje foldera `tools/.tmp/` je u bloku `finally`, koji se izvršava i kad skripta padne.

## 5. Zašto ovako (odluke i alternative)
- **`md-to-pdf` umesto Pandoc-a.** Pandoc za PDF traži i dodatni program, često LaTeX. Ovde su dovoljni Node i pregledač.
- **Postojeći Chrome ili Edge.** Alat bi inače preuzeo još jedan pregledač.
- **Fiksirana verzija `5.2.5`.** Nova verzija alata ne može iznenada da promeni ili pokvari PDF.
- **PDF je u Gitu.** Dostupan je i na GitHubu, ali svaka verzija ostaje u istoriji i repozitorijum polako raste. Ako to zasmeta, PDF se može dodati u `.gitignore`.

## 6. Novi pojmovi
- **npx** – pokreće Node alat bez trajne instalacije. [npm: npx](https://docs.npmjs.com/cli/commands/npx)
- **Execution policy** – Windows zaštita od slučajnog pokretanja skripti. [Microsoft: Execution policies](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_execution_policies)
- **BOM** – nevidljiva oznaka na početku fajla. PowerShell 5.1 po njoj prepoznaje UTF-8, pa bez nje slova č, ć, š, ž i đ u skripti budu pogrešna.

## 7. Bezbednost i zamke
- Prvo pokretanje traži internet, da `npx` preuzme alat.
- U lekcije ne upisuj prave lozinke, jer bi završile i u PDF-u.
- PDF ne menjaj ručno: sledeće pokretanje ga prepisuje. Menjaj `.md` fajl.

### Šta ako ne radi
| Poruka ili problem | Šta da uradiš |
|---|---|
| Nedostaje Node.js | instaliraj LTS verziju sa https://nodejs.org i otvori nov terminal |
| `md-to-pdf` nije uspeo | proveri internet, pa pokreni ponovo; tačna greška je iznad poruke |
| PDF ne može da se zameni | zatvori ga u čitaču ili pregledaču, pa pokreni ponovo |
| Lekcije nema u PDF-u | proveri da je u `docs/ucenje/` i da ima nastavak `.md` |
| Naša slova su pogrešna | sačuvaj lekciju kao UTF-8 (donji desni ugao u VS Code-u) |

## 8. Testovi
Skripta nema automatske testove. Posle pokretanja proveri tri stvari: da je lekcija u sadržaju, da se odgovori vide i da su naša slova ispravna.

## 9. Probaj sama
**Mala vežba:** u skripti promeni veličinu slova sa 11 na 12 pt i napravi PDF.

<details><summary>Rešenje</summary>

U delu `$css` promeni `font-size: 11pt` u `font-size: 12pt` i pokreni skriptu. Za povratak na staro: `git checkout -- tools docs/ucenje/Dremka-lekcije.pdf`. Ta komanda odbacuje sve necommitovane izmene u folderu `tools` i u PDF-u.

</details>

## 10. Pitanja za proveru
1. Zašto skripta koristi `Ordinal` sortiranje?
2. Zašto je brisanje privremenih fajlova u `finally`?
3. Zašto je verzija alata fiksirana?

<details><summary>Odgovori</summary>

1. Da `00` uvek bude pre `00a`, bez obzira na jezik računara.
2. Da se izvrši i posle greške.
3. Da isti ulaz daje isti rezultat i da nova verzija ne pokvari skriptu.

</details>

## 11. Problemi tokom rada
- **Skripta se zaglavila bez poruke.** `md-to-pdf` čita standardni ulaz (stdin) do kraja, a kad skriptu pokrene agent, taj ulaz ostaje otvoren. Rešenje je prazan ulaz: `@() | & npx.cmd ...`.
- **PowerShell 7 nije isproban,** jer nije instaliran na ovom računaru. Skripta je proverena u verziji 5.1.

## 12. Moje beleške *(popunjavam ja)*
-
