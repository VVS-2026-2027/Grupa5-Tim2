using System;
using System.Collections.Generic;
using DigitalniKlubCitalaca.Services;

namespace DigitalniKlubCitalaca.Tests.Berina
{
    // Autorica: Berina Sabeta
    // Regresijski testovi: svaka verzija mora vratiti isti rezultat kao pocetna metoda TopKnjige(int, int).
    [TestClass]
    public class TopKnjigeVerzijeTests
    {
        private static List<int> Pozovi(OcjenaService s, string verzija, int n, int min) => verzija switch
        {
            "Tuning1" => s.TopKnjige1(n, min),
            "Tuning2" => s.TopKnjige2(n, min),
            "Tuning3" => s.TopKnjige3(n, min),
            "Refaktoring1" => s.TopKnjigeRefaktoring1(n, min),
            "Refaktoring2" => s.TopKnjigeRefaktoring2(n, min),
            "Refaktoring3" => s.TopKnjigeRefaktoring3(n, min),
            _ => throw new ArgumentException("Nepoznata verzija", nameof(verzija))
        };

        // 40 korisnika, 15 knjiga, razlicit broj ocjena po korisniku
        private static OcjenaService NapuniServis()
        {
            var s = new OcjenaService();
            for (int k = 1; k <= 40; k++)
                for (int i = 0; i < 1 + k % 6; i++)
                    s.Ocijeni(k, (k * 3 + i * i) % 15 + 1, 1 + (k * 2 + i) % 5);
            return s;
        }

        [DataTestMethod]
        [DataRow("Tuning1")]
        [DataRow("Tuning2")]
        [DataRow("Tuning3")]
        [DataRow("Refaktoring1")]
        [DataRow("Refaktoring2")]
        [DataRow("Refaktoring3")]
        public void Verzija_VracaIstoKaoPocetna(string verzija)
        {
            var s = NapuniServis();
            for (int n = 1; n <= 16; n++)
                foreach (int min in new[] { 1, 5, 9, 100 })
                    CollectionAssert.AreEqual(s.TopKnjige(n, min), Pozovi(s, verzija, n, min), $"{verzija}: n={n}, min={min}");
        }

        [DataTestMethod]
        [DataRow("Tuning1")]
        [DataRow("Tuning2")]
        [DataRow("Tuning3")]
        [DataRow("Refaktoring1")]
        [DataRow("Refaktoring2")]
        [DataRow("Refaktoring3")]
        public void Verzija_PogresniParametri_BacaIzuzetak(string verzija)
        {
            var s = new OcjenaService();
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Pozovi(s, verzija, 0, 1));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Pozovi(s, verzija, 1, 0));
            Assert.AreEqual(0, Pozovi(s, verzija, 1, 1).Count);
        }
    }
}
