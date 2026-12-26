# Lekcija 00a – Rad sa granama: zašto svaki task ima svoju granu

**Datum:** 2026-12-26 · **Grana:** `docs-learning-notes` · **Pravila iz specifikacije:** nema (način rada)
**Pre ovoga pročitaj:** [Lekcija 00 – Arhitektura i paterni](00-arhitektura.md)

---

## 1. Ukratko
`master` je uvek ispravna verzija Dremke. Svaki task radiš na posebnoj grani, npr. `task-01-solution-structure`, i spajaš je u `master` tek kad pregledaš izmene i kad testovi prođu. Ako nešto pođe naopako, `master` ostaje netaknut.

## 2. Velika slika

```
master   ──●───────────────●───────────────●──►   uvek radi
            \             / \             /
task-01      ●──●──●──●──●   \           /        pregled + testovi → merge
                              \         /
task-02                        ●──●──●─●          kreće iz novog master-a
```

Svaki `●` je commit. Grana task-02 kreće tek kad je task-01 spojen, pa u sebi već ima sve iz njega.

## 3. Mapa: šta je gde
| Naziv | Gde živi | Čemu služi |
|---|---|---|
| `master` | kod tebe i na GitHubu | ispravna verzija |
| `task-XX-naziv` | kod tebe, a posle push-a i na GitHubu | rad na jednom tasku |
| `origin` | GitHub | ime za udaljeni repozitorijum |
| `origin/master` | kod tebe | poslednje poznato stanje `master`-a sa GitHuba |

## 4. Prolaz kroz jedan task, korak po korak

### 4.1 Komande
| Komanda | Šta radi |
|---|---|
| `git checkout master` | prelazi na `master` |
| `git pull` | preuzima najnovije stanje sa GitHuba |
| `git checkout -b task-02-ef-core` | pravi novu granu i odmah prelazi na nju |
| `git status` | pokazuje na kojoj si grani i šta je izmenjeno |
| `git diff` | pokazuje izmene koje još nisu pripremljene za commit |
| `git diff master` | pokazuje sve po čemu se tvoj folder razlikuje od `master`-a |
| `git add <fajl>` | priprema fajl za commit |
| `git commit -m "feat: ..."` | čuva pripremljene izmene kao jedan korak u istoriji |
| `git push -u origin task-02-ef-core` | šalje granu na GitHub; `-u` pamti vezu, pa je sledeći put dovoljno `git push` |
| `git merge task-02-ef-core` | spaja tu granu u granu na kojoj se nalaziš |
| `git branch -d task-02-ef-core` | briše spojenu granu; odbija ako izmene nisu spojene |

### 4.2 Tok
1. **Kreni iz svežeg `master`-a:**
   ```powershell
   git checkout master
   git pull
   git checkout -b task-02-ef-core
   ```
2. **Radi task.** Agent predloži plan, ti ga odobriš, pa nastaje kod.
3. **Pregledaj:** `git status`, `git diff`, pa `dotnet test`.
4. **Commituj** u manjim, logičnim celinama. Task 01 ih ima pet: struktura, osnova, `/health`, testovi i dokumentacija.
5. **Pošalji granu:** `git push -u origin task-02-ef-core`.
6. **Otvori Pull Request** na GitHubu, pročitaj ceo diff još jednom i spoj ga.
7. **Počisti:**
   ```powershell
   git checkout master
   git pull
   git branch -d task-02-ef-core
   ```

Ako spajaš preko Pull Requesta, `git merge` ne pokrećeš ručno: to uradi GitHub, a ti rezultat preuzmeš sa `git pull`.

## 5. Zašto ovako (odluke i alternative)
**Odluka:** jedan task = jedna grana = jedan Pull Request.

- **Bezbedno eksperimentisanje.** Lošu granu obrišeš i kreneš ponovo. To je posebno važno kad kod piše AI agent.
- **Pregled na jednom mestu.** `git diff master` pokazuje ceo task, bez tuđih izmena.
- **Čitljiva istorija.** Po nazivu grane i PR-u znaš zašto je neki kod nastao.
- **`master` uvek radi.** U svakom trenutku imaš verziju koju možeš da pokreneš ili pokažeš.
- **Tako se radi u timovima:** grana → PR → review → merge.

**Alternative:**

