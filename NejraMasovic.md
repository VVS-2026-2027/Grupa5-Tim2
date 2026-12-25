# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

**Ime i prezime studenta:** Nejra Mašović  
**Broj indeksa:** 19787  
**Tim / Grupa:** Tim 2 / Grupa 5  
**Analizirana metoda:** `GlasanjeService.BrojGlasova()`

## 0. Proširenje metode

Početna metoda prebrojavala je glasove za određenu knjigu pomoću LINQ izraza. Kako bi se dobila metoda odgovarajuće ciklomatske kompleksnosti za analizu, uvedeno je filtriranje glasova prema odabranim članovima kluba i računanje procentualnog udjela glasova za knjigu.

Proširena metoda prima identifikator knjige, kolekciju odabranih članova i izlazni parametar `procenat`. Prva petlja izdvaja relevantne glasove, a druga među njima prebrojava glasove za traženu knjigu. Procenat se računa u odnosu na broj relevantnih glasova, a ne na broj članova. Ako je filter `null`, uzimaju se u obzir svi glasovi; ako je filter prazan ili nema relevantnih glasova, metoda vraća 0 i procenat 0%. Postojeće preopterećenje s jednim parametrom zadržano je radi kompatibilnosti. Proširena metoda ima ciklomatsku kompleksnost 11.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `be32bb8`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
|---|---:|---:|---|
| Ciklomatska kompleksnost V(G) | 11 | 11 | Rezultati se podudaraju. |
| Broj linija koda (LOC) | – | 52 | 19 izvršnih linija |
| Indeks održavanja (MI) | – | 53 | – |
| Dubina nasljeđivanja / Class Coupling | – | 1 / 3 | Dubina se odnosi na klasu. |

### 1.2. Kontrolni graf i IDE Code Metrics

**Kontrolni graf početne metode:**

![Kontrolni graf](dodatak_izvjestaju/NejraMasovic/kontrolni-graf.png)

- N = 19 čvorova, E = 28 grana, P = 1 povezana komponenta.
- V(G) = E − N + 2P = 28 − 19 + 2 = **11**.
- Čvorovi odlučivanja su 1, 2, 3, 6, 7, 9, 10, 12, 15 i 16, što daje 10 + 1 = 11. Početni složeni uslov razdvojen je na tri odluke zbog kratkog spoja.

**Oznake čvorova:**

| Čvor | Iskaz / odluka | Čvor | Iskaz / odluka |
|---|---|---|---|
| 1 | Inicijalizacija procenta i provjera broja glasova | 11 | Dodavanje glasa i `break` |
| 2 | Filter nije null? | 12 | Nema relevantnih glasova? |
| 3 | Filter prazan? | 13 | Povratak 0 |
| 4 | Povratak 0 | 14 | Inicijalizacija brojača |
| 5 | Kreiranje liste relevantnih glasova | 15 | Petlja kroz relevantne glasove |
| 6 | Petlja kroz sve glasove | 16 | Glas za traženu knjigu? |
| 7 | Filter je null? | 17 | Povećavanje brojača |
| 8 | Dodavanje glasa bez filtera | 18 | Računanje procenta i povratak rezultata |
| 9 | Petlja kroz odabrane članove | 19 | Izlaz |
| 10 | Poklapanje ID-a člana? | | |

**Code Metrics početne metode:**

![Početne metrike](dodatak_izvjestaju/NejraMasovic/metrike-baseline.png)

**Raspisane putanje u kontrolnom grafu:**

Zapis `(7-8-6)x4` označava četiri ponavljanja navedenog niza čvorova.

