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

        // TC-01
        [TestMethod]
        public void Pobjednik_BezGlasova()
        {
            Assert.IsNull(_servis.Pobjednik());
        }

        // TC-02
        [TestMethod]
        public void Pobjednik_JedanGlas()
        {
            UnesiGlasove(1);

            Assert.AreEqual(1, _servis.Pobjednik());
        }

        // TC-03
        [TestMethod]
        public void Pobjednik_ViseGlasovaZaIstuKnjigu()
        {
            UnesiGlasove(1, 1);

            Assert.AreEqual(1, _servis.Pobjednik());
        }

        // TC-04
        [TestMethod]
        public void Pobjednik_DvijeKnjigeNerijeseno()
        {
            UnesiGlasove(1, 2);

            Assert.IsNull(_servis.Pobjednik());
        }

        // TC-05
        [TestMethod]
        public void Pobjednik_PrvaKnjigaPobjedjuje()
        {
            UnesiGlasove(1, 1, 2);

            Assert.AreEqual(1, _servis.Pobjednik());
        }

        // TC-06
        [TestMethod]
        public void Pobjednik_DrugaKnjigaPobjedjuje()
        {
            UnesiGlasove(1, 2, 2);

            Assert.AreEqual(2, _servis.Pobjednik());
        }

        // TC-07
        [TestMethod]
        public void Pobjednik_TriKnjigeNerijeseno()
        {
            UnesiGlasove(1, 2, 3);

            Assert.IsNull(_servis.Pobjednik());
        }

        // TC-08
        [TestMethod]
        public void Pobjednik_PonistavanjeNerijesenogRezultata()
        {
            UnesiGlasove(1, 2, 3, 3);

            Assert.AreEqual(3, _servis.Pobjednik());
        }

        // TC-09
        [TestMethod]
        public void Pobjednik_NaknadnoIzjednacenje()
        {
            UnesiGlasove(1, 1, 2, 3, 3);

            Assert.IsNull(_servis.Pobjednik());
        }

        // TC-10
        [TestMethod]
        public void Pobjednik_ZadrzavanjePobjednika()
        {
            UnesiGlasove(1, 1, 1, 2, 3, 3);

            Assert.AreEqual(1, _servis.Pobjednik());
        }
    }
}