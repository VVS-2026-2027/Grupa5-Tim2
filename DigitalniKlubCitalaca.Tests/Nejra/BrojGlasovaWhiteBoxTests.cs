using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DigitalniKlubCitalaca.Services;

namespace DigitalniKlubCitalaca.Tests
{
    [TestClass]
    public class BrojGlasovaWhiteBoxTests
    {
        private static readonly DateTime _rok =
            new DateTime(2026, 12, 31);

        private static readonly DateTime _prijeRoka =
            new DateTime(2026, 12, 25);

        private GlasanjeService KreirajServis(
            params (int ClanId, int KnjigaId)[] glasovi)
        {
            var servis = new GlasanjeService(
                new[] { 1, 2, 3, 4, 5, 6 }, _rok);

            foreach (var glas in glasovi)
            {
                servis.Glasaj(
                    glas.ClanId, glas.KnjigaId, _prijeRoka);
            }

            return servis;
        }

        private void ProvjeriRezultat(
            GlasanjeService servis,
            IReadOnlyCollection<int>? odabraniClanovi,
            int ocekivaniBroj,
            double ocekivaniProcenat)
        {
            int rezultat = servis.BrojGlasova(
                10, odabraniClanovi, out double procenat);

            Assert.AreEqual(ocekivaniBroj, rezultat);
            Assert.AreEqual(ocekivaniProcenat, procenat, 0.000001);
        }

        // TC-01: Statement, Branch i MCDC coverage - nema glasova.
        [TestMethod]
        public void BrojGlasova_BezGlasova_VracaNulu()
        {
            var servis = KreirajServis();

            ProvjeriRezultat(servis, new[] { 1 }, 0, 0);
        }

        // TC-02: Condition i MCDC coverage - prazna lista clanova.
        [TestMethod]
        public void BrojGlasova_PraznaListaClanova_VracaNulu()
        {
            var servis = KreirajServis((1, 10));

            ProvjeriRezultat(servis, Array.Empty<int>(), 0, 0);
        }

        // TC-03: Statement, MCDC i Loop coverage - jedan glas bez filtera.
        [TestMethod]
        public void BrojGlasova_JedanGlas_VracaStoPosto()
        {
            var servis = KreirajServis((1, 10));

            ProvjeriRezultat(servis, null, 1, 100);
        }

        // TC-04: Branch i Data flow coverage - glas za drugu knjigu.
        [TestMethod]
        public void BrojGlasova_DrugaKnjiga_VracaNulu()
        {
            var servis = KreirajServis((1, 20));

            ProvjeriRezultat(servis, null, 0, 0);
        }

        // TC-05: Loop i Data flow coverage - vise glasova bez filtera.
        [TestMethod]
        public void BrojGlasova_ViseGlasova_RacunaProcenat()
        {
            var servis = KreirajServis(
                (1, 10), (2, 20), (3, 10), (4, 30));

            ProvjeriRezultat(servis, null, 2, 50);
        }

        // TC-06: MCDC, Branch i Loop coverage - clan pronadjen odmah.
        [TestMethod]
        public void BrojGlasova_OdabraniClan_VracaGlas()
        {
            var servis = KreirajServis((1, 10));

            ProvjeriRezultat(servis, new[] { 1 }, 1, 100);
        }

        // TC-07: Branch i Path coverage - clan nije pronadjen.
        [TestMethod]
        public void BrojGlasova_ClanNijeOdabran_VracaNulu()
        {
            var servis = KreirajServis((1, 10));

            ProvjeriRezultat(servis, new[] { 2 }, 0, 0);
        }

        // TC-08: Loop i Path coverage - pronalazak u drugoj iteraciji.
        [TestMethod]
        public void BrojGlasova_ClanPronadjenUDrugojIteraciji()
        {
            var servis = KreirajServis((2, 10));

            ProvjeriRezultat(servis, new[] { 1, 2 }, 1, 100);
        }

        // TC-09: Data flow, Loop i Path coverage - kombinovani glasovi.
        [TestMethod]
        public void BrojGlasova_FilterClanova_RacunaTacanProcenat()
        {
            var servis = KreirajServis(
                (1, 10), (2, 20), (3, 10), (4, 30), (5, 10));

            ProvjeriRezultat(servis, new[] { 1, 2, 4 },
                1, 33.333333333333336);
        }

        // TC-10: Loop i Path coverage - vise glasova, nijedan relevantan.
        [TestMethod]
        public void BrojGlasova_NemaRelevantnihGlasova()
        {
            var servis = KreirajServis((1, 10), (2, 20));

            ProvjeriRezultat(servis, new[] { 3, 4 }, 0, 0);
        }

        // TC-11: Branch i Condition coverage - relevantan glas za drugu knjigu.
        [TestMethod]
        public void BrojGlasova_RelevantanGlasZaDruguKnjigu()
        {
            var servis = KreirajServis((1, 10), (2, 20));

            ProvjeriRezultat(servis, new[] { 2 }, 0, 0);
        }

        // TC-12: Loop i Data flow coverage - duplikati u filteru.
        [TestMethod]
        public void BrojGlasova_DuplikatiClanova_NeBrojiDvostruko()
        {
            var servis = KreirajServis((1, 10), (2, 20));

            ProvjeriRezultat(servis, new[] { 1, 1, 2 }, 1, 50);
        }

        // TC-13: Data flow coverage - odabrani clan koji nije glasao.
        [TestMethod]
        public void BrojGlasova_ClanBezGlasa_NeUticeNaProcenat()
        {
            var servis = KreirajServis((1, 10));

            ProvjeriRezultat(servis, new[] { 1, 3 }, 1, 100);
        }

        // TC-14: Loop i Data flow coverage - svi glasovi za istu knjigu.
        [TestMethod]
        public void BrojGlasova_SviGlasoviZaIstuKnjigu()
        {
            var servis = KreirajServis(
                (1, 10), (2, 10), (3, 10));

            ProvjeriRezultat(servis, new[] { 1, 2, 3 }, 3, 100);
        }

        // TC-15: Branch i Loop coverage - nepostojeci clan u filteru.
        [TestMethod]
        public void BrojGlasova_NepostojeciClan_VracaNulu()
        {
            var servis = KreirajServis((1, 10));

            ProvjeriRezultat(servis, new[] { 99 }, 0, 0);
        }

        // TC-16: Regresijsko i Statement testiranje - stari nacin poziva.
        [TestMethod]
        public void BrojGlasova_StariPoziv_ZadrzavaFunkcionalnost()
        {
            var servis = KreirajServis(
                (1, 10), (2, 20), (3, 10));

            Assert.AreEqual(2, servis.BrojGlasova(10));
        }
    }
}