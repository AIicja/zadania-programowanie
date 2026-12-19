using System;

namespace BasenApp
{
    public class Szafka
    {
        public int Numer { get; }
        public bool Zajeta { get; private set; }

        public Szafka(int numer)
        {
            Numer = numer;
            Zajeta = false;
        }

        public void Zajmij()
        {
            if (Zajeta)
                throw new InvalidOperationException("Szafka jest już zajęta");
            Zajeta = true;
        }

        public void Zwolnij()
        {
            Zajeta = false;
        }
    }
}
