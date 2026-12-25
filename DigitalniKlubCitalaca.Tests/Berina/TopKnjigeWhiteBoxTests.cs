using System;
using System.Collections.Generic;
using DigitalniKlubCitalaca.Services;

namespace DigitalniKlubCitalaca.Tests.Berina
{
    // Autorica: Berina Sabeta
    // White-box testovi za OcjenaService.TopKnjige(int, int). Brojevi cvorova su sa kontrolnog grafa.
    [TestClass]
    public class TopKnjigeWhiteBoxTests
    {
        private OcjenaService _servis = null!;

        [TestInitialize]
        public void Setup() => _servis = new OcjenaService();

        private void Provjeri(int n, int min, params int[] ocekivano) =>
            CollectionAssert.AreEqual(new List<int>(ocekivano), _servis.TopKnjige(n, min));

        // TC-01 | Path P1, Condition, MCDC: n <= 0 tacno, drugi uslov se ne provjerava
        [TestMethod]
        public void TopKnjige_NNula_BacaIzuzetak() =>
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _servis.TopKnjige(0, 1));

        // TC-02 | Path P2, Condition, MCDC: n <= 0 netacno, minBrojOcjena < 1 tacno
        [TestMethod]
        public void TopKnjige_MinimumNula_BacaIzuzetak() =>
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _servis.TopKnjige(1, 0));

        // TC-03 | Path P3, Loop: petlje 5 i 9 se izvrse 0 puta; MCDC: oba uslova netacna
        [TestMethod]
        public void TopKnjige_NemaOcjena_VracaPraznuListu() => Provjeri(3, 1);

        // TC-04 | Path P4, Branch: 14 netacno, knjiga nema dovoljno ocjena
        [TestMethod]
        public void TopKnjige_PremaloOcjena_KnjigaSePreskace()
        {
            _servis.Ocijeni(1, 10, 5);
            Provjeri(3, 2);
        }

        // TC-05 | Path P5, Loop: petlje 5, 9 i 11 po 1 prolaz, petlja 16 nijedan
        [TestMethod]
        public void TopKnjige_JednaKnjiga_VracaTuKnjigu()
        {
            _servis.Ocijeni(1, 10, 5);
            Provjeri(3, 1, 10);
        }

        // TC-06 | Path P6, Branch: 6 netacno, knjiga je vec u listi; Loop: petlja 11 ima 2 prolaza
        [TestMethod]
        public void TopKnjige_DvijeOcjeneIsteKnjige_KnjigaSeJavljaJednom()
        {
            _servis.Ocijeni(1, 10, 5);
            _servis.Ocijeni(2, 10, 4);
            Provjeri(3, 1, 10);
        }

        // TC-07 | Path P7, Loop: petlja 16 ima 1 prolaz; Condition, MCDC: 16 i 17 tacni, zatim 16 netacno
        [TestMethod]
        public void TopKnjige_DrugaKnjigaLosija_IdeNaKraj()
        {
            _servis.Ocijeni(1, 10, 5);
            _servis.Ocijeni(1, 20, 3);
            Provjeri(2, 1, 10, 20);
        }

        // TC-08 | Path P8, Condition, MCDC: 16 tacno, 17 netacno, nova knjiga ide na pocetak
        [TestMethod]
        public void TopKnjige_DrugaKnjigaBolja_IdeNaPocetak()
        {
            _servis.Ocijeni(1, 10, 3);
            _servis.Ocijeni(1, 20, 5);
            Provjeri(2, 1, 20, 10);
        }

        // TC-09 | Path P9, Branch: 20 tacno, nova losija knjiga se izbacuje
        [TestMethod]
        public void TopKnjige_ListaPunaNovaLosija_NovaSeIzbacuje()
        {
            _servis.Ocijeni(1, 10, 5);
            _servis.Ocijeni(1, 20, 3);
            Provjeri(1, 1, 10);
        }

        // TC-10 | Path P10, Data flow: broj (13 -> 15) odlucuje kad je prosjek isti
        [TestMethod]
        public void TopKnjige_IstiProsjek_PrednostImaViseOcjena()
        {
            _servis.Ocijeni(1, 10, 4);
            _servis.Ocijeni(1, 20, 4);
            _servis.Ocijeni(2, 20, 4);
            Provjeri(2, 1, 20, 10);
        }

        // TC-11 | Branch: 17 netacno pa 20 tacno, nova bolja knjiga izbacuje staru
        [TestMethod]
        public void TopKnjige_ListaPunaNovaBolja_StaraSeIzbacuje()
        {
            _servis.Ocijeni(1, 10, 3);
            _servis.Ocijeni(1, 20, 5);
            Provjeri(1, 1, 20);
        }

        // TC-12 | Condition: 17 tacno zbog jednakosti (CompareTo vraca 0), redoslijed ostaje isti
        [TestMethod]
        public void TopKnjige_IstiProsjekIBroj_OstajeRedoslijedUnosa()
        {
            _servis.Ocijeni(1, 10, 4);
            _servis.Ocijeni(1, 20, 4);
            Provjeri(2, 1, 10, 20);
        }

        // TC-13 | Loop: petlja 9 ima 3 prolaza, petlja 16 do 2 prolaza
        [TestMethod]
        public void TopKnjige_TriKnjige_SortiranePoProsjeku()
        {
            _servis.Ocijeni(1, 10, 5);
            _servis.Ocijeni(1, 20, 4);
            _servis.Ocijeni(1, 30, 3);
            Provjeri(3, 1, 10, 20, 30);
        }

        // TC-14 | Branch: 14 netacno za prvu, tacno za drugu knjigu
        // Data flow: suma i broj se za svaku knjigu ponovo postave na 0 (cvor 10)
        [TestMethod]
        public void TopKnjige_SamoJednaImaDovoljnoOcjena_VracaSamoNju()
        {
            _servis.Ocijeni(1, 10, 5);
            _servis.Ocijeni(1, 20, 4);
            _servis.Ocijeni(2, 20, 4);
            Provjeri(3, 2, 20);
        }

        // TC-15 | Loop: vise prolaza svih petlji; Data flow: rang se mijenja u 19 i 21, koristi u 16 i 17
        [TestMethod]
        public void TopKnjige_CetiriKnjige_VracaDvijeNajbolje()
        {
            _servis.Ocijeni(1, 10, 5);
            _servis.Ocijeni(1, 20, 2);
            _servis.Ocijeni(1, 30, 4);
            _servis.Ocijeni(1, 40, 3);
            Provjeri(2, 1, 10, 30);
        }

        // TC-16 | Branch: granica u cvoru 20 za 3 knjige, n je za 1 manji, jednak i za 1 veci
        [DataTestMethod]
        [DataRow(2, 2)]
        [DataRow(3, 3)]
        [DataRow(4, 3)]
        public void TopKnjige_NOkoBrojaKnjiga_VracaNajviseN(int n, int ocekivanBroj)
        {
            _servis.Ocijeni(1, 10, 5);
            _servis.Ocijeni(1, 20, 4);
            _servis.Ocijeni(1, 30, 3);
            Assert.AreEqual(ocekivanBroj, _servis.TopKnjige(n, 1).Count);
        }
    }
}
