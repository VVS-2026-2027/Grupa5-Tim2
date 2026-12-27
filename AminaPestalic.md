# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

- **Ime i prezime studenta:** Amina Peštalić
- **Broj indeksa:** 19777
- **Tim / Grupa:** Grupa 5 – Tim 2 (Digitalni klub čitalaca)
- **Analizirana metoda:** `CitalackaGrupaController.DostupneGrupe()`

---

## 0. Proširenje metode

Metoda `DostupneGrupe` prikazuje čitalačke grupe kojima se prijavljeni korisnik može pridružiti. Iz rezultata se isključuju grupe u kojima je korisnik već član i grupe za koje ima zahtjev na čekanju, uz mogućnost filtriranja po regiji i žanru.

Početna implementacija koristila je LINQ operaciju `OrderByDescending` za sortiranje grupa prema datumu kreiranja. Sortiranje je zamijenjeno algoritmom Insertion Sort, čime su uvedene dodatne petlje i složeni uslov.

Proširenjem metode postignuta je ciklomatska kompleksnost 9, uz očuvanje postojeće funkcionalnosti.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `7815a54`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat alata | Napomena |
|---|---:|---:|---|
| Ciklomatska kompleksnost V(G) | 9 | 9 | Identično |
| Broj linija koda (LOC) | 58 | – | Zasebno prebrojavanje |
| Indeks održavanja (MI) | – | 43 | |
| Class Coupling | – | 23 | |
| Dubina nasljeđivanja (DIT) | 3 | – | Ručno   određena za klasu CitalackaGrupaController |

Ručni proračun za glavni kontrolni graf:

- N = 18
- E = 23
- P = 1

V(G) = E − N + 2P = 23 − 18 + 2 · 1 = **7**

Glavni kontrolni graf ima šest binarnih odluka, pa se isti rezultat dobija kao 6 + 1 = 7.

Dodatna dva grananja nalaze se unutar LINQ predikata za provjeru zahtjeva na čekanju i dostupnosti grupa.

Ukupna ciklomatska kompleksnost iznosi:

V(G) = 7 + 1 + 1 = **9**

Dobijeni rezultat odgovara rezultatu Roslyn Code Metrics analize.

### 1.2. Kontrolni graf i IDE Code Metrics

**Rukom nacrtan kontrolni graf:**

![Kontrolni graf](dodatak_izvjestaju/AminaPestalic/kontrolni_graf.jpeg)

**Dodatna grananja unutar LINQ predikata:**

![LINQ predikati](dodatak_izvjestaju/AminaPestalic/linq_predikati.jpeg)

| Čvor | Opis | Čvor | Opis |
|---:|---|---:|---|
| 1 | Početak | 10 | i < Count |
| 2 | korisnik == null | 11 | Trenutna grupa, j = i - 1 |
| 3 | Redirect na prijavu | 12 | j >= 0 |
| 4 | Dohvatanje podataka i opcija | 13 | Poređenje datuma |
| 5 | Regija unesena | 14 | Pomjeranje grupe, j-- |
| 6 | Filtriranje regije | 15 | Umetanje trenutne grupe |
| 7 | Žanr unesen | 16 | i++ |
| 8 | Filtriranje žanra | 17 | Return View |
| 9 | Dohvatanje liste, i = 1 | 18 | Kraj |

**Primjeri putanja kroz kontrolni graf:**

| Put | Čvorovi | Test |
|---|---|---|
| P1 | 1-2-3-18 | WB01 |
| P2 | 1-2-4-5-7-9-10-17-18 | WB02 |
| P3 | 1-2-4-5-6-7-9-10-11-12-13-14-12-15-16-10-17-18 | WB04 |
| P4 | 1-2-4-5-7-8-9-10-11-12-13-14-12-15-16-10-17-18 | WB05 |
| P5 | 1-2-4-5-7-9-10-(11-12-13-15-16-10)x2-17-18 | WB08 |
| P6 | 1-2-4-5-7-9-10-11-(12-13-14)-12-15-16-10-11-(12-13-14)x2-12-15-16-10-11-(12-13-14)x3-12-15-16-10-17-18 | WB09 |
| P7 | 1-2-4-5-7-9-10-11-12-13-15-16-10-11-12-13-14-12-13-15-16-10-17-18 | WB10 |

Zbog korištenja macOS operativnog sistema, metrike su dobijene pomoću Roslyn analizatora CA1502, CA1505 i CA1506 na izdvojenoj kopiji projekta.

![Code Metrics – baseline](dodatak_izvjestaju/AminaPestalic/code_metrics_baseline.png)

Broj linija koda dobijen je prebrojavanjem nepraznih linija koje nisu komentari.

![Broj linija koda](dodatak_izvjestaju/AminaPestalic/LOC_rezultati.png)

### 1.3. Diskusija kvaliteta koda

