using Microsoft.EntityFrameworkCore;
using DigitalniKlubCitalaca.Controllers;
using DigitalniKlubCitalaca.Data;
using DigitalniKlubCitalaca.Models;
using DigitalniKlubCitalaca.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DigitalniKlubCitalaca.Tests.Amina
{
    [TestClass]
    public class DostupneGrupeVerzijeTests
    {
        // Regresijsko testiranje:
        // Provjera jednakosti rezultata, redoslijeda,
        // filtriranja i ViewBag vrijednosti.
        [DataTestMethod]
        [DataRow(null, null)]
        [DataRow("Sarajevo", null)]
        [DataRow(null, "Krimi")]
        [DataRow("Sarajevo", "Krimi")]
        [DataRow("   ", "   ")]
        [DataRow("Nepostojeca", null)]
        public async Task Tuning1_JednakostRezultata(
            string? regija, string? zanr)
        {
            using var kontekst = TestHelper.NoviKontekst(
                TestHelper.NoveOpcije());

            var korisnik = TestHelper.NoviKorisnik("regresija");

            kontekst.Korisnici.Add(korisnik);

            for (int i = 1; i <= 20; i++)
            {
                kontekst.CitalackeGrupe.Add(
                    new CitalackaGrupa
                    {
                        GrupaId = i,
                        Naziv = $"Grupa {i}",
                        Regija = i % 2 == 0
                            ? "Sarajevo" : "Mostar",
                        Zanr = i % 3 == 0
                            ? "Krimi" : "Roman",
                        TipGrupe = TipGrupe.javna,
                        DatumKreiranja =
                            new DateTime(2026, 1, i % 7 + 1)
                    });
            }

            kontekst.ClanstvaGrupe.Add(new ClanstvoGrupe
            {
                ClanstvoId = 1,
                KorisnikId = korisnik.Id,
                GrupaId = 2,
                StatusClanstva = StatusClanstva.clan
            });

            kontekst.ZahtjeviZaPristup.Add(
                new ZahtjevZaPristup
                {
                    ZahtjevId = 1,
                    KorisnikId = korisnik.Id,
                    GrupaId = 3,
                    StatusZahtjeva =
                        StatusZahtjeva.na_cekanju
                });

            await kontekst.SaveChangesAsync();

            var mock = TestHelper.UserManagerMock(korisnik);

            var pocetni = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object), korisnik.Id);

            var optimizovani = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object), korisnik.Id);

            var rezultat0 = await pocetni
                .DostupneGrupe(regija, zanr) as ViewResult;

            var rezultat1 = await optimizovani
                .DostupneGrupe1(regija, zanr) as ViewResult;

            Assert.IsNotNull(rezultat0);
            Assert.IsNotNull(rezultat1);

            var grupe0 =
                ((List<CitalackaGrupa>)rezultat0.Model!)
                .Select(g => g.GrupaId).ToArray();

            var grupe1 =
                ((List<CitalackaGrupa>)rezultat1.Model!)
                .Select(g => g.GrupaId).ToArray();

            CollectionAssert.AreEqual(grupe0, grupe1);

            CollectionAssert.AreEqual(
                (List<string>)pocetni.ViewBag.Regije,
                (List<string>)optimizovani.ViewBag.Regije);

            CollectionAssert.AreEqual(
                (List<string>)pocetni.ViewBag.Zanrovi,
                (List<string>)optimizovani.ViewBag.Zanrovi);

            Assert.AreEqual(
                (string?)pocetni.ViewBag.OdabranaRegija,
                (string?)optimizovani.ViewBag.OdabranaRegija);

            Assert.AreEqual(
                (string?)pocetni.ViewBag.OdabraniZanr,
                (string?)optimizovani.ViewBag.OdabraniZanr);
        }

        // Regresijsko testiranje:
        // Neprijavljeni korisnik mora biti preusmjeren
        // na istu stranicu u obje verzije.
        [TestMethod]
        public async Task Tuning1_NeprijavljenKorisnik()
        {
            using var kontekst = TestHelper.NoviKontekst(
                TestHelper.NoveOpcije());

            var mock = TestHelper.UserManagerMock(null);

            var kontroler = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object));

            var rezultat0 = await kontroler
                .DostupneGrupe(null, null)
                as RedirectToPageResult;

            var rezultat1 = await kontroler
                .DostupneGrupe1(null, null)
                as RedirectToPageResult;

            Assert.IsNotNull(rezultat0);
            Assert.IsNotNull(rezultat1);

            Assert.AreEqual(
                rezultat0.PageName, rezultat1.PageName);

            Assert.AreEqual(
                rezultat0.RouteValues!["area"],
                rezultat1.RouteValues!["area"]);
        }

        // Regresijsko testiranje:
        // Provjera jednakosti rezultata, redoslijeda,
        // filtriranja i ViewBag vrijednosti.
        [DataTestMethod]
        [DataRow(null, null)]
        [DataRow("Sarajevo", null)]
        [DataRow(null, "Krimi")]
        [DataRow("Sarajevo", "Krimi")]
        [DataRow("   ", "   ")]
        [DataRow("Nepostojeca", null)]
        public async Task Tuning2_JednakostRezultata(
            string? regija, string? zanr)
        {
            using var kontekst = TestHelper.NoviKontekst(
                TestHelper.NoveOpcije());

            var korisnik = TestHelper.NoviKorisnik("regresija");

            kontekst.Korisnici.Add(korisnik);

            for (int i = 1; i <= 20; i++)
            {
                kontekst.CitalackeGrupe.Add(
                    new CitalackaGrupa
                    {
                        GrupaId = i,
                        Naziv = $"Grupa {i}",
                        Regija = i % 2 == 0
                            ? "Sarajevo" : "Mostar",
                        Zanr = i % 3 == 0
                            ? "Krimi" : "Roman",
                        TipGrupe = TipGrupe.javna,
                        DatumKreiranja =
                            new DateTime(2026, 1, i % 7 + 1)
                    });
            }

            kontekst.ClanstvaGrupe.Add(new ClanstvoGrupe
            {
                ClanstvoId = 1,
                KorisnikId = korisnik.Id,
                GrupaId = 2,
                StatusClanstva = StatusClanstva.clan
            });

            kontekst.ZahtjeviZaPristup.Add(
                new ZahtjevZaPristup
                {
                    ZahtjevId = 1,
                    KorisnikId = korisnik.Id,
                    GrupaId = 3,
                    StatusZahtjeva =
                        StatusZahtjeva.na_cekanju
                });

            await kontekst.SaveChangesAsync();

            var mock = TestHelper.UserManagerMock(korisnik);

            var pocetni = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object), korisnik.Id);

            var optimizovani = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object), korisnik.Id);

            var rezultat0 = await pocetni
                .DostupneGrupe(regija, zanr) as ViewResult;

            var rezultat1 = await optimizovani
                .DostupneGrupe2(regija, zanr) as ViewResult;

            Assert.IsNotNull(rezultat0);
            Assert.IsNotNull(rezultat1);

            var grupe0 =
                ((List<CitalackaGrupa>)rezultat0.Model!)
                .Select(g => g.GrupaId).ToArray();

            var grupe1 =
                ((List<CitalackaGrupa>)rezultat1.Model!)
                .Select(g => g.GrupaId).ToArray();

            CollectionAssert.AreEqual(grupe0, grupe1);

            CollectionAssert.AreEqual(
                (List<string>)pocetni.ViewBag.Regije,
                (List<string>)optimizovani.ViewBag.Regije);

            CollectionAssert.AreEqual(
                (List<string>)pocetni.ViewBag.Zanrovi,
                (List<string>)optimizovani.ViewBag.Zanrovi);

            Assert.AreEqual(
                (string?)pocetni.ViewBag.OdabranaRegija,
                (string?)optimizovani.ViewBag.OdabranaRegija);

            Assert.AreEqual(
                (string?)pocetni.ViewBag.OdabraniZanr,
                (string?)optimizovani.ViewBag.OdabraniZanr);
        }

        // Regresijsko testiranje:
        // Neprijavljeni korisnik mora biti preusmjeren
        // na istu stranicu u obje verzije.
        [TestMethod]
        public async Task Tuning2_NeprijavljenKorisnik()
        {
            using var kontekst = TestHelper.NoviKontekst(
                TestHelper.NoveOpcije());

            var mock = TestHelper.UserManagerMock(null);

            var kontroler = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object));

            var rezultat0 = await kontroler
                .DostupneGrupe(null, null)
                as RedirectToPageResult;

            var rezultat1 = await kontroler
                .DostupneGrupe2(null, null)
                as RedirectToPageResult;

            Assert.IsNotNull(rezultat0);
            Assert.IsNotNull(rezultat1);

            Assert.AreEqual(
                rezultat0.PageName, rezultat1.PageName);

            Assert.AreEqual(
                rezultat0.RouteValues!["area"],
                rezultat1.RouteValues!["area"]);
        }

        // Provjera kompatibilnosti HashSet optimizacije
        // sa SQL Server providerom, bez konekcije na bazu.
        [TestMethod]
        public void Tuning2_SqlPrevodjenje()
        {
            var opcije =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(
                    "Server=localhost;Database=Test;Trusted_Connection=True;")
                .Options;

            using var kontekst = new ApplicationDbContext(opcije);

            var iskljuceneGrupe = new HashSet<int> { 2, 3 };

            var sql = kontekst.CitalackeGrupe
                .Where(g => !iskljuceneGrupe.Contains(g.GrupaId))
                .ToQueryString();

            Assert.IsFalse(string.IsNullOrWhiteSpace(sql));
            Console.WriteLine(sql);
        }


        // Regresijsko testiranje:
        // Provjera jednakosti rezultata, redoslijeda,
        // filtriranja i ViewBag vrijednosti.
        [DataTestMethod]
        [DataRow(null, null)]
        [DataRow("Sarajevo", null)]
        [DataRow(null, "Krimi")]
        [DataRow("Sarajevo", "Krimi")]
        [DataRow("   ", "   ")]
        [DataRow("Nepostojeca", null)]
        public async Task Tuning3_JednakostRezultata(
            string? regija, string? zanr)
        {
            using var kontekst = TestHelper.NoviKontekst(
                TestHelper.NoveOpcije());

            var korisnik = TestHelper.NoviKorisnik("regresija");

            kontekst.Korisnici.Add(korisnik);

            for (int i = 1; i <= 20; i++)
            {
                kontekst.CitalackeGrupe.Add(
                    new CitalackaGrupa
                    {
                        GrupaId = i,
                        Naziv = $"Grupa {i}",
                        Regija = i % 2 == 0
                            ? "Sarajevo" : "Mostar",
                        Zanr = i % 3 == 0
                            ? "Krimi" : "Roman",
                        TipGrupe = TipGrupe.javna,
                        DatumKreiranja =
                            new DateTime(2026, 1, i % 7 + 1)
                    });
            }

            kontekst.ClanstvaGrupe.Add(new ClanstvoGrupe
            {
                ClanstvoId = 1,
                KorisnikId = korisnik.Id,
                GrupaId = 2,
                StatusClanstva = StatusClanstva.clan
            });

            kontekst.ZahtjeviZaPristup.Add(
                new ZahtjevZaPristup
                {
                    ZahtjevId = 1,
                    KorisnikId = korisnik.Id,
                    GrupaId = 3,
                    StatusZahtjeva =
                        StatusZahtjeva.na_cekanju
                });

            await kontekst.SaveChangesAsync();

            var mock = TestHelper.UserManagerMock(korisnik);

            var pocetni = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object), korisnik.Id);

            var optimizovani = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object), korisnik.Id);

            var rezultat0 = await pocetni
                .DostupneGrupe(regija, zanr) as ViewResult;

            var rezultat1 = await optimizovani
                .DostupneGrupe3(regija, zanr) as ViewResult;

            Assert.IsNotNull(rezultat0);
            Assert.IsNotNull(rezultat1);

            var grupe0 =
                ((List<CitalackaGrupa>)rezultat0.Model!)
                .Select(g => g.GrupaId).ToArray();

            var grupe1 =
                ((List<CitalackaGrupa>)rezultat1.Model!)
                .Select(g => g.GrupaId).ToArray();

            CollectionAssert.AreEqual(grupe0, grupe1);

            CollectionAssert.AreEqual(
                (List<string>)pocetni.ViewBag.Regije,
                (List<string>)optimizovani.ViewBag.Regije);

            CollectionAssert.AreEqual(
                (List<string>)pocetni.ViewBag.Zanrovi,
                (List<string>)optimizovani.ViewBag.Zanrovi);

            Assert.AreEqual(
                (string?)pocetni.ViewBag.OdabranaRegija,
                (string?)optimizovani.ViewBag.OdabranaRegija);

            Assert.AreEqual(
                (string?)pocetni.ViewBag.OdabraniZanr,
                (string?)optimizovani.ViewBag.OdabraniZanr);
        }

        // Regresijsko testiranje:
        // Neprijavljeni korisnik mora biti preusmjeren
        // na istu stranicu u obje verzije.
        [TestMethod]
        public async Task Tuning3_NeprijavljenKorisnik()
        {
            using var kontekst = TestHelper.NoviKontekst(
                TestHelper.NoveOpcije());

            var mock = TestHelper.UserManagerMock(null);

            var kontroler = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object));

            var rezultat0 = await kontroler
                .DostupneGrupe(null, null)
                as RedirectToPageResult;

            var rezultat1 = await kontroler
                .DostupneGrupe3(null, null)
                as RedirectToPageResult;

            Assert.IsNotNull(rezultat0);
            Assert.IsNotNull(rezultat1);

            Assert.AreEqual(
                rezultat0.PageName, rezultat1.PageName);

            Assert.AreEqual(
                rezultat0.RouteValues!["area"],
                rezultat1.RouteValues!["area"]);
        }


        // Regresijsko testiranje:
        // Provjera jednakosti rezultata, redoslijeda,
        // filtriranja i ViewBag vrijednosti.
        [DataTestMethod]
        [DataRow(null, null)]
        [DataRow("Sarajevo", null)]
        [DataRow(null, "Krimi")]
        [DataRow("Sarajevo", "Krimi")]
        [DataRow("   ", "   ")]
        [DataRow("Nepostojeca", null)]
        public async Task Refaktoring_JednakostRezultata(
            string? regija, string? zanr)
        {
            using var kontekst = TestHelper.NoviKontekst(
                TestHelper.NoveOpcije());

            var korisnik = TestHelper.NoviKorisnik("regresija");

            kontekst.Korisnici.Add(korisnik);

            for (int i = 1; i <= 20; i++)
            {
                kontekst.CitalackeGrupe.Add(
                    new CitalackaGrupa
                    {
                        GrupaId = i,
                        Naziv = $"Grupa {i}",
                        Regija = i % 2 == 0
                            ? "Sarajevo" : "Mostar",
                        Zanr = i % 3 == 0
                            ? "Krimi" : "Roman",
                        TipGrupe = TipGrupe.javna,
                        DatumKreiranja =
                            new DateTime(2026, 1, i % 7 + 1)
                    });
            }

            kontekst.ClanstvaGrupe.Add(new ClanstvoGrupe
            {
                ClanstvoId = 1,
                KorisnikId = korisnik.Id,
                GrupaId = 2,
                StatusClanstva = StatusClanstva.clan
            });

            kontekst.ZahtjeviZaPristup.Add(
                new ZahtjevZaPristup
                {
                    ZahtjevId = 1,
                    KorisnikId = korisnik.Id,
                    GrupaId = 3,
                    StatusZahtjeva =
                        StatusZahtjeva.na_cekanju
                });

            await kontekst.SaveChangesAsync();

            var mock = TestHelper.UserManagerMock(korisnik);

            var pocetni = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object), korisnik.Id);

            var optimizovani = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object), korisnik.Id);

            var rezultat0 = await pocetni
                .DostupneGrupe3(regija, zanr) as ViewResult;

            var rezultat1 = await optimizovani
                .DostupneGrupeRefaktorisana(regija, zanr) as ViewResult;

            Assert.IsNotNull(rezultat0);
            Assert.IsNotNull(rezultat1);

            var grupe0 =
                ((List<CitalackaGrupa>)rezultat0.Model!)
                .Select(g => g.GrupaId).ToArray();

            var grupe1 =
                ((List<CitalackaGrupa>)rezultat1.Model!)
                .Select(g => g.GrupaId).ToArray();

            CollectionAssert.AreEqual(grupe0, grupe1);

            CollectionAssert.AreEqual(
                (List<string>)pocetni.ViewBag.Regije,
                (List<string>)optimizovani.ViewBag.Regije);

            CollectionAssert.AreEqual(
                (List<string>)pocetni.ViewBag.Zanrovi,
                (List<string>)optimizovani.ViewBag.Zanrovi);

            Assert.AreEqual(
                (string?)pocetni.ViewBag.OdabranaRegija,
                (string?)optimizovani.ViewBag.OdabranaRegija);

            Assert.AreEqual(
                (string?)pocetni.ViewBag.OdabraniZanr,
                (string?)optimizovani.ViewBag.OdabraniZanr);
        }

        // Regresijsko testiranje:
        // Neprijavljeni korisnik mora biti preusmjeren
        // na istu stranicu u obje verzije.
        [TestMethod]
        public async Task Refaktoring_NeprijavljenKorisnik()
        {
            using var kontekst = TestHelper.NoviKontekst(
                TestHelper.NoveOpcije());

            var mock = TestHelper.UserManagerMock(null);

            var kontroler = TestHelper.PripremiKontroler(
                new CitalackaGrupaController(
                    kontekst, mock.Object));

            var rezultat0 = await kontroler
                .DostupneGrupe3(null, null)
                as RedirectToPageResult;

            var rezultat1 = await kontroler
                .DostupneGrupeRefaktorisana(null, null)
                as RedirectToPageResult;

            Assert.IsNotNull(rezultat0);
            Assert.IsNotNull(rezultat1);

            Assert.AreEqual(
                rezultat0.PageName, rezultat1.PageName);

            Assert.AreEqual(
                rezultat0.RouteValues!["area"],
                rezultat1.RouteValues!["area"]);
        }

    }
}