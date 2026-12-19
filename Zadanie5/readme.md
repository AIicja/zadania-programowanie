# Basen publiczny

Projekt z programowania obiektowego, aplikacja konsolowa w C#.

## 1. O czym jest aplikacja

Program obsługuje publiczny basen:
- klient kupuje karnet w kasie,
- przy wejściu basen sprawdza karnet i daje wolną szafkę,
- przy wyjściu wizyta jest rozliczana i szafka się zwalnia,
- za zbyt długi pobyt może być dopłata.

Uruchomienie: `dotnet run` (.NET 8 lub nowszy). Dane są przykładowe, a czas pobytu podaje się w minutach.

## 2. Klasy

**Klient** - dane osoby.
Ma: Id, Imie, Telefon. Robi: ZmienTelefon().

**Karnet** - klasa abstrakcyjna, baza dla karnetów.
Ma: Numer, Klient, Cena, Oplacony. Robi: OznaczJakoOplacony(), CzyMoznaWejsc(), RozliczWizyte(), Opis().

**KarnetCzasowy** - pula minut, potem 0,50 zł za minutę.
Ma: PozostaleMinuty.

**KarnetNaWejscia** - wejścia po 90 minut, potem 0,30 zł za minutę.
Ma: PozostaleWejscia.

**KarnetOpen** - bez limitu i bez dopłat.

**Szafka** - wolna albo zajęta.
Ma: Numer, Zajeta. Robi: Zajmij(), Zwolnij().

**Wizyta** - jeden pobyt na basenie.
Ma: Id, Karnet, Szafka, Zakonczona, Minuty, Doplata. Robi: Zakoncz().

**ICennik** - interfejs do liczenia ceny.
Robi: ObliczCene().

**CennikZwykly, CennikWakacyjny** - zwykła cena albo 20% taniej.

**Kasa** - sprzedaż karnetów.
Ma: Utarg. Robi: Sprzedaj().

**Basen** - szafki, karnety i wizyty w jednym miejscu.
Ma: Nazwa, Karnety, Wizyty. Robi: DodajKarnet(), Wejscie(), PoliczWolneSzafki().

**Program** - przykładowe dane i wypisywanie wyników.

## 3. Relacje

- Karnet ma klienta: właściwość, przekazany w konstruktorze.
- Wizyta ma karnet i szafkę: asocjacja.
- Basen ma szafki: kompozycja, basen sam je tworzy.
- Basen ma listę karnetów: agregacja, karnety powstają poza nim.
- Basen ma listę wizyt: kolekcja.
- Trzy karnety i klasa Karnet: dziedziczenie.
- Dwa cenniki i ICennik: realizacja interfejsu.
- Kasa dostaje cennik w konstruktorze: wstrzykiwanie zależności.
- Kasa używa karnetu w metodzie Sprzedaj(): parametr metody.
- Wejscie() szuka karnetu po numerze: identyfikator.

## 4. Zasady OOP

- **Enkapsulacja:** minut, wejść i stanu szafki nie da się zmienić spoza klasy, bo mają private set. Konstruktory sprawdzają dane.
- **Dziedziczenie:** KarnetCzasowy, KarnetNaWejscia i KarnetOpen są rodzajami karnetu, więc dziedziczą po klasie Karnet.
- **Polimorfizm:** Wizyta wywołuje RozliczWizyte() i nie sprawdza rodzaju karnetu. Za 120 minut wychodzi 10 zł, 9 zł albo 0 zł dopłaty.
- **Abstrakcja:** Karnet i ICennik mówią, co trzeba zrobić, a konkretne klasy robią to po swojemu.

## 5. Użycie AI

Kod i opis powstały z pomocą AI (Claude).
