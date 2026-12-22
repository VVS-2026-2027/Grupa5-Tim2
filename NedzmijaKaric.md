\# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)



\*\*Ime i prezime studenta:\*\* Nedžmija Karić  

\*\*Broj indeksa:\*\* 19710  

\*\*Tim / Grupa:\*\* Tim 2 / Grupa 5  

\*\*Analizirana metoda:\*\* `GlasanjeService.Pobjednik()`



\## 0. Proširenje metode



Početna metoda koristila je LINQ operacije za grupisanje, prebrojavanje i sortiranje glasova, pa je zamijenjena eksplicitnim petljama i uslovnim naredbama za formiranje liste jedinstvenih knjiga, prebrojavanje glasova i određivanje pobjednika. Proširena metoda ima ciklomatsku kompleksnost 10 i zadržava postojeće ponašanje: vraća identifikator knjige s najvećim brojem glasova ili `null` kada nema glasova ili je rezultat neriješen. Metoda se uspješno kompajlira i prolazi postojećih 451 testova.



\## 1. McCabe metrika i kontrolni graf



\*\*Početni Git commit hash (baseline):\*\* `9a0932e`



\### 1.1. Poređenje ručnog proračuna i IDE alata



| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |

|---|---:|---:|---|

| Ciklomatska kompleksnost ($V(G)$) | 10 | 10 | Identično; odstupanje 0 |

| Broj linija koda (LOC) | - | 44 | - |

| Indeks održavanja (MI) | - | 53 | - |

| Dubina nasljeđivanja / Coupling | - | 1 / 3 | Dubina 1 odnosi se na klasu; Coupling 3 na metodu. |



\### 1.2. Kontrolni graf i IDE Code Metrics



\*\*Rukom nacrtan kontrolni graf (CFG):\*\*



!\[Rukom nacrtan kontrolni graf](dodatak\_izvjestaju/NedzmijaKaric/kontrolni\_graf.jpeg)



\- N = 21 (broj čvorova), E = 29 (broj grana), P = 1 (broj povezanih komponenti).

\- $V(G) = E - N + 2P = 29 - 21 + 2 = 10$.

\- Dodatna provjera: 9 čvorova odlučivanja (2, 5, 6, 9, 11, 12, 14, 16, 18) + 1 = 10.



\*\*Screenshot IDE Code Metrics alata:\*\*



!\[Početne Code Metrics](dodatak\_izvjestaju/NedzmijaKaric/code\_metrics\_baseline.png)



\*\*Raspisane putanje u kontrolnom grafu:\*\*



Zbog tri petlje broj putanja zavisi od broja glasova i različitih knjiga, pa se sve putanje ne mogu prikazati konačnim spiskom bez unaprijed zadane granice ulaza. Opšti oblik putanja je:



\- Bez glasova: 1 → 2 → 3 → 21.

\- Uz n ≥ 1 glasova: 1 → 2 → 4 → 5, zatim n puta (6 → 7 → 5 za novu knjigu ili 6 → 5 za već evidentiranu knjigu), pa 8 → 9.

\- Za svaku od k različitih knjiga slijedi 10 → 11, zatim n puta (12 → 13 → 11 ako glas pripada toj knjizi ili 12 → 11 ako ne pripada), pa 14 → 15 → 9 (novi maksimum), 14 → 16 → 17 → 9 (izjednačenje) ili 14 → 16 → 9 (manji broj glasova).

\- Završetak: 18 → 19 → 21 ako je rezultat neriješen, odnosno 18 → 20 → 21 ako postoji pobjednik.



Za neprazan ulaz važi 1 ≤ k ≤ n; pojedini izbori grana zavise od konkretnih identifikatora knjiga i tekućeg maksimuma. Sljedećih deset ostvarivih putanja odgovara testovima TC-01–TC-10:



\- \*\*P1:\*\* 1 → 2 → 3 → 21

\- \*\*P2:\*\* 1 → 2 → 4 → 5 → 6 → 7 → 5 → 8 → 9 → 10 → 11 → 12 → 13 → 11 → 14 → 15 → 9 → 18 → 20 → 21

