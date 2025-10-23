public class Student
{
    private string _id;
    private string _fullName;
    private int _age;
    private string _nationality;

    public Student(string id, string fullName, int age, string nationality) 
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentNullException("Id cannot be null or empty", nameof(id));

        if (id.Length != 5)
            throw new ArgumentException("Id must be exactly 5 digits long", nameof(id));

        if (id.Any(x => x < '0' || x > '9')) //trust me
            throw new ArgumentException("Id must contain only digits", nameof(id));

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentNullException("Name cannot be null or empty", nameof(fullName));

        if (!fullName.Contains(" "))
            throw new ArgumentException("Name should include first name and last name", nameof(fullName));

        if(age < 16)
            throw new ArgumentException("Age must be at least 16", nameof(age));

        if (nationality != "Polish" && nationality != "Ukrainian" && nationality != "Indian")
            throw new ArgumentException("Nationality can be Polish, Ukrainian or Indian", nameof(nationality));

        _id = id;
        _fullName = fullName;
        _age = age;
        _nationality = nationality;
    }

    public string Id => _id;
    public int Age => _age;
    public string Nationality => _nationality;

    public string FullName
    {
        get => _fullName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException("Name cannot be null or empty", nameof(value));

            if (!value.Contains(" "))
                throw new ArgumentException("Name should include first name and last name", nameof(value));

            _fullName = value;
        }
    }
}