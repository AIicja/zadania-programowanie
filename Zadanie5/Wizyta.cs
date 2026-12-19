using System;

namespace BasenApp
{
    public class Wizyta
    {
        public int Id { get; }
        public Karnet Karnet { get; }
        public Szafka Szafka { get; }
        public bool Zakonczona { get; private set; }
        public int Minuty { get; private set; }
        public decimal Doplata { get; private set; }

        public Wizyta(int id, Karnet karnet, Szafka szafka)
        {
            if (karnet == null)
                throw new ArgumentNullException(nameof(karnet));
            if (szafka == null)
                throw new ArgumentNullException(nameof(szafka));

            Id = id;
            Karnet = karnet;
            Szafka = szafka;
            Szafka.Zajmij();
        }

        public void Zakoncz(int minuty)
        {
            if (Zakonczona)
                throw new InvalidOperationException("Wizyta jest już zakończona");
            if (minuty <= 0)
                throw new ArgumentException("Czas wizyty musi być dodatni");

            Minuty = minuty;
            Doplata = Karnet.RozliczWizyte(minuty);
            Szafka.Zwolnij();
            Zakonczona = true;
        }
    }
}
