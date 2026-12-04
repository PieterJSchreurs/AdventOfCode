var inputPath = Path.Combine(AppContext.BaseDirectory, "Input.txt");
var inputFile = File.ReadAllLines(inputPath);
var allNumbers = inputFile.Select(int.Parse).ToArray();

allNumbers.Sort();

List<(int,int)> numbersHowMany = new List<(int, int)>();

var previousNumber = 0;
var howManyNumbers = 0;

foreach(var number in allNumbers) {
    if (number == previousNumber)
    {
        howManyNumbers++;
    }
    else
    {
        numbersHowMany.Add(new ValueTuple<int, int>(howManyNumbers, previousNumber));
        previousNumber = number;
        howManyNumbers = 0;
    }
}

// Part 1
// numbersHowMany.Sort((x,y) => y.Item1.CompareTo(x.Item1));

// Part 2
numbersHowMany.Sort((x,y) => x.Item1.CompareTo(y.Item1));

var subset = numbersHowMany[1..4];
foreach (var i in subset)
{
    Console.WriteLine($"{i.Item2} is used {i.Item1} times");
}
int sum = 1;

foreach (var number in subset)
{
    sum *= number.Item2;
}

Console.WriteLine(sum);

Console.ReadKey();