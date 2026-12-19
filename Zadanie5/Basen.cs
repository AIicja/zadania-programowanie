using System;
using System.Collections.Generic;

namespace BasenApp
{
    public class Basen
    {
        private readonly List<Szafka> szafki = new List<Szafka>();
        private readonly List<Karnet> karnety = new List<Karnet>();
        private readonly List<Wizyta> wizyty = new List<Wizyta>();

        public string Nazwa { get; }
        public IReadOnlyList<Karnet> Karnety => karnety.AsReadOnly();
        public IReadOnlyList<Wizyta> Wizyty => wizyty.AsReadOnly();

        public Basen(string nazwa, int liczbaSzafek)
        {
            if (string.IsNullOrWhiteSpace(nazwa))
                throw new ArgumentException("Nazwa nie może być pusta");
            if (liczbaSzafek <= 0)
                throw new ArgumentException("Liczba szafek musi być dodatnia");

            Nazwa = nazwa;
            for (int numer = 1; numer <= liczbaSzafek; numer++)
            {
                szafki.Add(new Szafka(numer));
            }
        }

        public void DodajKarnet(Karnet karnet)
        {
            foreach (Karnet k in karnety)
            {
                if (k.Numer == karnet.Numer)
                    throw new ArgumentException("Karnet o takim numerze już istnieje");
            }
            karnety.Add(karnet);
        }

        public Wizyta Wejscie(int numerKarnetu)
        {
            Karnet karnet = ZnajdzKarnet(numerKarnetu);
            if (!karnet.CzyMoznaWejsc())
                throw new InvalidOperationException("Karnet jest nieopłacony lub wykorzystany");
            if (CzyJestNaBasenie(numerKarnetu))
                throw new InvalidOperationException("Ten karnet jest już używany na basenie");

            Wizyta wizyta = new Wizyta(wizyty.Count + 1, karnet, ZnajdzWolnaSzafke());
            wizyty.Add(wizyta);
            return wizyta;
        }

        public int PoliczWolneSzafki()
        {
            int wolne = 0;
            foreach (Szafka szafka in szafki)
            {
                if (!szafka.Zajeta)
                    wolne++;
            }
            return wolne;
        }

        private bool CzyJestNaBasenie(int numerKarnetu)
        {
            foreach (Wizyta wizyta in wizyty)
            {
                if (wizyta.Karnet.Numer == numerKarnetu && !wizyta.Zakonczona)
                    return true;
            }
            return false;
        }

        private Karnet ZnajdzKarnet(int numer)
        {
            foreach (Karnet karnet in karnety)
            {
                if (karnet.Numer == numer)
                    return karnet;
            }
            throw new ArgumentException("Nie ma karnetu o podanym numerze");
        }

        private Szafka ZnajdzWolnaSzafke()
        {
            foreach (Szafka szafka in szafki)
            {
                if (!szafka.Zajeta)
                    return szafka;
            }
            throw new InvalidOperationException("Brak wolnych szafek");
        }
    }
}
