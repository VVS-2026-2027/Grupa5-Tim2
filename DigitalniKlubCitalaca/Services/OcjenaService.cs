using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalniKlubCitalaca.Services
{
    public partial class OcjenaService
    {
        private const int MinOcjena = 1;
        private const int MaxOcjena = 5;

        private readonly Dictionary<(int KorisnikId, int KnjigaId), int> _ocjene = new Dictionary<(int, int), int>();

        // Suplementarni indeks (code tuning 2): broj ocjena koje je dao svaki korisnik.
        private readonly Dictionary<int, int> _brojOcjenaPoKorisniku = new Dictionary<int, int>();

        public void Ocijeni(int korisnikId, int knjigaId, int ocjena)
        {
            if (ocjena < MinOcjena || ocjena > MaxOcjena)
                throw new ArgumentOutOfRangeException(nameof(ocjena), $"Ocjena mora biti između {MinOcjena} i {MaxOcjena}.");

            // Pomoćni indeks se uvećava samo za novu ocjenu, ne i kad korisnik mijenja postojeću.
            if (!_ocjene.ContainsKey((korisnikId, knjigaId)))
                _brojOcjenaPoKorisniku[korisnikId] = _brojOcjenaPoKorisniku.GetValueOrDefault(korisnikId) + 1;

            _ocjene[(korisnikId, knjigaId)] = ocjena;
        }

        public int BrojOcjena(int knjigaId) => OcjeneKnjige(knjigaId).Count();

        // Prosječna ocjena knjige, zaokružena na jednu decimalu (0 ako knjiga nema ocjena).
        // ponderisano: ocjene iskusnijih čitalaca (sa više datih ocjena) imaju veću težinu.
        // pragPouzdanosti: knjiga sa manje ocjena od praga se približava prosjeku svih ocjena.
        // Sa podrazumijevanim vrijednostima metoda radi isto kao prije proširenja.
        public double ProsjecnaOcjena(int knjigaId, bool ponderisano = false, int pragPouzdanosti = 0)
        {
            if (knjigaId <= 0 || pragPouzdanosti < 0)
                throw new ArgumentOutOfRangeException(nameof(knjigaId), "Id knjige mora biti pozitivan, a prag ne smije biti negativan.");

            var ocjeneKnjige = _ocjene.Where(o => o.Key.KnjigaId == knjigaId).ToList();
            if (ocjeneKnjige.Count == 0)
                return 0;

            double suma = 0;
            double sumaTezina = 0;

            foreach (var o in ocjeneKnjige)
            {
                double tezina = 1;

                if (ponderisano)
                {
                    int broj = 0;
                    foreach (var x in _ocjene)
                    {
                        if (x.Key.KorisnikId == o.Key.KorisnikId)
                            broj++;
                    }

                    if (broj >= 10)
                        tezina = 1.5;
                    else if (broj >= 5)
                        tezina = 1.25;
                }

                suma += o.Value * tezina;
                sumaTezina += tezina;
            }

            double prosjek = suma / sumaTezina;

            if (ocjeneKnjige.Count < pragPouzdanosti)
            {
                double globalnaSuma = 0;
                foreach (var x in _ocjene)
                    globalnaSuma += x.Value;

                double globalniProsjek = globalnaSuma / _ocjene.Count;
                prosjek = (ocjeneKnjige.Count * prosjek + (pragPouzdanosti - ocjeneKnjige.Count) * globalniProsjek) / pragPouzdanosti;
            }

            return Math.Round(prosjek, 1);
        }

        public List<int> TopKnjige(int n) =>
    _ocjene.Keys.Select(k => k.KnjigaId).Distinct()
        .OrderByDescending(id => ProsjecnaOcjena(id))
        .ThenByDescending(id => BrojOcjena(id))
        .Take(n)
        .ToList();

        private IEnumerable<int> OcjeneKnjige(int knjigaId) =>
            _ocjene.Where(o => o.Key.KnjigaId == knjigaId).Select(o => o.Value);
    }
}
