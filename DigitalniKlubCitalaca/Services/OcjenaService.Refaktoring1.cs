using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalniKlubCitalaca.Services
{
    // Refaktoring 1 - nivo podataka: imenovane konstante, jasniji nazivi varijabli i posredna varijabla.
    public partial class OcjenaService
    {
        private const int PragIskusan = 5;
        private const int PragVeteran = 10;
        private const double TezinaPocetnik = 1;
        private const double TezinaIskusan = 1.25;
        private const double TezinaVeteran = 1.5;
        private const int BrojDecimala = 1;

        public double ProsjecnaOcjenaRefaktoring1(int knjigaId, bool ponderisano = false, int pragPouzdanosti = 0)
        {
            if (knjigaId <= 0 || pragPouzdanosti < 0)
                throw new ArgumentOutOfRangeException(nameof(knjigaId), "Id knjige mora biti pozitivan, a prag ne smije biti negativan.");

            double suma = 0;
            double sumaTezina = 0;
            double globalnaSuma = 0;
            int brojOcjena = 0;

            if (ponderisano)
            {
                foreach (var ocjena in _ocjene)
                {
                    globalnaSuma += ocjena.Value;

                    if (ocjena.Key.KnjigaId == knjigaId)
                    {
                        int iskustvoKorisnika = _brojOcjenaPoKorisniku[ocjena.Key.KorisnikId];

                        double tezina = TezinaPocetnik;
                        if (iskustvoKorisnika >= PragVeteran)
                            tezina = TezinaVeteran;
                        else if (iskustvoKorisnika >= PragIskusan)
                            tezina = TezinaIskusan;

                        suma += ocjena.Value * tezina;
                        sumaTezina += tezina;
                        brojOcjena++;
                    }
                }
            }
            else
            {
                foreach (var ocjena in _ocjene)
                {
                    globalnaSuma += ocjena.Value;

                    if (ocjena.Key.KnjigaId == knjigaId)
                    {
                        suma += ocjena.Value;
                        sumaTezina += TezinaPocetnik;
                        brojOcjena++;
                    }
                }
            }

            if (brojOcjena == 0)
                return 0;

            double prosjek = suma / sumaTezina;

            if (brojOcjena < pragPouzdanosti)
            {
                double globalniProsjek = globalnaSuma / _ocjene.Count;
                int brojNedostajucih = pragPouzdanosti - brojOcjena;
                prosjek = (brojOcjena * prosjek + brojNedostajucih * globalniProsjek) / pragPouzdanosti;
            }

            return Math.Round(prosjek, BrojDecimala);
        }
    }
}
