# Advent of Code

My [Advent of Code](https://adventofcode.com/) solutions in C#.

## Layout

Each year is its own console project, listed in `AdventOfCode.slnx`.

| Year | Project |
| ---- | ------- |
| 2026 | [`2026/`](2026/) |

## Running

Requires the .NET 11 SDK.

```
dotnet run --project 2026
```

This runs every puzzle in the project and prints each one's answers under its name.

## Adding a day

Add a class that implements `IPuzzle` to the year's project, for example `2026/Day4.cs`:

```csharp
namespace Y2026;

public sealed class Day4 : IPuzzle
{
    public string Name => "Day 4";

    public void Solve()
    {
        // ...
    }
}
```

`Program.cs` finds all `IPuzzle` implementations by reflection, so there is nothing to register.
