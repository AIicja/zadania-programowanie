using System;

namespace BasenApp
{
    public class Kasa
    {
        private readonly ICennik cennik;

        public decimal Utarg { get; private set; }

        public Kasa(ICennik cennik)
        {
            if (cennik == null)
                throw new ArgumentNullException(nameof(cennik));
            this.cennik = cennik;
        }

        public decimal Sprzedaj(Karnet karnet)
        {
            karnet.OznaczJakoOplacony();
            decimal kwota = cennik.ObliczCene(karnet);
            Utarg += kwota;
            return kwota;
        }
    }
}
