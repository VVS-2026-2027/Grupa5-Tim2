using System;
using System.Collections.Generic;

namespace DigitalniKlubCitalaca.Services
{
    // Refaktoring 3 - nivo metode: svaki dio posla izdvojen je u svoju privatnu metodu.
    public partial class OcjenaService
    {
        public List<int> TopKnjigeRefaktoring3(int brojKnjiga, int minBrojOcjena)
        {
            ProvjeriTopParametre(brojKnjiga, minBrojOcjena);

            var rang = new List<StavkaRanga>();
            foreach (var (knjigaId, zbir) in SaberiPoKnjigama())
            {
                if (zbir.Broj >= minBrojOcjena)
                {
                    double prosjek = Math.Round(zbir.Suma / zbir.Broj, BrojDecimala);
                    UbaciURang(rang, new StavkaRanga(knjigaId, prosjek, zbir.Broj), brojKnjiga);
                }
            }

            return rang.ConvertAll(stavka => stavka.KnjigaId);
        }

        private static void ProvjeriTopParametre(int brojKnjiga, int minBrojOcjena)
        {
            if (brojKnjiga <= 0 || minBrojOcjena < 1)
                throw new ArgumentOutOfRangeException(nameof(brojKnjiga), "Broj knjiga i minimalan broj ocjena moraju biti pozitivni.");
        }

        private Dictionary<int, (double Suma, int Broj)> SaberiPoKnjigama()
        {
            var zbirPoKnjizi = new Dictionary<int, (double Suma, int Broj)>();
            foreach (var ocjena in _ocjene)
            {
                zbirPoKnjizi.TryGetValue(ocjena.Key.KnjigaId, out var zbir);
                zbirPoKnjizi[ocjena.Key.KnjigaId] = (zbir.Suma + ocjena.Value, zbir.Broj + 1);
            }
            return zbirPoKnjizi;
        }

        private static void UbaciURang(List<StavkaRanga> rang, StavkaRanga nova, int brojKnjiga)
        {
            if (NeUlaziURang(rang, nova, brojKnjiga))
                return;

            rang.Insert(NadjiPoziciju(rang, nova), nova);

            if (rang.Count > brojKnjiga)
                rang.RemoveAt(brojKnjiga);
        }

        private static bool NeUlaziURang(List<StavkaRanga> rang, StavkaRanga nova, int brojKnjiga) =>
            rang.Count == brojKnjiga && rang[brojKnjiga - 1].NijeLosijaOd(nova);

        private static int NadjiPoziciju(List<StavkaRanga> rang, StavkaRanga nova)
        {
            int pozicija = 0;
            while (pozicija < rang.Count && rang[pozicija].NijeLosijaOd(nova))
                pozicija++;
            return pozicija;
        }
    }
}
