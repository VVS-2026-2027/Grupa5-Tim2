using System;
using System.Collections.Generic;

namespace DigitalniKlubCitalaca.Services
{
    // Code tuning 2 - jamming: trazenje knjiga i sabiranje ocjena spojeni su u jedan prolaz kroz ocjene.
    public partial class OcjenaService
    {
        public List<int> TopKnjige2(int n, int minBrojOcjena)
        {
            if (n <= 0 || minBrojOcjena < 1)
                throw new ArgumentOutOfRangeException(nameof(n), "Broj knjiga i minimalan broj ocjena moraju biti pozitivni.");

            var zbirovi = new Dictionary<int, (double Suma, int Broj)>();
            foreach (var o in _ocjene)
            {
                zbirovi.TryGetValue(o.Key.KnjigaId, out var zbir);
                zbirovi[o.Key.KnjigaId] = (zbir.Suma + o.Value, zbir.Broj + 1);
            }

            var rezultat = new List<int>();
            var rang = new List<(double Prosjek, int Broj)>();

            foreach (var k in zbirovi)
            {
                if (k.Value.Broj >= minBrojOcjena)
                {
                    var novi = (Prosjek: Math.Round(k.Value.Suma / k.Value.Broj, 1), Broj: k.Value.Broj);

                    int pozicija = 0;
                    while (pozicija < rang.Count && rang[pozicija].CompareTo(novi) >= 0)
                        pozicija++;

                    rezultat.Insert(pozicija, k.Key);
                    rang.Insert(pozicija, novi);

                    if (rezultat.Count > n)
                    {
                        rezultat.RemoveAt(n);
                        rang.RemoveAt(n);
                    }
                }
            }

            return rezultat;
        }
    }
}
