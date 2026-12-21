using System;
using DigitalniKlubCitalaca.Services;

namespace DigitalniKlubCitalaca.Tests.Lejla
{
    // Autorica: Lejla Bajrić
    // White-box testovi za OcjenaService.ProsjecnaOcjena. Brojevi čvorova su sa kontrolnog grafa iz izvještaja.
    // TC-01 do TC-12 čine bazni skup od V(G) = 12 nezavisnih puteva.
    [TestClass]
    public class ProsjecnaOcjenaWhiteBoxTests
    {
        private const int Knjiga = 10;
        private const double Tolerancija = 0.0001;

        private OcjenaService _servis = null!;

        [TestInitialize]
        public void Setup() => _servis = new OcjenaService();

        // Korisnik ocjenjuje još "broj" drugih knjiga (id 100, 101, ...), čime raste njegova težina.
        private void DodajDrugeOcjene(int korisnikId, int broj, int ocjena)
        {
            for (int i = 0; i < broj; i++)
                _servis.Ocijeni(korisnikId, 100 + i, ocjena);
        }

        // TC-01 | Path / Condition / MCDC: prvi uslov (knjigaId <= 0) tačan, drugi se ne provjerava
        // Put: 1-3-24
        [TestMethod]
        public void ProsjecnaOcjena_IdKnjigeNula_BacaIzuzetak()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _servis.ProsjecnaOcjena(0));
        }

        // TC-02 | Path / Condition / MCDC: prvi uslov netačan, drugi (pragPouzdanosti < 0) tačan
        // Put: 1-2-3-24
        [TestMethod]
        public void ProsjecnaOcjena_NegativanPrag_BacaIzuzetak()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _servis.ProsjecnaOcjena(Knjiga, false, -1));
        }

        // TC-03 | Path / Branch: lista ocjena je prazna (grana 4-5); Loop: 0 prolaza, petlja se preskače
        // Put: 1-2-4-5-24
        [TestMethod]
        public void ProsjecnaOcjena_NemaOcjena_VracaNulu()
        {
            Assert.AreEqual(0, _servis.ProsjecnaOcjena(Knjiga), Tolerancija);
        }

        // TC-04 | Path / Branch: bez težina (8-17) i bez korekcije (18-23); MCDC: oba uslova netačna
        // Loop: 1 prolaz vanjske petlje
        // Put: 1-2-4-6-7-8-17-7-18-23-24
        [TestMethod]
        public void ProsjecnaOcjena_JednaOcjena_VracaTuOcjenu()
        {
            _servis.Ocijeni(1, Knjiga, 4);

            Assert.AreEqual(4.0, _servis.ProsjecnaOcjena(Knjiga), Tolerancija);
        }

        // TC-05 | Path / Loop: 2 prolaza vanjske petlje
        // Put: 1-2-4-6-(7-8-17)x2-7-18-23-24
        [TestMethod]
        public void ProsjecnaOcjena_DvijeOcjene_VracaAritmetickuSredinu()
        {
            _servis.Ocijeni(1, Knjiga, 5);
            _servis.Ocijeni(2, Knjiga, 4);

            Assert.AreEqual(4.5, _servis.ProsjecnaOcjena(Knjiga), Tolerancija);
        }

        // TC-06 | Path / Branch: ponderisano (8-9), korisnik ima 1 ocjenu pa težina ostaje 1 (15-17)
        // Loop: vanjska petlja na minimumu, 1 prolaz unutrašnje petlje
        // Put: 1-2-4-6-7-8-9-10-11-12-10-13-15-17-7-18-23-24
        [TestMethod]
        public void ProsjecnaOcjena_PonderisanoJednaOcjena_VracaTuOcjenu()
        {
            _servis.Ocijeni(1, Knjiga, 4);

            Assert.AreEqual(4.0, _servis.ProsjecnaOcjena(Knjiga, true), Tolerancija);
        }

        // TC-07 | Path / Loop: vanjska petlja na minimumu, 2 prolaza unutrašnje petlje
        // Put: 1-2-4-6-7-8-9-(10-11-12)x2-10-13-15-17-7-18-23-24
        [TestMethod]
        public void ProsjecnaOcjena_PonderisanoKorisnikOcijenioDvijeKnjige_DrugaKnjigaNeUticeNaProsjek()
        {
            _servis.Ocijeni(1, Knjiga, 5);
            _servis.Ocijeni(1, 20, 2);

            Assert.AreEqual(5.0, _servis.ProsjecnaOcjena(Knjiga, true), Tolerancija);
        }

        // TC-08 | Path / Branch: u unutrašnjoj petlji ocjena drugog korisnika se preskače (11-10)
        // Put: 1-2-4-6-7-8-9-10-11-12-10-11-10-13-15-17-7-8-9-(10-11)x2-12-10-13-15-17-7-18-23-24
        [TestMethod]
        public void ProsjecnaOcjena_PonderisanoDvaPocetnika_JednakeTezine()
        {
            _servis.Ocijeni(1, Knjiga, 5);
            _servis.Ocijeni(2, Knjiga, 2);

            Assert.AreEqual(3.5, _servis.ProsjecnaOcjena(Knjiga, true), Tolerancija);
        }

        // TC-09 | Path / Statement: korisnik sa 5 ocjena dobija težinu 1.25 (čvor 16)
        // (5 * 1.25 + 2 * 1) / 2.25 = 3.67 -> 3.7
        [TestMethod]
        public void ProsjecnaOcjena_PonderisanoIskusanKorisnik_Tezina125()
        {
            _servis.Ocijeni(1, Knjiga, 5);
            DodajDrugeOcjene(1, 4, 3);
            _servis.Ocijeni(2, Knjiga, 2);

            Assert.AreEqual(3.7, _servis.ProsjecnaOcjena(Knjiga, true), Tolerancija);
        }

        // TC-10 | Path / Statement: korisnik sa 10 ocjena dobija težinu 1.5 (čvor 14)
        // (5 * 1.5 + 2 * 1) / 2.5 = 3.8
        [TestMethod]
        public void ProsjecnaOcjena_PonderisanoVeteran_Tezina15()
        {
            _servis.Ocijeni(1, Knjiga, 5);
            DodajDrugeOcjene(1, 9, 3);
            _servis.Ocijeni(2, Knjiga, 2);

            Assert.AreEqual(3.8, _servis.ProsjecnaOcjena(Knjiga, true), Tolerancija);
        }

        // TC-11 | Path / Branch: korekcija prema globalnom prosjeku (18-19); Loop: 1 prolaz globalne petlje
        // Put: 1-2-4-6-7-8-17-7-18-19-20-21-20-22-23-24
        [TestMethod]
        public void ProsjecnaOcjena_JedinaOcjenaIspodPraga_GlobalniProsjekIsti()
        {
            _servis.Ocijeni(1, Knjiga, 5);

            Assert.AreEqual(5.0, _servis.ProsjecnaOcjena(Knjiga, false, 3), Tolerancija);
        }

        // TC-12 | Path / Loop: više prolaza globalne petlje
        // Globalni prosjek 12 / 4 = 3; (1 * 5 + 2 * 3) / 3 = 3.67 -> 3.7
        // Put: 1-2-4-6-7-8-17-7-18-19-(20-21)x4-20-22-23-24
        [TestMethod]
        public void ProsjecnaOcjena_IspodPraga_PriblizavaSeGlobalnomProsjeku()
        {
            _servis.Ocijeni(1, Knjiga, 5);
            _servis.Ocijeni(2, 20, 2);
            _servis.Ocijeni(3, 20, 2);
            _servis.Ocijeni(4, 20, 3);

            Assert.AreEqual(3.7, _servis.ProsjecnaOcjena(Knjiga, false, 3), Tolerancija);
        }

        // TC-13 | Loop: proizvoljan broj (5) prolaza vanjske petlje
        // Put: 1-2-4-6-(7-8-17)x5-7-18-23-24
        [TestMethod]
        public void ProsjecnaOcjena_PetOcjena_VracaAritmetickuSredinu()
        {
            _servis.Ocijeni(1, Knjiga, 5);
            _servis.Ocijeni(2, Knjiga, 4);
            _servis.Ocijeni(3, Knjiga, 4);
            _servis.Ocijeni(4, Knjiga, 3);
            _servis.Ocijeni(5, Knjiga, 2);

            Assert.AreEqual(3.6, _servis.ProsjecnaOcjena(Knjiga), Tolerancija);
        }

        // TC-14 | Loop / Branch: n-1, n, n+1 prebrojanih ocjena oko granica 5 i 10 (čvorovi 13 i 15)
        [DataTestMethod]
        [DataRow(4, 3.5)]
        [DataRow(5, 3.7)]
        [DataRow(6, 3.7)]
        [DataRow(9, 3.7)]
        [DataRow(10, 3.8)]
        [DataRow(11, 3.8)]
        public void ProsjecnaOcjena_BrojOcjenaKorisnikaOkoGranice_BiraIspravnuTezinu(int brojOcjena, double ocekivano)
        {
            _servis.Ocijeni(1, Knjiga, 5);
            DodajDrugeOcjene(1, brojOcjena - 1, 3);
            _servis.Ocijeni(2, Knjiga, 2);

            Assert.AreEqual(ocekivano, _servis.ProsjecnaOcjena(Knjiga, true), Tolerancija);
        }

        // TC-15 | Branch: granica odluke u čvoru 18 za knjigu sa 2 ocjene (prag 1, 2 i 3)
        // Prag 3: globalni prosjek 13 / 6 = 2.17; (2 * 4.5 + 1 * 2.17) / 3 = 3.72 -> 3.7
        [DataTestMethod]
        [DataRow(1, 4.5)]
        [DataRow(2, 4.5)]
        [DataRow(3, 3.7)]
        public void ProsjecnaOcjena_PragOkoBrojaOcjena_KorigujeSamoIspodPraga(int prag, double ocekivano)
        {
            _servis.Ocijeni(1, Knjiga, 5);
            _servis.Ocijeni(2, Knjiga, 4);
            _servis.Ocijeni(3, 20, 1);
            _servis.Ocijeni(4, 20, 1);
            _servis.Ocijeni(5, 20, 1);
            _servis.Ocijeni(6, 20, 1);

            Assert.AreEqual(ocekivano, _servis.ProsjecnaOcjena(Knjiga, false, prag), Tolerancija);
        }

        // TC-16 | Data flow: tezina (def 14 -> upotreba 17), broj (def 12 -> 13), globalnaSuma (def 21 -> 22),
        // prosjek (def 18 -> 22, zatim nova def 22 -> 23)
        // Ponderisani prosjek 3.8; globalni 34 / 11 = 3.09; (2 * 3.8 + 2 * 3.09) / 4 = 3.45 -> 3.4
        [TestMethod]
        public void ProsjecnaOcjena_PonderisanoIIspodPraga_KorigujePonderisaniProsjek()
        {
            _servis.Ocijeni(1, Knjiga, 5);
            DodajDrugeOcjene(1, 9, 3);
            _servis.Ocijeni(2, Knjiga, 2);

            Assert.AreEqual(3.4, _servis.ProsjecnaOcjena(Knjiga, true, 4), Tolerancija);
        }
    }
}
