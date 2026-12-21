using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalniKlubCitalaca.Services
{
    // Refaktoring 2 - nivo metode: svaka odgovornost izdvojena u svoju privatnu metodu.
    public partial class OcjenaService
    {
        // Povezani podaci koji se uvijek koriste zajedno.
        private readonly record struct ZbirOcjena(double Suma, double SumaTezina, double GlobalnaSuma, int Broj);

        public double ProsjecnaOcjenaRefaktoring2(int knjigaId, bool ponderisano = false, int pragPouzdanosti = 0)
        {
            ProvjeriParametre(knjigaId, pragPouzdanosti);

            ZbirOcjena zbir = ponderisano ? SaberiPonderisano(knjigaId) : SaberiObicno(knjigaId);
            if (zbir.Broj == 0)
                return 0;

            return Math.Round(IzracunajProsjek(zbir, pragPouzdanosti), BrojDecimala);
        }

        private static void ProvjeriParametre(int knjigaId, int pragPouzdanosti)
        {
            if (knjigaId <= 0 || pragPouzdanosti < 0)
                throw new ArgumentOutOfRangeException(nameof(knjigaId), "Id knjige mora biti pozitivan, a prag ne smije biti negativan.");
        }

        private static double OdrediTezinu(int iskustvoKorisnika)
        {
            if (iskustvoKorisnika >= PragVeteran) return TezinaVeteran;
            if (iskustvoKorisnika >= PragIskusan) return TezinaIskusan;
            return TezinaPocetnik;
        }

        private double IzracunajProsjek(ZbirOcjena zbir, int pragPouzdanosti)
        {
            double prosjek = zbir.Suma / zbir.SumaTezina;
            if (zbir.Broj >= pragPouzdanosti)
                return prosjek;

            double globalniProsjek = zbir.GlobalnaSuma / _ocjene.Count;
            int brojNedostajucih = pragPouzdanosti - zbir.Broj;
            return (zbir.Broj * prosjek + brojNedostajucih * globalniProsjek) / pragPouzdanosti;
        }

        private ZbirOcjena SaberiPonderisano(int knjigaId)
        {
            double suma = 0, sumaTezina = 0, globalnaSuma = 0;
            int brojOcjena = 0;

            foreach (var ocjena in _ocjene)
            {
                globalnaSuma += ocjena.Value;
                if (ocjena.Key.KnjigaId == knjigaId)
                {
                    double tezina = OdrediTezinu(_brojOcjenaPoKorisniku[ocjena.Key.KorisnikId]);
                    suma += ocjena.Value * tezina;
                    sumaTezina += tezina;
                    brojOcjena++;
                }
            }

            return new ZbirOcjena(suma, sumaTezina, globalnaSuma, brojOcjena);
        }

        private ZbirOcjena SaberiObicno(int knjigaId)
        {
            double suma = 0, sumaTezina = 0, globalnaSuma = 0;
            int brojOcjena = 0;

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

            return new ZbirOcjena(suma, sumaTezina, globalnaSuma, brojOcjena);
        }
    }
}
