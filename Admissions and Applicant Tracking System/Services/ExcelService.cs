using ClosedXML.Excel;
using Admissions_and_Applicant_Tracking_System.Models;

namespace Admissions_and_Applicant_Tracking_System.Services;

public static class ExcelService
{
    private static readonly string[] MainHeaders =
    {
        "№ п/п", "Категория абитуриента", "Средний балл аттестата", "СНИЛС абитуриента",
        "Форма обучения", "Основа обучения", "Базовое образование",
        "Дополнительное образование", "Оригинал в личном деле", "Внесена плата за обучение",
        "Специальность №1 в заявлении", "Специальность №2 в заявлении"
    };

    private static readonly string[] BudgetHeaders =
        { "№ п/п", "Категория", "Средний балл аттестата", "СНИЛС", "Форма обучения", "Основа обучения" };

    private static readonly string[] CommercialHeaders =
        { "№ п/п", "СНИЛС", "Средний балл аттестата за 9 классов", "Основа обучения" };

    public static void SaveApplicants(string path, IEnumerable<Applicant> list)
    {
        using var wb = NewWorkbook();
        var ws = wb.Worksheets.Add("Лист1");
        WriteHeader(ws, 1, MainHeaders);
        int r = 2;
        foreach (var a in list)
        {
            ws.Cell(r, 1).Value = r - 1;
            ws.Cell(r, 2).Value = a.Category;
            ws.Cell(r, 3).Value = (double)a.Score;
            ws.Cell(r, 3).Style.NumberFormat.Format = "0.0000";
            ws.Cell(r, 4).Value = a.Snils;
            ws.Cell(r, 5).Value = a.Form;
            ws.Cell(r, 6).Value = a.Basis;
            ws.Cell(r, 7).Value = a.BaseEdu;
            ws.Cell(r, 8).Value = a.ExtraEdu;
            ws.Cell(r, 9).Value = a.HasOriginal ? "Да" : "";
            ws.Cell(r, 10).Value = a.HasPaid ? "Да" : "";
            ws.Cell(r, 11).Value = a.Spec1;
            ws.Cell(r, 12).Value = a.Spec2;
            r++;
        }
        Finish(ws, 1, r - 1, MainHeaders.Length);
        wb.SaveAs(path);
    }

    public static (List<Applicant> Items, List<string> Errors) LoadApplicants(string path)
    {
        var items = new List<Applicant>();
        var errors = new List<string>();
        using var wb = new XLWorkbook(path);
        var ws = wb.Worksheet(1);
        int last = ws.LastRowUsed()?.RowNumber() ?? 0;
        int first = ws.Cell(1, 1).GetString().Contains('№') || ws.Cell(1, 1).GetString().Contains("п/п") ? 2 : 1;
        var seen = new HashSet<string>();

        for (int r = first; r <= last; r++)
        {
            if (ws.Row(r).IsEmpty()) continue;

            var snils = Rules.NormalizeSnils(ws.Cell(r, 4).GetString());
            if (snils is null) { errors.Add($"Строка {r}: некорректный СНИЛС"); continue; }
            if (!seen.Add(snils)) { errors.Add($"Строка {r}: повторяющийся СНИЛС {snils}"); continue; }
            if (!TryReadScore(ws.Cell(r, 3), out var score)) { errors.Add($"Строка {r}: средний балл вне диапазона 3–5 или не число"); continue; }

            var form = Rules.MatchFrom(ws.Cell(r, 5).GetString(), AppState.StudyForms);
            var basis = Rules.MatchFrom(ws.Cell(r, 6).GetString(), AppState.StudyBases);
            var spec1 = Rules.MatchSpecialty(ws.Cell(r, 11).GetString());
            var spec2 = Rules.MatchSpecialty(ws.Cell(r, 12).GetString()) ?? "";
            var category = ws.Cell(r, 2).GetString().Trim();

            if (form is null) { errors.Add($"Строка {r}: не распознана форма обучения"); continue; }
            if (basis is null) { errors.Add($"Строка {r}: не распознана основа обучения"); continue; }
            if (spec1 is null) { errors.Add($"Строка {r}: не распознана специальность №1"); continue; }
            if (!Rules.IsValidCategory(category)) { errors.Add($"Строка {r}: некорректная категория"); continue; }

            items.Add(new Applicant
            {
                Category = category,
                Score = score,
                Snils = snils,
                Form = form,
                Basis = basis,
                BaseEdu = ws.Cell(r, 7).GetString().Trim(),
                ExtraEdu = ws.Cell(r, 8).GetString().Trim(),
                HasOriginal = IsYes(ws.Cell(r, 9)),
                HasPaid = IsYes(ws.Cell(r, 10)),
                Spec1 = spec1,
                Spec2 = spec2 == spec1 ? "" : spec2
            });
        }
        return (items, errors);
    }