\- \*\*P3:\*\* 1 → 2 → 4 → 5 → 6 → 7 → 5 → 6 → 5 → 8 → 9 → 10 → 11 → 12 → 13 → 11 → 12 → 13 → 11 → 14 → 15 → 9 → 18 → 20 → 21

\- \*\*P4:\*\* 1 → 2 → 4 → 5 → 6 → 7 → 5 → 6 → 7 → 5 → 8 → 9 → 10 → 11 → 12 → 13 → 11 → 12 → 11 → 14 → 15 → 9 → 10 → 11 → 12 → 11 → 12 → 13 → 11 → 14 → 16 → 17 → 9 → 18 → 19 → 21

\- \*\*P5:\*\* 1 → 2 → 4 → 5 → 6 → 7 → 5 → 6 → 5 → 6 → 7 → 5 → 8 → 9 → 10 → 11 → 12 → 13 → 11 → 12 → 13 → 11 → 12 → 11 → 14 → 15 → 9 → 10 → 11 → 12 → 11 → 12 → 11 → 12 → 13 → 11 → 14 → 16 → 9 → 18 → 20 → 21

\- \*\*P6:\*\* 1 → 2 → 4 → 5 → 6 → 7 → 5 → 6 → 7 → 5 → 6 → 5 → 8 → 9 → 10 → 11 → 12 → 13 → 11 → 12 → 11 → 12 → 11 → 14 → 15 → 9 → 10 → 11 → 12 → 11 → 12 → 13 → 11 → 12 → 13 → 11 → 14 → 15 → 9 → 18 → 20 → 21

\- \*\*P7:\*\* 1 → 2 → 4 → 5 → 6 → 7 → 5 → 6 → 7 → 5 → 6 → 7 → 5 → 8 → 9 → 10 → 11 → 12 → 13 → 11 → 12 → 11 → 12 → 11 → 14 → 15 → 9 → 10 → 11 → 12 → 11 → 12 → 13 → 11 → 12 → 11 → 14 → 16 → 17 → 9 → 10 → 11 → 12 → 11 → 12 → 11 → 12 → 13 → 11 → 14 → 16 → 17 → 9 → 18 → 19 → 21

\- \*\*P8:\*\* 1 → 2 → 4 → 5 → 6 → 7 → 5 → 6 → 7 → 5 → 6 → 7 → 5 → 6 → 5 → 8 → 9 → 10 → 11 → 12 → 13 → 11 → 12 → 11 → 12 → 11 → 12 → 11 → 14 → 15 → 9 → 10 → 11 → 12 → 11 → 12 → 13 → 11 → 12 → 11 → 12 → 11 → 14 → 16 → 17 → 9 → 10 → 11 → 12 → 11 → 12 → 11 → 12 → 13 → 11 → 12 → 13 → 11 → 14 → 15 → 9 → 18 → 20 → 21

\- \*\*P9:\*\* 1 → 2 → 4 → 5 → 6 → 7 → 5 → 6 → 5 → 6 → 7 → 5 → 6 → 7 → 5 → 6 → 5 → 8 → 9 → 10 → 11 → 12 → 13 → 11 → 12 → 13 → 11 → 12 → 11 → 12 → 11 → 12 → 11 → 14 → 15 → 9 → 10 → 11 → 12 → 11 → 12 → 11 → 12 → 13 → 11 → 12 → 11 → 12 → 11 → 14 → 16 → 9 → 10 → 11 → 12 → 11 → 12 → 11 → 12 → 11 → 12 → 13 → 11 → 12 → 13 → 11 → 14 → 16 → 17 → 9 → 18 → 19 → 21

