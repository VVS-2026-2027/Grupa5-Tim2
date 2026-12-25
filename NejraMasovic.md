# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

- **Ime i prezime studenta:** Nejra Mašović
- **Broj indeksa:** 19787
- **Tim / Grupa:** Grupa 5 – Tim 2 (Digitalni klub čitalaca)
- **Analizirana metoda:** `GlasanjeService.BrojGlasova()`
- **Grana repozitorija:** `projekat-2`

---

## 0. Proširenje metode

Početna metoda `BrojGlasova(int knjigaId)` prebrojavala je glasove za jednu knjigu pomoću LINQ izraza. Budući da takva implementacija nema dovoljno odluka i petlji za zahtjev zadatka (minimalna ciklomatska kompleksnost 7), prije početka analize proširena je funkcionalnost metode.

Dodana je mogućnost prebrojavanja glasova samo odabranih članova čitalačkog kluba i izračunavanja procentualnog udjela glasova za traženu knjigu u skupu relevantnih glasova. Metoda se može koristiti za prikaz rezultata glasanja među svim članovima ili samo među odabranim članovima.

Novi potpis metode:

```csharp
public int BrojGlasova(int knjigaId,
    IReadOnlyCollection<int>? odabraniClanovi,
    out double procenat)
```

- `knjigaId` – identifikator knjige čiji se glasovi prebrojavaju.
- `odabraniClanovi` – kolekcija identifikatora članova koji se uzimaju u obzir; `null` znači da se svi glasovi uzimaju u obzir.
- `procenat` – izlazni parametar koji predstavlja udio glasova za knjigu u ukupnom broju relevantnih glasova.
- Povratna vrijednost je broj relevantnih glasova za traženu knjigu.

Ako nema glasova, ako je proslijeđena prazna kolekcija članova ili nijedan glas ne pripada odabranim članovima, rezultat i procenat su 0. Članovi bez glasa ne ulaze u nazivnik, a ponovljeni identifikatori ne uzrokuju višestruko brojanje istog glasa. Stari potpis `BrojGlasova(int knjigaId)` ostaje dostupan i prosljeđuje poziv novom preopterećenju bez filtera. Time se zadržava kompatibilnost s postojećim pozivima.

Početna proširena verzija namjerno je izvedena eksplicitnim petljama i uslovima: u prvoj petlji se formira lista relevantnih glasova, a u drugoj prebrojavaju glasovi za traženu knjigu. Procenat se računa kao 100 × broj glasova za knjigu / broj relevantnih glasova. Metoda radi nad kolekcijama u memoriji, tako da se pri kasnijem mjerenju ne mjeri pristup bazi podataka.

**Commit proširenja i baseline analize:** `be32bb8`. Implementacija se nalazi u [GlasanjeService.cs](DigitalniKlubCitalaca/Services/GlasanjeService.cs). U konačnom kodu proširena početna verzija je sačuvana pod nazivom `BrojGlasova0`.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `be32bb8`

### 1.1. Poređenje ručnog proračuna i IDE alata

Za kontrolni graf početne proširene metode (sa tri parametra):

- Broj čvorova N = 19
- Broj usmjerenih grana E = 28
- Broj povezanih komponenti P = 1

McCabe metrika: **V(G) = E − N + 2P = 28 − 19 + 2 = 11.**

Provjera alternativnim postupkom: 10 binarnih odluka + 1 = 11. Složeni početni uslov rastavljen je na tri pojedinačne odluke zbog kratkog spoja (short-circuit) operatora `||` i `&&`.

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
|---|---:|---:|---|
| Ciklomatska kompleksnost V(G) | 11 | 11 | Rezultati se podudaraju. |
| Broj linija izvornog koda (LOC) | — | 52 | Uključuje deklaraciju, zagrade i ostale linije metode prema IDE alatu. |
| Broj izvršnih linija koda | — | 19 | Metrika se razlikuje od broja čvorova grafa po definiciji. |
| Indeks održavanja (MI) | — | 53 | Vrijednost iz Code Metrics alata. |
| Povezanost klasa (Class Coupling) | — | 3 | Mjeri zavisnosti prema drugim tipovima. |
| Dubina nasljeđivanja | — | 1 (klasa) | Vrijednost pripada klasi, ne pojedinačnoj metodi. |

### 1.2. Kontrolni graf i IDE Code Metrics

**Ručno nacrtan kontrolni graf:**