Metoda ima ciklomatsku kompleksnost 9 i zadovoljava minimalni zahtjev postavke projekta. Indeks održavanja iznosi 43.

Metoda obavlja više odgovornosti, od dohvaćanja podataka i filtriranja do sortiranja grupa, zbog čega postoji prostor za optimizaciju i refaktoring.

---

## 2. White-box testiranje

**Git commit hash:** `d233052`

Testovi se nalaze u:

`DigitalniKlubCitalaca.Tests/Amina/DostupneGrupeWhiteBoxTests.cs`

Za testiranje sam koristila MSTest, EF Core InMemory bazu i Moq za simulaciju prijavljenog korisnika.

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva (Da/Ne) | Obrazloženje | Nazivi unit test metoda u kodu |
|---|---|---|---|
| Statement Coverage | Da | Pokrivenost naredbi metode | `WB01_NeprijavljenKorisnik`, `WB14_ViewBagVrijednosti` i ostali WB testovi |
| Branch (Decision) Coverage | Da | Provjera različitih ishoda grananja | `WB01_NeprijavljenKorisnik`, `WB04_SamoRegija`, `WB05_SamoZanr`, `WB06_ObaFiltera` |
| Condition Coverage | Da | Provjera pojedinačnih uslova i njihovih kombinacija | `WB07_PrazniFilteri`, `WB08_VecSortiraneGrupe`, `WB09_ObrnutoSortiraneGrupe`, `WB12_PostojeceClanstvo`, `WB13_ZahtjevNaCekanju` |
| MC/DC Coverage | Da | Djelimično primijenjena na složeni while uslov | `WB08_VecSortiraneGrupe`, `WB09_ObrnutoSortiraneGrupe`, `WB10_DjelimicnoSortiraneGrupe` |
| Loop Coverage | Da | Nula, jedan i više prolaza kroz petlje | `WB02_PraznaLista`, `WB03_JednaGrupa`, `WB04_SamoRegija`, `WB09_ObrnutoSortiraneGrupe` |
| Data Flow Coverage | Da | Provjerene odabrane definicije i upotrebe varijabli | `WB09_ObrnutoSortiraneGrupe`, `WB10_DjelimicnoSortiraneGrupe`, `WB14_ViewBagVrijednosti` |
| Path Coverage | Da | Odabrane putanje; potpuna pokrivenost nije moguća zbog neograničenog broja prolaza kroz petlje | `WB01_NeprijavljenKorisnik`, `WB02_PraznaLista`, `WB04_SamoRegija`, `WB05_SamoZanr`, `WB08_VecSortiraneGrupe`, `WB09_ObrnutoSortiraneGrupe`, `WB10_DjelimicnoSortiraneGrupe` |

Potpuna MC/DC pokrivenost LINQ predikata i svih DU parova nije zasebno izmjerena.

Primjeri definicije i upotrebe podataka:

| Varijabla | Definicija i upotreba | Testovi |
|---|---|---|
| j | Inicijalizacija, provjera granice, smanjivanje i umetanje | WB09, WB10 |
| trenutnaGrupa | Dohvatanje, poređenje i umetanje | WB08–WB11 |
| mojeGrupe, mojiZahtjevi | Dohvatanje ID-jeva i isključivanje grupa | WB12, WB13 |
| regija, zanr | Ulazni parametri, filtriranje i ViewBag | WB04–WB07, WB14 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri i testni podaci | Očekivani izlaz / ponašanje | Grana / putanja CFG-a |
|---|---|---|---|---|
| WB01 | `WB01_NeprijavljenKorisnik` | Korisnik = null, regija = null, zanr = null | Redirect na /Account/Login, area Identity | P1 |
| WB02 | `WB02_PraznaLista` | Prijavljen korisnik, regija = null, zanr = null, 0 grupa | Prazna lista | P2 |
| WB03 | `WB03_JednaGrupa` | regija = null, zanr = null, grupa 1 | [1] | P2 |
| WB04 | `WB04_SamoRegija` | regija = Sarajevo, zanr = null; Sarajevo, Mostar, Sarajevo | [3, 1] | P3 |
| WB05 | `WB05_SamoZanr` | regija = null, zanr = Krimi; Krimi, Roman, Krimi | [3, 1] | P4 |
| WB06 | `WB06_ObaFiltera` | regija = Sarajevo, zanr = Krimi; Sarajevo/Krimi, Mostar/Krimi, Sarajevo/Roman | [1] | 1-2-4-5-6-7-8-9-10-17-18 |
| WB07 | `WB07_PrazniFilteri` | regija = "   ", zanr = "   ", dani kreiranja: 1, 2 | [2, 1] | 1-2-4-5-7-9-10-11-12-13-14-12-15-16-10-17-18 |
| WB08 | `WB08_VecSortiraneGrupe` | regija = null, zanr = null, dani kreiranja: 3, 2, 1 | [1, 2, 3] | P5 |
| WB09 | `WB09_ObrnutoSortiraneGrupe` | regija = null, zanr = null, dani kreiranja: 1, 2, 3, 4 | [4, 3, 2, 1] | P6 |
| WB10 | `WB10_DjelimicnoSortiraneGrupe` | regija = null, zanr = null, dani kreiranja: 5, 1, 3 | [1, 3, 2] | P7 |
| WB11 | `WB11_JednakiDatumi` | regija = null, zanr = null, obje grupe kreirane 5.1.2026. | Obje grupe prisutne | 1-2-4-5-7-9-10-11-12-13-15-16-10-17-18 |
| WB12 | `WB12_PostojeceClanstvo` | regija = null, zanr = null, članstvo u grupi 1 | [2] | P2 |
| WB13 | `WB13_ZahtjevNaCekanju` | regija = null, zanr = null, zahtjev za grupu 2 na čekanju | [1] | P2 |
| WB14 | `WB14_ViewBagVrijednosti` | regija = Sarajevo, zanr = Krimi; Sarajevo/Krimi, Mostar/Roman, Sarajevo/Krimi | Odabrani filteri: Sarajevo i Krimi; regije: Mostar, Sarajevo; žanrovi: Krimi, Roman | 1-2-4-5-6-7-8-9-10-11-12-13-14-12-15-16-10-17-18 |