\- \*\*P10:\*\* 1 → 2 → 4 → 5 → 6 → 7 → 5 → 6 → 5 → 6 → 5 → 6 → 7 → 5 → 6 → 7 → 5 → 6 → 5 → 8 → 9 → 10 → 11 → 12 → 13 → 11 → 12 → 13 → 11 → 12 → 13 → 11 → 12 → 11 → 12 → 11 → 12 → 11 → 14 → 15 → 9 → 10 → 11 → 12 → 11 → 12 → 11 → 12 → 11 → 12 → 13 → 11 → 12 → 11 → 12 → 11 → 14 → 16 → 9 → 10 → 11 → 12 → 11 → 12 → 11 → 12 → 11 → 12 → 11 → 12 → 13 → 11 → 12 → 13 → 11 → 14 → 16 → 9 → 18 → 20 → 21



Zajedno ove putanje obuhvataju svih 29 grana početnog CFG-a; ne tvrdi se da svih deset čine dokazanu linearno nezavisnu bazu niti da je ostvarena potpuna pokrivenost putanja.



\### 1.3. Diskusija kvaliteta koda



Ciklomatska kompleksnost 10 ukazuje na veći broj nezavisnih tokova izvršavanja i potrebu za pažljivim projektovanjem testnih slučajeva. Indeks održavanja 53 pokazuje da postoji prostor za poboljšanje čitljivosti i održivosti metode. Ugniježđene petlje i ponovljena pretraga liste glasova dodatno otežavaju razumijevanje koda i povećavaju vrijeme izvršavanja.



\## 2. White-box testiranje



\*\*Git commit hash sa implementiranim testovima:\*\* `5a8d238` (komentari o tehnikama dopunjeni u commitu `86ef4ae`).



\### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)



| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje | Naziv unit test metoda u kodu |

|---|---|---|---|

| Statement coverage | Da | Pokrivenost izvršivih linija prema Coverletu: 100%. | `Pobjednik\_BezGlasova`, `Pobjednik\_DvijeKnjigeNerijeseno`, `Pobjednik\_PrvaKnjigaPobjedjuje` |

| Branch (Decision) coverage | Da | Svi ishodi grananja; Coverlet: 100%. | `Pobjednik\_BezGlasova`, `Pobjednik\_DvijeKnjigeNerijeseno`, `Pobjednik\_PrvaKnjigaPobjedjuje` |

| Condition coverage | Da | Svaki uslov je jednostavan; obuhvaćeni su njegovi True i False ishodi. | `Pobjednik\_BezGlasova`, `Pobjednik\_DvijeKnjigeNerijeseno`, `Pobjednik\_PrvaKnjigaPobjedjuje` |

| MCDC coverage | Da | Odluke imaju samo jedan uslov, pa nezavisni uticaj tog uslova na odluku odgovara pokrivenosti oba ishoda; nije posebno izmjeren. | `Pobjednik\_BezGlasova`, `Pobjednik\_DvijeKnjigeNerijeseno`, `Pobjednik\_PrvaKnjigaPobjedjuje` |

| Loop coverage | Da | Pokrivene su ostvarive situacije s jednom, dvije i više iteracija; prazna lista preskače sve petlje zbog ranog povratka u čvoru 3. | `Pobjednik\_BezGlasova`, `Pobjednik\_JedanGlas`, `Pobjednik\_ViseGlasovaZaIstuKnjigu`, `Pobjednik\_DvijeKnjigeNerijeseno`, `Pobjednik\_TriKnjigeNerijeseno`, `Pobjednik\_ZadrzavanjePobjednika` |

| Data flow coverage | Da | Ciljano ispitivani parovi definicija–upotreba varijabli `brojGlasova`, `maxGlasova`, `pobjednik` i `nerijeseno`; potpuna all-DU pokrivenost nije dokazana. | `Pobjednik\_JedanGlas`, `Pobjednik\_ViseGlasovaZaIstuKnjigu`, `Pobjednik\_PrvaKnjigaPobjedjuje`, `Pobjednik\_DrugaKnjigaPobjedjuje`, `Pobjednik\_PonistavanjeNerijesenogRezultata`, `Pobjednik\_NaknadnoIzjednacenje`, `Pobjednik\_ZadrzavanjePobjednika` |

