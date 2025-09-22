using System;

class Employee
{
    public string Position { get; set; }
    public double Salary { get; set; }
    public int Experience { get; set; }

    public Employee(string position, double salary, int experience)
    {
        Position = position;
        Salary = salary;
        Experience = experience;
    }

    public void IncreaseExperience()
    {
        Experience += 1;
        Salary *= 1.1;
    }

    public override string ToString()
    {
        return $"Должность: {Position}, Зарплата: {Salary:F2} руб., Стаж: {Experience} лет";
    }
}

class Program
{
    static void Main()
    {
        Employee employee = new Employee("Депутат", 6000000, 2);

        Console.WriteLine("Исходные данные");
        Console.WriteLine(employee.ToString());

        Console.WriteLine("\nПовышаем опыт 3 раза");
        for (int i = 0; i < 3; i++)
        {
            employee.IncreaseExperience();
            Console.WriteLine(employee.ToString());
        }
    }
}
