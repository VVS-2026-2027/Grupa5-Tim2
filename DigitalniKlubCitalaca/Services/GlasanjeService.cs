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

        public int BrojGlasova(int knjigaId) => _glasovi.Count(g => g.KnjigaId == knjigaId);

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
    }
}