![Kontrolni graf početne metode BrojGlasova](dodatak_izvjestaju/NejraMasovic/kontrolni-graf.png)

| Čvor | Iskaz ili odluka |
|---|---|
| 1 | Inicijalizacija procenta na 0; provjera da li je `_glasovi.Count == 0`. |
| 2 | Provjera da li je `odabraniClanovi != null`. |
| 3 | Provjera da li je `odabraniClanovi.Count == 0`. |
| 4 | Prijevremeni povratak 0. |
| 5 | Kreiranje privremene liste relevantnih glasova. |
| 6 | Prva foreach petlja – postoji li sljedeći glas? |
| 7 | Da li filter članova nije zadan (`odabraniClanovi == null`)? |
| 8 | Dodavanje glasa u listu bez filtriranja. |
| 9 | Unutrašnja foreach petlja – postoji li sljedeći odabrani član? |
| 10 | Poklapa li se ID odabranog člana sa ID-jem glasača? |
| 11 | Dodavanje glasa u listu i izlazak iz unutrašnje petlje (`break`). |
| 12 | Da li je lista relevantnih glasova prazna? |
| 13 | Povratak 0 kada nema relevantnih glasova. |
| 14 | Inicijalizacija broja glasova na 0. |
| 15 | Druga foreach petlja – postoji li sljedeći relevantni glas? |
| 16 | Da li glas pripada traženoj knjizi? |
| 17 | Povećavanje broja glasova. |
| 18 | Računanje procenta i povratak broja glasova. |
| 19 | Jedinstveni izlaz iz metode. |

Čvorovi odluke: 1, 2, 3, 6, 7, 9, 10, 12, 15 i 16. Oznake T i F u grafu predstavljaju tačnu i netačnu granu provjere, a kod petlji ulazak u narednu iteraciju i završetak iteriranja.

**Code Metrics – početna metoda:**

![Baseline Code Metrics](dodatak_izvjestaju/NejraMasovic/metrike-baseline.png)

### 1.3. Diskusija kvaliteta koda

Kompleksnost 11 pokazuje da je potrebno analizirati više različitih putanja kroz metodu i da je početna implementacija pogodna za white-box testiranje. Indeks održavanja 53 pokazuje da postoji prostor za poboljšanje, iako sama vrijednost ne označava neispravnost algoritma. Složeni početni uslov sprečava nepotreban rad i dijeljenje nulom. Međutim, ugniježđeno pretraživanje članova, privremena lista i ponovno prolazak kroz relevantne glasove povećavaju trošak izvršavanja. Zbog toga su odabrane tehnike koje smanjuju broj pretraga, prolaza i alokacija.

## 2. White-box testiranje

**Git commit hash:** `bd849cf`

Testovi su implementirani korištenjem MSTest okvira u datoteci [BrojGlasovaWhiteBoxTests.cs](DigitalniKlubCitalaca.Tests/Nejra/BrojGlasovaWhiteBoxTests.cs). Za svaki test naveden je komentar o tehnici i specifičnom slučaju. Testovi koriste novu instancu servisa, determinističke glasove i provjeravaju i povratnu vrijednost i izlazni procenat (osim testa kompatibilnosti koji koristi stari potpis).

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? | Obrazloženje | Unit testovi (ID iz 2.2) |
|---|---|---|---|
| Pokrivenost iskaza/linija (Statement/Line Coverage) | Da | Izvršavanje svih naredbi, uključujući oba prijevremena povratka i izračun procenta. | TC-01–TC-10 |
| Pokrivenost grana/odluka (Branch/Decision Coverage) | Da | Svaka odluka ima T i F ishod, uključujući prelaze u petljama. | TC-01–TC-10 |
| Osnovna pokrivenost uslova (Condition Coverage) | Da | Svaki pojedinačni uslov složenog izraza ima ostvariva stanja T i F. | TC-01, TC-02, TC-03, TC-06 |
| Višestruka pokrivenost uslova (Multiple Condition Coverage) | Da, ostvarive kombinacije | Pokrivene su sve četiri stvarne evaluacijske putanje početnog izraza; ostale kombinacije nisu ostvarive kao evaluacije zbog kratkog spoja i null vrijednosti. | TC-01, TC-02, TC-03, TC-06 |
| Modifikovana pokrivenost uslova/odluka (MC/DC) | Da, uz ograničenje kratkog spoja | Poređenja koja pokazuju samostalni uticaj pojedinačnih uslova gdje je to moguće; maskirani uslov nije evaluiran. | TC-01/06, TC-02/03, TC-02/06 |
| Pokrivenost petlji (Loop Coverage) | Da | Provjereni su preskakanje, jedna i više iteracija, pronalazak u prvoj i kasnijoj iteraciji te završetak pretrage bez pogotka. | TC-01–TC-10, TC-12, TC-14 |
| Pokrivenost toka podataka (Data Flow Coverage) | Da | Provjera odabranih parova definicija–upotreba liste, broja glasova i procenta. | TC-01, TC-03–TC-07, TC-09–TC-14 |
| Pokrivenost putanja (Path Coverage) | Da, ostvarive bazne putanje | Analizirano je 10 ostvarivih linearno nezavisnih putanja; sve grane CFG-a su obuhvaćene. Potpuna pokrivenost svih putanja nije moguća konačnim skupom testova zbog petlji. | TC-01–TC-10 |