| Path coverage | Ne | Potpuna pokrivenost nije ostvariva konačnim opštim skupom zbog neograničenog broja ponavljanja petlji u modelu; testirane su odabrane ostvarive putanje P1–P10. | Svih deset metoda iz tabele 2.2. |



\*\*Data flow:\*\* čvorovi 10 → 13 → 14 obuhvataju inicijalizaciju, povećavanje i upotrebu broja glasova (TC-02, TC-03); 15 → 14/16 i 15 → 20 obuhvataju ažuriranje i korištenje maksimuma i pobjednika (TC-05, TC-06, TC-10); 17 → 18 te 17 → 15 → 18 predstavljaju postavljanje i poništavanje neriješenog rezultata (TC-08, TC-09). Oznake ovdje predstavljaju relevantne definicije i upotrebe duž putanja, a ne nužno neposredne grane grafa.



\### 2.2. Dizajnirani testni slučajevi (Pregled)



Metoda nema formalnih parametara; ulaz predstavlja redoslijed identifikatora knjiga za koje su različiti članovi glasali prije roka. Svaki test koristi novu instancu servisa i unaprijed definisan očekivani rezultat.



| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |

|---|---|---|---|---|

| TC-01 | `Pobjednik\_BezGlasova` | `\[]` | `null` | P1; 2 → 3 → 21 |

| TC-02 | `Pobjednik\_JedanGlas` | `\[1]` | `1` | P2; 14 → 15 → 9; 18 → 20 → 21 |

| TC-03 | `Pobjednik\_ViseGlasovaZaIstuKnjigu` | `\[1, 1]` | `1` | P3; 6 → 5; 12 → 13 → 11 |

| TC-04 | `Pobjednik\_DvijeKnjigeNerijeseno` | `\[1, 2]` | `null` | P4; 12 → 11; 14 → 16 → 17 → 9; 18 → 19 → 21 |

| TC-05 | `Pobjednik\_PrvaKnjigaPobjedjuje` | `\[1, 1, 2]` | `1` | P5; 14 → 16 → 9; 18 → 20 → 21 |

| TC-06 | `Pobjednik\_DrugaKnjigaPobjedjuje` | `\[1, 2, 2]` | `2` | P6; 14 → 15 → 9 (novi maksimum) |

| TC-07 | `Pobjednik\_TriKnjigeNerijeseno` | `\[1, 2, 3]` | `null` | P7; 16 → 17 → 9 (ponovljeno izjednačenje) |

| TC-08 | `Pobjednik\_PonistavanjeNerijesenogRezultata` | `\[1, 2, 3, 3]` | `3` | P8; 16 → 17 → 9, zatim 14 → 15 → 9; 18 → 20 → 21 |

| TC-09 | `Pobjednik\_NaknadnoIzjednacenje` | `\[1, 1, 2, 3, 3]` | `null` | P9; 14 → 16 → 9, zatim 16 → 17 → 9; 18 → 19 → 21 |

| TC-10 | `Pobjednik\_ZadrzavanjePobjednika` | `\[1, 1, 1, 2, 3, 3]` | `1` | P10; 16 → 9 (ponovljeno); 18 → 20 → 21 |



\### 2.3. Dokaz izvršavanja i pokrivenosti



\*\*Screenshot Test Runner-a i Code Coverage alata:\*\*



!\[Test Runner – 10 white-box testova](dodatak\_izvjestaju/NedzmijaKaric/TestRunner.jpg)



!\[Code Coverage – početna metoda](dodatak\_izvjestaju/NedzmijaKaric/CodeCoverage.jpg)



Svih 10 novih white-box testova i svih 461 testova ukupno je uspješno izvršeno. Coverlet (`coverlet.collector`) izvještaj za metodu `Pobjednik()`, uz filtriranje na `PobjednikWhiteBoxTests`, prikazuje line coverage 100% i branch coverage 100%.



\## 3. Code Tuning (Optimizacija performansi)



