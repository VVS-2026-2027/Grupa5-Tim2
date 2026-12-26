using DigitalniKlubCitalaca.Controllers;
using DigitalniKlubCitalaca.Data;
using DigitalniKlubCitalaca.Models;
using DigitalniKlubCitalaca.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace DigitalniKlubCitalaca.Tests.Amina
{
    [TestClass]
    public class DostupneGrupeWhiteBoxTests
    {
        private const string KorisnikId = "amina-wb";
        private ApplicationDbContext _kontekst = null!;
        private Korisnik _korisnik = null!;

        [TestInitialize]
        public void Inicijalizacija()
        {
            var opcije = TestHelper.NoveOpcije();
            _kontekst = TestHelper.NoviKontekst(opcije);

            _korisnik = TestHelper.NoviKorisnik(KorisnikId);
            _kontekst.Korisnici.Add(_korisnik);
            _kontekst.SaveChanges();
        }

        [TestCleanup]
        public void Ciscenje()
        {
            _kontekst.Dispose();
        }

        private CitalackaGrupaController NapraviKontroler(
            Korisnik? korisnik)
        {
            var userManager = TestHelper.UserManagerMock(korisnik);

            return TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    _kontekst, userManager.Object),
                korisnik?.Id);
        }

        private void DodajGrupu(
            int id,
            int dan,
            string regija = "Sarajevo",
            string zanr = "Krimi")
        {
            _kontekst.CitalackeGrupe.Add(
                new CitalackaGrupa
                {
                    GrupaId = id,
                    Naziv = $"Grupa {id}",
                    Regija = regija,
                    Zanr = zanr,
                    TipGrupe = TipGrupe.javna,
                    DatumKreiranja = new DateTime(2026, 1, dan)
                });

            _kontekst.SaveChanges();
        }

        private async Task<int[]> DajIdGrupe(
            string? regija = null,
            string? zanr = null)
        {
            var kontroler = NapraviKontroler(_korisnik);

            var rezultat = await kontroler
                .DostupneGrupe(regija, zanr) as ViewResult;

            Assert.IsNotNull(rezultat);

            return ((System.Collections.Generic.List<CitalackaGrupa>)
                rezultat.Model!).Select(g => g.GrupaId).ToArray();
        }

        // WB01 - Statement i Branch Coverage:
        // Korisnik nije prijavljen; izvrsava se rani izlaz.
        [TestMethod]
        public async Task WB01_NeprijavljenKorisnik()
        {
            var kontroler = NapraviKontroler(null);

            var rezultat = await kontroler
                .DostupneGrupe(null, null);

            var redirect = rezultat as RedirectToPageResult;

            Assert.IsNotNull(redirect);
            Assert.AreEqual("/Account/Login", redirect.PageName);
            Assert.AreEqual("Identity", redirect.RouteValues!["area"]);
        }

        // WB02 - Loop i Path Coverage:
        // Prazna lista; tijelo for petlje se ne izvrsava.
        [TestMethod]
        public async Task WB02_PraznaLista()
        {
            var rezultat = await DajIdGrupe();

            Assert.AreEqual(0, rezultat.Length);
        }

        // WB03 - Loop Coverage:
        // Jedan element; sortiranje nije potrebno.
        [TestMethod]
        public async Task WB03_JednaGrupa()
        {
            DodajGrupu(1, 5);

            CollectionAssert.AreEqual(
                new[] { 1 }, await DajIdGrupe());
        }

        // WB04 - Branch Coverage:
        // Filter regije je aktivan, filter zanra nije.
        [TestMethod]
        public async Task WB04_SamoRegija()
        {
            DodajGrupu(1, 1, "Sarajevo");
            DodajGrupu(2, 2, "Mostar");
            DodajGrupu(3, 3, "Sarajevo");

            CollectionAssert.AreEqual(
                new[] { 3, 1 },
                await DajIdGrupe("Sarajevo", null));
        }

        // WB05 - Branch Coverage:
        // Filter zanra je aktivan, filter regije nije.
        [TestMethod]
        public async Task WB05_SamoZanr()
        {
            DodajGrupu(1, 1, "Sarajevo", "Krimi");
            DodajGrupu(2, 2, "Sarajevo", "Roman");
            DodajGrupu(3, 3, "Mostar", "Krimi");

            CollectionAssert.AreEqual(
                new[] { 3, 1 },
                await DajIdGrupe(null, "Krimi"));
        }

        // WB06 - Branch i Path Coverage:
        // Oba uslova za filtriranje su istinita.
        [TestMethod]
        public async Task WB06_ObaFiltera()
        {
            DodajGrupu(1, 1, "Sarajevo", "Krimi");
            DodajGrupu(2, 2, "Mostar", "Krimi");
            DodajGrupu(3, 3, "Sarajevo", "Roman");

            CollectionAssert.AreEqual(
                new[] { 1 },
                await DajIdGrupe("Sarajevo", "Krimi"));
        }

        // WB07 - Condition Coverage:
        // Filteri sastavljeni od razmaka nisu aktivni.
        [TestMethod]
        public async Task WB07_PrazniFilteri()
        {
            DodajGrupu(1, 1);
            DodajGrupu(2, 2);

            CollectionAssert.AreEqual(
                new[] { 2, 1 },
                await DajIdGrupe("   ", "   "));
        }

        // WB08 - Loop i Condition Coverage:
        // Vec sortirani elementi; poredjenje datuma je netacno.
        [TestMethod]
        public async Task WB08_VecSortiraneGrupe()
        {
            DodajGrupu(1, 3);
            DodajGrupu(2, 2);
            DodajGrupu(3, 1);

            CollectionAssert.AreEqual(
                new[] { 1, 2, 3 },
                await DajIdGrupe());
        }

        // WB09 - Loop i Data Flow Coverage:
        // Obrnut redoslijed; visestruko pomjeranje elemenata
        // i azuriranje promjenljive j.
        [TestMethod]
        public async Task WB09_ObrnutoSortiraneGrupe()
        {
            DodajGrupu(1, 1);
            DodajGrupu(2, 2);
            DodajGrupu(3, 3);
            DodajGrupu(4, 4);

            CollectionAssert.AreEqual(
                new[] { 4, 3, 2, 1 },
                await DajIdGrupe());
        }

        // WB10 - Condition i Loop Coverage:
        // Pomjeranje elementa prestaje kada se pronadje
        // odgovarajuca pozicija unutar liste.
        [TestMethod]
        public async Task WB10_DjelimicnoSortiraneGrupe()
        {
            DodajGrupu(1, 5);
            DodajGrupu(2, 1);
            DodajGrupu(3, 3);

            CollectionAssert.AreEqual(
                new[] { 1, 3, 2 },
                await DajIdGrupe());
        }

        // WB11 - Condition Coverage:
        // Jednaki datumi; strogo poredjenje je netacno.
        [TestMethod]
        public async Task WB11_JednakiDatumi()
        {
            DodajGrupu(1, 5);
            DodajGrupu(2, 5);

            var rezultat = await DajIdGrupe();

            CollectionAssert.AreEquivalent(
                new[] { 1, 2 }, rezultat);
        }

        // WB12 - Condition Coverage:
        // Postojece clanstvo iskljucuje grupu iz rezultata.
        [TestMethod]
        public async Task WB12_PostojeceClanstvo()
        {
            DodajGrupu(1, 1);
            DodajGrupu(2, 2);

            _kontekst.ClanstvaGrupe.Add(
                new ClanstvoGrupe
                {
                    ClanstvoId = 1,
                    KorisnikId = KorisnikId,
                    GrupaId = 1,
                    StatusClanstva = StatusClanstva.clan
                });

            await _kontekst.SaveChangesAsync();

            CollectionAssert.AreEqual(
                new[] { 2 }, await DajIdGrupe());
        }

        // WB13 - Condition Coverage:
        // Zahtjev na cekanju iskljucuje odgovarajucu grupu.
        [TestMethod]
        public async Task WB13_ZahtjevNaCekanju()
        {
            DodajGrupu(1, 1);
            DodajGrupu(2, 2);

            _kontekst.ZahtjeviZaPristup.Add(
                new ZahtjevZaPristup
                {
                    ZahtjevId = 1,
                    KorisnikId = KorisnikId,
                    GrupaId = 2,
                    StatusZahtjeva = StatusZahtjeva.na_cekanju
                });

            await _kontekst.SaveChangesAsync();

            CollectionAssert.AreEqual(
                new[] { 1 }, await DajIdGrupe());
        }

        // WB14 - Statement i Data Flow Coverage:
        // Provjera dodijeljenih i naknadno koristenih
        // vrijednosti filtera i dostupnih opcija.
        [TestMethod]
        public async Task WB14_ViewBagVrijednosti()
        {
            DodajGrupu(1, 1, "Sarajevo", "Krimi");
            DodajGrupu(2, 2, "Mostar", "Roman");
            DodajGrupu(3, 3, "Sarajevo", "Krimi");

            var kontroler = NapraviKontroler(_korisnik);

            await kontroler.DostupneGrupe("Sarajevo", "Krimi");

            Assert.AreEqual(
                "Sarajevo", (string)kontroler.ViewBag.OdabranaRegija);

            Assert.AreEqual(
                "Krimi", (string)kontroler.ViewBag.OdabraniZanr);

            CollectionAssert.AreEqual(
                new[] { "Mostar", "Sarajevo" },
                ((System.Collections.Generic.List<string>)
                    kontroler.ViewBag.Regije).ToArray());

            CollectionAssert.AreEqual(
                new[] { "Krimi", "Roman" },
                ((System.Collections.Generic.List<string>)
                    kontroler.ViewBag.Zanrovi).ToArray());
        }
    }
}