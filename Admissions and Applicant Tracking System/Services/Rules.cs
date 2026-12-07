using System.Globalization;
using System.Text.RegularExpressions;
using Admissions_and_Applicant_Tracking_System.Models;

namespace Admissions_and_Applicant_Tracking_System.Services;

public static class Rules
{
    private static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");
    private static readonly Regex ScoreRx = new(@"^\d(,\d{1,4})?$", RegexOptions.Compiled);
    private static readonly Regex CategoryRx = new(@"^[\p{L}\s\-.,()«»""']*$", RegexOptions.Compiled);

    public static string Budget => AppState.StudyBases[0];
    public static string Commercial => AppState.StudyBases[1];

    public static bool TryParseScore(string? text, out decimal score)
    {
        score = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var t = text.Trim().Replace('.', ',');
        if (!ScoreRx.IsMatch(t)) return false;
        if (!decimal.TryParse(t, NumberStyles.Number, Ru, out var v)) return false;
        v = Math.Round(v, 4);
        if (v < 3m || v > 5m) return false;
        score = v;
        return true;
    }

    public static string FormatScore(decimal score) => score.ToString("0.0000", Ru);

    public static string? NormalizeSnils(string? text)
    {
        if (text is null) return null;
        var d = new string(text.Where(char.IsDigit).ToArray());
        if (d.Length != 11) return null;
        return $"{d[..3]}-{d[3..6]}-{d[6..9]} {d[9..]}";
    }

    public static bool IsValidCategory(string? text) => string.IsNullOrWhiteSpace(text) || CategoryRx.IsMatch(text);

    public static string? MatchSpecialty(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var code = text.Trim().Split(' ')[0];
        return AppState.Specialties.FirstOrDefault(s => s.StartsWith(code + " ", StringComparison.Ordinal));
    }

    public static string? MatchFrom(string? text, IEnumerable<string> options)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var t = text.Trim();
        return options.FirstOrDefault(o => o.Equals(t, StringComparison.OrdinalIgnoreCase))
               ?? options.FirstOrDefault(o => o.StartsWith(t.Split(' ')[0], StringComparison.OrdinalIgnoreCase));
    }
}
