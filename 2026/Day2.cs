using System.Text;

namespace Y2026;

public sealed class Day2 : IPuzzle
{
    public string Name => "Day 2";

    private const string _instr = "roygbv";
    private const string _input = "bbvrgrbgogrbvrbgbrrbgogbvgbvrgvgbvrgovboggrovvvgvrgvrvogrrrbvgrbrggbbvbrgbgvvrrogvvobvgggrbogvvvbororobvgggbgbgrogvrgvvggbbvvbrggbgvgvggbovgbrrvrgrgggrgbrgbgbgobvbvvbbbbgbvgvrrrgrgrgrbggobbgbgvbvgrbgbrbvrovvvvbroobgvbbogovgroogbvgrvrgggvrroobgvbbgvorgvgogbobgobvvgoggrbrgbrgbgbbgogbvgrobbbvgvvgvrgbrbgbgvggrrbrovgggbrbvrgborrggvbbvbgbvrgvbvrbgggbrovgbobbvgrvbboggrrrbbrborovogvrrbororgvbrbobgovbbbvrbogvbogvgvbrorbbrbbggrogggbrgobbrggoogrogvrbvvrgvgvgggbvovobrvggvggbrbggrvboorbborbbggbrgggvgvgbogbbrogvbrggvrogrvvgvgbbvovgrgbgbgvvgvrvrbbrggbgvbbvbbbrbvborrbvvrgbrorbvvrvggboogbrvorbbovbgrrggbrvogvgvggbvbvgorggggrvrvvogbvorgvgbgggvggrgovbvgrvboovgovbbgorgovgbgoboggrvvvbgbvvvvvbbogvrbrvogrbrgvggrrrgbvgbbgrgbbggbrbgvrbgorbvbvgvgbbobrbbbobgvvvogvvvrbrgvvbgbbgogrgrgggvrrogbrbrrrbrrgbvrvbvrvovbvgbbbbgggggvbgbvgrgbbvbvgrgvrovvgvrggvvgvboborbrbobgbrbggbvrvgogbbgggvbvbvbbbrggbggvbrvbgrrbvgvgbgoogbgrrgrgrvrrvgrbbbggvvbbobobvvoobrrvvvvbrbbogrvoobogbgorvbgrbgbvbgvvvobrbbgvgborrobrrgbbrogvorggborbrgvogvrobv";
    
    private static int Walk(ReadOnlySpan<char> commands)
    {
        int pos = 0, dist = 0;

        foreach (char cmd in commands)
        {
            while (true)
            {
                if (++pos >= _instr.Length) pos = 0;
                ++dist;

                if (cmd == _instr[pos]) break;
            }
        }

        return dist;
    }

    private static void AppendCountCharacters(StringBuilder sb, ReadOnlySpan<char> commands, int idx)
    {
        int count = commands.Count(_instr[idx]);
        for (int i = 0; i < count; ++i) {
            sb.Append(_instr[idx]);
        }
    }

    private static string WorstSort(ReadOnlySpan<char> commands)
    {
        if (_instr.Length == 0) return string.Empty;

        var sb = new StringBuilder(commands.Length);

        AppendCountCharacters(sb, commands, 0);

        for (int i = _instr.Length - 1; i != 0; --i) {
            AppendCountCharacters(sb, commands, i);
        }

        return sb.ToString();
    }

    public void Solve()
    {
        int distNow = Walk(_input);
        Console.WriteLine($"Answer 1: {distNow}");

        int distWorst = Walk(WorstSort(_input));
        Console.WriteLine($"Answer 2: {distWorst}");
    }
}