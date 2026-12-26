using System;
using System.Collections.Generic;

namespace DigitalniKlubCitalaca.Services
{
    // Refaktoring 2 - dvije povezane liste spojene su u jednu listu objekata StavkaRanga.
    public partial class OcjenaService
    {
        private readonly record struct StavkaRanga(int KnjigaId, double Prosjek, int Broj)
        {
            public bool NijeLosijaOd(StavkaRanga druga) =>
                (Prosjek, Broj).CompareTo((druga.Prosjek, druga.Broj)) >= 0;
        }

        public List<int> TopKnjigeRefaktoring2(int brojKnjiga, int minBrojOcjena)
        {
            if (brojKnjiga <= 0 || minBrojOcjena < 1)
                throw new ArgumentOutOfRangeException(nameof(brojKnjiga), "Broj knjiga i minimalan broj ocjena moraju biti pozitivni.");

            var zbirPoKnjizi = new Dictionary<int, (double Suma, int Broj)>();
            foreach (var ocjena in _ocjene)
            {
                zbirPoKnjizi.TryGetValue(ocjena.Key.KnjigaId, out var zbir);
                zbirPoKnjizi[ocjena.Key.KnjigaId] = (zbir.Suma + ocjena.Value, zbir.Broj + 1);
            }

            var rang = new List<StavkaRanga>();

            foreach (var (knjigaId, zbir) in zbirPoKnjizi)
            {
                if (zbir.Broj >= minBrojOcjena)
                {
                    var nova = new StavkaRanga(knjigaId, Math.Round(zbir.Suma / zbir.Broj, BrojDecimala), zbir.Broj);

                    bool neUlaziURang = rang.Count == brojKnjiga && rang[brojKnjiga - 1].NijeLosijaOd(nova);
                    if (neUlaziURang)
                        continue;

                    int pozicija = 0;
                    while (pozicija < rang.Count && rang[pozicija].NijeLosijaOd(nova))
                        pozicija++;

                    rang.Insert(pozicija, nova);

                    if (rang.Count > brojKnjiga)
                        rang.RemoveAt(brojKnjiga);
                }
            }

            return rang.ConvertAll(stavka => stavka.KnjigaId);
        }
    }
}
