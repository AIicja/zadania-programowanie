from datetime import date


class Animal:
    def __init__(self, name, species, age):
        self.name = name
        self.species = species
        self.age = age
        self.is_adopted = False
        self.caretaker = None

    def display_info(self):
        caretaker = self.caretaker.name if self.caretaker else "brak"
        status = "adoptowany" if self.is_adopted else "do adopcji"
        print(f"Zwierzak: {self.name} ({self.species}), Wiek: {self.age} lat, Opiekun: {caretaker}, Status: {status}")


class Volunteer:
    def __init__(self, name, phone):
        self.name = name
        self.phone = phone
        self.animals = []

    def assign_animal(self, animal):
        self.animals.append(animal)
        animal.caretaker = self

    def display_info(self):
        print(f"Wolontariusz: {self.name}, Telefon: {self.phone}, Liczba podopiecznych: {len(self.animals)}")


class Adoption:
    def __init__(self, animal, adopter_name, adoption_date):
        self.animal = animal
        self.adopter_name = adopter_name
        self.adoption_date = adoption_date

    def process(self):
        if self.animal.is_adopted:
            print(f"{self.animal.name} jest juz adoptowany")
            return False
        self.animal.is_adopted = True
        print(f"{self.adopter_name} adoptowal {self.animal.name} dnia {self.adoption_date.strftime('%d.%m.%Y')}")
        return True


if __name__ == "__main__":
    animals = []
    burek = Animal("Burek", "Pies", 10)
    filemon = Animal("Filemon", "Kot", 3)
    reksio = Animal("Reksio", "Pies", 5)
    animals.append(burek)
    animals.append(filemon)
    animals.append(reksio)

    anna = Volunteer("Anna Kowalska", "123-456-789")
    anna.assign_animal(burek)
    anna.assign_animal(filemon)

    for animal in animals:
        animal.display_info()
    anna.display_info()

    adoption1 = Adoption(filemon, "Tomasz Nowak", date(2026, 12, 4))
    adoption1.process()

    adoption2 = Adoption(filemon, "Jan Kowalski", date(2026, 12, 5))
    adoption2.process()

    for animal in animals:
        animal.display_info()
