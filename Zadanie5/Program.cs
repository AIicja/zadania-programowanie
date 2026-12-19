using System;

namespace BasenApp
{
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Basen basen = new Basen("Basen Miejski", 2);
            Kasa kasa = new Kasa(new CennikZwykly());
            Kasa kasaWakacyjna = new Kasa(new CennikWakacyjny());

            Klient ola = new Klient(1, "Ola", "500100200");
            Klient marek = new Klient(2, "Marek", "500300400");
            Klient ewa = new Klient(3, "Ewa", "500500600");

            Karnet karnet1 = new KarnetCzasowy(101, ola, 60, 100);
            Karnet karnet2 = new KarnetNaWejscia(102, marek, 90, 5);
            Karnet karnet3 = new KarnetOpen(103, ewa, 150);
            basen.DodajKarnet(karnet1);
            basen.DodajKarnet(karnet2);
            basen.DodajKarnet(karnet3);

            Console.WriteLine(basen.Nazwa);
            Console.WriteLine($"Wolne szafki: {basen.PoliczWolneSzafki()}");

            Console.WriteLine();
            SprobujWejsc(basen, 101);

            Console.WriteLine();
            Console.WriteLine($"Sprzedaż karnetu 101: {kasa.Sprzedaj(karnet1):0.##} zł");
            Console.WriteLine($"Sprzedaż karnetu 102: {kasa.Sprzedaj(karnet2):0.##} zł");
            Console.WriteLine($"Sprzedaż karnetu 103 w wakacje: {kasaWakacyjna.Sprzedaj(karnet3):0.##} zł");

            Console.WriteLine();
            Wizyta wizyta1 = basen.Wejscie(101);
            WypiszWejscie(wizyta1);
            Wizyta wizyta2 = basen.Wejscie(102);
            WypiszWejscie(wizyta2);
            SprobujWejsc(basen, 103);

            Console.WriteLine();
            wizyta1.Zakoncz(120);
            WypiszWyjscie(wizyta1);
            Wizyta wizyta3 = basen.Wejscie(103);
            WypiszWejscie(wizyta3);
            wizyta2.Zakoncz(120);
            WypiszWyjscie(wizyta2);
            wizyta3.Zakoncz(120);
            WypiszWyjscie(wizyta3);

            Console.WriteLine();
            Console.WriteLine("Stan karnetów:");
            foreach (Karnet karnet in basen.Karnety)
            {
                Console.WriteLine($"{karnet.Numer}, {karnet.Klient.Imie}: {karnet.Opis()}");
            }
            SprobujWejsc(basen, 101);
            Console.WriteLine($"Wolne szafki: {basen.PoliczWolneSzafki()}");
            Console.WriteLine($"Utarg ze sprzedaży karnetów: {kasa.Utarg + kasaWakacyjna.Utarg:0.##} zł");
        }

        private static void SprobujWejsc(Basen basen, int numerKarnetu)
        {
            try
            {
                WypiszWejscie(basen.Wejscie(numerKarnetu));
            }
            catch (InvalidOperationException blad)
            {
                Console.WriteLine($"Karnet {numerKarnetu}, brak wejścia: {blad.Message}");
            }
        }

        private static void WypiszWejscie(Wizyta wizyta)
        {
            Console.WriteLine($"Wejście nr {wizyta.Id}: {wizyta.Karnet.Klient.Imie}, szafka {wizyta.Szafka.Numer}");
        }

        private static void WypiszWyjscie(Wizyta wizyta)
        {
            Console.WriteLine($"Wyjście nr {wizyta.Id}: {wizyta.Karnet.Klient.Imie}, {wizyta.Minuty} min, dopłata {wizyta.Doplata:0.##} zł");
        }
    }
}
