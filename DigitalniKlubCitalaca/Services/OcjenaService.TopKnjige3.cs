using System;
using System.Collections.Generic;

namespace DigitalniKlubCitalaca.Services
{
    // Code tuning 3 - prekid testiranja kad je odgovor poznat: knjiga koja ne moze uci u top n odmah se preskace.
    public partial class OcjenaService
    {
        public List<int> TopKnjige3(int n, int minBrojOcjena)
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

                    if (rang.Count == n && rang[n - 1].CompareTo(novi) >= 0)
                        continue;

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
