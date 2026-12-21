using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalniKlubCitalaca.Services
{
    // Code tuning 3 - Jamming: izdvajanje ocjena knjige, sabiranje i globalna suma spojeni su u jedan prolaz, bez pomoćne liste.
    public partial class OcjenaService
    {
        public double ProsjecnaOcjena3(int knjigaId, bool ponderisano = false, int pragPouzdanosti = 0)
        {
            if (knjigaId <= 0 || pragPouzdanosti < 0)
                throw new ArgumentOutOfRangeException(nameof(knjigaId), "Id knjige mora biti pozitivan, a prag ne smije biti negativan.");

            double suma = 0;
            double sumaTezina = 0;
            double globalnaSuma = 0;
            int n = 0;

            if (ponderisano)
            {
                foreach (var o in _ocjene)
                {
                    globalnaSuma += o.Value;

                    if (o.Key.KnjigaId == knjigaId)
                    {
                        int broj = _brojOcjenaPoKorisniku[o.Key.KorisnikId];

                        double tezina = 1;
                        if (broj >= 10)
                            tezina = 1.5;
                        else if (broj >= 5)
                            tezina = 1.25;

                        suma += o.Value * tezina;
                        sumaTezina += tezina;
                        n++;
                    }
                }
            }
            else
            {
                foreach (var o in _ocjene)
                {
                    globalnaSuma += o.Value;

                    if (o.Key.KnjigaId == knjigaId)
                    {
                        suma += o.Value;
                        sumaTezina += 1;
                        n++;
                    }
                }
            }

            if (n == 0)
                return 0;

            double prosjek = suma / sumaTezina;

            if (n < pragPouzdanosti)
            {
                double globalniProsjek = globalnaSuma / _ocjene.Count;
                prosjek = (n * prosjek + (pragPouzdanosti - n) * globalniProsjek) / pragPouzdanosti;
            }

            return Math.Round(prosjek, 1);
        }
    }
}
