# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

- **Ime i prezime studenta:** Lejla Bajrić
- **Broj indeksa:** 19530
- **Tim / Grupa:** Grupa 5 – Tim 2 (Digitalni klub čitalaca)
- **Analizirana metoda:** `OcjenaService.ProsjecnaOcjena()`

---

## 0. Proširenje metode

Početna metoda je samo računala aritmetičku sredinu ocjena knjige i imala je kompleksnost 2, pa je proširena prije početka rada. Metode u aplikaciji sa kompleksnošću iznad 7 (npr. `SadrzajGrupeController.Create`) nemaju algoritam preračunavanja i zavise od baze, pa bi mjerenje pokazivalo brzinu baze, a ne metode.

Dodano je:

1. **Validacija parametara** (`if` sa složenim uslovom).
2. **Ponderisani prosjek** (`ponderisano`): za svakog korisnika se u petlji broji koliko je ocjena dao. Težina je 1.25 za 5 i više, a 1.5 za 10 i više ocjena.
3. **Korekcija za knjige sa malo ocjena** (`pragPouzdanosti`): prosjek se približava prosjeku svih ocjena, da knjiga sa jednom peticom ne bude prva na listi.

Novi parametri su opcioni, pa stari pozivi (`TopKnjige`) i postojeći testovi rade bez izmjene.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `6c5d421`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
|---|:-:|:-:|---|
| Ciklomatska kompleksnost (V(G)) | 12 | 12 | Identično |
| Broj linija koda (LOC) | - | 53 (izvršnih 25) | - |
| Indeks održavanja (MI) | - | 47 | - |
| Dubina nasljeđivanja / Coupling | - | 1 (klasa) / 10 | - |

Ručni proračun:

- V(G) = e − n + 2p = 34 − 24 + 2 · 1 = **12**
- V(G) = broj binarnih odluka + 1 = 11 + 1 = **12** (čvorovi 1, 2, 4, 7, 8, 10, 11, 13, 15, 18 i 20)
- V(G) = broj regija = 11 zatvorenih + 1 vanjska = **12**

### 1.2. Kontrolni graf i IDE Code Metrics

**Rukom nacrtan kontrolni graf (CFG):**

![Kontrolni graf](dodatak_izvjestaju/LejlaBajric/kontrolni-graf.jpeg)

| Čvor | Kod | Čvor | Kod |
|:-:|---|:-:|---|
| 1 | `knjigaId <= 0` | 13 | `if (broj >= 10)` |
| 2 | `pragPouzdanosti < 0` | 14 | `tezina = 1.5` |
| 3 | `throw` | 15 | `else if (broj >= 5)` |
| 4 | `ocjeneKnjige = ...; if (Count == 0)` | 16 | `tezina = 1.25` |
| 5 | `return 0` | 17 | `suma += ...; sumaTezina += ...` |
| 6 | `suma = 0; sumaTezina = 0` | 18 | `prosjek = ...; if (Count < pragPouzdanosti)` |
| 7 | `foreach (o in ocjeneKnjige)` | 19 | `globalnaSuma = 0` |
| 8 | `tezina = 1; if (ponderisano)` | 20 | `foreach (x in _ocjene)` |
| 9 | `broj = 0` | 21 | `globalnaSuma += x.Value` |
| 10 | `foreach (x in _ocjene)` | 22 | `globalniProsjek = ...; prosjek = ...` |
| 11 | `if (isti korisnik)` | 23 | `return Math.Round(prosjek, 1)` |
| 12 | `broj++` | 24 | kraj metode |

**Screenshot IDE Code Metrics alata:**

![Code Metrics - baseline](dodatak_izvjestaju/LejlaBajric/metrike-baseline.png)

**Raspisane putanje u kontrolnom grafu:** zbog petlji je ukupan broj putanja neograničen, pa je raspisan bazni skup od V(G) = 12 nezavisnih puteva. Zapis `(7-8-17)x2` znači da se taj dio ponavlja dva puta.

