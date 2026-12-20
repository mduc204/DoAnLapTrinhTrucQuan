using System.Text.RegularExpressions;

namespace DoAnLapTrinhTrucQuan.Models;

internal record TableArea(int Id, string Name)
{
    // Reserve S for the garden, then continue with T, U, ..., Z, AA, AB...
    private const string FloorLetters = "ABCDEFGHIJKLMNOPQRTUVWXYZ";
    private static readonly Regex FloorPattern = new(@"^(?:Tầng|Tang)\s*([0-9]+)$", RegexOptions.IgnoreCase);

    public static string NormalizeName(string input)
    {
        string name = Regex.Replace(input.Trim().Normalize(), @"\s+", " ");
        var floor = FloorPattern.Match(name);
        if (floor.Success)
        {
            if (!int.TryParse(floor.Groups[1].Value, out int number) || number < 1)
                throw new InvalidOperationException("Số tầng phải là số nguyên dương.");
            return $"Tầng {number}";
        }
        if (name.Equals("Sân vườn", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("San vuon", StringComparison.OrdinalIgnoreCase)) return "Sân vườn";
        return name;
    }

    public string Prefix
    {
        get
        {
            var name = NormalizeName(Name);
            if (name == "Sân vườn") return "S";
            var floor = FloorPattern.Match(name);
            if (!floor.Success) return $"K{Id}-";
            int number = int.Parse(floor.Groups[1].Value);
            string prefix = "";
            while (number > 0)
            {
                number--;
                prefix = FloorLetters[number % FloorLetters.Length] + prefix;
                number /= FloorLetters.Length;
            }
            return prefix;
        }
    }

    public override string ToString() => Name;
}
