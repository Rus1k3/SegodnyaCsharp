class Shape:
    def square(self):
        pass

class Square(Shape):
    def __init__(self, side_length):
        if side_length <= 0:
            raise ValueError("Сторона квадрата должна быть положительной")
        self.side_length = side_length

    def square(self):
        return self.side_length ** 2

class Triangle(Shape):
    def __init__(self, base, height):
        if base <= 0 or height <= 0:
            raise ValueError("Основание и высота треугольника должны быть положительными")
        self.base = base
        self.height = height

    def square(self):
        return 0.5 * self.base * self.height

if __name__ == "__main__":
    try:
        sq = Square(5)
        tr = Triangle(10, 6)

        print(f"Площадь квадрата со стороной {sq.side_length} = {sq.square()}")
        print(f"Площадь треугольника с основанием {tr.base} и высотой {tr.height} = {tr.square()}")
        bad_sq = Square(-3)

    except ValueError as e:
        print("Ошибка:", e)
