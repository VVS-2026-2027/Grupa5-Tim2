using System;
using System.Collections.Generic;

namespace DigitalniKlubCitalaca.Services
{
    // Refaktoring 1 - nivo podataka: jasniji nazivi, imenovana konstanta i posredna varijabla.
    public partial class OcjenaService
    {
        public List<int> TopKnjigeRefaktoring1(int brojKnjiga, int minBrojOcjena)
        {
            if (brojKnjiga <= 0 || minBrojOcjena < 1)
                throw new ArgumentOutOfRangeException(nameof(brojKnjiga), "Broj knjiga i minimalan broj ocjena moraju biti pozitivni.");

            var zbirPoKnjizi = new Dictionary<int, (double Suma, int Broj)>();
            foreach (var ocjena in _ocjene)
            {
                zbirPoKnjizi.TryGetValue(ocjena.Key.KnjigaId, out var zbir);
                zbirPoKnjizi[ocjena.Key.KnjigaId] = (zbir.Suma + ocjena.Value, zbir.Broj + 1);
            }

            var najboljeKnjige = new List<int>();
            var rang = new List<(double Prosjek, int Broj)>();

            foreach (var (knjigaId, zbir) in zbirPoKnjizi)
            {
                if (zbir.Broj >= minBrojOcjena)
                {
                    var rangKnjige = (Prosjek: Math.Round(zbir.Suma / zbir.Broj, BrojDecimala), Broj: zbir.Broj);

                    bool neUlaziURang = rang.Count == brojKnjiga && rang[brojKnjiga - 1].CompareTo(rangKnjige) >= 0;
                    if (neUlaziURang)
                        continue;

                    int pozicija = 0;
                    while (pozicija < rang.Count && rang[pozicija].CompareTo(rangKnjige) >= 0)
                        pozicija++;

                    najboljeKnjige.Insert(pozicija, knjigaId);
                    rang.Insert(pozicija, rangKnjige);

                    if (najboljeKnjige.Count > brojKnjiga)
                    {
                        najboljeKnjige.RemoveAt(brojKnjiga);
                        rang.RemoveAt(brojKnjiga);
                    }
                }
            }

            return najboljeKnjige;
        }
    }
}