| Putanja | Čvorovi | Test |
|---|---|---|
| P1 | 1-4-19 | TC-01 |
| P2 | 1-2-3-4-19 | TC-02 |
| P3 | 1-2-5-6-7-8-6-12-14-15-16-17-15-18-19 | TC-03 |
| P4 | 1-2-5-6-7-8-6-12-14-15-16-15-18-19 | TC-04 |
| P5 | 1-2-5-6-(7-8-6)x4-12-14-15-(16-17-15-16-15)x2-18-19 | TC-05 |
| P6 | 1-2-3-5-6-7-9-10-11-6-12-14-15-16-17-15-18-19 | TC-06 |
| P7 | 1-2-3-5-6-7-9-10-9-6-12-13-19 | TC-07 |
| P8 | 1-2-3-5-6-7-9-10-9-10-11-6-12-14-15-16-17-15-18-19 | TC-08 |
| P9 | 1-2-3-5-6-7-9-10-11-6-7-9-10-9-10-11-6-7-9-(10-9)x3-6-7-9-(10-9)x2-10-11-6-7-9-(10-9)x3-6-12-14-15-16-17-15-(16-15)x2-18-19 | TC-09 |
| P10 | 1-2-3-5-6-(7-9-10-9-10-9-6)x2-12-13-19 | TC-10 |

Ovih deset ostvarivih nezavisnih putanja pokriva svih 28 grana grafa. Iako je V(G) = 11, broj iteracija druge petlje zavisi od broja glasova dodatih u privremenu listu, pa sve strukturno nezavisne putanje nisu izvršive. Zbog petlji nije moguće konačnim skupom testova obuhvatiti sve putanje.

### 1.3. Diskusija kvaliteta koda

Kompleksnost 11 i indeks održavanja 53 ukazuju na potrebu za poboljšanjem preglednosti metode. Najveći nedostaci početnog rješenja su ugniježđena pretraga odabranih članova, kreiranje privremene liste i dodatni prolazak kroz relevantne glasove. Ovi dijelovi predstavljaju osnovu za kasniju optimizaciju.

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `bd849cf`

Testovi su implementirani korištenjem MSTest-a u datoteci [BrojGlasovaWhiteBoxTests.cs](DigitalniKlubCitalaca.Tests/Nejra/BrojGlasovaWhiteBoxTests.cs).

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? | Obrazloženje | Testovi |
|---|---|---|---|
| Statement coverage | Da | Obuhvaćene sve izvršive naredbe, uključujući ranije povratke. | TC-01–TC-10 |
| Branch (Decision) coverage | Da | Provjereni tačni i netačni ishodi svih odluka. | TC-01–TC-10 |
| Condition coverage | Da | Svaki pojedinačni uslov ima oba ostvariva ishoda. | TC-01–TC-10 |
| Multiple condition coverage | Da, ostvarive kombinacije | Obuhvaćene sve četiri moguće evaluacije početnog složenog uslova. | TC-01, TC-02, TC-03, TC-06 |
| MC/DC coverage | Da, uz ograničenje | Ispitan uticaj pojedinačnih uslova na odluku, uz maskiranje zbog kratkog spoja. | TC-01/06, TC-02/03, TC-02/06 |
| Loop coverage | Da | Provjereni preskakanje petlji, jedna i više iteracija, uspješna i neuspješna pretraga. | TC-01–TC-10, TC-12, TC-14 |
| Data flow coverage | Da | Ispitani odabrani parovi definicija i upotreba varijabli. | TC-01–TC-07, TC-09–TC-14 |
| Path coverage | Djelimično | Testirano deset ostvarivih baznih putanja; potpuna pokrivenost svih putanja nije moguća zbog petlji. | TC-01–TC-10 |

**MC/DC analiza:** Početni izraz je `A || (B && C)`, gdje A označava da nema glasova, B da filter nije null, a C da je filter prazan.

| Test | A | B | C | Ishod |
|---|---|---|---|---|
| TC-01 | T | – | – | T |
| TC-02 | F | T | T | T |
| TC-03 | F | F | – | F |
| TC-06 | F | T | F | F |

Par TC-01/TC-06 ispituje uticaj A, TC-02/TC-03 uticaj B uz maskirani C, a TC-02/TC-06 uticaj C. Crta označava da uslov nije evaluiran. Stroga nezavisna evaluacija C uz null filter nije moguća.

