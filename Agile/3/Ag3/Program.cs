class Athlete
{
    public string Name;
    public double PersonalBest;

    public Athlete(string name, double personalBest)
    {
        Name = name;
        PersonalBest = personalBest;
    }
}

class Sprinter : Athlete
{
    public int Distance;

    public Sprinter(string name, double personalBest, int distance)
        : base(name, personalBest)
    {
        Distance = distance;
    }

    public void ImprovePerformance()
    {
        double improvement = Distance <= 100 ? 0.05 : 0.1;
        PersonalBest -= improvement;
        Console.WriteLine($"{Name} теперь бежит {Distance}м за {PersonalBest:F2} сек.");
    }
}

class Jumper : Athlete
{
    public string Category;

    public Jumper(string name, double personalBest, string category)
        : base(name, personalBest)
    {
        Category = category;
    }

    public void ImprovePerformance()
    {
        double improvement = Category == "длина" ? 0.1 :
                             Category == "высота" ? 0.05 : 0.15;

        PersonalBest += improvement;
        Console.WriteLine($"{Name} теперь прыгает в {Category} на {PersonalBest:F2} м.");
    }
}

class Program
{
    static void Main()
    {
        Sprinter sprinter = new Sprinter("Усэйн Болт", 9.58, 100);
        Jumper jumper = new Jumper("Хавьер Сотомайор", 2.45, "высота");

        sprinter.ImprovePerformance();
        jumper.ImprovePerformance();
    }
}
