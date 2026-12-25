using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalniKlubCitalaca.Services
{
    public class GlasanjeService
    {
        private readonly HashSet<int> _clanovi;
        private readonly DateTime _rok;
        private readonly List<(int ClanId, int KnjigaId)> _glasovi = new List<(int, int)>();

        public GlasanjeService(IEnumerable<int> clanoviKluba, DateTime rokGlasanja)
        {
            _clanovi = new HashSet<int>(clanoviKluba);
            _rok = rokGlasanja;
        }

        public void Glasaj(int clanId, int knjigaId, DateTime vrijeme)
        {
            ProvjeriPravoGlasa(clanId, vrijeme);
            _glasovi.Add((clanId, knjigaId));
        }

        private void ProvjeriPravoGlasa(int clanId, DateTime vrijeme)
        {
            if (vrijeme > _rok)
                throw new InvalidOperationException("Glasanje je zatvoreno.");

            if (!_clanovi.Contains(clanId))
                throw new InvalidOperationException("Samo članovi kluba mogu glasati.");

            if (_glasovi.Any(g => g.ClanId == clanId))
                throw new InvalidOperationException("Član je već glasao.");
        }

        public int BrojGlasova(int knjigaId)
        {
            return BrojGlasova(knjigaId, null, out _);
        }

        public int BrojGlasova0(int knjigaId,
            IReadOnlyCollection<int>? odabraniClanovi,
            out double procenat)
        {
            procenat = 0;

            if (_glasovi.Count == 0 ||
                (odabraniClanovi != null && odabraniClanovi.Count == 0))
            {
                return 0;
            }

            var relevantniGlasovi = new List<(int ClanId, int KnjigaId)>();

            foreach (var glas in _glasovi)
            {
                if (odabraniClanovi == null)
                {
                    relevantniGlasovi.Add(glas);
                }
                else
                {
                    foreach (int clanId in odabraniClanovi)
                    {
                        if (clanId == glas.ClanId)
                        {
                            relevantniGlasovi.Add(glas);
                            break;
                        }
                    }
                }
            }

            if (relevantniGlasovi.Count == 0)
            {
                return 0;
            }

            int brojGlasova = 0;

            foreach (var glas in relevantniGlasovi)
            {
                if (glas.KnjigaId == knjigaId)
                {
                    brojGlasova++;
                }
            }

            procenat = 100.0 * brojGlasova / relevantniGlasovi.Count;

            return brojGlasova;
        }
        private const double FaktorProcenta = 100.0;

        // Refaktorisana verzija metode BrojGlasova.
        public int BrojGlasova(
            int knjigaId,
            IReadOnlyCollection<int>? odabraniClanovi,
            out double procenat)
        {
            procenat = 0;

            if (_glasovi.Count == 0)
            {
                return 0;
            }

            int ukupnoRelevantnih;
            int brojGlasova;

            if (odabraniClanovi == null)
            {
                ukupnoRelevantnih = _glasovi.Count;

                brojGlasova = PrebrojGlasoveBezFiltera(knjigaId);
            }
            else
            {
                if (odabraniClanovi.Count == 0)
                {
                    return 0;
                }

                brojGlasova = PrebrojGlasoveSaFilterom(
                    knjigaId, odabraniClanovi, out ukupnoRelevantnih);
            }

            if (ukupnoRelevantnih == 0)
            {
                return 0;
            }

            procenat = FaktorProcenta * brojGlasova / ukupnoRelevantnih;

            return brojGlasova;
        }

        private int PrebrojGlasoveBezFiltera(int knjigaId)
        {
            int brojGlasova = 0;

            foreach (var glas in _glasovi)
            {
                if (glas.KnjigaId == knjigaId)
                {
                    brojGlasova++;
                }
            }

            return brojGlasova;
        }

        private int PrebrojGlasoveSaFilterom(
            int knjigaId,
            IReadOnlyCollection<int> odabraniClanovi,
            out int ukupnoRelevantnih)
        {
            var skupClanova = new HashSet<int>(odabraniClanovi);

            ukupnoRelevantnih = 0;
            int brojGlasova = 0;

            foreach (var glas in _glasovi)
            {
                if (!skupClanova.Contains(glas.ClanId))
                {
                    continue;
                }

                ukupnoRelevantnih++;

                if (glas.KnjigaId == knjigaId)
                {
                    brojGlasova++;
                }
            }

            return brojGlasova;
        }

        // Code tuning 1: efikasnija struktura podataka - HashSet.
        public int BrojGlasova1(
            int knjigaId,
            IReadOnlyCollection<int>? odabraniClanovi,
            out double procenat)
        {
            procenat = 0;

            if (_glasovi.Count == 0 ||
                (odabraniClanovi != null && odabraniClanovi.Count == 0))
            {
                return 0;
            }

            var skupClanova = odabraniClanovi == null
                ? null
                : new HashSet<int>(odabraniClanovi);

            var relevantniGlasovi =
                new List<(int ClanId, int KnjigaId)>();

            foreach (var glas in _glasovi)
            {
                if (skupClanova == null ||
                    skupClanova.Contains(glas.ClanId))
                {
                    relevantniGlasovi.Add(glas);
                }
            }

            if (relevantniGlasovi.Count == 0)
            {
                return 0;
            }

            int brojGlasova = 0;

            foreach (var glas in relevantniGlasovi)
            {
                if (glas.KnjigaId == knjigaId)
                {
                    brojGlasova++;
                }
            }

            procenat = 100.0 * brojGlasova / relevantniGlasovi.Count;

            return brojGlasova;
        }

        // Code tuning 2: spajanje petlji i uklanjanje privremene liste.
        public int BrojGlasova2(
            int knjigaId,
            IReadOnlyCollection<int>? odabraniClanovi,
            out double procenat)
        {
            procenat = 0;

            if (_glasovi.Count == 0 ||
                (odabraniClanovi != null && odabraniClanovi.Count == 0))
            {
                return 0;
            }

            var skupClanova = odabraniClanovi == null
                ? null
                : new HashSet<int>(odabraniClanovi);

            int ukupnoRelevantnih = 0;
            int brojGlasova = 0;

            foreach (var glas in _glasovi)
            {
                if (skupClanova != null &&
                    !skupClanova.Contains(glas.ClanId))
                {
                    continue;
                }

                ukupnoRelevantnih++;

                if (glas.KnjigaId == knjigaId)
                {
                    brojGlasova++;
                }
            }

            if (ukupnoRelevantnih == 0)
            {
                return 0;
            }

            procenat = 100.0 * brojGlasova / ukupnoRelevantnih;

            return brojGlasova;
        }

        // Code tuning 3: izmjestanje uslova iz petlje.
        public int BrojGlasova3(
            int knjigaId,
            IReadOnlyCollection<int>? odabraniClanovi,
            out double procenat)
        {
            procenat = 0;

            if (_glasovi.Count == 0)
            {
                return 0;
            }

            int brojGlasova = 0;
            int ukupnoRelevantnih;

            if (odabraniClanovi == null)
            {
                ukupnoRelevantnih = _glasovi.Count;

                foreach (var glas in _glasovi)
                {
                    if (glas.KnjigaId == knjigaId)
                    {
                        brojGlasova++;
                    }
                }
            }
            else
            {
                if (odabraniClanovi.Count == 0)
                {
                    return 0;
                }

                var skupClanova = new HashSet<int>(odabraniClanovi);

                ukupnoRelevantnih = 0;

                foreach (var glas in _glasovi)
                {
                    if (!skupClanova.Contains(glas.ClanId))
                    {
                        continue;
                    }

                    ukupnoRelevantnih++;

                    if (glas.KnjigaId == knjigaId)
                    {
                        brojGlasova++;
                    }
                }
            }

            if (ukupnoRelevantnih == 0)
            {
                return 0;
            }

            procenat = 100.0 * brojGlasova / ukupnoRelevantnih;

            return brojGlasova;
        }
        private const int MaksimalniPocetniKapacitet = 128;

        public int? Pobjednik()
        {
            if (_glasovi.Count == 0)
                return null;

            var glasoviPoKnjigama = PrebrojGlasove();

            return OdrediPobjednika(glasoviPoKnjigama);
        }

        private Dictionary<int, int> PrebrojGlasove()
        {
            var glasoviPoKnjigama = new Dictionary<int, int>(
                Math.Min(_glasovi.Count, MaksimalniPocetniKapacitet));

            foreach (var glas in _glasovi)
            {
                if (glasoviPoKnjigama.TryGetValue(
                    glas.KnjigaId, out int trenutniBrojGlasova))
                {
                    glasoviPoKnjigama[glas.KnjigaId] =
                        trenutniBrojGlasova + 1;
                }
                else
                {
                    glasoviPoKnjigama[glas.KnjigaId] = 1;
                }
            }

            return glasoviPoKnjigama;
        }

        private int? OdrediPobjednika(
            Dictionary<int, int> glasoviPoKnjigama)
        {
            int? pobjednik = null;
            int maksimalniBrojGlasova = 0;
            bool nerijeseno = false;

            foreach (var knjiga in glasoviPoKnjigama)
            {
                if (knjiga.Value > maksimalniBrojGlasova)
                {
                    maksimalniBrojGlasova = knjiga.Value;
                    pobjednik = knjiga.Key;
                    nerijeseno = false;
                }
                else if (knjiga.Value == maksimalniBrojGlasova)
                {
                    nerijeseno = true;
                }
            }

            if (nerijeseno)
                return null;

            return pobjednik;
        }

        public int? Pobjednik0()
        {
            if (_glasovi.Count == 0)
                return null;

            var knjige = new List<int>();

            foreach (var glas in _glasovi)
            {
                if (!knjige.Contains(glas.KnjigaId))
                    knjige.Add(glas.KnjigaId);
            }

            int? pobjednik = null;
            int maxGlasova = 0;
            bool nerijeseno = false;

            foreach (int knjigaId in knjige)
            {
                int brojGlasova = 0;

                foreach (var glas in _glasovi)
                {
                    if (glas.KnjigaId == knjigaId)
                        brojGlasova++;
                }

                if (brojGlasova > maxGlasova)
                {
                    maxGlasova = brojGlasova;
                    pobjednik = knjigaId;
                    nerijeseno = false;
                }
                else if (brojGlasova == maxGlasova)
                {
                    nerijeseno = true;
                }
            }

            if (nerijeseno)
                return null;

            return pobjednik;
        }

        public int? Pobjednik1()
        {
            if (_glasovi.Count == 0)
                return null;

            var brojGlasova = new Dictionary<int, int>();

            foreach (var glas in _glasovi)
            {
                if (brojGlasova.ContainsKey(glas.KnjigaId))
                    brojGlasova[glas.KnjigaId]++;
                else
                    brojGlasova[glas.KnjigaId] = 1;
            }

            int? pobjednik = null;
            int maxGlasova = 0;
            bool nerijeseno = false;

            foreach (var knjiga in brojGlasova)
            {
                if (knjiga.Value > maxGlasova)
                {
                    maxGlasova = knjiga.Value;
                    pobjednik = knjiga.Key;
                    nerijeseno = false;
                }
                else if (knjiga.Value == maxGlasova)
                {
                    nerijeseno = true;
                }
            }

            if (nerijeseno)
                return null;

            return pobjednik;
        }

        public int? Pobjednik2()
        {
            if (_glasovi.Count == 0)
                return null;

            var brojGlasova = new Dictionary<int, int>();

            foreach (var glas in _glasovi)
            {
                if (brojGlasova.TryGetValue(glas.KnjigaId, out int broj))
                    brojGlasova[glas.KnjigaId] = broj + 1;
                else
                    brojGlasova[glas.KnjigaId] = 1;
            }

            int? pobjednik = null;
            int maxGlasova = 0;
            bool nerijeseno = false;

            foreach (var knjiga in brojGlasova)
            {
                if (knjiga.Value > maxGlasova)
                {
                    maxGlasova = knjiga.Value;
                    pobjednik = knjiga.Key;
                    nerijeseno = false;
                }
                else if (knjiga.Value == maxGlasova)
                {
                    nerijeseno = true;
                }
            }

            if (nerijeseno)
                return null;

            return pobjednik;
        }

        public int? Pobjednik3()
        {
            if (_glasovi.Count == 0)
                return null;

            var brojGlasova = new Dictionary<int, int>(
    Math.Min(_glasovi.Count, 128));

            foreach (var glas in _glasovi)
            {
                if (brojGlasova.TryGetValue(glas.KnjigaId, out int broj))
                    brojGlasova[glas.KnjigaId] = broj + 1;
                else
                    brojGlasova[glas.KnjigaId] = 1;
            }

            int? pobjednik = null;
            int maxGlasova = 0;
            bool nerijeseno = false;

            foreach (var knjiga in brojGlasova)
            {
                if (knjiga.Value > maxGlasova)
                {
                    maxGlasova = knjiga.Value;
                    pobjednik = knjiga.Key;
                    nerijeseno = false;
                }
                else if (knjiga.Value == maxGlasova)
                {
                    nerijeseno = true;
                }
            }

            if (nerijeseno)
                return null;

            return pobjednik;
        }
    }
}