**Data flow:** Za `procenat` ispitane su putanje 1 → 4/13 i 18 → 19 (TC-01, TC-02, TC-07, TC-03, TC-09); za `relevantniGlasovi` čvorovi 5 → 12 i 5 → 8/11 → 12/15 (TC-07, TC-03, TC-06, TC-09); za `brojGlasova` čvorovi 14 → 18 i 14 → 17 → 18 (TC-04, TC-03, TC-05, TC-14). Ovo su odabrani parovi definicija i upotreba, a ne dokaz potpune all-DU pokrivenosti.

### 2.2. Dizajnirani testni slučajevi (Pregled)

U ulazu su glasovi zapisani kao parovi (ID člana, ID knjige), a tražena knjiga ima ID 10. Očekivani izlaz predstavlja broj glasova i procenat.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri (glasovi; filter) | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva |
|---|---|---|---|---|
| TC-01 | `BrojGlasova_BezGlasova_VracaNulu` | []; [1] | (0, 0%) | P1: nema glasova, 1→4 |
| TC-02 | `BrojGlasova_PraznaListaClanova_VracaNulu` | [(1,10)]; [] | (0, 0%) | P2: prazna lista, 3→4 |
| TC-03 | `BrojGlasova_JedanGlas_VracaStoPosto` | [(1,10)]; null | (1, 100%) | P3: 7→8, 16→17 |
| TC-04 | `BrojGlasova_DrugaKnjiga_VracaNulu` | [(1,20)]; null | (0, 0%) | P4: 16→15 bez povećanja |
| TC-05 | `BrojGlasova_ViseGlasova_RacunaProcenat` | [(1,10),(2,20),(3,10),(4,30)]; null | (2, 50%) | P5: ponavljanje petlji, oba ishoda 16 |
| TC-06 | `BrojGlasova_OdabraniClan_VracaGlas` | [(1,10)]; [1] | (1, 100%) | P6: 10→11, break u prvoj iteraciji |
| TC-07 | `BrojGlasova_ClanNijeOdabran_VracaNulu` | [(1,10)]; [2] | (0, 0%) | P7: 10→9, 9→6, 12→13 |
| TC-08 | `BrojGlasova_ClanPronadjenUDrugojIteraciji` | [(2,10)]; [1,2] | (1, 100%) | P8: 10→9→10→11 |
| TC-09 | `BrojGlasova_FilterClanova_RacunaTacanProcenat` | [(1,10),(2,20),(3,10),(4,30),(5,10)]; [1,2,4] | (1, približno 33,3333%) | P9: kombinovane grane i preračunavanje nad 3 relevantna glasa |
| TC-10 | `BrojGlasova_NemaRelevantnihGlasova` | [(1,10),(2,20)]; [3,4] | (0, 0%) | P10: višestruke neuspješne pretrage, 12→13 |
| TC-11 | `BrojGlasova_RelevantanGlasZaDruguKnjigu` | [(1,10),(2,20)]; [2] | (0, 0%) | Filter ima pogodak, 16→15 bez povećanja |
| TC-12 | `BrojGlasova_DuplikatiClanova_NeBrojiDvostruko` | [(1,10),(2,20)]; [1,1,2] | (1, 50%) | 10→11 uz break, bez dupliranja |
| TC-13 | `BrojGlasova_ClanBezGlasa_NeUticeNaProcenat` | [(1,10)]; [1,3] | (1, 100%) | Nazivnik je broj relevantnih glasova, ne članova |
| TC-14 | `BrojGlasova_SviGlasoviZaIstuKnjigu` | [(1,10),(2,10),(3,10)]; [1,2,3] | (3, 100%) | Više povećanja u čvoru 17 |
| TC-15 | `BrojGlasova_NepostojeciClan_VracaNulu` | [(1,10)]; [99] | (0, 0%) | Nepostojeći ID, 12→13 |
| TC-16 | `BrojGlasova_StariPoziv_ZadrzavaFunkcionalnost` | [(1,10),(2,20),(3,10)]; stari potpis | 2 | Kompatibilnost jednoparametarske metode |

