using System.Diagnostics;
using DigitalniKlubCitalaca.Services;

// Mjerenje vremena i alocirane memorije za sve verzije metode ProsjecnaOcjena.
// Enter  -> tabela za sve verzije (Release, Ctrl+F5)
// 0 do 4 -> samo jedna verzija, za snapshot u Diagnostic Tools (Debug, F5)

const int BrojPoziva = 1000;
const int KnjigaId = 1;
const int Prag = 500; // više od broja ocjena knjige, da se izvrši i korekcija

var servis = NapuniServis();

var verzije = new (string Naziv, Func<double> Poziv)[]
{
    ("ProsjecnaOcjena (početna)", () => servis.ProsjecnaOcjena(KnjigaId, true, Prag)),
    ("ProsjecnaOcjena1 (unswitching)", () => servis.ProsjecnaOcjena1(KnjigaId, true, Prag)),
    ("ProsjecnaOcjena2 (suplementarni indeks)", () => servis.ProsjecnaOcjena2(KnjigaId, true, Prag)),
    ("ProsjecnaOcjena3 (jamming)", () => servis.ProsjecnaOcjena3(KnjigaId, true, Prag)),
    ("ProsjecnaOcjenaRefaktoring3 (konačna)", () => servis.ProsjecnaOcjenaRefaktoring3(KnjigaId, true, Prag)),
};

Console.Write("Verzija 0-4 za snapshot, ili Enter za sve: ");
if (int.TryParse(Console.ReadLine(), out int izbor) && izbor >= 0 && izbor < verzije.Length)
    PokreniZaSnapshot(verzije[izbor].Naziv, verzije[izbor].Poziv);
else
    IspisiTabelu();

void PokreniZaSnapshot(string naziv, Func<double> poziv)
{
    poziv(); // zagrijavanje

    Console.WriteLine($"Početak: {naziv}, {BrojPoziva} poziva"); // BREAKPOINT 1 -> Take Snapshot
    var sat = Stopwatch.StartNew();
    for (int i = 0; i < BrojPoziva; i++)
        poziv();
    sat.Stop();
    Console.WriteLine($"Kraj: {sat.ElapsedMilliseconds} ms");    // BREAKPOINT 2 -> Take Snapshot
}

void IspisiTabelu()
{
    Console.WriteLine($"{BrojPoziva} poziva po verziji");
    Console.WriteLine("| Verzija | Vrijeme po pozivu (µs) | Alocirano po pozivu (B) | Rezultat |");
    Console.WriteLine("|---|---|---|---|");

    foreach (var (naziv, poziv) in verzije)
    {
        double rezultat = poziv(); // zagrijavanje
        GC.Collect();
        GC.WaitForPendingFinalizers();

        long memorijaPrije = GC.GetAllocatedBytesForCurrentThread();
        long pocetak = Stopwatch.GetTimestamp();
        for (int i = 0; i < BrojPoziva; i++)
            poziv();
        TimeSpan trajanje = Stopwatch.GetElapsedTime(pocetak);
        long alocirano = GC.GetAllocatedBytesForCurrentThread() - memorijaPrije;

        Console.WriteLine($"| {naziv} | {trajanje.TotalMicroseconds / BrojPoziva:F1} | {alocirano / BrojPoziva} | {rezultat} |");
    }
}

// 1000 korisnika, 200 knjiga, 20 500 ocjena; knjiga 1 ima 120 ocjena. Bez Random, da je svako mjerenje isto.
static OcjenaService NapuniServis()
{
    var servis = new OcjenaService();
    for (int korisnik = 1; korisnik <= 1000; korisnik++)
        for (int i = 0; i < 1 + korisnik % 40; i++)
            servis.Ocijeni(korisnik, (korisnik * 7 + i) % 200 + 1, 1 + (korisnik + i) % 5);
    return servis;
}