| Put | Čvorovi | Test |
|:-:|---|:-:|
| P1 | 1-3-24 | TC-01 |
| P2 | 1-2-3-24 | TC-02 |
| P3 | 1-2-4-5-24 | TC-03 |
| P4 | 1-2-4-6-7-8-17-7-18-23-24 | TC-04 |
| P5 | 1-2-4-6-(7-8-17)x2-7-18-23-24 | TC-05 |
| P6 | 1-2-4-6-7-8-9-10-11-12-10-13-15-17-7-18-23-24 | TC-06 |
| P7 | 1-2-4-6-7-8-9-(10-11-12)x2-10-13-15-17-7-18-23-24 | TC-07 |
| P8 | 1-2-4-6-7-8-9-10-11-12-10-11-10-13-15-17-7-8-9-(10-11)x2-12-10-13-15-17-7-18-23-24 | TC-08 |
| P9 | 1-2-4-6-7-8-9-(10-11-12)x5-10-11-10-13-15-16-17-7-8-9-(10-11)x6-12-10-13-15-17-7-18-23-24 | TC-09 |
| P10 | 1-2-4-6-7-8-9-(10-11-12)x10-10-11-10-13-14-17-7-8-9-(10-11)x11-12-10-13-15-17-7-18-23-24 | TC-10 |
| P11 | 1-2-4-6-7-8-17-7-18-19-20-21-20-22-23-24 | TC-11 |
| P12 | 1-2-4-6-7-8-17-7-18-19-(20-21)x4-20-22-23-24 | TC-12 |

### 1.3. Diskusija kvaliteta koda

**Kratka analiza (maksimalno 3 rečenice):** Kompleksnost 12 je u rasponu 10–20, u kojem se preporučuje pojačana kontrola i podjela modula, a indeks održavanja 47 je po skali sa predavanja (< 65) težak za održavanje, iako ga Visual Studio označava zeleno. Metoda istovremeno validira, filtrira, broji, računa težine i koriguje prosjek, a ugniježđena petlja dodatno otežava razumijevanje. Za pokrivanje svih nezavisnih puteva potrebno je najmanje 12 testova, pa je metoda dobar kandidat za refaktoring.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `85bc720`

Testovi su u `DigitalniKlubCitalaca.Tests/Lejla/ProsjecnaOcjenaWhiteBoxTests.cs`.

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Unit testovi (ID iz 2.2) |
|---|:-:|---|---|
| Statement coverage | Da | / | TC-01, TC-03, TC-09, TC-10, TC-11 zajedno prolaze sve čvorove |
| Branch (Decision) coverage | Da | / | TC-01 do TC-12, TC-14, TC-15 |
| Condition coverage | Da | Jedini složeni uslov je u validaciji (čvorovi 1 i 2) | TC-01, TC-02, TC-04 |
| MCDC coverage | Da | 2 uslova, pa N + 1 = 3 testa: (T, –), (F, T), (F, F) | TC-01, TC-02, TC-04 |
| Loop coverage | Da | Petlje nemaju maksimalan broj prolaza, pa se n−1, n, n+1 testira na granicama 5 i 10 | TC-03 (0), TC-04 (1), TC-05 (2), TC-13 (5), TC-06 i TC-07 (unutrašnja), TC-11 i TC-12 (globalna), TC-14 (granice) |
| Data flow coverage | Da | Pokriveni svi izvodljivi DU parovi (tabela ispod) | TC-04, TC-05, TC-07, TC-09, TC-10, TC-12, TC-16 |
| Path coverage | Djelimično | Potpuna pokrivenost nije moguća (beskonačan broj puteva zbog petlji); pokriven je bazni skup od 12 nezavisnih puteva | TC-01 do TC-12 |

DU parovi (definicija → upotreba):

| Varijabla | Parovi | Testovi |
|---|---|---|
| `tezina` | 8→17, 14→17, 16→17 | TC-04, TC-10, TC-09 |
| `broj` | 9→12, 12→12, 12→13, 12→15 | TC-07 |
| `suma`, `sumaTezina` | 6→17, 17→17, 17→18 | TC-05 |
| `prosjek` | 18→23, 18→22, 22→23 | TC-04, TC-12 |
| `globalnaSuma` | 19→21, 21→21, 21→22 | TC-12 |

