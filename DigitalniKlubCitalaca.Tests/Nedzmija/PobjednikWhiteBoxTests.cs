using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DigitalniKlubCitalaca.Services;

namespace DigitalniKlubCitalaca.Tests
{
    [TestClass]
    public class PobjednikWhiteBoxTests
    {
        private readonly DateTime _rok =
            new DateTime(2026, 11, 30);

        private readonly DateTime _prijeRoka =
            new DateTime(2026, 11, 20);

        private GlasanjeService _servis;

        [TestInitialize]
        public void Setup()
        {
            _servis = new GlasanjeService(
                new[] { 1, 2, 3, 4, 5, 6 }, _rok);
        }

        // Pomocna metoda za unos glasova
        private void UnesiGlasove(params int[] knjige)
        {
            for (int i = 0; i < knjige.Length; i++)
            {
                _servis.Glasaj(i + 1, knjige[i], _prijeRoka);
            }
        }

        // TC-01: Statement i Branch coverage - nema glasova.
        [TestMethod]
        public void Pobjednik_BezGlasova()
        {
            Assert.IsNull(_servis.Pobjednik());
        }

        // TC-02: Loop i Condition coverage - jedna iteracija petlji.
        [TestMethod]
        public void Pobjednik_JedanGlas()
        {
            UnesiGlasove(1);

            Assert.AreEqual(1, _servis.Pobjednik());
        }

        // TC-03: Branch i Loop coverage - ponavljanje identifikatora knjige.
        [TestMethod]
        public void Pobjednik_ViseGlasovaZaIstuKnjigu()
        {
            UnesiGlasove(1, 1);

            Assert.AreEqual(1, _servis.Pobjednik());
        }

        // TC-04: Branch i Condition coverage - nerijesen rezultat.
        [TestMethod]
        public void Pobjednik_DvijeKnjigeNerijeseno()
        {
            UnesiGlasove(1, 2);

            Assert.IsNull(_servis.Pobjednik());
        }

        // TC-05: Branch i Data flow coverage - zadrzavanje maksimuma.
        [TestMethod]
        public void Pobjednik_PrvaKnjigaPobjedjuje()
        {
            UnesiGlasove(1, 1, 2);

            Assert.AreEqual(1, _servis.Pobjednik());
        }

        // TC-06: Data flow coverage - promjena trenutnog pobjednika.
        [TestMethod]
        public void Pobjednik_DrugaKnjigaPobjedjuje()
        {
            UnesiGlasove(1, 2, 2);

            Assert.AreEqual(2, _servis.Pobjednik());
        }

        // TC-07: Loop coverage - obrada tri razlicite knjige.
        [TestMethod]
        public void Pobjednik_TriKnjigeNerijeseno()
        {
            UnesiGlasove(1, 2, 3);

            Assert.IsNull(_servis.Pobjednik());
        }

        // TC-08: Data flow coverage - ponistavanje nerijesenog rezultata.
        [TestMethod]
        public void Pobjednik_PonistavanjeNerijesenogRezultata()
        {
            UnesiGlasove(1, 2, 3, 3);

            Assert.AreEqual(3, _servis.Pobjednik());
        }

        // TC-09: Data flow coverage - naknadno izjednacenje.
        [TestMethod]
        public void Pobjednik_NaknadnoIzjednacenje()
        {
            UnesiGlasove(1, 1, 2, 3, 3);

            Assert.IsNull(_servis.Pobjednik());
        }

        // TC-10: Data flow coverage - ocuvanje postojeceg pobjednika.
        [TestMethod]
        public void Pobjednik_ZadrzavanjePobjednika()
        {
            UnesiGlasove(1, 1, 1, 2, 3, 3);

            Assert.AreEqual(1, _servis.Pobjednik());
        }
    }
}