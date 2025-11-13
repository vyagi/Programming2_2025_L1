using LinqPractice;

var musicians = MusicData.Musicians;

//Using Distinct, GroupBy, Any and All

var allAliveWithGivenLetter = musicians
    .GroupBy(x => x.Name[0])
    .Where(x => x.All(y => y.DateOfDeath == null));


foreach (var m in allAliveWithGivenLetter)
{
    Console.WriteLine(m.Key);
    foreach (var musician in m)
        Console.WriteLine(musician.Name + " " + musician.DateOfDeath);
}


//Retrieving specific elements from the collection 

//Task 3
//var firstWithFishing = musicians
//    .FirstOrDefault(x => x.Hobbies.Contains("Programming"));

//if (firstWithFishing != null)
//    Console.WriteLine(firstWithFishing.Name);
//else
//    Console.WriteLine("No musician who likes programming");


//Projection, ordering and filtration

//Task 31 (modified a bit)

//var wierdQuery = musicians
//    .Where(x => x.Hobbies.Sum(y => y.Length) > 20)
//    .OrderBy(x => x.Hobbies.Sum(y => y.Length));

//foreach (var m in wierdQuery)
//{
//    Console.WriteLine(m.Name);
//    foreach (var item in m.Hobbies)
//        Console.WriteLine(item);
//    Console.WriteLine();
//}

//var namesOfGuitaristsFromOldest = musicians
//    .Where(x => x.Instruments.Any(y => y.Contains("Guitar")))  // (*)
//    //.Where(x => x.Instruments.Contains("Guitar"))  //old
//    .OrderByDescending(x => x.BirthDate)
//    .Select(x => x.Name);

//foreach (var name in namesOfGuitaristsFromOldest)
//    Console.WriteLine(name);

//Task 3
//var namesOfTaller180 = musicians
//    .Where(x => x.Height > 180)
//    .Select(x => x.Name);

//foreach (var name in namesOfTaller180)
//    Console.WriteLine(name);

//Task 13
//var fromOldest = musicians
//    .OrderBy(x => x.BirthDate)
//    .ThenBy(x => x.Name);

//foreach (var musician in fromOldest)
//    Console.WriteLine(musician);


//Task 6
//var names = musicians.Select(x => x.Name);

//foreach (var name in names)
//    Console.WriteLine(name);

//Basic Linq features

//Task 4
//var maximumInstrumentNumber =
//    musicians.Max(x => x.Instruments.Count);
//Console.WriteLine(maximumInstrumentNumber);

//Task 7
//var averageNumberOfInstruments =
//    musicians.Average(x => x.Instruments.Count);
//Console.WriteLine(averageNumberOfInstruments);

//Task 3
//var averageHeight = musicians.Average(x=>x.Height);
//Console.WriteLine(averageHeight);

//Task 2
//var lowestHeight = musicians.Min(x=>x.Height);
//Console.WriteLine(lowestHeight);


//Task 1
//var numberOfMusicians = musicians.Count();
//Console.WriteLine(numberOfMusicians);