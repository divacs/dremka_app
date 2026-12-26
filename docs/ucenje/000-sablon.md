# Task XX – Naziv taska

**Datum:** GGGG-MM-DD · **Grana:** `task-XX-...` · **Pravila iz specifikacije:** npr. UN-01, PR-03
**Pre ovoga pročitaj:** lekcija za task YY (ako se nadovezuje)

> Ovaj dokument piše agent posle svakog taska, za mene. Cilj: da razumem svaki deo koda kao da sam ga sama napisala i da mogu da ga objasnim na intervjuu.
> Piši jednostavno, na srpskom, kao mentor koleginici koja zna C# i Angular, ali nije videla ovaj kod. Stručne termine objasni pri prvom pominjanju.

---

## 1. Ukratko
Tri do pet rečenica: šta aplikacija sada ume, a pre ovog taska nije umela. Bez tehničkih detalja.

## 2. Velika slika
- Gde se ovaj deo uklapa u arhitekturu (Domain / Application / Infrastructure / Api).
- Mali dijagram toka (Mermaid ili ASCII), na primer: zahtev → endpoint → validacija → servis → baza → odgovor.

## 3. Mapa fajlova
| Fajl | Sloj | Čemu služi |
|---|---|---|
| `src/...` | Api | ... |

## 4. Prolaz kroz kod, korak po korak
Prati jedan stvaran zahtev od početka do kraja. Za svaki važan deo:
- kratak isečak koda (do ~20 linija, samo ono bitno),
- šta radi, red po red gde je potrebno,
- zašto je napisano baš tako.

## 5. Zašto ovako (odluke i alternative)
Za svaku važniju odluku:
- **Odluka:** šta smo izabrali
- **Alternative:** šta smo mogli drugačije
- **Zašto ovo:** prednosti, mane i kada bi alternativa bila bolja

Ako je odluka velika, dodaj i zapis u `docs/odluke/`.

## 6. Novi pojmovi
Kratak rečnik pojmova koji su se prvi put pojavili u ovom tasku (npr. *middleware*, *migracija*, *refresh token rotacija*), sa objašnjenjem u 1–3 rečenice i linkom na zvaničnu Microsoft/Angular dokumentaciju.

## 7. Bezbednost i zamke
Šta bi moglo da pođe po zlu i kako je to sprečeno (tajne, validacija, pristup tuđim podacima, vreme i vremenske zone…).

## 8. Testovi
- Koji testovi postoje i šta tačno proveravaju.
- Kako da ih pokrenem: komanda.
- Jedan test objašnjen detaljno (Arrange / Act / Assert).

## 9. Probaj sama
- Tačan zahtev za Swagger (`/swagger`) ili `curl`, i šta treba da se vrati.
- Šta da vidim u bazi ili u Mailpit-u.
- **Mala vežba:** jedna sitna izmena koju mogu sama da napravim da proverim da razumem (npr. „dodaj još jedno pravilo validacije“), sa rešenjem u sklopivom delu na kraju.

## 10. Pitanja za proveru i intervju
3–5 pitanja koja bi mi neko mogao postaviti o ovom delu, sa kratkim odgovorima u sklopivom delu:

<details><summary>Odgovori</summary>

1. ...

</details>

## 11. Problemi tokom rada
Šta nije radilo iz prve, zašto i kako je rešeno.

## 12. Moje beleške *(popunjavam ja)*
- Šta mi nije jasno, šta bih pitala, šta bih uradila drugačije.
