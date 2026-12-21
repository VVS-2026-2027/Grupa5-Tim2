using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalniKlubCitalaca.Services
{
    // Refaktoring 3 (konačna verzija) - dvije slične metode sabiranja objedinjene parametrom, bez dupliranog koda.
    public partial class OcjenaService
    {
        public double ProsjecnaOcjenaRefaktoring3(int knjigaId, bool ponderisano = false, int pragPouzdanosti = 0)
        {
            ProvjeriParametre(knjigaId, pragPouzdanosti);

            ZbirOcjena zbir = SaberiOcjene(knjigaId, ponderisano);
            if (zbir.Broj == 0)
                return 0;

            return Math.Round(IzracunajProsjek(zbir, pragPouzdanosti), BrojDecimala);
        }

        private ZbirOcjena SaberiOcjene(int knjigaId, bool ponderisano)
        {
            double suma = 0, sumaTezina = 0, globalnaSuma = 0;
            int brojOcjena = 0;

            foreach (var ocjena in _ocjene)
            {
                globalnaSuma += ocjena.Value;
                if (ocjena.Key.KnjigaId == knjigaId)
                {
                    double tezina = ponderisano ? OdrediTezinu(_brojOcjenaPoKorisniku[ocjena.Key.KorisnikId]) : TezinaPocetnik;
                    suma += ocjena.Value * tezina;
                    sumaTezina += tezina;
                    brojOcjena++;
                }
            }

            return new ZbirOcjena(suma, sumaTezina, globalnaSuma, brojOcjena);
        }
    }
}