    public static void SaveBudget(string path, string spec, IEnumerable<RecommendedRow> rows)
    {
        using var wb = NewWorkbook();
        var ws = wb.Worksheets.Add("Лист1");
        WriteTitle(ws, 1, spec, BudgetHeaders.Length);
        WriteHeader(ws, 2, BudgetHeaders);
        int r = 3;
        foreach (var x in rows)
        {
            ws.Cell(r, 1).Value = x.Number;
            ws.Cell(r, 2).Value = x.Category;
            ws.Cell(r, 3).Value = (double)x.Score;
            ws.Cell(r, 3).Style.NumberFormat.Format = "0.0000";
            ws.Cell(r, 4).Value = x.Snils;
            ws.Cell(r, 5).Value = x.Form;
            ws.Cell(r, 6).Value = x.Basis;
            r++;
        }
        Finish(ws, 2, r - 1, BudgetHeaders.Length);
        wb.SaveAs(path);
    }

    public static void SaveCommercial(string path, IEnumerable<RecommendedRow> rows)
    {
        using var wb = NewWorkbook();
        var ws = wb.Worksheets.Add("Лист1");
        var all = rows.ToList();
        int r = 1;
        foreach (var spec in AppState.Specialties)
        {
            var block = all.Where(x => x.Spec == spec).ToList();
            if (block.Count == 0) continue;
            WriteTitle(ws, r, spec, CommercialHeaders.Length);
            WriteHeader(ws, r + 1, CommercialHeaders);
            int start = r + 1;
            r += 2;
            foreach (var x in block)
            {
                ws.Cell(r, 1).Value = x.Number;
                ws.Cell(r, 2).Value = x.Snils;
                ws.Cell(r, 3).Value = (double)x.Score;
                ws.Cell(r, 3).Style.NumberFormat.Format = "0.0000";
                ws.Cell(r, 4).Value = x.Basis;
                r++;
            }
            var range = ws.Range(start, 1, r - 1, CommercialHeaders.Length);
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            r++;
        }
        ws.Columns().AdjustToContents();
        ws.Column(1).Width = 8;
        wb.SaveAs(path);
    }

