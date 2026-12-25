using System.Diagnostics;
using System.Security.Claims;
using DigitalniKlubCitalaca.Controllers;
using DigitalniKlubCitalaca.Data;
using DigitalniKlubCitalaca.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;

const int brojGrupa = 500;
const int zagrijavanje = 100;
const int brojPokretanja = 1000;

var opcije = new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseInMemoryDatabase("AminaMjerenje", 
        b => b.EnableNullChecks(false))
    .Options;

using var kontekst = new ApplicationDbContext(opcije);

var korisnik = new Korisnik
{
    Id = "amina-mjerenje",
    UserName = "mjerenje@test.ba",
    Email = "mjerenje@test.ba",
    Ime = "Test",
    Prezime = "Korisnik",
    ProfilnaSlika = string.Empty,
    Uloga = Uloga.korisnik,
    StatusNaloga = StatusNaloga.aktivan
};

kontekst.Korisnici.Add(korisnik);

// Fiksno sjeme osigurava iste podatke pri svakom mjerenju.
var random = new Random(42);

for (int i = 1; i <= brojGrupa; i++)
{
    kontekst.CitalackeGrupe.Add(new CitalackaGrupa
    {
        GrupaId = i,
        Naziv = $"Grupa {i}",
        Regija = i % 2 == 0 ? "Sarajevo" : "Mostar",
        Zanr = i % 3 == 0 ? "Krimi" : "Roman",
        TipGrupe = TipGrupe.javna,
        DatumKreiranja = new DateTime(2026, 1, 1)
            .AddDays(random.Next(365))
    });

    if (i % 10 == 0)
    {
        kontekst.ClanstvaGrupe.Add(new ClanstvoGrupe
        {
            ClanstvoId = i,
            KorisnikId = korisnik.Id,
            GrupaId = i,
            StatusClanstva = StatusClanstva.clan
        });
    }
    else if (i % 15 == 0)
    {
        kontekst.ZahtjeviZaPristup.Add(new ZahtjevZaPristup
        {
            ZahtjevId = i,
            KorisnikId = korisnik.Id,
            GrupaId = i,
            StatusZahtjeva = StatusZahtjeva.na_cekanju
        });
    }
}

await kontekst.SaveChangesAsync();
kontekst.ChangeTracker.Clear();

var store = new Mock<IUserStore<Korisnik>>();

var userManager = new Mock<UserManager<Korisnik>>(
    store.Object, null!, null!, null!, null!,
    null!, null!, null!, null!);

userManager
    .Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
    .ReturnsAsync(korisnik);

var kontroler = new CitalackaGrupaController(
    kontekst, userManager.Object);

kontroler.ControllerContext = new ControllerContext
{
    HttpContext = new DefaultHttpContext
    {
        User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        korisnik.Id)
                },
                "Test"))
    }
};

Console.WriteLine("========================================");
Console.WriteLine("VVS - PROJEKAT 2");
Console.WriteLine("Metoda: DostupneGrupe");
Console.WriteLine("Verzija: Tuning 1 - Caching");
Console.WriteLine("========================================");
Console.WriteLine($"Broj grupa: {brojGrupa}");
Console.WriteLine($"Zagrijavanje: {zagrijavanje}");
Console.WriteLine($"Broj pokretanja: {brojPokretanja}");

// Zagrijavanje prije stvarnog mjerenja.
for (int i = 0; i < zagrijavanje; i++)
{
    await kontroler.DostupneGrupe1(null, null);
}

// Priprema prije mjerenja.
GC.Collect();
GC.WaitForPendingFinalizers();
GC.Collect();

var stopwatch = new Stopwatch();

long memorijaPrije = GC.GetTotalAllocatedBytes(true);

stopwatch.Start();

for (int i = 0; i < brojPokretanja; i++)
{
    await kontroler.DostupneGrupe1(null, null);
}

stopwatch.Stop();

long memorijaPoslije = GC.GetTotalAllocatedBytes(true);

long ukupnaMemorija = memorijaPoslije - memorijaPrije;

double prosjecnoVrijeme =
    stopwatch.Elapsed.TotalMilliseconds / brojPokretanja;

double prosjecnaMemorija =
    (double)ukupnaMemorija / brojPokretanja;

Console.WriteLine("----------------------------------------");

Console.WriteLine(
    $"Ukupno vrijeme: {stopwatch.Elapsed.TotalMilliseconds:F4} ms");

Console.WriteLine(
    $"Prosjecno vrijeme: {prosjecnoVrijeme:F4} ms");

Console.WriteLine(
    $"Ukupno alocirana memorija: {ukupnaMemorija} B");

Console.WriteLine(
    $"Prosjecno alocirana memorija: {prosjecnaMemorija:F2} B");

Console.WriteLine(
    $"Prosjecno alocirana memorija: {prosjecnaMemorija / 1024:F2} KB");

Console.WriteLine("========================================");