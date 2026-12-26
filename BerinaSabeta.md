# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

- **Ime i prezime studenta:** Berina Šabeta
- **Broj indeksa:** 19729
- **Tim / Grupa:** Grupa 5 – Tim 2 (Digitalni klub čitalaca)
- **Analizirana metoda:** `OcjenaService.TopKnjige(int n, int minBrojOcjena)`

---

## 0. Proširenje metode

Početna metoda `TopKnjige(int n)` bila je jedan LINQ izraz sa kompleksnošću 1, bez petlji i if iskaza, pa je proširena prije početka rada. Proširena metoda je u fajlu `OcjenaService.TopKnjige.cs`, a stara je ostala nepromijenjena.

Nova metoda ima ova četiri dijela:

1. **Provjera ulaza**: za `n` manji od 1 ili `minBrojOcjena` manji od 1 baca se izuzetak.
2. **Računanje prosjeka i broja ocjena** svake knjige u petljama, umjesto LINQ-a.
3. **Minimalan broj ocjena** (`minBrojOcjena`): knjiga sa premalo ocjena se ne rangira.
4. **Rangiranje umetanjem**: knjige se porede po prosjeku, a kod istog prosjeka po broju ocjena. U listi ostaje najviše `n` knjiga.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `efd56c8`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
|---|:-:|:-:|---|
| Ciklomatska kompleksnost (V(G)) | 12 | 12 | Identično |
| Broj linija koda (LOC) | - | 51 (izvršnih 23) | - |
| Indeks održavanja (MI) | - | 49 | - |
| Dubina nasljeđivanja / Coupling | - | 1 (klasa) / 7 | - |

Ručni proračun:

- V(G) = e − n + 2p = 33 − 23 + 2 · 1 = **12**
- V(G) = broj binarnih odluka + 1 = 11 + 1 = **12** (čvorovi 1, 2, 5, 6, 9, 11, 12, 14, 16, 17 i 20)
- V(G) = broj regija = 11 zatvorenih + 1 vanjska = **12**

### 1.2. Kontrolni graf i IDE Code Metrics

**Rukom nacrtan kontrolni graf (CFG):**

![Kontrolni graf](dodatak_izvjestaju/BerinaSabeta/kontrolni-graf.jpeg)

| Čvor | Kod | Čvor | Kod |
|:-:|---|:-:|---|
| 1 | `n <= 0` | 13 | `suma += ...; broj++` |
| 2 | `minBrojOcjena < 1` | 14 | `if (broj >= minBrojOcjena)` |
| 3 | `throw` | 15 | `novi = ...; pozicija = 0` |
| 4 | `knjige = new List` | 16 | `pozicija < rang.Count` |
| 5 | `foreach (o in _ocjene)` | 17 | `rang[pozicija].CompareTo(novi) >= 0` |
| 6 | `if (!knjige.Contains(...))` | 18 | `pozicija++` |
| 7 | `knjige.Add(...)` | 19 | `Insert(...)` u `rezultat` i `rang` |
| 8 | `rezultat = ...; rang = ...` | 20 | `if (rezultat.Count > n)` |
| 9 | `foreach (knjigaId in knjige)` | 21 | `RemoveAt(n)` iz `rezultat` i `rang` |
| 10 | `suma = 0; broj = 0` | 22 | `return rezultat` |
| 11 | `foreach (o in _ocjene)` | 23 | kraj metode |
| 12 | `if (o.Key.KnjigaId == knjigaId)` | | |

**Screenshot IDE Code Metrics alata:**

![Code Metrics - baseline](dodatak_izvjestaju/BerinaSabeta/metrike-baseline.png)

**Raspisane putanje u kontrolnom grafu:** metoda ima četiri petlje i broj prolaza zavisi od podataka, zato nisam mogla ispisati baš sve putanje, nego samo nezavisne. Oznaka `x2` iza zagrade znači dva uzastopna prolaza kroz te čvorove.

