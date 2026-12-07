var inputPath = Path.Combine(AppContext.BaseDirectory, "input.txt");
var inputCharacters = File.ReadAllLines(inputPath);
var inputArray = inputCharacters.Select(x => x.ToCharArray()).ToArray();
var indexesOfTrees = new List<(int,int)>();

// Create coordinates of trees
for (int i = 0; i < inputArray.Length; i++)
{
    for (int j = 0; j < inputArray[i].Length; j++)
    {
        if (inputArray[i][j] == '#')
        {
            indexesOfTrees.Add((i,j));
            Console.WriteLine($"{i} {j}");
        }
    }
}

// Part 1
// var amountOfSquares = 0;
// var otherPoints = new List<(int, int)>(indexesOfTrees);
// foreach (var point in indexesOfTrees)
// {
//     otherPoints.Remove(point);
//     foreach (var otherPoint in otherPoints)
//     {
//         var xDiff = point.Item2 - otherPoint.Item2;
//         var yDiff = point.Item1 - otherPoint.Item1;
//
//         // At least same row
//         if (yDiff == 0)
//         {
//             // Check if other 2 exist
//             if (indexesOfTrees.Contains((point.Item1 + xDiff, point.Item2)) &&
//                 indexesOfTrees.Contains((otherPoint.Item1 + xDiff, otherPoint.Item2)))
//             {
//                 amountOfSquares++;
//             }
//         }
//     }
// }

// Part 2
var amountOfSquares = 0;
var otherPoints = new List<(int, int)>(indexesOfTrees);
foreach (var point in indexesOfTrees)
{
    otherPoints.Remove(point);
    foreach (var otherPoint in otherPoints)
    {
        var yDiff = otherPoint.Item2 - point.Item2;
        var xDiff = otherPoint.Item1 - point.Item1;

         // At least same row
         if (xDiff == 0)
         {
             // Check if other 2 exist
             if (indexesOfTrees.Contains((point.Item1 - yDiff, point.Item2)) &&
                 indexesOfTrees.Contains((otherPoint.Item1 - yDiff, otherPoint.Item2)))
             {
                 amountOfSquares++;
             }
         }
         else
         {
             var pointC = (point.Item1 + yDiff, point.Item2 - xDiff);
             var pointD = (point.Item1 + yDiff + xDiff, point.Item2 + yDiff - xDiff);
            // Console.WriteLine("Point: " + point + $" with x diff {xDiff}, y diff {yDiff} " + otherPoint + pointC + pointD);
             if (otherPoints.Contains(pointC) &&
                 otherPoints.Contains(pointD))
             {
                 amountOfSquares++;
             }
         }
    }
}

Console.WriteLine(amountOfSquares);
Console.ReadLine();