**Pokrivenost uslova i MC/DC analiza**

Početni složeni izraz može se predstaviti kao `A || (B && C)`:

- A: nema glasova (`_glasovi.Count == 0`)
- B: filter nije null (`odabraniClanovi != null`)
- C: filter je prazan (`odabraniClanovi.Count == 0`)

| Test | A | B | C | Ishod odluke |
|---|---|---|---|---|
| TC-01 | T | — | — | T |
| TC-02 | F | T | T | T |
| TC-03 | F | F | — | F |
| TC-06 | F | T | F | F |

Crta označava da se izraz ne evaluira. TC-01 i TC-06 pokazuju uticaj A (uz neprazan filter); TC-02 i TC-03 pokazuju uticaj B uz maskiran C kod null filtera; TC-02 i TC-06 izoluju C uz A = F i B = T. Kod TC-03 vrijednost C nije definisana, pa strogi unique-cause MC/DC par za B sa istim evaluiranim C nije ostvariv. Time se razlikuje ručna analiza uslova od procenta linijske i grananja pokrivenosti koji daje alat.

**Pokrivenost petlji**

| Petlja | Preskakanje | Jedna iteracija | Više iteracija |
|---|---|---|---|
| Prva petlja kroz glasove (6) | TC-01, TC-02 – raniji povratak | TC-03, TC-06 | TC-05, TC-09 |
| Unutrašnja petlja kroz odabrane članove (9) | TC-03, TC-05 – nema filtera | TC-06 (pogodak), TC-07 (bez pogotka) | TC-08 (pogodak kasnije), TC-10 (bez pogotka) |
| Druga petlja kroz relevantne glasove (15) | TC-07, TC-10 – lista prazna, raniji povratak | TC-03, TC-04 | TC-05, TC-09, TC-14 |

Početne provjere sprečavaju ulazak u pojedine petlje s praznim skupovima, pa su takvi slučajevi provjereni kroz zaštitne grane. Nije definisan fiksan maksimalni broj iteracija; veći skup od 1000 glasova dodatno je obrađen u mjerenju performansi.

**Pokrivenost toka podataka**

| Podatak | Definicija → upotreba (čvorovi CFG-a) | Testovi |
|---|---|---|
| `procenat` | 1 → 4/13 (zadržavanje nule); 18 → 19 (izlazni rezultat) | TC-01, TC-02, TC-07, TC-03, TC-09 |
| `relevantniGlasovi` | 5 → 12 (prazna lista); 5 → 8/11 → 12/15 (dodavanje i upotreba) | TC-07, TC-03, TC-06, TC-09 |
| `brojGlasova` | 14 → 18 bez pogodaka; 14 → 17 → 18; ponovljeni 17 | TC-04, TC-03, TC-05, TC-14 |
| `odabraniClanovi` | Ulaz → 2/3/7/9 | TC-02, TC-03, TC-06, TC-10 |
| `knjigaId` | Ulaz → 16 | TC-03, TC-04, TC-05 |
| `glas` i `clanId` | 6/9 → 8/10/11; 15 → 16 | TC-06, TC-07, TC-08, TC-09 |

Navedeni su relevantni parovi definicija i upotreba duž putanja, ne nužno direktne grane grafa. Ne tvrdi se da alat automatski mjeri all-DU pokrivenost.

### 2.2. Dizajnirani testni slučajevi (Pregled)

U tabeli su glasovi zapisani kao parovi (ID člana, ID knjige). Tražena je knjiga ID 10. Izlaz je zapisan kao (broj glasova, procenat); znak `null` znači bez filtriranja.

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

