namespace AKDEMIC.INDICATORS.Report.IntranetReports.ReportModels
{
    public class QuantityOfAllPassingStudentsByTermIdAndFacultyId
    {
        public string TermName { get; set; }
        public string FacultyName { get; set; }
        public string CareerName { get; set; }
        public int ApprovedStudents { get; set; }
        public int DisapprovedStudents { get; set; }
    }
}