Neizvodljivi su slučajevi u kojima se petlja u čvoru 7, 10 ili 20 izvrši 0 puta: do njih se dolazi samo ako knjiga ima bar jednu ocjenu (čvor 4), pa ni `_ocjene` nije prazna. Zato je preskakanje petlje pokriveno testom TC-03.

### 2.2. Dizajnirani testni slučajevi (Pregled)

Knjiga koja se testira ima id 10. Zapis `K1:5` znači da je korisnik 1 dao ocjenu 5.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva |
|---|---|---|---|---|
| TC-01 | `ProsjecnaOcjena_IdKnjigeNula_BacaIzuzetak` | knjigaId = 0 | `ArgumentOutOfRangeException` | P1 |
| TC-02 | `ProsjecnaOcjena_NegativanPrag_BacaIzuzetak` | prag = −1 | `ArgumentOutOfRangeException` | P2 |
| TC-03 | `ProsjecnaOcjena_NemaOcjena_VracaNulu` | nema ocjena | 0 | P3 |
| TC-04 | `ProsjecnaOcjena_JednaOcjena_VracaTuOcjenu` | K1:4 | 4.0 | P4 |
| TC-05 | `ProsjecnaOcjena_DvijeOcjene_VracaAritmetickuSredinu` | K1:5, K2:4 | 4.5 | P5 |
| TC-06 | `ProsjecnaOcjena_PonderisanoJednaOcjena_VracaTuOcjenu` | K1:4, ponderisano | 4.0 | P6 |
| TC-07 | `ProsjecnaOcjena_PonderisanoKorisnikOcijenioDvijeKnjige_DrugaKnjigaNeUticeNaProsjek` | K1:5 i druga knjiga 2, ponderisano | 5.0 | P7 |
| TC-08 | `ProsjecnaOcjena_PonderisanoDvaPocetnika_JednakeTezine` | K1:5, K2:2, ponderisano | 3.5 | P8 |
| TC-09 | `ProsjecnaOcjena_PonderisanoIskusanKorisnik_Tezina125` | K1:5 (ukupno 5 ocjena), K2:2, ponderisano | 3.7 | P9, čvor 16 |
| TC-10 | `ProsjecnaOcjena_PonderisanoVeteran_Tezina15` | K1:5 (ukupno 10 ocjena), K2:2, ponderisano | 3.8 | P10, čvor 14 |
| TC-11 | `ProsjecnaOcjena_JedinaOcjenaIspodPraga_GlobalniProsjekIsti` | K1:5, prag = 3 | 5.0 | P11 |
| TC-12 | `ProsjecnaOcjena_IspodPraga_PriblizavaSeGlobalnomProsjeku` | K1:5, druga knjiga 2, 2, 3; prag = 3 | 3.7 | P12 |
| TC-13 | `ProsjecnaOcjena_PetOcjena_VracaAritmetickuSredinu` | 5, 4, 4, 3, 2 | 3.6 | 1-2-4-6-(7-8-17)x5-7-18-23-24 |
| TC-14 | `ProsjecnaOcjena_BrojOcjenaKorisnikaOkoGranice_BiraIspravnuTezinu` | K1:5, K2:2, ponderisano; K1 ukupno ima 4 / 5 / 6 / 9 / 10 / 11 ocjena | 3.5 / 3.7 / 3.7 / 3.7 / 3.8 / 3.8 | 13-15-17, 13-15-16-17, 13-14-17 |
| TC-15 | `ProsjecnaOcjena_PragOkoBrojaOcjena_KorigujeSamoIspodPraga` | K1:5, K2:4, druga knjiga četiri puta 1; prag = 1 / 2 / 3 | 4.5 / 4.5 / 3.7 | 18-23, 18-19 |
| TC-16 | `ProsjecnaOcjena_PonderisanoIIspodPraga_KorigujePonderisaniProsjek` | kao TC-10, prag = 4 | 3.4 | 13-14-17 i 18-19-(20-21)x11-20-22-23 |

