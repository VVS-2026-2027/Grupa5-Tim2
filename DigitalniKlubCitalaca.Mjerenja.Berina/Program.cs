using System.Diagnostics;
using DigitalniKlubCitalaca.Services;

// Mjerenje vremena i alocirane memorije za verzije metode TopKnjige.
// Enter  -> tabela za sve verzije (Release)
// 0 do 4 -> samo jedna verzija, za snapshot u Diagnostic Tools (Debug, F5)

const int BrojPoziva = 1000;
const int N = 50;
const int MinOcjena = 5;

var servis = new OcjenaService();
for (int k = 1; k <= 1000; k++)
    for (int i = 0; i < 10; i++)
        servis.Ocijeni(k, (k * 37 + i * i * 53 + i * k) % 500 + 1, 1 + (k * 7 + i * 3 + k / 11) % 5);

var verzije = new (string Naziv, Func<List<int>> Poziv)[]
{
    ("TopKnjige (pocetna)", () => servis.TopKnjige(N, MinOcjena)),
    ("TopKnjige1 (HashSet)", () => servis.TopKnjige1(N, MinOcjena)),
    ("TopKnjige2 (jamming)", () => servis.TopKnjige2(N, MinOcjena)),
    ("TopKnjige3 (prekid)", () => servis.TopKnjige3(N, MinOcjena)),
    ("Refaktoring3 (konacna)", () => servis.TopKnjigeRefaktoring3(N, MinOcjena)),
};

Console.Write("Verzija 0-4 za snapshot, ili Enter za sve: ");
if (int.TryParse(Console.ReadLine(), out int izbor) && izbor >= 0 && izbor < verzije.Length)
    JednaVerzija(verzije[izbor].Naziv, verzije[izbor].Poziv);
else
    SveVerzije();

void JednaVerzija(string naziv, Func<List<int>> poziv)
{
    poziv(); // zagrijavanje
    Console.WriteLine($"Pocetak: {naziv}"); // BREAKPOINT 1 -> Take Snapshot
    var sat = Stopwatch.StartNew();
    for (int i = 0; i < BrojPoziva; i++)
        poziv();
    sat.Stop();
    Console.WriteLine($"Kraj: {sat.ElapsedMilliseconds} ms"); // BREAKPOINT 2 -> Take Snapshot
}

void SveVerzije()
{
    Console.WriteLine($"{BrojPoziva} poziva po verziji, n = {N}, minBrojOcjena = {MinOcjena}");
    foreach (var (naziv, poziv) in verzije)
    {
        poziv(); // zagrijavanje
        GC.Collect();
        GC.WaitForPendingFinalizers();

        long prije = GC.GetAllocatedBytesForCurrentThread();
        var sat = Stopwatch.StartNew();
        for (int i = 0; i < BrojPoziva; i++)
            poziv();
        sat.Stop();
        long memorija = GC.GetAllocatedBytesForCurrentThread() - prije;

        Console.WriteLine($"{naziv,-24} {sat.Elapsed.TotalMilliseconds * 1000 / BrojPoziva,10:F1} us {memorija / BrojPoziva,8} B");
    }
}