### 2.3. Dokaz izvršavanja i pokrivenosti

![Test Runner – white-box testovi](dodatak_izvjestaju/NejraMasovic/test-runner-whitebox.png)

![Code Coverage – početna metoda](dodatak_izvjestaju/NejraMasovic/code-coverage-baseline.png)

Svih 16 white-box testova je uspješno izvršeno. [Coverlet izvještaj](dodatak_izvjestaju/NejraMasovic/branch-coverage-baseline.png) za oba preopterećenja metode `BrojGlasova()` potvrđuje 100% line coverage i 100% branch coverage. Ostale tehnike provjerene su analizom grafa i testnih slučajeva.

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** `Stopwatch` i `GC.GetAllocatedBytesForCurrentThread()` u [konzolnom projektu za mjerenja](DigitalniKlubCitalaca.Mjerenja.Nejra/Program.cs), u Release konfiguraciji. Korišteno je 1000 glasova raspoređenih na 10 knjiga, a testirane su dvije varijante: bez filtera i s filterom od 500 članova. Očekivani rezultat je 100 glasova (10% bez filtera i 20% s filterom). Nakon 100 poziva za zagrijavanje izvršena su tri mjerenja po 1000 poziva; prikazane su medijane prosječnih vrijednosti po pozivu.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

Vrijednosti u tabeli navedene su redoslijedom **bez filtera / s filterom**.

| Faza / Tehnika tuninga | Git commit hash | Opis izmjene | Vrijeme (ms/poziv) | Memorija (B/poziv) | V(G) | MI |
|---|---|---|---:|---:|---:|---:|
| 0. Baseline | `be32bb8` | Pretraga članova i privremena lista glasova. | 0,013410 / 0,774330 | 16600 / 40384 | 11 | 53 |
| 1. Efikasnija struktura podataka | `4c54d01` | Uveden `HashSet<int>` umjesto ugniježđene pretrage članova. | 0,009945 / 0,017462 | 16600 / 16872 | 11 | 54 |
| 2. Spajanje petlji (Jamming) | `15c0fb5` | Relevantni glasovi i glasovi za knjigu broje se u istoj petlji bez privremene liste. | 0,005884 / 0,021849 | 0 / 8488 | 10 | 55 |
| 3. Izmještanje uslova iz petlje (Unswitching) | `aae3f3c` | Provjera filtera izdvojena je iz petlje, pa postoje dvije odvojene putanje obrade. | 0,005575 / 0,018568 | 0 / 8488 | 10 | 51 |

Sve četiri verzije metode sačuvane su u klasi `GlasanjeService` pod nazivima `BrojGlasova0`, `BrojGlasova1`, `BrojGlasova2` i `BrojGlasova3`.

**Dokazi mjerenja:**

| Faza | Mjerenje performansi | Code Metrics |
|---|---|---|
| Baseline | [Mjerenje](dodatak_izvjestaju/NejraMasovic/mjerenje-baseline.png) | [Početne metrike](dodatak_izvjestaju/NejraMasovic/metrike-baseline.png) |
| Tuning 1 | [Mjerenje](dodatak_izvjestaju/NejraMasovic/mjerenje-tuning1.png) | [BrojGlasova1](dodatak_izvjestaju/NejraMasovic/metrike-final.png) |
| Tuning 2 | [Mjerenje](dodatak_izvjestaju/NejraMasovic/mjerenje-tuning2.png) | [BrojGlasova2](dodatak_izvjestaju/NejraMasovic/metrike-final.png) |
| Tuning 3 | [Mjerenje](dodatak_izvjestaju/NejraMasovic/mjerenje-tuning3.png) | [BrojGlasova3](dodatak_izvjestaju/NejraMasovic/metrike-final.png) |

Zajednički prikaz završnih metrika sadrži sve numerisane verzije. Nakon svake optimizacije svih 16 white-box testova je prošlo.

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