\*\*Alat korišten za mjerenje:\*\* `Stopwatch` i `GC.GetAllocatedBytesForCurrentThread()`, u zasebnom projektu `DigitalniKlubCitalaca.Mjerenja.Nedzmija` (commit `3d0a490`), konfiguracija Release, 100 poziva za zagrijavanje i 1000 mjerenih poziva po fazi. Skup podataka je isti u svim fazama: 1000 glasova različitih članova za 100 knjiga, po 10 glasova za svaku knjigu; očekivani izlaz je `null`. Prikazane su prosječne vrijednosti po pozivu iz pojedinačnog dokumentovanog mjerenja od 1000 iteracija za svaku fazu, a ne prosjek svih ponovljenih pokretanja programa.



\### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja



| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja (ms) | Alocirana memorija (B) | McCabe ($V(G)$) | Indeks održavanja (MI) |

|---|---|---|---:|---:|---:|---:|

| 0. Baseline (prije tuninga) | `9a0932e` | Početno stanje metode. | 0,142702 | 1184 | 10 | 53 |

| 1. Efikasnija struktura podataka | `1db25bb` | Ugniježđeno prebrojavanje glasova zamijenjeno je rječnikom `Dictionary<int, int>`. | 0,041026 | 7392 | 8 | 55 |

| 2. Eliminacija redundantnih pretraga | `d98d32f` | Provjera `ContainsKey` i ponovno dohvaćanje vrijednosti zamijenjeni su pozivom `TryGetValue`. | 0,032864 | 7392 | 8 | 55 |

| 3. Optimizacija početnog kapaciteta | `47b46e1` | Rječnik se kreira s početnim kapacitetom `Math.Min(\_glasovi.Count, 128)` radi smanjenja naknadnih realokacija. | 0,028432 | 2752 | 8 | 54 |



Numerisane verzije `Pobjednik0()`, `Pobjednik1()`, `Pobjednik2()` i `Pobjednik3()` sačuvane su iz odgovarajućih commitova u commitu `86ef4ae`; mjerenja su izvršena prethodno nad odgovarajućim tijelima metode pod izvornim nazivom.



\*\*Dokazi mjerenja i provjere:\*\*



| Faza | Mjerenje | Code Metrics | Test Runner / Code Coverage |

|---|---|---|---|

| 0 | \[Mjerenje](dodatak\_izvjestaju/NedzmijaKaric/Mjerenje\_Baseline.jpg) | \[Code Metrics](dodatak\_izvjestaju/NedzmijaKaric/code\_metrics\_baseline.png) | \[Test Runner](dodatak\_izvjestaju/NedzmijaKaric/TestRunner.jpg); \[Code Coverage](dodatak\_izvjestaju/NedzmijaKaric/CodeCoverage.jpg) |

| 1 | \[Mjerenje](dodatak\_izvjestaju/NedzmijaKaric/Mjerenje\_Optimized.jpg) | \[Code Metrics](dodatak\_izvjestaju/NedzmijaKaric/CodeMetrics\_Optimized.jpg) | \[Test Runner](dodatak\_izvjestaju/NedzmijaKaric/TestRunner\_Optimized.jpg); \[Code Coverage](dodatak\_izvjestaju/NedzmijaKaric/CodeCoverage\_Optimized.jpg) |

| 2 | \[Mjerenje](dodatak\_izvjestaju/NedzmijaKaric/Mjerenje\_Tuning2.jpg) | \[Code Metrics](dodatak\_izvjestaju/NedzmijaKaric/CodeMetrics\_Tuning2.jpg) | \[Test Runner](dodatak\_izvjestaju/NedzmijaKaric/TestRunner\_Tuning2.jpg) |

| 3 | \[Mjerenje](dodatak\_izvjestaju/NedzmijaKaric/Mjerenje\_Tuning3.jpg) | \[Code Metrics](dodatak\_izvjestaju/NedzmijaKaric/CodeMetrics\_Tuning3.jpg) | \[Test Runner](dodatak\_izvjestaju/NedzmijaKaric/TestRunner\_Tuning3.jpg) |



\### 3.2. Diskusija (Performanse vs. Kvalitet koda)