**Ostvarive bazne putanje na kontrolnom grafu**

| Putanja | Test | Redoslijed čvorova |
|---|---|---|
| P1 | TC-01 | 1 → 4 → 19 |
| P2 | TC-02 | 1 → 2 → 3 → 4 → 19 |
| P3 | TC-03 | 1 → 2 → 5 → 6 → 7 → 8 → 6 → 12 → 14 → 15 → 16 → 17 → 15 → 18 → 19 |
| P4 | TC-04 | 1 → 2 → 5 → 6 → 7 → 8 → 6 → 12 → 14 → 15 → 16 → 15 → 18 → 19 |
| P5 | TC-05 | 1 → 2 → 5 → 6 → 7 → 8 → 6 → 7 → 8 → 6 → 7 → 8 → 6 → 7 → 8 → 6 → 12 → 14 → 15 → 16 → 17 → 15 → 16 → 15 → 16 → 17 → 15 → 16 → 15 → 18 → 19 |
| P6 | TC-06 | 1 → 2 → 3 → 5 → 6 → 7 → 9 → 10 → 11 → 6 → 12 → 14 → 15 → 16 → 17 → 15 → 18 → 19 |
| P7 | TC-07 | 1 → 2 → 3 → 5 → 6 → 7 → 9 → 10 → 9 → 6 → 12 → 13 → 19 |
| P8 | TC-08 | 1 → 2 → 3 → 5 → 6 → 7 → 9 → 10 → 9 → 10 → 11 → 6 → 12 → 14 → 15 → 16 → 17 → 15 → 18 → 19 |
| P9 | TC-09 | 1 → 2 → 3 → 5 → 6 → 7 → 9 → 10 → 11 → 6 → 7 → 9 → 10 → 9 → 10 → 11 → 6 → 7 → 9 → 10 → 9 → 10 → 9 → 10 → 9 → 6 → 7 → 9 → 10 → 9 → 10 → 9 → 10 → 11 → 6 → 7 → 9 → 10 → 9 → 10 → 9 → 10 → 9 → 6 → 12 → 14 → 15 → 16 → 17 → 15 → 16 → 15 → 16 → 15 → 18 → 19 |
| P10 | TC-10 | 1 → 2 → 3 → 5 → 6 → 7 → 9 → 10 → 9 → 10 → 9 → 6 → 7 → 9 → 10 → 9 → 10 → 9 → 6 → 12 → 13 → 19 |

McCabe V(G) = 11 označava dimenziju prostora baznih putanja u strukturnom grafu. Nije svaka kombinacija grana ostvariva: broj ulazaka u tijelo druge petlje (15→16) uvijek je jednak broju dodatih relevantnih glasova, odnosno zbiru prolazaka 8→6 i 11→6. Zbog ove dodatne zavisnosti analiziranih 10 putanja ima rang 10 kada se predstave vektorima broja prelazaka preko grana. Zajedno obuhvataju svih 28 grana grafa. Ne navodi se jedanaesta nezavisna izvršiva putanja samo da bi se formalno izjednačio broj testova s metrikom.

### 2.3. Dokaz izvršavanja i pokrivenosti

![Test Explorer – 16 uspješnih white-box testova](dodatak_izvjestaju/NejraMasovic/test-runner-whitebox.png)

![IDE Code Coverage – početna verzija](dodatak_izvjestaju/NejraMasovic/code-coverage-baseline.png)

![Coverlet – pokrivenost oba preopterećenja BrojGlasova](dodatak_izvjestaju/NejraMasovic/branch-coverage-baseline.png)

Svih **16 white-box testova** je uspješno izvršeno. Početno izvršavanje kompletnog testnog projekta rezultiralo je sa **501 uspješnim testom**, bez neuspješnih i preskočenih testova (prikazano u zaglavlju Test Explorer-a na priloženoj slici). Coverlet izvještaj filtriran na klasu `BrojGlasovaWhiteBoxTests` pokazuje za oba preopterećenja metode `line-rate = 1` i `branch-rate = 1`, odnosno 100% pokrivenosti linija i grana prema izvještaju alata. Kod preopterećenja sa jednim parametrom nema zasebnih uslovnih grana.

Komanda za ponavljanje ciljanog testiranja (iz korijena repozitorija):

```powershell
dotnet test DigitalniKlubCitalaca.Tests/DigitalniKlubCitalaca.Tests.csproj --filter "FullyQualifiedName~BrojGlasovaWhiteBoxTests" --collect:"XPlat Code Coverage"
```