    public static (List<RecommendedRow> Rows, bool IsBudget, int Skipped) LoadRecommended(string path)
    {
        var rows = new List<RecommendedRow>();
        bool? isBudget = null;
        string spec = "";
        int skipped = 0;
        using var wb = new XLWorkbook(path);
        var ws = wb.Worksheet(1);
        int last = ws.LastRowUsed()?.RowNumber() ?? 0;

        for (int r = 1; r <= last; r++)
        {
            if (ws.Row(r).IsEmpty()) continue;
            var first = ws.Cell(r, 1).GetString().Trim();

            if (first.StartsWith("№"))
            {
                var text = string.Join("|", Enumerable.Range(1, 8).Select(c => ws.Cell(r, c).GetString()));
                isBudget = text.Contains("Категория", StringComparison.OrdinalIgnoreCase)
                           || text.Contains("Форма обучения", StringComparison.OrdinalIgnoreCase);
                continue;
            }

            var match = Rules.MatchSpecialty(first);
            if (match is not null && ws.Cell(r, 2).IsEmpty())
            {
                spec = match;
                continue;
            }

            if (isBudget is null) continue;

            if (isBudget.Value)
            {
                var snils = Rules.NormalizeSnils(ws.Cell(r, 4).GetString());
                if (snils is null || !TryReadScore(ws.Cell(r, 3), out var sc)) { skipped++; continue; }
                rows.Add(new RecommendedRow
                {
                    Spec = spec,
                    Category = ws.Cell(r, 2).GetString().Trim(),
                    Score = sc,
                    Snils = snils,
                    Form = Rules.MatchFrom(ws.Cell(r, 5).GetString(), AppState.StudyForms) ?? "",
                    Basis = Rules.MatchFrom(ws.Cell(r, 6).GetString(), AppState.StudyBases) ?? Rules.Budget
                });
            }
            else
            {
                var snils = Rules.NormalizeSnils(ws.Cell(r, 2).GetString());
                if (snils is null || !TryReadScore(ws.Cell(r, 3), out var sc)) { skipped++; continue; }
                rows.Add(new RecommendedRow
                {
                    Spec = spec,
                    Score = sc,
                    Snils = snils,
                    Basis = Rules.MatchFrom(ws.Cell(r, 4).GetString(), AppState.StudyBases) ?? Rules.Commercial
                });
            }
        }

        if (isBudget is null)
            throw new InvalidDataException("Файл не похож на список рекомендованных к зачислению (не найдена строка заголовков).");

        foreach (var g in rows.GroupBy(x => x.Spec))
        {
            int n = 1;
            foreach (var x in g) x.Number = n++;
        }
        return (rows, isBudget.Value, skipped);
    }

    private static XLWorkbook NewWorkbook()
    {
        var wb = new XLWorkbook();
        wb.Style.Font.FontName = "Times New Roman";
        return wb;
    }

    private static bool IsYes(IXLCell c) => c.GetString().Trim().Equals("Да", StringComparison.OrdinalIgnoreCase);

    private static bool TryReadScore(IXLCell c, out decimal score)
    {
        score = 0;
        if (c.DataType == XLDataType.Number)
        {
            var v = Math.Round((decimal)c.GetDouble(), 4);
            if (v < 3m || v > 5m) return false;
            score = v;
            return true;
        }
        return Rules.TryParseScore(c.GetString(), out score);
    }

    private static void WriteTitle(IXLWorksheet ws, int row, string title, int cols)
    {
        var rng = ws.Range(row, 1, row, cols);
        rng.Merge();
        ws.Cell(row, 1).Value = title;
        rng.Style.Font.Bold = true;
        rng.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        rng.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        rng.Style.Alignment.WrapText = true;
    }

    private static void WriteHeader(IXLWorksheet ws, int row, string[] headers)
    {
        for (int i = 0; i < headers.Length; i++) ws.Cell(row, i + 1).Value = headers[i];
        var rng = ws.Range(row, 1, row, headers.Length);
        rng.Style.Font.Bold = true;
        rng.Style.Fill.BackgroundColor = XLColor.LightGray;
        rng.Style.Alignment.WrapText = true;
        rng.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        rng.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
    }

    private static void Finish(IXLWorksheet ws, int headerRow, int lastRow, int cols)
    {
        var rng = ws.Range(headerRow, 1, Math.Max(lastRow, headerRow), cols);
        rng.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        rng.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        ws.Columns().AdjustToContents();
        for (int c = 1; c <= cols; c++)
            if (ws.Column(c).Width > 45) ws.Column(c).Width = 45;
        ws.Row(headerRow).Style.Alignment.WrapText = true;
    }
}
