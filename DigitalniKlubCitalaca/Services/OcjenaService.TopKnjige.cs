using System;
using System.Collections.Generic;

namespace DigitalniKlubCitalaca.Services
{
    public partial class OcjenaService
    {
        // Top n knjiga po prosjeku, pa po broju ocjena.
        // Knjige sa manje od minBrojOcjena ocjena se ne rangiraju.
        public List<int> TopKnjige(int n, int minBrojOcjena)
        {
            if (n <= 0 || minBrojOcjena < 1)
                throw new ArgumentOutOfRangeException(nameof(n), "Broj knjiga i minimalan broj ocjena moraju biti pozitivni.");

            var knjige = new List<int>();
            foreach (var o in _ocjene)
            {
                if (!knjige.Contains(o.Key.KnjigaId))
                    knjige.Add(o.Key.KnjigaId);
            }

            var rezultat = new List<int>();
            var rang = new List<(double Prosjek, int Broj)>();

            foreach (int knjigaId in knjige)
            {
                double suma = 0;
                int broj = 0;
                foreach (var o in _ocjene)
                {
                    if (o.Key.KnjigaId == knjigaId)
                    {
                        suma += o.Value;
                        broj++;
                    }
                }

                if (broj >= minBrojOcjena)
                {
                    var novi = (Prosjek: Math.Round(suma / broj, 1), Broj: broj);

                    int pozicija = 0;
                    while (pozicija < rang.Count && rang[pozicija].CompareTo(novi) >= 0)
                        pozicija++;

                    rezultat.Insert(pozicija, knjigaId);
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
