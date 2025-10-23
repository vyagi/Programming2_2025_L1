Car opel = new Car("Opel", "Insignia", 55, 6.5);

Console.WriteLine(opel.Odometer);
Console.WriteLine(opel.FuelLevel);

opel.AddFuel(10);

Console.WriteLine(opel.Odometer);
Console.WriteLine(opel.FuelLevel);

opel.Drive(50);

Console.WriteLine(opel.Odometer);
Console.WriteLine(opel.FuelLevel);

public class Car
{
    private string _brand;
    private string _model;
    private int _tankCapacity;
    private double _fuelConsumption;

    private double _fuelLevel;
    private double _odometer;

    public Car(string brand, string model, int tankCapacity, double fuelConsumption)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentNullException("Brand cannot be null or empty",nameof(brand));

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentNullException("Model cannot be null or empty", nameof(model));

        if (tankCapacity < 1 || tankCapacity > 500)
            throw new ArgumentOutOfRangeException(nameof(tankCapacity), "The tank capacity must be between 1 and 500");

        if (fuelConsumption <= 0)
            throw new ArgumentOutOfRangeException(nameof(fuelConsumption), "The fuel consumption must be positive");

        _brand = brand;
        _model = model;
        _tankCapacity = tankCapacity;
        _fuelConsumption = fuelConsumption;
    }

    public void AddFuel(double fuel)
    {
        if(fuel < 0)
            throw new ArgumentException("Fuel amount must be positive", nameof(fuel));

        if (_fuelLevel + fuel > _tankCapacity)
            _fuelLevel = _tankCapacity;
        else
            _fuelLevel += fuel;
    }

    public void Drive(int distance)
    {
        var maximumDistance = _fuelLevel / _fuelConsumption * 100;
        if (distance <= maximumDistance)
        {
            _fuelLevel -= distance * _fuelConsumption / 100;
            _odometer += distance;
        }
        else 
        {
            _fuelLevel = 0;
            _odometer += maximumDistance;
        }
    }

    public string Brand => _brand;
    public string Model => _model;
    public int FuelLevel => (int)_fuelLevel;
    public int Odometer => (int)_odometer;
}


//Student firstStudent = new Student("00001", "Bob Bean", 20, "Polish");

//Console.WriteLine(firstStudent.FullName);
//firstStudent.FullName = "Bob Bond";
//Console.WriteLine(firstStudent.Id);
//Console.WriteLine(firstStudent.Nationality);
//Console.WriteLine(firstStudent.Age);
