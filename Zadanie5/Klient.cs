using System;

namespace BasenApp
{
    public class Klient
    {
        public int Id { get; }
        public string Imie { get; }
        public string Telefon { get; private set; }

        public Klient(int id, string imie, string telefon)
        {
            if (string.IsNullOrWhiteSpace(imie))
                throw new ArgumentException("Imię nie może być puste");

            Id = id;
            Imie = imie;
            Telefon = SprawdzTelefon(telefon);
        }

        public void ZmienTelefon(string nowyTelefon)
        {
            Telefon = SprawdzTelefon(nowyTelefon);
        }

        private static string SprawdzTelefon(string telefon)
        {
            if (string.IsNullOrWhiteSpace(telefon) || telefon.Length != 9)
                throw new ArgumentException("Telefon musi mieć 9 cyfr");
            foreach (char znak in telefon)
            {
                if (!char.IsDigit(znak))
                    throw new ArgumentException("Telefon musi mieć 9 cyfr");
            }
            return telefon;
        }
    }
}
