namespace AKDEMIC.INDICATORS.Report.LaurassiaReports.ReportModels
{
    public class QuantityOfAllActivitiesByCareerIdAndCourseId
    {
        public string CareerName { get; set; }
        public string CourseName { get; set; }
        public string SectionCode { get; set; }
        public string TeachersName { get; set; }
        public int QuantityOfForums { get; set; }
        public int QuantityOfExams { get; set; }
        public int QuantityOfUnits { get; set; }
        public int QuantityOfHomeworks { get; set; }
        public int QuantityOfReadings { get; set; }
    }
}