Pokrivenost se odnosi na analiziranu funkcionalnost, a ne na kompletnu aplikaciju. Pokrivenost ostalih pristupa obrazložena je ručnom analizom testova i grafa.

## 3. Code Tuning (Optimizacija performansi)

### Metodologija mjerenja

Za mjerenje je napravljen zaseban konzolni projekat [DigitalniKlubCitalaca.Mjerenja.Nejra](DigitalniKlubCitalaca.Mjerenja.Nejra/Program.cs), commit `442a4aa`. Mjerenja su izvršena u Release konfiguraciji, nad projektom koji koristi .NET 8, na istom računaru i uz isti skup podataka.

- Skup podataka: 1000 glasova različitih članova kluba za 10 knjiga, po 100 glasova za svaku knjigu.
- Scenarij 1: prebrojavanje bez filtera za knjigu ID 10; očekivano 100 glasova (10%).
- Scenarij 2: prebrojavanje za knjigu ID 10 s filterom od 500 članova s parnim ID-jem; očekivano 100 glasova (20%).
- Za svaki scenarij: 100 poziva za zagrijavanje, zatim 3 ponavljanja po 1000 poziva metode.
- Vrijeme se mjeri pomoću `Stopwatch`, a alocirana memorija pomoću `GC.GetAllocatedBytesForCurrentThread()`.
- Priprema podataka i zagrijavanje nisu uključeni u mjereno vrijeme.
- Vrijeme i alokacije dijele se brojem poziva; u glavnoj tabeli je prikazana medijana tri mjerenja prosječne vrijednosti po pozivu.
- Provjerava se korektnost broja glasova i procenta. U svim prikazanim mjerenjima provjera rezultata je uspješna.

Komanda za pokretanje mjerenja:

```powershell
dotnet run --project DigitalniKlubCitalaca.Mjerenja.Nejra/DigitalniKlubCitalaca.Mjerenja.Nejra.csproj -c Release
```

Završni repozitorij zadržava numerisane implementacije `BrojGlasova0`, `BrojGlasova1`, `BrojGlasova2` i `BrojGlasova3`. Projekat za mjerenje koristi odgovarajuću verziju u commitu svake faze; u konačnom stanju mjeri refaktorisanu javnu metodu. Baseline mjerenje je u commitu `442a4aa`, jer commit `be32bb8` još nije sadržavao projekat za mjerenje.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

Vrijednosti vremena i memorije u tabeli predstavljaju medijanu po pozivu. Redoslijed unutar ćelije je **bez filtera / sa filterom**.

| Faza / Tehnika tuninga | Git commit hash | Opis izmjene | Vrijeme (ms/poziv) | Alocirana memorija (B/poziv) | McCabe V(G) | MI |
|---|---|---|---:|---:|---:|---:|
| 0. Baseline | `be32bb8` (mjerenje `442a4aa`) | Ugniježđena pretraga i privremena lista. | 0,013410 / 0,774330 | 16600 / 40384 | 11 | 53 |
| 1. Efikasnija struktura podataka | `4c54d01` | Ugniježđena pretraga zamijenjena je `HashSet<int>` i pozivom `Contains`. | 0,009945 / 0,017462 | 16600 / 16872 | 11 | 54 |
| 2. Spajanje petlji (Jamming) | `15c0fb5` | Uklonjena je privremena lista; relevantni i traženi glasovi broje se u jednom prolazu. | 0,005884 / 0,021849 | 0 / 8488 | 10 | 55 |
| 3. Izmještanje uslova iz petlje (Unswitching) | `aae3f3c` | Odvojene su putanje s filterom i bez filtera, izvan petlje. | 0,005575 / 0,018568 | 0 / 8488 | 10 | 51 |

**Tehnika 1 – efikasnija struktura podataka (`BrojGlasova1`)**

U početnom rješenju za svaki glas pretražuje se kolekcija odabranih članova dok se ne pronađe odgovarajući ID. Uveden je `HashSet<int>`, koji se kreira jednom prije prolaska kroz glasove. Umjesto unutrašnje petlje poziva se `Contains(glas.ClanId)`. Ako je n broj glasova, a m broj odabranih članova, složenost pretrage u najgorem slučaju početnog pristupa je O(n × m), dok je uz uobičajeno ponašanje hash strukture očekivana ukupna složenost O(n + m). Kreiranje skupa ima svoj trošak i memorijsku cijenu, ali se izbjegava ponovljeno linearno pretraživanje. Privremena lista i odvojena petlja za brojanje ostaju u ovoj fazi.