| Alternativa | Zašto ne ovde | Kada ima smisla |
|---|---|---|
| Sve direktno na `master` | nedovršen kod kvari jedinu ispravnu verziju | mali probni projekti |
| Jedna velika grana za ceo backend | ogroman diff koji niko ne može da pregleda | skoro nikad |
| Git Flow (`develop`, `release`, `hotfix`) | previše grana i pravila za jednu osobu | kad se održava više objavljenih verzija |

## 6. Novi pojmovi
- **Commit** – sačuvan korak u istoriji, sa porukom i jedinstvenom oznakom.
- **Grana** – pokazivač na commit koji se pomera kako dodaješ nove. Zato je pravljenje grane trenutno: ništa se ne kopira.
- **Merge** – spajanje izmena iz jedne grane u drugu.
- **Pull Request (PR)** – predlog na GitHubu da se grana spoji, sa diffom i mestom za komentare.
- **Diff** – prikaz razlike, red po red: `+` je dodato, `-` je obrisano.
- **Konflikt** – dve grane su menjale isto mesto, pa Git traži da ti odlučiš šta ostaje.

Za više detalja: [Pro Git, poglavlje o granama](https://git-scm.com/book/en/v2/Git-Branching-Branches-in-a-Nutshell) (besplatna knjiga).

## 7. Bezbednost i zamke
- **Zaboravljena nova grana.** Ako si počela na `master`-u, a nisi commitovala, samo pokreni `git checkout -b task-XX-naziv`. Izmene prelaze sa tobom.
- **Grana iz starog `master`-a.** Preskočen `git pull` donosi nepotrebne konflikte.
- **`git diff` ne prikazuje potpuno nove fajlove.** Oni se vide u `git status`.
- **`git branch -D` (veliko D)** briše granu i kad nije spojena. Koristi ga samo kad stvarno želiš da odbaciš rad.
- **Tajna u commitu ostaje u istoriji** i kad je kasnije obrišeš. Zato je `.env` u `.gitignore`. Ako tajna ipak ode na GitHub, odmah je promeni.
- **Konflikt nije greška.** Otvori fajl, izaberi šta ostaje, obriši oznake `<<<<<<<`, `=======` i `>>>>>>>`, pokreni testove, pa `git add` i `git commit`. Ako se predomisliš: `git merge --abort`.

## 8. Testovi
Git nema unit testove, ali ima pravilo: **pre spajanja `dotnet test` mora da prođe na grani.** Kad u tasku 57 dodamo GitHub Actions, testovi će se pokretati i automatski.

## 9. Probaj sama
**Mala vežba:** napravi granu, pokvari nešto i odbaci je. Počni sa čistim `git status`.

1. Napravi granu `vezba-grane`.
2. Dodaj red u `README.md` i commituj ga.
3. Pogledaj razliku u odnosu na granu sa koje si krenula.
4. Vrati se i obriši vežbu. Šta se desilo sa redom u `README.md`?

<details><summary>Rešenje</summary>

```powershell
git checkout -b vezba-grane
Add-Content README.md "Probni red"
git add README.md
git commit -m "docs: practice branch"
git diff "@{-1}"
git checkout -
git branch -D vezba-grane
```
`@{-1}` i `-` znače „grana na kojoj sam bila pre ove“. Red je nestao iz `README.md`, jer je postojao samo na obrisanoj grani. Ovde je potrebno veliko `-D`, zato što grana nije spojena.

</details>

## 10. Pitanja za proveru i intervju
1. Zašto ne radiš direktno na `master`-u?
2. Šta je Pull Request i čemu služi kad radiš sama?
3. Kako nastaje konflikt i kako ga rešavaš?
4. Zašto nisi izabrala Git Flow?

<details><summary>Odgovori</summary>

1. `master` mora uvek da radi. Na grani mogu da grešim, a spajam tek posle pregleda i testova.
2. To je predlog za spajanje sa celim diffom na jednom mestu. I kad radim sama, tera me da još jednom pročitam ceo task, a ostaje i trag zašto je nešto urađeno.
3. Nastaje kad dve grane promene isto mesto. Pogledam obe verzije, zadržim ispravnu ili ih spojim, pokrenem testove i commitujem.
4. Git Flow je koristan kad se održava više objavljenih verzija. Dremka ima jednu, pa su `master` i kratke grane po tasku dovoljni.

</details>

## 11. Problemi tokom rada
- Ova lekcija je na grani napravljenoj iz `task-01-solution-structure`, a ne iz `master`-a, jer task 01 tada još nije bio spojen. To je dozvoljeno, ali onda grane moraju da se spoje redom: prvo task 01, pa ova.

## 12. Moje beleške *(popunjavam ja)*
-