### 2.3. Dokaz izvršavanja i pokrivenosti

Prošla su sva 23 testa (16 test metoda, od kojih se dvije izvršavaju sa više ulaza). Pokrivenost metode `ProsjecnaOcjena` je 100 % blokova i 100 % linija.

![Test Runner](dodatak_izvjestaju/LejlaBajric/test-runner.png)

![Code Coverage](dodatak_izvjestaju/LejlaBajric/code-coverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** `Stopwatch` i `GC.GetAllocatedBytesForCurrentThread()`, 1000 poziva po verziji (projekat `DigitalniKlubCitalaca.Mjerenja`), uz snapshote iz Diagnostic Tools. Podaci: 1000 korisnika, 200 knjiga, 20 500 ocjena, od čega 120 za mjerenu knjigu.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja (µs) | Alocirana memorija (B) | McCabe (V(G)) | Indeks održavanja (MI) |
|---|:-:|---|:-:|:-:|:-:|:-:|
| 0. Baseline (prije tuninga) | `6c5d421` | Početno stanje metode | 6609.6 | 4416 | 12 | 47 |
| 1. Unswitching – `ProsjecnaOcjena1` | `9f37be6` | Uslov `ponderisano` se ne mijenja tokom petlje, pa je izvučen ispred nje. | 6841.4 | 4416 | 13 | 46 |
| 2. Suplementarni indeks – `ProsjecnaOcjena2` | `9a98f41` | Broj ocjena korisnika se čita iz indeksa koji održava `Ocijeni`, umjesto brojanja u ugniježđenoj petlji. | 278.7 | 4416 | 11 | 47 |
| 3. Jamming – `ProsjecnaOcjena3` | `adff4f0` | Filtriranje, sabiranje i globalna suma spojeni su u jedan prolaz, bez pomoćne liste. | 63.6 | 0 | 12 | 45 |

Vrijeme i memorija su prosjek po pozivu (Release). Ručno izračunate McCabe vrijednosti se u svim fazama poklapaju sa Code Metrics alatom.

**Diagnostic Tools (dva snapshota: prije i poslije 1000 poziva, Debug način, pa su vremena duža nego u tabeli):**

![Snapshot - tuning 1](dodatak_izvjestaju/LejlaBajric/snapshot-tuning1.png)

Između snapshota je prošlo 31,4 s. Memorija procesa ravnomjerno raste do oko 18 MB jer svaki poziv pravi novu listu, dok je heap skoro isti (406,24 → 406,30 KB) jer se liste odmah oslobađaju.

![Snapshot - tuning 2](dodatak_izvjestaju/LejlaBajric/snapshot-tuning2.png)

Između snapshota je prošlo 0,55 s umjesto 31,4 s. Memorija procesa i dalje raste do oko 18 MB, jer lista i dalje postoji, a heap ostaje 405,88 KB.

![Snapshot - tuning 3](dodatak_izvjestaju/LejlaBajric/snapshot-tuning3.png)

Između snapshota je prošlo 0,29 s. Memorija procesa više ne raste (oko 14 MB) jer se lista ne pravi, a heap ostaje 405,88 KB.

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `adff4f0`

**Kratka analiza (maksimalno 4 rečenice):** Metoda je poslije tuninga oko 104 puta brža (6609.6 → 63.6 µs), a najviše je doprinio suplementarni indeks, koji uklanja ugniježđenu petlju, uz malu trajnu memoriju za sam indeks u servisu. Unswitching ovdje nije donio ubrzanje (razlika od 3,5 % je vjerovatno odstupanje mjerenja), jer gotovo sve vrijeme odlazi na ugniježđenu petlju, dok je jamming uklonio pomoćnu listu i spustio alokaciju sa 4416 B na 0 B. V(G) se mijenjao 12 → 13 → 11 → 12: unswitching duplira petlju, indeks uklanja petlju i `if`, a jamming uklanja globalnu petlju, ali dodaje dva `if` iskaza. MI je pao sa 47 na 45 jer je kod duži (53 → 60 linija) i ima dvije slične grane, pa je bolja brzina plaćena slabijom održivošću.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `4db0b21`

### 4.1. Pregled refaktoring koraka po checklisti

Polazna verzija je `ProsjecnaOcjena3`. V(G) je ručni proračun za glavnu metodu nakon koraka.

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu | V(G) | MI |
|:-:|---|---|---|:-:|:-:|
| 1. | Replace Magic Number (`Refaktoring1`) | Data Level – *Replace a magic number with a named constant* | Uvedene konstante za granice 5 i 10, težine i broj decimala | 12 | 45 |
| 2. | Rename Variable (`Refaktoring1`) | Data Level – *Rename a variable with a clearer or more informative name* | `n` → `brojOcjena`, `broj` → `iskustvoKorisnika`, `o` → `ocjena` | 12 | ↑ isto |
| 3. | Introduce Intermediate Variable (`Refaktoring1`) | Data Level – *Introduce an intermediate variable* | `brojNedostajucih` umjesto izraza u formuli | 12 | ↑ isto |
| 4. | Extract Method (`Refaktoring2`) | Routine Level – *Extract a routine* | Izdvojene `ProvjeriParametre`, `OdrediTezinu`, `IzracunajProsjek`, `SaberiPonderisano` i `SaberiObicno` | 3 | 66 |
| 5. | Introduce Parameter Object (`Refaktoring2`) | Data Level – *Convert a data primitive to a class* (code smell: povezani podaci nisu organizovani u klase) | Suma, težine, globalna suma i broj ocjena spojeni u `ZbirOcjena` | 3 | ↑ isto |
| 6. | Early Return (`Refaktoring2`) | Statement Level – *Return as soon as you know the answer* | `OdrediTezinu` i `IzracunajProsjek` vraćaju rezultat čim je poznat | 3 | ↑ isto |
| 7. | Parameterize Method (`Refaktoring3`) | Routine Level – *Combine similar routines by parameterizing them* (code smell: kod je ponovljen) | `SaberiPonderisano` i `SaberiObicno` spojene u `SaberiOcjene(knjigaId, ponderisano)` | 2 | 66 |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena (Δ) |
|---|:-:|:-:|:-:|
| Ciklomatska kompleksnost (V(G)) | 12 | 2 | −10 |
| Broj linija koda (LOC) | 60 | 10 | −50 |
| Indeks održavanja (MI) | 45 | 66 | +21 |

Metrike se odnose na glavnu metodu. Metode izdvojene iz nje u konačnoj verziji:

| Metoda | V(G) | LOC | MI |
|---|:-:|:-:|:-:|
| `ProvjeriParametre` | 3 | 5 | 88 |
| `OdrediTezinu` | 3 | 6 | 78 |
| `IzracunajProsjek` | 2 | 10 | 68 |
| `SaberiOcjene` | 4 | 19 | 61 |

Sa izdvojenim metodama konačna verzija ima ukupno 50 linija, umjesto 60. Vrijeme izvršavanja je 56.5 µs i 0 B, pa refaktoring nije pokvario performanse.

**Screenshot finalnog stanja Code Metrics alata:**

![Code Metrics - final](dodatak_izvjestaju/LejlaBajric/metrike-final.png)

### 4.3. Zaključak o refaktoringu

**Kratka analiza (maksimalno 3 rečenice):** Logika je podijeljena na male metode sa po jednom odgovornošću, pa glavna metoda čita kao opis algoritma, a V(G) joj je pao sa 12 na 2 i MI porastao sa 45 na 66. Odluke nisu nestale nego su raspoređene, tako da nijedna metoda konačne verzije nema V(G) veći od 4. Svih 15 regresijskih testova (`ProsjecnaOcjenaVerzijeTests`) prolazi, pa ponašanje metode nije promijenjeno.
