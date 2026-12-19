using System;

namespace BasenApp
{
    public abstract class Karnet
    {
        public int Numer { get; }
        public Klient Klient { get; }
        public decimal Cena { get; }
        public bool Oplacony { get; private set; }

        protected Karnet(int numer, Klient klient, decimal cena)
        {
            if (klient == null)
                throw new ArgumentNullException(nameof(klient));
            if (cena <= 0)
                throw new ArgumentException("Cena musi być dodatnia");

            Numer = numer;
            Klient = klient;
            Cena = cena;
        }

        public void OznaczJakoOplacony()
        {
            if (Oplacony)
                throw new InvalidOperationException("Karnet jest już opłacony");
            Oplacony = true;
        }

        public abstract bool CzyMoznaWejsc();
        public abstract decimal RozliczWizyte(int minuty);
        public abstract string Opis();
    }

    public class KarnetCzasowy : Karnet
    {
        private const decimal DoplataZaMinute = 0.50m;

        public int PozostaleMinuty { get; private set; }

        public KarnetCzasowy(int numer, Klient klient, decimal cena, int minuty)
            : base(numer, klient, cena)
        {
            if (minuty <= 0)
                throw new ArgumentException("Liczba minut musi być dodatnia");
            PozostaleMinuty = minuty;
        }

        public override bool CzyMoznaWejsc()
        {
            return Oplacony && PozostaleMinuty > 0;
        }

        public override decimal RozliczWizyte(int minuty)
        {
            if (minuty <= PozostaleMinuty)
            {
                PozostaleMinuty -= minuty;
                return 0;
            }

            int nadmiar = minuty - PozostaleMinuty;
            PozostaleMinuty = 0;
            return nadmiar * DoplataZaMinute;
        }

        public override string Opis()
        {
            return $"czasowy, pozostało minut: {PozostaleMinuty}";
        }
    }

    public class KarnetNaWejscia : Karnet
    {
        private const int LimitMinut = 90;
        private const decimal DoplataZaMinute = 0.30m;

        public int PozostaleWejscia { get; private set; }

        public KarnetNaWejscia(int numer, Klient klient, decimal cena, int wejscia)
            : base(numer, klient, cena)
        {
            if (wejscia <= 0)
                throw new ArgumentException("Liczba wejść musi być dodatnia");
            PozostaleWejscia = wejscia;
        }

        public override bool CzyMoznaWejsc()
        {
            return Oplacony && PozostaleWejscia > 0;
        }

        public override decimal RozliczWizyte(int minuty)
        {
            PozostaleWejscia--;
            if (minuty <= LimitMinut)
                return 0;
            return (minuty - LimitMinut) * DoplataZaMinute;
        }

        public override string Opis()
        {
            return $"na wejścia, pozostało wejść: {PozostaleWejscia}";
        }
    }

    public class KarnetOpen : Karnet
    {
        public KarnetOpen(int numer, Klient klient, decimal cena)
            : base(numer, klient, cena)
        {
        }

        public override bool CzyMoznaWejsc()
        {
            return Oplacony;
        }

        public override decimal RozliczWizyte(int minuty)
        {
            return 0;
        }

        public override string Opis()
        {
            return "open, bez limitu";
        }
    }
}