\*\*Git commit hash sa implementiranim promjenama:\*\* `47b46e1` (numerisane verzije sačuvane u `86ef4ae`).



Prosječno vrijeme izvršavanja smanjeno je sa 0,142702 ms na 0,028432 ms, približno 80,08%, odnosno metoda je u prikazanom mjerenju oko pet puta brža. Rječnik povećava alociranu memoriju u odnosu na početnu listu, ali rezervisanje početnog kapaciteta smanjilo je alokaciju sa 7392 B na 2752 B, što je i dalje više od početnih 1184 B. Uklanjanjem ugniježđenih petlji kompleksnost je smanjena sa 10 na 8, dok izmjena načina pretrage i početnog kapaciteta nije promijenila broj odluka. Indeks održavanja povećao se sa 53 na 55 nakon prve i druge optimizacije, a zatim se smanjio na 54 nakon uvođenja dodatnog izraza za početni kapacitet.



\## 4. Refaktoring



\*\*Finalni Git commit hash (nakon refaktoringa):\*\* `696fdcb` (naknadno arhiviranje numerisanih verzija i dopuna komentara u `86ef4ae`).



\### 4.1. Pregled refaktoring koraka po checklisti



| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |

|---|---|---|---|

| 1. | Extract Method | Routine Level Refactorings, slajd 24, prva stavka: Extract a routine. | Izdvojene metode `PrebrojGlasove()` i `OdrediPobjednika()`. |

| 2. | Replace Magic Number with Named Constant | Data Level Refactorings, slajd 18, prva stavka: Replace a magic number with a named constant. | Vrijednost 128 zamijenjena konstantom `MaksimalniPocetniKapacitet`. |

| 3. | Rename Variable | Data Level Refactorings, slajd 18, druga stavka: Rename a variable with a clearer or more informative name. | `brojGlasova`, `broj` i `maxGlasova` preimenovani u `glasoviPoKnjigama`, `trenutniBrojGlasova` i `maksimalniBrojGlasova`. |



\### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)



| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\\Delta$) |

|---|---:|---:|---:|

| Ciklomatska kompleksnost ($V(G)$) | 8 | 2 | −6 |

| Broj linija koda (LOC) | 39 | 9 | −30 |

| Indeks održavanja (MI) | 54 | 78 | +24 |



\*\*Screenshot finalnog stanja Code Metrics alata:\*\*



!\[Finalne Code Metrics nakon refaktoringa](dodatak\_izvjestaju/NedzmijaKaric/CodeMetrics\_Refactored.jpg)



Metrike u tabeli odnose se na metodu `Pobjednik()`, izmjerenu nakon refaktoringa, prije arhiviranja numerisanih kopija. Pomoćne metode imaju sljedeće metrike: `PrebrojGlasove()` – V(G)=3, LOC=21, MI=67; `OdrediPobjednika()` – V(G)=5, LOC=26, MI=60.



\*\*Dokaz regresijskog testiranja:\*\* \[Test Runner nakon refaktoringa](dodatak\_izvjestaju/NedzmijaKaric/TestRunner\_Refactored.jpg); \[Code Coverage nakon refaktoringa](dodatak\_izvjestaju/NedzmijaKaric/CodeCoverage\_Refactored.jpg).



\### 4.3. Zaključak o refaktoringu



Izdvajanjem dvije pomoćne metode, uvođenjem imenovane konstante i jasnijih naziva varijabli poboljšana je čitljivost, a indeks održavanja metode `Pobjednik()` porastao je sa 54 na 78. Kompleksnost glavne metode smanjena je sa 8 na 2, ali je logika raspoređena u pomoćne metode i nije u potpunosti uklonjena, pri čemu je ukupan broj linija klase prije arhiviranja numerisanih verzija porastao sa 72 na 93. Svih 461 testova ostalo je uspješno, a deset white-box testova nakon refaktoringa ostvaruje 100% pokrivenosti linija i grana za sve tri metode koje provode analiziranu funkcionalnost.



