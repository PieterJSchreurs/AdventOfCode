var inputPath = Path.Combine(AppContext.BaseDirectory, "input.txt");
var inputCharacters = File.ReadAllText(inputPath);
var charInput =  inputCharacters.ToCharArray();

// Part 2 sorting
Array.Sort(charInput, customSorting);

// Sorting and counting steps
char[] defaultOrder = ['r', 'o', 'y', 'g', 'b', 'v'];
var previousChar = defaultOrder[0];
var sum = 0;

foreach (var c in charInput)
{
    var currentIndex = defaultOrder.IndexOf(c);
    var previousIndex = defaultOrder.IndexOf(previousChar);
    if (previousIndex >= currentIndex)
    {
        sum += defaultOrder.Length - previousIndex;
        sum += currentIndex;
    }
    else
    {
        sum += Math.Abs(currentIndex - previousIndex);
    }

    previousChar = c;
}

Console.WriteLine(sum);
Console.ReadLine();

static int customSorting(char x, char y)
{
    char[] defaultOrder = ['r', 'o', 'y', 'g', 'b', 'v'];
    char[] mostSkipsOrder = ['r', 'v', 'b', 'g', 'y', 'o'];
    return mostSkipsOrder.IndexOf(x).CompareTo(mostSkipsOrder.IndexOf(y));
}