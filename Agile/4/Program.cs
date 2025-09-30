class Sensor
{
    public string Id { get; set; }
    public bool Active { get; private set; }

    public Sensor(string id) => Id = string.IsNullOrWhiteSpace(id) ? throw new ArgumentException() : id;

    public void Activate() => Active = true;
    public void Deactivate() => Active = false;
    public string Info() => $"{Id} / Active: {Active}";
    public virtual double Read() => Active ? 0.0 : double.NaN;
}

class Thermometer : Sensor
{
    public double Celsius { get; private set; }
    public Thermometer(string id) : base(id) { }
    public void SetCelsius(double c) => Celsius = c;
    public override double Read() => Active ? Celsius : double.NaN;
}

class Hygrometer : Sensor
{
    public double Humidity { get; private set; }
    public Hygrometer(string id) : base(id) { }
    public void SetHumidity(double h) => Humidity = h;
}

class SmartHygrometer : Hygrometer
{
    public double Calibration { get; private set; }
    public SmartHygrometer(string id) : base(id) { }
    public void Calibrate(double delta) => Calibration = delta;
    public override double Read() => Active ? Humidity + Calibration : double.NaN;
}


class Program
{
    static void Main()
    {
        var t = new Thermometer("T1");
        t.SetCelsius(22.3);
        t.Activate();
        Console.WriteLine(t.Info());
        Console.WriteLine("Temp: " + t.Read());

        var h = new SmartHygrometer("H1");
        h.SetHumidity(60);
        h.Calibrate(5);
        h.Activate();
        Console.WriteLine(h.Info());
        Console.WriteLine("Humidity: " + h.Read());
    }
}
