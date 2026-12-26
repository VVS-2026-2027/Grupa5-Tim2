using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using DigitalniKlubCitalaca.Services;

const int brojClanova = 1000;
const int brojPoziva = 1000;
const int brojZagrijavanja = 100;
const int brojPonavljanja = 3;

var clanovi = Enumerable.Range(1, brojClanova).ToArray();

var servis = new GlasanjeService(
    clanovi, new DateTime(2026, 12, 31));

foreach (int clanId in clanovi)
{
    int knjigaId = (clanId - 1) % 10 + 1;

    servis.Glasaj(
        clanId, knjigaId, new DateTime(2026, 12, 25));
}

var odabraniClanovi = clanovi
    .Where(id => id % 2 == 0)
    .ToArray();

MetodaBrojGlasova metoda = servis.BrojGlasova;

Console.WriteLine("=== BrojGlasova - REFAKTORING ===");
Console.WriteLine($"Broj glasova: {brojClanova}");
Console.WriteLine($"Poziva po mjerenju: {brojPoziva}");
Console.WriteLine($"Broj ponavljanja: {brojPonavljanja}");

Izmjeri(
    metoda, null, "Bez filtriranja",
    100, 10.0);

Izmjeri(
    metoda, odabraniClanovi, "Sa filtriranjem",
    100, 20.0);

void Izmjeri(
    MetodaBrojGlasova metoda,
    IReadOnlyCollection<int>? filter,
    string naziv,
    int ocekivaniBroj,
    double ocekivaniProcenat)
{
    Console.WriteLine($"\n--- {naziv} ---");

    // Zagrijavanje prije mjerenja.
    for (int i = 0; i < brojZagrijavanja; i++)
    {
        metoda(10, filter, out _);
    }

    double[] vremena = new double[brojPonavljanja];
    double[] memorija = new double[brojPonavljanja];

    for (int p = 0; p < brojPonavljanja; p++)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        int rezultat = 0;
        double procenat = 0;

        var stopwatch = new Stopwatch();

        long memorijaPrije =
            GC.GetAllocatedBytesForCurrentThread();

        stopwatch.Start();

        for (int i = 0; i < brojPoziva; i++)
        {
            rezultat = metoda(10, filter, out procenat);
        }

        stopwatch.Stop();

        long memorijaPoslije =
            GC.GetAllocatedBytesForCurrentThread();

        if (rezultat != ocekivaniBroj ||
            Math.Abs(procenat - ocekivaniProcenat) > 0.000001)
        {
            throw new InvalidOperationException(
                "Rezultat metode nije ispravan.");
        }

        vremena[p] =
            stopwatch.Elapsed.TotalMilliseconds / brojPoziva;

        memorija[p] =
            (memorijaPoslije - memorijaPrije) / (double)brojPoziva;

        Console.WriteLine(
            $"Mjerenje {p + 1}: {vremena[p]:F6} ms/poziv | " +
            $"{memorija[p]:F2} B/poziv");
    }

    Array.Sort(vremena);
    Array.Sort(memorija);

    Console.WriteLine(
        $"MEDIJAN: {vremena[brojPonavljanja / 2]:F6} ms/poziv | " +
        $"{memorija[brojPonavljanja / 2]:F2} B/poziv");

    Console.WriteLine(
        $"Provjera rezultata: USPJESNA");
}

delegate int MetodaBrojGlasova(
    int knjigaId,
    IReadOnlyCollection<int>? odabraniClanovi,
    out double procenat);
