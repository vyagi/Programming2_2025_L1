//Task 10
var numbers = new List<int>();

for (var i = 0; i < 4; i++)
{
    Console.WriteLine($"Enter number no {i + 1}");
    numbers.Add(int.Parse(Console.ReadLine()));
}

var sum = 0;

for (var i = 0; i < numbers.Count; i++)
{
    sum += numbers[i];
}

var average = 1.0 * sum / numbers.Count;

Console.WriteLine($"Sum is {sum} and average is {average}");

//int[] numbers = new int[6];

//for (int i = 0; i < numbers.Length; i++)
//{
//    Console.WriteLine($"Enter number no {i+1}");
//    numbers[i] = int.Parse(Console.ReadLine());
//}

//int sum = 0;

//for (int i = 0; i < numbers.Length; i++)
//{
//    sum += numbers[i];
//}

//double average = 1.0 * sum / numbers.Length;

//Console.WriteLine($"Sum is {sum} and average is {average}");

//a
//Console.WriteLine("Enter number no 1");
//int a = int.Parse(Console.ReadLine());

//Console.WriteLine("Enter number no 2");
//int b = int.Parse(Console.ReadLine());

//Console.WriteLine("Enter number no 3");
//int c = int.Parse(Console.ReadLine());

//Console.WriteLine("Enter number no 4");
//int d = int.Parse(Console.ReadLine());

//int sum = a + b + c + d;
//double average = sum / 4.0;

//Console.WriteLine($"Sum is {sum} and average is {average}");

//Task 8
//Console.WriteLine("What is the side a?");
//double a = double.Parse(Console.ReadLine());

//Console.WriteLine("What is the side b?");
//double b = double.Parse(Console.ReadLine());

//Console.WriteLine("What is the side c?");
//double c = double.Parse(Console.ReadLine());

//double perimeter = a + b + c;

//double s = perimeter / 2;

//double area = Math.Sqrt(s * (s-a) * (s-b) * (s-c));
//Console.WriteLine($"Area: {area}, perimeter: {perimeter}");

//Task 5
//Console.WriteLine("What is the radius?");

//double radius = double.Parse(Console.ReadLine());

//double area = Math.PI * radius * radius;

//Console.WriteLine($"The area is {area}");

//Task 4
//string name = Console.ReadLine();
//Console.WriteLine("Hello " + name);


//Task 3
//string name = "Marcin";
//a
//Console.Write("Hello ");
//Console.Write(name);

//b   (avoid)
//Console.WriteLine("Hello " + name);

//c
//Console.WriteLine(string.Format("Hello {0}",name));

//d  recommended !!!
//Console.WriteLine($"Hello {name}");

//Task 2
//string name = "Marcin";
//Console.WriteLine(name);

//Task 1
//Console.WriteLine("Hello");