| Put | Čvorovi | Test |
|:-:|---|:-:|
| P1 | 1-3-23 | TC-01 |
| P2 | 1-2-3-23 | TC-02 |
| P3 | 1-2-4-5-8-9-22-23 | TC-03 |
| P4 | 1-2-4-5-6-7-5-8-9-10-11-12-13-11-14-9-22-23 | TC-04 |
| P5 | 1-2-4-5-6-7-5-8-9-10-11-12-13-11-14-15-16-19-20-9-22-23 | TC-05 |
| P6 | 1-2-4-5-6-7-5-6-5-8-9-10-(11-12-13)x2-11-14-15-16-19-20-9-22-23 | TC-06 |
| P7 | 1-2-4-(5-6-7)x2-5-8-9-10-11-12-13-11-12-11-14-15-16-19-20-9-10-11-12-11-12-13-11-14-15-16-17-18-16-19-20-9-22-23 | TC-07 |
| P8 | 1-2-4-(5-6-7)x2-5-8-9-10-11-12-13-11-12-11-14-15-16-19-20-9-10-11-12-11-12-13-11-14-15-16-17-19-20-9-22-23 | TC-08 |
| P9 | 1-2-4-(5-6-7)x2-5-8-9-10-11-12-13-11-12-11-14-15-16-19-20-9-10-11-12-11-12-13-11-14-15-16-17-18-16-19-20-21-9-22-23 | TC-09 |
| P10 | 1-2-4-(5-6-7)x2-5-6-5-8-9-10-11-12-13-(11-12)x2-11-14-15-16-19-20-9-10-11-12-(11-12-13)x2-11-14-15-16-17-19-20-9-22-23 | TC-10 |

V(G) = 12 je gornja granica broja nezavisnih puteva, a izvodljivo ih je 10. Dva otpadaju jer su dijelovi koda povezani: svaka ocjena pripada tačno jednoj knjizi (broj prolaza kroz čvor 13 jednak je broju ulazaka u petlju 5), a svaka knjiga dodana u čvoru 7 obradi se tačno jednom u petlji 9. Putevi P1–P10 zajedno prolaze svih 33 grane.

### 1.3. Diskusija kvaliteta koda

**Kratka analiza:** V(G) je 12, znači malo iznad preporučene granice od 10, i samo za nezavisne puteve mi je trebalo 10 testova. MI je 49, a tek od 65 se metoda smatra umjerenom za održavanje, tako da ova spada u teške. Najveći problem je što sve radi na jednom mjestu: provjerava parametre, traži knjige, sabira ocjene i rangira, a uz to ima petlju u petlji.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `5817811`

Testovi su u `DigitalniKlubCitalaca.Tests/Berina/TopKnjigeWhiteBoxTests.cs`.

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Unit testovi (ID iz 2.2) |
|---|:-:|---|---|
| Statement coverage | Da | / | TC-01 i TC-09 zajedno prolaze sve čvorove |
| Branch (Decision) coverage | Da | / | TC-01 do TC-09 (sve 33 grane), dodatno TC-11, TC-14 i TC-16 |
| Condition coverage | Da | Dva složena uslova: validacija (1, 2) i petlja `while` (16, 17) | TC-01, TC-02, TC-03; TC-05, TC-07, TC-08; TC-12 (jednakost) |
| MCDC coverage | Da | Po 2 uslova, pa N + 1 = 3 testa. Validacija: (T, –), (F, T), (F, F); `while`: (F, –), (T, T), (T, F) | TC-01, TC-02, TC-03; TC-05, TC-07, TC-08 |
| Loop coverage | Da | Petlje nemaju fiksan maksimum, pa se n−1, n, n+1 ne testira. Petlja 11 se ne može izvršiti 0 puta, jer se do nje dolazi samo ako postoji bar jedna ocjena | TC-03 (0), TC-05 (1), TC-06 (unutrašnja petlja 11: 2, vanjska na minimumu), TC-07 (vanjska: 2), TC-13 i TC-15 (više prolaza) |
| Data flow coverage | Da | Pokriveni su glavni DU parovi (tabela ispod) | TC-03, TC-05, TC-06, TC-07, TC-09, TC-10, TC-13, TC-14, TC-15 |
| Path coverage | Djelimično | Potpuna pokrivenost nije moguća zbog petlji (neograničen broj puteva); pokriveno je svih 10 izvodljivih nezavisnih puteva | TC-01 do TC-10 |

