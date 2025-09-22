using System;

class Athlete
{
    public string AthleteName { get; set; }
    public double PersonalBest { get; set; }

    public Athlete(string name, double personalBest)
    {
        AthleteName = name;
        PersonalBest = personalBest;
    }

    public virtual void ImprovePerformance()
    {
        Console.WriteLine($"{AthleteName} улучшает результат.");
    }

    public override string ToString()
    {
        return $"{AthleteName}, личный лучший результат: {PersonalBest}";
    }
}

class Sprinter : Athlete
{
    public int SprintDistance { get; set; }

    public Sprinter(string name, double personalBest, int distance)
        : base(name, personalBest)
    {
        SprintDistance = distance;
    }

    public override void ImprovePerformance()
    {
        double improvementFactor = SprintDistance <= 100 ? 0.05 : 0.1;
        PersonalBest -= improvementFactor;
        Console.WriteLine($"{AthleteName} улучшил результат на дистанции {SprintDistance}м! Новый результат: {PersonalBest:F2} сек.");
    }
}

class Jumper : Athlete
{
    public string JumpCategory { get; set; }

    public Jumper(string name, double personalBest, string category)
        : base(name, personalBest)
    {
        JumpCategory = category;
    }

    public override void ImprovePerformance()
    {
        double improvement = 0;

        switch (JumpCategory.ToLower())
        {
            case "длина":
                improvement = 0.1;
                break;
            case "высота":
                improvement = 0.05;
                break;
            case "тройной":
                improvement = 0.15;
                break;
            default:
                improvement = 0.08;
                break;
        }

        PersonalBest += improvement;
        Console.WriteLine($"{AthleteName} улучшил результат в категории прыжков ({JumpCategory}) Новый результат: {PersonalBest:F2} м.");
    }
}

class Program
{
    static void Main()
    {
        Sprinter sprinter = new Sprinter("Усэйн Болт", 9.58, 100);
        Jumper jumper = new Jumper("Хавьер Сотомайор", 2.45, "высота");

        Console.WriteLine(sprinter);
        Console.WriteLine(jumper);

        sprinter.ImprovePerformance();
        jumper.ImprovePerformance();

        Console.WriteLine(sprinter);
        Console.WriteLine(jumper);
    }
}
