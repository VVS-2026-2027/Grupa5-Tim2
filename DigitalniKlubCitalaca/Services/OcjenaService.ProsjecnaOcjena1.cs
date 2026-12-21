using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalniKlubCitalaca.Services
{
    // Code tuning 1 - Unswitching: uslov "ponderisano" se ne mijenja tokom petlje, pa je izvučen ispred nje.
    public partial class OcjenaService
    {
        public double ProsjecnaOcjena1(int knjigaId, bool ponderisano = false, int pragPouzdanosti = 0)
        {
            if (knjigaId <= 0 || pragPouzdanosti < 0)
                throw new ArgumentOutOfRangeException(nameof(knjigaId), "Id knjige mora biti pozitivan, a prag ne smije biti negativan.");

            var ocjeneKnjige = _ocjene.Where(o => o.Key.KnjigaId == knjigaId).ToList();
            if (ocjeneKnjige.Count == 0)
                return 0;

            double suma = 0;
            double sumaTezina = 0;

            if (ponderisano)
            {
                foreach (var o in ocjeneKnjige)
                {
                    int broj = 0;
                    foreach (var x in _ocjene)
                    {
                        if (x.Key.KorisnikId == o.Key.KorisnikId)
                            broj++;
                    }

                    double tezina = 1;
                    if (broj >= 10)
                        tezina = 1.5;
                    else if (broj >= 5)
                        tezina = 1.25;

                    suma += o.Value * tezina;
                    sumaTezina += tezina;
                }
            }
            else
            {
                foreach (var o in ocjeneKnjige)
                    suma += o.Value;

                sumaTezina = ocjeneKnjige.Count;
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
    }
}