Pretraga se optimizira primjenom dodatne indeksne strukture (Predavanje 9-1, tehnike transformacije podataka / suplementarni indeks).

**Tehnika 2 – Jamming (`BrojGlasova2`)**

Dvije faze obrade glasova spojene su u jedan prolaz. Umjesto da se relevantni glasovi privremeno smještaju u listu, brojači odmah bilježe broj relevantnih glasova i broj glasova za traženu knjigu. Druga petlja i privremena lista postaju nepotrebne. Procenat se računa iz ta dva brojača, nakon provjere da relevantnih glasova ima. Ova optimizacija odgovara tehnici spajanja petlji iz Predavanja 9-1, slajd 12.

**Tehnika 3 – Unswitching (`BrojGlasova3`)**

Provjera da li je filter zadan ne zavisi od trenutnog glasa i zato je prebačena izvan petlje. U putanji bez filtera direktno se prebrojavaju glasovi za ciljanu knjigu, dok putanja s filterom kreira HashSet i prebrojava relevantne glasove. Time se izbjegava ponavljanje provjere istog uslova pri svakoj iteraciji. Kod je nešto duži zbog odvojenih putanja, ali se uklanja nepotrebna provjera u petlji. Tehnika odgovara Predavanju 9-1, slajd 11.

**Detaljni rezultati ponavljanja (vrijeme u ms/poziv)**

| Verzija | Scenarij | Mjerenje 1 | Mjerenje 2 | Mjerenje 3 | Medijana | B/poziv |
|---|---|---:|---:|---:|---:|---:|
| Baseline | Bez filtera | 0,017513 | 0,011838 | 0,013410 | 0,013410 | 16600 |
| Baseline | Sa filterom | 0,774330 | 0,793042 | 0,737443 | 0,774330 | 40384 |
| Tuning 1 | Bez filtera | 0,012064 | 0,009945 | 0,009152 | 0,009945 | 16600 |
| Tuning 1 | Sa filterom | 0,019776 | 0,016885 | 0,017462 | 0,017462 | 16872 |
| Tuning 2 | Bez filtera | 0,007497 | 0,005869 | 0,005884 | 0,005884 | 0 |
| Tuning 2 | Sa filterom | 0,024342 | 0,017310 | 0,021849 | 0,021849 | 8488 |
| Tuning 3 | Bez filtera | 0,005575 | 0,005571 | 0,005712 | 0,005575 | 0 |
| Tuning 3 | Sa filterom | 0,018568 | 0,022597 | 0,014057 | 0,018568 | 8488 |
| Refaktoring | Bez filtera | 0,005596 | 0,005288 | 0,005879 | 0,005596 | 0 |
| Refaktoring | Sa filterom | 0,017320 | 0,019193 | 0,016325 | 0,017320 | 8488 |

**Dokazi mjerenja i Code Metrics:**

| Faza | Mjerenje performansi | Code Metrics |
|---|---|---|
| Baseline | [Mjerenje](dodatak_izvjestaju/NejraMasovic/mjerenje-baseline.png) | [Početne metrike](dodatak_izvjestaju/NejraMasovic/metrike-baseline.png) |
| Tuning 1 | [Mjerenje](dodatak_izvjestaju/NejraMasovic/mjerenje-tuning1.png) | [BrojGlasova1 u završnom prikazu](dodatak_izvjestaju/NejraMasovic/metrike-final.png) |
| Tuning 2 | [Mjerenje](dodatak_izvjestaju/NejraMasovic/mjerenje-tuning2.png) | [BrojGlasova2 u završnom prikazu](dodatak_izvjestaju/NejraMasovic/metrike-final.png) |
| Tuning 3 | [Mjerenje](dodatak_izvjestaju/NejraMasovic/mjerenje-tuning3.png) | [BrojGlasova3 u završnom prikazu](dodatak_izvjestaju/NejraMasovic/metrike-final.png) |

Zasebne slike Code Metrics za svaku optimizaciju nisu ponovljene, jer završni prikaz sadrži metrike sačuvanih numerisanih implementacija zajedno sa refaktorisanom metodom. Rezultati regresijskih testova nakon svake optimizacije bili su uspješni (16/16); priloženi su početni i završni dokazi testiranja.

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

