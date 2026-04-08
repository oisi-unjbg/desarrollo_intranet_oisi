using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ReportViewModel
{
    public class ReportDailyAssistanceViewModel
    {
        public string HeaderText { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string AcademicDepartment { get; set; }
        public string Semester { get; set; }
        public string Turn { get; set; }
        public List<ReportDailyAssistanceDetail> Details { get; set; }
        public string image { get;  set; }
        public int Year { get;  set; }
        public string Cycle { get;  set; }
    }
    public class ReportDailyAssistanceDetail
    {
        public string Schedule { get; set; }
        public string CurriculumComponent { get; set; }
        public string Cycle { get; set; }
        public string Section { get; set; }
        public string ClassRoom { get; set; }
        public string NumberOfStudents { get; set; }
        public string Teacher { get; set; }
        public string Subject { get; set; }
        public string Signature => "";
        public string Observation => "";
    }
    public class ReportMonthlyAssitance
    {
        public string TeacherId { get; set; }
        public string Career { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public int month { get; set; }
        public int year { get; set; }
        public List<int> Months { get; set; }
    }
    public class ReportClassAssistanceViewModel
    {
        public string HeaderText { get; set; }
        public string Career { get; set; }
        public string Faculty { get; set; }
        public List<ReportClassAssitance> Details { get; set; }
        public string image { get; set; }
        public int Year { get; set; }
    }
    public class ReportClassAssitance
    {
        public string career { get; set; }
        public string teacher { get; set; }
        public string course { get; set; }
        public string section { get; set; }
        public int scheduledClasses { get; set; }
        public int dictatedClasses { get; set; }
        public int reScheduledClasses { get; set; }
        public string classroom { get; set; }
        public string schedule { get; set; }
        public int students { get; set; }
        public string subject { get; set; }
        public string cycle { get; set; }
        public byte academicyear { get; set; }
        public DateTime start { get; set; }
        public bool IsDictated { get; set; }
        public string DictatedDate { get; set; }
        public string VirtualClass { get; set; }
    }
}
