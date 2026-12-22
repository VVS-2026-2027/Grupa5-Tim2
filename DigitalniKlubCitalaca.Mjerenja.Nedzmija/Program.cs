using System;
using System.Diagnostics;
using System.Linq;
using DigitalniKlubCitalaca.Services;

const int brojClanova = 1000;
const int brojKnjiga = 100;
const int brojIteracija = 1000;

DateTime rok = new DateTime(2026, 11, 30);
DateTime prijeRoka = new DateTime(2026, 11, 20);

var servis = new GlasanjeService(
    Enumerable.Range(1, brojClanova), rok);

// Priprema ulaznih podataka
for (int i = 1; i <= brojClanova; i++)
{
    int knjigaId = i % brojKnjiga + 1;
    servis.Glasaj(i, knjigaId, prijeRoka);
}

// Dodatni glas za jedinstvenog pobjednika
// nije potreban: mjerimo nerijesen rezultat.

// Zagrijavanje prije mjerenja
for (int i = 0; i < 100; i++)
{
    servis.Pobjednik();
}

GC.Collect();
GC.WaitForPendingFinalizers();
GC.Collect();

var stopwatch = new Stopwatch();

long memorijaPrije =
    GC.GetAllocatedBytesForCurrentThread();

stopwatch.Start();

int? rezultat = null;

for (int i = 0; i < brojIteracija; i++)
{
    rezultat = servis.Pobjednik();
}

stopwatch.Stop();

long memorijaPoslije =
    GC.GetAllocatedBytesForCurrentThread();

double prosjecnoVrijeme =
    stopwatch.Elapsed.TotalMilliseconds / brojIteracija;

double prosjecnaMemorija =
    (memorijaPoslije - memorijaPrije) / (double)brojIteracija;

Console.WriteLine("MJERENJE METODE POBJEDNIK");
Console.WriteLine("------------------------");
Console.WriteLine($"Broj clanova: {brojClanova}");
Console.WriteLine($"Broj knjiga: {brojKnjiga}");
Console.WriteLine($"Broj iteracija: {brojIteracija}");
Console.WriteLine($"Ukupno vrijeme: {stopwatch.Elapsed.TotalMilliseconds:F4} ms");
Console.WriteLine($"Prosjecno vrijeme: {prosjecnoVrijeme:F6} ms");
Console.WriteLine($"Prosjecna alocirana memorija: {prosjecnaMemorija:F2} B");
Console.WriteLine($"Pobjednik: {rezultat?.ToString() ?? "null"}");