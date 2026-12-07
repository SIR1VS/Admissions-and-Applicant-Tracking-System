namespace Admissions_and_Applicant_Tracking_System.Models;

public class Applicant
{
    public string Snils { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Score { get; set; }
    public string Form { get; set; } = "";
    public string Basis { get; set; } = "";
    public string BaseEdu { get; set; } = "";
    public string ExtraEdu { get; set; } = "";
    public bool HasOriginal { get; set; }
    public bool HasPaid { get; set; }
    public string Spec1 { get; set; } = "";
    public string Spec2 { get; set; } = "";
}