Oznake P1–P7 odgovaraju putanjama prethodno definisanim u poglavlju 1.2. Putanje se odnose na glavni kontrolni graf i redoslijed testnih podataka u InMemory okruženju.

### 2.3. Dokaz izvršavanja i pokrivenosti

Svih 14 white-box testova uspješno je izvršeno.

![Test Runner](dodatak_izvjestaju/AminaPestalic/TestRunner.png)

Izvještaj za generisanu async metodu `MoveNext`, koja odgovara metodi `DostupneGrupe`, pokazuje 100% Line Coverage i 100% Branch Coverage.

![Code Coverage](dodatak_izvjestaju/AminaPestalic/Coverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

Za mjerenje vremena i alocirane memorije korišteni su `Stopwatch` i `GC.GetTotalAllocatedBytes(true)` u zasebnom projektu `DigitalniKlubCitalaca.Mjerenja.Amina`.

**Commit za implementaciju mjerenja:** `dd8b3d4`

U svim fazama korišteno je:

- 500 čitalačkih grupa
- 100 pokretanja za zagrijavanje
- 1000 pokretanja za mjerenje
- Release konfiguracija
- Fiksno sjeme generatora slučajnih brojeva
- EF Core InMemory baza

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika | Git Commit Hash | Opis izmjene | Vrijeme (ms) | Memorija (B) | V(G) | MI |
|---|---|---|---:|---:|---:|---:|
| Baseline | `7815a54` | Insertion Sort | 1,2579 | 610642,47 | 9 | 43 |
| Tuning 1 – Caching | `c51c3fb` | Eliminacija redundantnih pristupa | 1,2107 | 610674,47 | 9 | 42 |
| Tuning 2 – HashSet | `b956ea9` | Objedinjavanje ID-jeva u HashSet | 1,1137 | 611114,74 | 8 | 41 |
| Tuning 3 – Binary Insertion Sort | `43f5d5f` | Binarna pretraga pozicije umetanja | 1,0991 | 611148,80 | 9 | 40 |

Vrijeme i memorija predstavljaju prosječne vrijednosti po pozivu.

**Početno mjerenje:**

![Mjerenje baseline](dodatak_izvjestaju/AminaPestalic/Mjerenje_Baseline.png)

#### Tuning 1 – Eliminacija redundantnih pristupa

U metodi `DostupneGrupe1` vrijednosti `dostupneGrupe.Count` i `trenutnaGrupa.DatumKreiranja` pohranjene su u lokalne varijable kako bi se izbjegli ponovljeni pristupi unutar petlji.

![Mjerenje Tuning 1](dodatak_izvjestaju/AminaPestalic/Mjerenje_Tuning1.png)

![Test Runner Tuning 1](dodatak_izvjestaju/AminaPestalic/TestRunner_Tuning1.png)

Mjerenje je ponovljeno u izdvojenoj kopiji odgovarajućeg commita, uz dodatne reference potrebne za kompajliranje. Implementacija algoritma nije mijenjana.

#### Tuning 2 – Efikasnija struktura podataka

U metodi `DostupneGrupe2` liste postojećih članstava i zahtjeva na čekanju objedinjene su u `HashSet` pomoću operacija `ToHashSet()` i `UnionWith()`.

Umjesto dvije provjere pripadnosti listama izvršava se jedna provjera pripadnosti skupu.

Dodatno je provjerena mogućnost SQL prevođenja upita pomoću `ToQueryString()`.

![Mjerenje Tuning 2](dodatak_izvjestaju/AminaPestalic/Mjerenje_Tuning2.png)

![Test Runner Tuning 2](dodatak_izvjestaju/AminaPestalic/TestRunner_Tuning2.png)

#### Tuning 3 – Binary Insertion Sort

U metodi `DostupneGrupe3` pozicija za umetanje trenutne grupe određuje se binarnom pretragom.

Broj poređenja potrebnih za pronalaženje pozicije smanjen je na O(log n) po elementu. Pomjeranje elemenata je i dalje potrebno, zbog čega ukupna složenost sortiranja u najgorem slučaju ostaje O(n²).

![Mjerenje Tuning 3](dodatak_izvjestaju/AminaPestalic/Mjerenje_Tuning3.png)

![Test Runner Tuning 3](dodatak_izvjestaju/AminaPestalic/TestRunner_Tuning3.png)

**Code Metrics nakon optimizacija:**

![Code Metrics](dodatak_izvjestaju/AminaPestalic/CodeMetrics.png)

Regresijski testovi nalaze se u fajlu `DostupneGrupeVerzijeTests.cs`. Nakon svake optimizacije provjeravana je jednakost rezultata, redoslijeda grupa, vrijednosti filtera i preusmjeravanja neprijavljenog korisnika.

Nakon Tuning 1 prošlo je 7 testova, nakon Tuning 2 ukupno 15, a nakon Tuning 3 ukupno 22 regresijska testa.

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `43f5d5f`

Prosječno vrijeme izvršavanja smanjeno je sa 1,2579 ms na 1,0991 ms, što predstavlja poboljšanje od približno 12,62%.

Najveće pojedinačno smanjenje vremena ostvareno je uvođenjem HashSet strukture, uz neznatno povećanje alocirane memorije.

Objedinjavanjem provjera pripadnosti skupu kompleksnost je smanjena na 8, dok je uvođenjem binarne pretrage ponovo povećana na 9, a dodatna logika optimizacija doprinijela je smanjenju indeksa održavanja sa 43 na 40.

Rezultati se odnose na InMemory okruženje i mogu se razlikovati pri ponovljenim mjerenjima ili korištenju stvarne baze podataka.

---

## 4. Refaktoring

**Finalni Git commit hash:** `06d50b0`

Polazna verzija za refaktoring bila je `DostupneGrupe3`. Refaktorisana metoda nosi naziv `DostupneGrupeRefaktorisana`.

### 4.1. Pregled refaktoring koraka po checklisti

| Redni broj | Tehnika | Stavka iz checkliste (Predavanje 8-1) | Opis promjene |
|---|---|---|---|
| 1 | Extract Method | Routine Level – Extract a routine | Izdvojena metoda `DajIskljuceneGrupe` |
| 2 | Extract Method | Routine Level – Extract a routine | Izdvojena metoda `SortirajGrupePoDatumu` |
| 3 | Rename Variable | Data Level – Rename a variable with a clearer or more informative name | Varijable `lijevo` i `desno` preimenovane u `donjaGranica` i `gornjaGranica` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika | Poslije tuninga | Poslije refaktoringa | Promjena |
|---|---:|---:|---:|
| Ciklomatska kompleksnost V(G) | 9 | 4 | -5 |
| Broj linija koda (LOC) | 75 | 40 | -35 |
| Indeks održavanja (MI) | 40 | 49 | +9 |
| Class Coupling | 26 | 21 | -5 |

**Metrike izdvojenih pomoćnih metoda:**

| Metoda | V(G) | MI | LOC | Class Coupling |
|---|---:|---:|---:|---:|
| DajIskljuceneGrupe | 2 | 62 | 16 | 16 |
| SortirajGrupePoDatumu | 5 | 56 | 30 | 3 |

![Code Metrics nakon refaktoringa](dodatak_izvjestaju/AminaPestalic/CodeMetrics_Refactored.png)

### 4.3. Zaključak o refaktoringu

Izdvajanjem pomoćnih metoda poboljšana je preglednost glavne metode, čija je ciklomatska kompleksnost smanjena sa 9 na 4, a indeks održavanja povećan sa 40 na 49.

Iako je ukupan broj linija koda povećan sa 75 na 86, odgovornosti metoda su jasnije razdvojene.

Svih 29 regresijskih testova i 528 testova cijelog projekta uspješno je izvršeno, čime je potvrđeno očuvanje ponašanja za provjerene slučajeve, dok performanse nakon refaktoringa nisu zasebno mjerene.

![Regresijski testovi nakon refaktoringa](dodatak_izvjestaju/AminaPestalic/TestRunner_Refactored_Regresija.png)

![Završno testiranje](dodatak_izvjestaju/AminaPestalic/TestRunner_Refactored.png)