Najveće ubrzanje s filterom ostvareno je uvođenjem `HashSet<int>`, jer više nije potrebno linearno pretraživati odabrane članove za svaki glas. Spajanjem petlji uklonjene su alokacije privremene liste, iako je izmjereno vrijeme s filterom poraslo u odnosu na prvu optimizaciju. Treća optimizacija uklanja ponovljenu provjeru filtera i donosi dodatno ubrzanje, ali zbog razdvajanja putanja broj linija porastao je sa 46 na 64, a MI je opao sa 55 na 51.

U odnosu na početnu verziju, nakon treće optimizacije vrijeme je smanjeno za približno 58,4% bez filtera i 97,6% s filterom. Bez filtera više nema zabilježenih novih alokacija po pozivu, dok je s filterom memorija smanjena sa 40384 B na 8488 B. Ciklomatska kompleksnost smanjena je sa 11 na 10. Rezultati pokazuju da brži kod nije nužno i pregledniji, zbog čega je izvršen refaktoring.

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `fb10e98`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene |
|---|---|---|---|
| 1. | Extract Method | Routine Level Refactorings, slajd 24 – Extract a routine. | Izdvojene metode `PrebrojGlasoveBezFiltera` i `PrebrojGlasoveSaFilterom`. |
| 2. | Razdvajanje ponašanja prema parametru | Routine Level Refactorings, slajd 24 – Separate routines whose behavior depends on parameters passed in. | Glavna metoda bira pomoćnu metodu zavisno od filtera. |
| 3. | Replace Magic Number with Named Constant | Data Level Refactorings, slajd 18 – Replace a magic number with a named constant. | Vrijednost 100.0 zamijenjena je konstantom `FaktorProcenta`. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena |
|---|---:|---:|---:|
| Ciklomatska kompleksnost V(G) | 10 | 5 | −5 |
| Broj linija koda (LOC) | 64 | 42 | −22 |
| Indeks održavanja (MI) | 51 | 59 | +8 |
| Class Coupling | 5 | 3 | −2 |

![Code Metrics nakon refaktoringa](dodatak_izvjestaju/NejraMasovic/metrike-final.png)

Tabela prikazuje metrike glavne metode. Pomoćne metode `PrebrojGlasoveBezFiltera` i `PrebrojGlasoveSaFilterom` imaju redom kompleksnost 3 i 4, LOC 14 i 27 te MI 73 i 63. Ukupni broj linija ove tri metode iznosi 83, jer je postojeća logika raspoređena u manje cjeline.

**Poređenje performansi:**

| Scenarij | Vrijeme nakon tuninga (ms/poziv) | Vrijeme nakon refaktoringa (ms/poziv) | Memorija nakon tuninga (B/poziv) | Memorija nakon refaktoringa (B/poziv) |
|---|---:|---:|---:|---:|
| Bez filtera | 0,005575 | 0,005596 | 0 | 0 |
| S filterom | 0,018568 | 0,017320 | 8488 | 8488 |

[Mjerenje nakon refaktoringa](dodatak_izvjestaju/NejraMasovic/mjerenje-final.png)

**Dokazi regresijskog testiranja:** [Test Runner](dodatak_izvjestaju/NejraMasovic/testovi-final.png) i [Code Coverage](dodatak_izvjestaju/NejraMasovic/branch-coverage-final.png).

### 4.3. Zaključak o refaktoringu

Refaktoringom je poboljšana čitljivost glavne metode, a indeks održavanja porastao je sa 51 na 59. Smanjenje njene kompleksnosti sa 10 na 5 rezultat je izdvajanja logike u dvije pomoćne metode, a ne uklanjanja svih odluka. U odnosu na početnu verziju, završno vrijeme izvršavanja smanjeno je za 58,27% bez filtera i 97,76% s filterom, uz zadržane uštede memorije. Nakon refaktoringa svih 501 testova je uspješno izvršeno, a 16 ciljanih testova pokriva 100% linija i grana glavne i obje pomoćne metode.

AI alat korišten je kao pomoć u pripremi koda, testova i izvještaja.