Lijevo od strelice je čvor u kojem varijabla dobija vrijednost, a desno čvor u kojem se koristi:

| Varijabla | Parovi | Testovi |
|---|---|---|
| `knjige` | 4→6, 4→9, 7→6, 7→9 | TC-05, TC-03, TC-06, TC-05 |
| `suma`, `broj` | 10→13, 13→13, 13→14 (samo `broj`), 13→15 | TC-05, TC-06, TC-05, TC-05 |
| `novi` | 15→17, 15→19 | TC-07, TC-05 |
| `pozicija` | 15→16, 15→17, 15→18, 15→19, 18→16, 18→17, 18→18, 18→19 | TC-05, TC-07, TC-13 |
| `rang` | 8→16, 19→16, 19→17, 21→16, 21→17 | TC-05, TC-07, TC-15 |
| `rezultat` | 8→22, 19→20, 19→21, 19→22, 21→22 | TC-03, TC-05, TC-09 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

Ocjene su zapisane kao korisnik→knjiga:ocjena, npr. `K1→10:5`.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva |
|---|---|---|---|---|
| TC-01 | `TopKnjige_NNula_BacaIzuzetak` | n = 0, min = 1 | `ArgumentOutOfRangeException` | P1 |
| TC-02 | `TopKnjige_MinimumNula_BacaIzuzetak` | n = 1, min = 0 | `ArgumentOutOfRangeException` | P2 |
| TC-03 | `TopKnjige_NemaOcjena_VracaPraznuListu` | nema ocjena; n = 3, min = 1 | prazna lista | P3 |
| TC-04 | `TopKnjige_PremaloOcjena_KnjigaSePreskace` | K1→10:5; n = 3, min = 2 | prazna lista | P4, grana 14-9 |
| TC-05 | `TopKnjige_JednaKnjiga_VracaTuKnjigu` | K1→10:5; n = 3, min = 1 | [10] | P5 |
| TC-06 | `TopKnjige_DvijeOcjeneIsteKnjige_KnjigaSeJavljaJednom` | K1→10:5, K2→10:4; n = 3, min = 1 | [10] | P6, grana 6-5 |
| TC-07 | `TopKnjige_DrugaKnjigaLosija_IdeNaKraj` | K1→10:5, K1→20:3; n = 2, min = 1 | [10, 20] | P7, 16-17-18-16 |
| TC-08 | `TopKnjige_DrugaKnjigaBolja_IdeNaPocetak` | K1→10:3, K1→20:5; n = 2, min = 1 | [20, 10] | P8, grana 17-19 |
| TC-09 | `TopKnjige_ListaPunaNovaLosija_NovaSeIzbacuje` | K1→10:5, K1→20:3; n = 1, min = 1 | [10] | P9, grana 20-21 |
| TC-10 | `TopKnjige_IstiProsjek_PrednostImaViseOcjena` | K1→10:4, K1→20:4, K2→20:4; n = 2, min = 1 | [20, 10] | P10 |
| TC-11 | `TopKnjige_ListaPunaNovaBolja_StaraSeIzbacuje` | K1→10:3, K1→20:5; n = 1, min = 1 | [20] | 16-17-19-20-21 |
| TC-12 | `TopKnjige_IstiProsjekIBroj_OstajeRedoslijedUnosa` | K1→10:4, K1→20:4; n = 2, min = 1 | [10, 20] | 17-18 (jednakost) |
| TC-13 | `TopKnjige_TriKnjige_SortiranePoProsjeku` | K1→10:5, K1→20:4, K1→30:3; n = 3, min = 1 | [10, 20, 30] | (16-17-18)x2-16-19 |
| TC-14 | `TopKnjige_SamoJednaImaDovoljnoOcjena_VracaSamoNju` | K1→10:5, K1→20:4, K2→20:4; n = 3, min = 2 | [20] | 14-9 i 14-15 |
| TC-15 | `TopKnjige_CetiriKnjige_VracaDvijeNajbolje` | K1→10:5, K1→20:2, K1→30:4, K1→40:3; n = 2, min = 1 | [10, 30] | 20-21-9 dva puta |
| TC-16 | `TopKnjige_NOkoBrojaKnjiga_VracaNajviseN` | tri knjige kao u TC-13; n = 2 / 3 / 4 | 2 / 3 / 3 knjige | 20-21 i 20-9 |

