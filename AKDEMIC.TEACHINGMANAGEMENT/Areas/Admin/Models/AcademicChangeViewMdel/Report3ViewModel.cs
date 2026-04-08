using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicChangeViewMdel
{
    public class Report3ViewModel
    {
        public string HeaderText { get; set; }
        public string Cycle { get; set; }
        public int Year { get; set; }
        public List<Report3Row> List { get; set; }
        public string image { get; set; }
        public string Faculty { get;  set; }
        public string Career { get;  set; }
        public string Term { get; set; }
        public string AcademicDepartment { get; set; }
        public string Curriculum { get; set; }
    }

    public class Report3Row
    {
        public string Teacher { get; set; }
        public string Category { get; set; }
        public string Grade { get; set; }
        public string Condition { get; set; }
        public string Course { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string CourseArea{ get; set; }
        public string AcademicDepartment { get; set; }
        public string Cycle { get; set; }
        public double HT { get; set; }
        public double HP { get; set; }
        public double HS { get; set; }
        public double HV { get; set; }
        public string Group { get; set; }
        public double TotalHours { get; set; }
        public string Turn { get;  set; }
        public int NumberStudents { get;  set; }
        public int ClassRoom { get;  set; }
        public string CareerCode { get; set; }
        public string ClassRoomName{ get; set; }
        public decimal Credits { get;  set; }

        public string Monday { get; set; }
        public string Tuesday { get; set; }
        public string Wednesday { get; set; }
        public string Thursday { get; set; }
        public string Friday { get; set; }
        public string Saturday { get; set; }

        public int SessionTypeMonday { get; set; }
        public int SessionTypeTuesday { get; set; }
        public int SessionTypeWednesday { get; set; }
        public int SessionTypeThursday { get; set; }
        public int SessionTypeFriday { get; set; }
        public int SessionTypeSaturday { get; set; }
        public List<int> SessionTypes { get; set; }
        public List<SessionTypeTemplate> SessionTypeTemplates { get; set; }
        public string Section { get; set; }
    }

    public class SessionTypeTemplate
    {
        public string Duration { get; set; }
        public string Range { get; set; }
        public int WeekDay { get; set; }
        public int SessionType { get; set; }
    }
}
