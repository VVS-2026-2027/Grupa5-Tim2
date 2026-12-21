using System;
using DigitalniKlubCitalaca.Services;

namespace DigitalniKlubCitalaca.Tests.Lejla
{
    // Autorica: Lejla Bajrić
    // Regresijski testovi: svaka verzija nakon code tuninga i refaktoringa mora vratiti isto što i početna metoda.
    [TestClass]
    public class ProsjecnaOcjenaVerzijeTests
    {
        private static double Pozovi(OcjenaService servis, string verzija, int knjigaId, bool ponderisano, int prag) => verzija switch
        {
            "Tuning1" => servis.ProsjecnaOcjena1(knjigaId, ponderisano, prag),
            "Tuning2" => servis.ProsjecnaOcjena2(knjigaId, ponderisano, prag),
            "Tuning3" => servis.ProsjecnaOcjena3(knjigaId, ponderisano, prag),
            "Refaktoring1" => servis.ProsjecnaOcjenaRefaktoring1(knjigaId, ponderisano, prag),
            "Refaktoring2" => servis.ProsjecnaOcjenaRefaktoring2(knjigaId, ponderisano, prag),
            "Refaktoring3" => servis.ProsjecnaOcjenaRefaktoring3(knjigaId, ponderisano, prag),
            _ => throw new ArgumentException("Nepoznata verzija", nameof(verzija))
        };

        // 30 korisnika sa 1 do 15 ocjena, 20 knjiga (postoje sve tri težine)
        private static OcjenaService NapuniServis()
        {
            var servis = new OcjenaService();
            for (int korisnik = 1; korisnik <= 30; korisnik++)
                for (int i = 0; i < 1 + korisnik % 15; i++)
                    servis.Ocijeni(korisnik, (korisnik * 7 + i) % 20 + 1, 1 + (korisnik + i) % 5);
            return servis;
        }

        private static void UporediSaPocetnom(OcjenaService servis, string verzija)
        {
            foreach (bool ponderisano in new[] { false, true })
                foreach (int prag in new[] { 0, 5, 12, 100 })
                    for (int knjiga = 1; knjiga <= 21; knjiga++) // knjiga 21 nema ocjena
                        Assert.AreEqual(
                            servis.ProsjecnaOcjena(knjiga, ponderisano, prag),
                            Pozovi(servis, verzija, knjiga, ponderisano, prag),
                            0.0001,
                            $"{verzija}: knjiga {knjiga}, ponderisano {ponderisano}, prag {prag}");
        }

        [DataTestMethod]
        [DataRow("Tuning1")]
        [DataRow("Tuning2")]
        [DataRow("Tuning3")]
        [DataRow("Refaktoring1")]
        [DataRow("Refaktoring2")]
        [DataRow("Refaktoring3")]
        public void Verzija_IstiPodaci_VracaIstoKaoPocetnaMetoda(string verzija)
        {
            UporediSaPocetnom(NapuniServis(), verzija);
        }

        [DataTestMethod]
        [DataRow("Tuning1")]
        [DataRow("Tuning2")]
        [DataRow("Tuning3")]
        [DataRow("Refaktoring1")]
        [DataRow("Refaktoring2")]
        [DataRow("Refaktoring3")]
        public void Verzija_NeispravniParametri_BacaIzuzetak(string verzija)
        {
            var servis = new OcjenaService();

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Pozovi(servis, verzija, 0, false, 0));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Pozovi(servis, verzija, 10, false, -1));
        }

        // Izmjena postojeće ocjene ne smije povećati broj ocjena u indeksu (težina mora ostati 1).
        [DataTestMethod]
        [DataRow("Tuning2")]
        [DataRow("Tuning3")]
        [DataRow("Refaktoring3")]
        public void Verzija_KorisnikVisePutaMijenjaOcjenu_IndeksSeNePovecava(string verzija)
        {
            var servis = new OcjenaService();
            for (int i = 0; i < 12; i++)
                servis.Ocijeni(1, 10, 5);
            servis.Ocijeni(2, 10, 2);

            Assert.AreEqual(3.5, Pozovi(servis, verzija, 10, true, 0), 0.0001);
        }
    }
}