Najveće ubrzanje u scenariju sa filterom postignuto je prvom optimizacijom: medijana je smanjena sa 0,774330 na 0,017462 ms/poziv, odnosno približno 97,74%. Alocirana memorija se također smanjila sa 40384 B na 16872 B. U scenariju bez filtera nema kreiranja skupa pa su alokacije iste kao u početnoj verziji.

Druga optimizacija uklanja alokacije privremene liste, pa u scenariju bez filtera mjerenje prikazuje 0 B novih alokacija po pozivu, a sa filterom 8488 B. Vrijeme bez filtera je dodatno smanjeno, dok je izmjereno vrijeme sa filterom povećano sa 0,017462 na 0,021849 ms/poziv (oko 25,1%). Dakle, druga optimizacija ne ubrzava oba scenarija u svim mjerenjima, ali znatno smanjuje memorijske alokacije.

Treća optimizacija u odnosu na drugu smanjuje medijanu vremena bez filtera na 0,005575, a sa filterom na 0,018568 ms/poziv. Alokacije ostaju iste. Kompleksnost je i dalje 10 jer su putanje razdvojene, a MI se smanjuje sa 55 na 51; kod se produžio sa 46 na 64 linije. To je primjer situacije u kojoj code tuning poboljšava performanse uz slabiju održivost.

U odnosu na baseline, treća optimizacija smanjuje medijanu vremena izvršavanja bez filtera približno 58,4%, a sa filterom 97,6%. V(G) je smanjen sa 11 na 10. Svi testovi ciljane funkcionalnosti prolaze nakon svake faze. Rezultati se odnose na konkretan računar i konkretni testni skup; male razlike između brzih verzija mogu biti posljedica oscilacija pri mjerenju, JIT kompajliranja i drugih procesa. Vrijednost 0 B ne znači da metoda ili aplikacija ne koriste memoriju, nego da mjereni poziv nije zabilježio nove alokacije na trenutnoj niti.

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `fb10e98`

Nakon treće optimizacije razdvojeni dio za prebrojavanje bez filtera i dio s filterom izdvojeni su u pomoćne metode, a broj 100.0 dobio je značenjski naziv. Javna metoda `BrojGlasova` zadržava provjere parametara i računanje rezultata, a numerisane verzije ostaju dostupne za poređenje.

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene |
|---|---|---|---|
| 1 | Extract Method | Routine Level Refactorings, slajd 24, stavka 1 – Extract a routine. | Izdvojene metode `PrebrojGlasoveBezFiltera` i `PrebrojGlasoveSaFilterom`. |
| 2 | Razdvajanje ponašanja prema parametru | Routine Level Refactorings, slajd 24 – Separate routines whose behavior depends on parameters passed in. | Glavna metoda odlučuje koji dio prebrojavanja poziva, a pomoćne metode zasebno implementiraju algoritme s filterom i bez filtera. |
| 3 | Replace Magic Number with Named Constant | Data Level Refactorings, slajd 18, stavka 1 – Replace a magic number with a named constant. | Vrijednost 100.0 prilikom računanja procenta zamijenjena je konstantom `FaktorProcenta`. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena |
|---|---:|---:|---:|
| Ciklomatska kompleksnost V(G) | 10 | 5 | −5 |
| Broj linija izvornog koda | 64 | 42 | −22 |
| Broj izvršnih linija | 23 | 13 | −10 |
| Indeks održavanja (MI) | 51 | 59 | +8 |
| Class Coupling | 5 | 3 | −2 |

Metrike se odnose na glavni dio analizirane funkcionalnosti: `BrojGlasova3` prije refaktoringa i konačno preopterećenje `BrojGlasova` sa tri parametra poslije refaktoringa.

| Metoda | V(G) | MI | LOC | Izvršne linije | Class Coupling |
|---|---:|---:|---:|---:|---:|
| `BrojGlasova0` (baseline) | 11 | 53 | 52 | 19 | 3 |
| `BrojGlasova1` | 11 | 54 | 49 | 16 | 5 |
| `BrojGlasova2` | 10 | 55 | 46 | 16 | 5 |
| `BrojGlasova3` | 10 | 51 | 64 | 23 | 5 |
| `BrojGlasova` (tri parametra, finalna) | 5 | 59 | 42 | 13 | 3 |
| `PrebrojGlasoveBezFiltera` | 3 | 73 | 14 | 5 | 2 |
| `PrebrojGlasoveSaFilterom` | 4 | 63 | 27 | 10 | 5 |

![Code Metrics – finalna implementacija i sačuvane numerisane verzije](dodatak_izvjestaju/NejraMasovic/metrike-final.png)

