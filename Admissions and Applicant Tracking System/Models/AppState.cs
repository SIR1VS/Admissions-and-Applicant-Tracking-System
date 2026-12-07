namespace Admissions_and_Applicant_Tracking_System.Models;

public static class AppState
{
    public static List<Applicant> Applicants { get; } = new();
    public static string? CurrentFilePath { get; set; }

    public static readonly string[] Specialties =
    {
        "09.02.11 Разработка и управление программным обеспечением",
        "38.02.01 Экономика и бухгалтерский учёт (по отраслям)",
        "15.02.16 Технология машиностроения",
        "15.02.17 Монтаж, техническое обслуживание, эксплуатация и ремонт промышленного оборудования (по отраслям)"
    };

    public static readonly string[] StudyForms =
    {
        "Очная форма обучения",
        "Заочная форма обучения"
    };

    public static readonly string[] StudyBases =
    {
        "Бюджетное финансирование",
        "Коммерческое финансирование"
    };
}