### 2.3. Dokaz izvršavanja i pokrivenosti

Test Explorer prikazuje 18 uspješnih testova, jer se TC-16 pokreće za tri vrijednosti `n`. Metoda `TopKnjige(int, int)` je u potpunosti pokrivena, i po blokovima i po linijama (100 %).

![Test Runner](dodatak_izvjestaju/BerinaSabeta/test-runner.png)

![Code Coverage](dodatak_izvjestaju/BerinaSabeta/code-coverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** `Stopwatch` za vrijeme i `GC.GetAllocatedBytesForCurrentThread()` za memoriju (broj iteracija: 1000), a dodatno i Diagnostic Tools u Visual Studiju. Program za mjerenje je u projektu `DigitalniKlubCitalaca.Mjerenja.Berina` (commit `a6f157e`). Svaka verzija je tražila 50 najboljih od 500 knjiga, uz najmanje 5 ocjena po knjizi, a ukupno je bilo oko 9800 ocjena od 1000 korisnika.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja (µs) | Alocirana memorija (B) | McCabe (V(G)) | Indeks održavanja (MI) |
|---|:-:|---|:-:|:-:|:-:|:-:|
| 0. Baseline (prije tuninga) | `efd56c8` | Početno stanje metode | 21351.9 | 7088 | 12 | 49 |
| 1. Tuning podataka: indeksna struktura za bržu pretragu – `TopKnjige1` | `4c4bf15` | Lista knjiga i provjera `Contains` zamijenjene su sa `HashSet`. | 18741.5 | 30496 | 11 | 50 |
| 2. Tuning petlji: jamming – `TopKnjige2` | `7333eca` | Traženje knjiga i sabiranje ocjena spojeni su u jedan prolaz, a zbirovi se čuvaju u rječniku. | 248.4 | 64480 | 9 | 51 |
| 3. Tuning logičkih izraza: prekid provjere čim je rezultat poznat – `TopKnjige3` | `288960d` | Kad je lista puna, knjiga koja nije bolja od posljednje odmah se preskače. | 210.4 | 64480 | 11 | 50 |

Program sam u Release konfiguraciji pokrenula tri puta, a u tabelu upisala srednju od tri vrijednosti, preračunatu na jedan poziv. V(G) sam za svaku verziju izbrojala i ručno i dobila isto što i Code Metrics. Da verzije i dalje daju isti rezultat provjeravaju testovi u `TopKnjigeVerzijeTests`.

![Mjerenje](dodatak_izvjestaju/BerinaSabeta/mjerenje.png)

![Code Metrics - tuning](dodatak_izvjestaju/BerinaSabeta/metrike-tuning.png)

**Diagnostic Tools:** prvi snapshot je napravljen prije petlje sa pozivima, a drugi poslije nje. Program je ovdje pokrenut u Debug konfiguraciji, zato je sporiji nego u tabeli.

![Snapshot - tuning 1](dodatak_izvjestaju/BerinaSabeta/snapshot-tuning1.png)

**Tuning 1:** 1000 poziva je trajalo 73,7 s. Graf memorije je cijelo vrijeme ravan, na oko 13 MB, a heap je na kraju čak malo manji (405,12 → 403,71 KB), što znači da GC počisti sve što metoda privremeno napravi.

![Snapshot - tuning 2](dodatak_izvjestaju/BerinaSabeta/snapshot-tuning2.png)

**Tuning 2:** vrijeme je palo na 0,91 s. Na početku petlje memorija skoči sa 13 na oko 16 MB, jer se u svakom pozivu pravi rječnik, i tu ostane. Heap se praktično ne mijenja (405,48 → 403,71 KB).

![Snapshot - tuning 3](dodatak_izvjestaju/BerinaSabeta/snapshot-tuning3.png)

**Tuning 3:** vrijeme je 0,72 s. Memorija nakratko dođe do oko 21 MB, pa se spusti, a heap završi na istoj vrijednosti kao kod prva dva tuninga (403,71 KB).

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `288960d`

**Kratka analiza:** Najviše je pomogao jamming, jer se kroz ocjene sada prolazi samo jednom, a ne ponovo za svaku knjigu, pa je vrijeme palo sa 18741.5 na 248.4 µs. Na kraju je metoda oko 101 put brža nego na početku, ali troši više memorije (64480 B umjesto 7088 B) jer se zbirovi čuvaju u rječniku. V(G) je pao sa 12 na 9 kad su petlje spojene, a u trećem tuningu porastao na 11 zbog novog uslova. MI se skoro nije mijenjao (49 do 51), jer je metoda i dalje ostala u jednom komadu.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `fc77dd6`

### 4.1. Pregled refaktoring koraka po checklisti

Refaktoring je rađen nad `TopKnjige3`, koja ima V(G) = 11 i MI = 50. Zadnje dvije kolone pokazuju metrike glavne metode poslije svakog koraka.

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu | V(G) | MI |
|:-:|---|---|---|:-:|:-:|
| 1. | Replace Magic Number (`TopKnjigeRefaktoring1`) | Data Level – *Replace a magic number with a named constant* | Broj 1 u `Math.Round` zamijenjen konstantom `BrojDecimala` | 11 | 50 |
| 2. | Rename Variable (`TopKnjigeRefaktoring1`) | Data Level – *Rename a variable with a clearer or more informative name* | `n` → `brojKnjiga`, `novi` → `rangKnjige`, `zbirovi` → `zbirPoKnjizi`, `o` → `ocjena` | 11 | ↑ isto |
| 3. | Introduce Intermediate Variable (`TopKnjigeRefaktoring1`) | Data Level – *Introduce an intermediate variable* | Složeni uslov za preskakanje izdvojen u varijablu `neUlaziURang` | 11 | ↑ isto |
| 4. | Introduce Object (`TopKnjigeRefaktoring2`) | Data Level – *Convert a data primitive to a class* (code smell: povezani podaci nisu organizovani u klase) | Povezane liste `rezultat` i `rang` spojene u jednu listu objekata `StavkaRanga` | 11 | 51 |
| 5. | Extract Method (`TopKnjigeRefaktoring3`) | Routine Level – *Extract a routine* | Izdvojene `ProvjeriTopParametre`, `SaberiPoKnjigama`, `UbaciURang` i `NadjiPoziciju` | 3 | 64 |
| 6. | Extract Boolean Function (`TopKnjigeRefaktoring3`) | Statement Level – *Move a complex boolean expression into a well-named boolean function* | Složeni uslov za preskakanje izdvojen u metodu `NeUlaziURang` | 3 | ↑ isto |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena (Δ) |
|---|:-:|:-:|:-:|
| Ciklomatska kompleksnost (V(G)) | 11 | 3 | −8 |
| Broj linija koda (LOC) | 41 | 16 | −25 |
| Indeks održavanja (MI) | 50 | 64 | +14 |

U tabeli je samo glavna metoda. Pomoćne metode imaju ove vrijednosti:

| Metoda | V(G) | LOC | MI |
|---|:-:|:-:|:-:|
| `ProvjeriTopParametre` | 3 | 5 | 88 |
| `SaberiPoKnjigama` | 2 | 10 | 69 |
| `UbaciURang` | 3 | 10 | 77 |
| `NeUlaziURang` | 2 | 2 | 88 |
| `NadjiPoziciju` | 3 | 7 | 76 |

Koda je ukupno malo više nego prije (50 linija umjesto 41), ali je podijeljen u kratke metode. Konačna verzija treba 206.0 µs i 65080 B po pozivu, znači skoro isto kao `TopKnjige3`.

**Screenshot finalnog stanja Code Metrics alata:**

![Code Metrics - final](dodatak_izvjestaju/BerinaSabeta/metrike-final.png)

### 4.3. Zaključak o refaktoringu

**Kratka analiza:** Najviše je pomoglo izdvajanje dijelova u manje metode, pa je V(G) glavne metode pao sa 11 na 3, a MI porastao sa 50 na 64, skoro do granice od 65 za umjereno održavanje. Uslovi nisu nestali, samo su raspoređeni, i sada nijedna metoda nema V(G) veći od 3. Regresijski testovi prolaze i vrijeme je ostalo skoro isto, tako da refaktoring nije ništa pokvario.
