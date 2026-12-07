using System.Reflection;
using Y2026;

var puzzles = Assembly.GetExecutingAssembly()
    .GetTypes()
    .Where(t => typeof(IPuzzle).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
    .Select(Activator.CreateInstance)
    .OfType<IPuzzle>()
    .ToArray();

if (puzzles is null or [])
{
    Console.WriteLine("No puzzles found");
    return;
}

foreach (var puzzle in puzzles)
{
    Console.WriteLine("\r\n" + puzzle.Name);
    puzzle.Solve();
}