Kompleksnost glavne metode je smanjena, ali odluke nisu sve uklonjene nego su raspoređene u manje cjeline. Zbir pojedinačnih kompleksnosti tri povezane metode je 5 + 3 + 4 = 12, pri čemu svaka metoda ima vlastitu osnovnu vrijednost 1. Broj odluka je (5−1) + (3−1) + (4−1) = 9, jednako kao u fazi 3 (10−1). Zbir linija izvornog koda te tri metode iznosi 83, u odnosu na 64 linije treće optimizacije. Prednost refaktoringa je bolja raspodjela odgovornosti, a ne nužno smanjenje ukupne količine koda.

**Završne performanse:**

| Scenarij | Baseline (ms/poziv) | Refaktoring (ms/poziv) | Smanjenje vremena | Baseline (B/poziv) | Refaktoring (B/poziv) |
|---|---:|---:|---:|---:|---:|
| Bez filtera | 0,013410 | 0,005596 | 58,27% | 16600 | 0 |
| Sa filterom | 0,774330 | 0,017320 | 97,76% | 40384 | 8488 |

U scenariju bez filtera završna verzija je oko 2,4 puta brža od početne, a u scenariju sa filterom oko 44,7 puta brža. U drugom scenariju ukupne nove alokacije po pozivu smanjene su za približno 78,98%. U odnosu na treću optimizaciju, refaktoring ima gotovo isto vrijeme izvršavanja bez filtera (0,005575 naspram 0,005596 ms), dok za scenarij s filterom izmjerena medijana pada sa 0,018568 na 0,017320 ms. Memorijske alokacije su zadržane.

![Mjerenje nakon refaktoringa](dodatak_izvjestaju/NejraMasovic/mjerenje-final.png)

**Dokaz završnog regresijskog testiranja:**

![Izvršavanje svih 501 testova nakon refaktoringa](dodatak_izvjestaju/NejraMasovic/testovi-final.png)

![Coverlet – 100% line i branch coverage završnih metoda](dodatak_izvjestaju/NejraMasovic/branch-coverage-final.png)

Nakon refaktoringa izvršen je kompletan testni projekat: 501 uspješan test, 0 neuspješnih i 0 preskočenih. Dodatno je izvršeno 16 ciljnih white-box testova, svi uspješno. Coverlet izvještaj pokazuje line-rate = 1 i branch-rate = 1 za oba preopterećenja `BrojGlasova` i obje pomoćne metode. U build-u ostaju ranije zabilježena upozorenja u drugim dijelovima projekta, ali nema grešaka koje bi spriječile izvršavanje testova.

### 4.3. Zaključak o refaktoringu

Refaktoringom je povećan indeks održavanja glavne metode sa 51 na 59, a smanjena njena ciklomatska kompleksnost sa 10 na 5. Izdvajanje pomoćnih metoda čini poslovnu logiku preglednijom i olakšava buduće izmjene algoritma za prebrojavanje. Unapređenje performansi postignuto code tuningom praktično je zadržano, dok uspješno regresijsko testiranje potvrđuje očekivano ponašanje u dizajniranim slučajevima. Istovremeno, poređenje s početnom proširenom verzijom pokazuje značajno smanjenje vremena i memorijskih alokacija u oba mjerena scenarija.

## Dodatak – pregled Git commitova

| Faza | Git commit hash |
|---|---|
| Proširenje metode i baseline | `be32bb8` |
| White-box testiranje | `bd849cf` |
| Projekat za mjerenje performansi | `442a4aa` |
| Code tuning 1 | `4c54d01` |
| Code tuning 2 | `15c0fb5` |
| Code tuning 3 | `aae3f3c` |
| Refaktoring | `fb10e98` |

**Korišteni materijali:** Postavka projektnog zadatka II; Predavanje 7 (McCabe i kontrolni graf), Predavanje 8 (white-box testiranje), Predavanje 9-1 (Code Tuning), Predavanje 8-1 (refaktoring i checklist-e), rezultati Visual Studio Code Metrics, Test Explorer i Coverlet.

AI alat korišten je kao pomoć pri planiranju testova, implementaciji, interpretaciji rezultata i strukturiranju izvještaja. Mjerenja, testovi, metrike i Git commitovi dokumentovani su stvarnim izvršavanjem na računaru; screenshotovi su izrezani samo radi uklanjanja nepotrebnog sadržaja sa strane, bez izmjene rezultata.
