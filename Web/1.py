class Book:
    def __init__(self, name, author, pages_full):
        self.name: str = name
        self.author: str = author
        self.pages_full: int = pages_full
        self.pages_read: int = 0

    def read(self, pages: int) -> None:
        if self.pages_read + pages > self.pages_full:
            self.pages_read = self.pages_full
            print(f'Ты прочел красава "{self.name}"!')
        else:
            self.pages_read += pages
            print(f"Прочитано ещё {pages} стр. (всего {self.pages_read}/{self.pages_full})")

    def __str__(self) -> str:
        return f"{self.name} — {self.author}, {self.pages_read}/{self.pages_full} стр."

def main():
    f1 = Book("Искусство войны", "Сунь Цзы", 223)
    print(f1)

    f1.read(50)
    print(f1)

    f1.read(200)
    print(f1)

if __name__ == "__main__":
    main()
