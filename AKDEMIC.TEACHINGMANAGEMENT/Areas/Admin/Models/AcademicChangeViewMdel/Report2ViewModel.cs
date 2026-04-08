using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicChangeViewMdel
{
    public class Report2Row
    {
        public string AcademicDepartment { get; set; }
        public string Faculty { get; set; }
        public string Course { get;set; }
        public string Cycle { get; set; }
        public double TheoricalHours { get; set; }
        public double VirtualHours { get; set; }
        public double SeminarHours { get; set; }
        public double PracticalHours { get; set; }
        public double TotalHours { get; set; }
        public string Group { get; set; }
        public double NumberStudents { get; set; }
        public string Career { get; set; }
        public bool IsElective { get; set; }
        /// <summary>
        /// nombre de docente de planta
        /// Si el profesor a cargo del curso pertenece a la escuela su nombre va en docente de planta
        /// </summary>
        public string PlantTeacher { get; set; }
        public string TeacherFromAnotherSchool { get; set; }
        public string SchoolOfOrigin { get; set; }
        public string Turn { get; set; }

        public List<string> Teachers { get; set; }
        public List<string> AcademicDepartments { get; set; }
    }

    public class Report2ViewModel
    {
        public string Cycle { get; set; }
        public string HeaderText { get; set; }

        public string Curriculum { get; set; }
        public int Year { get; set; }

        public List<Report2Row> List { get; set; }

        public string image { get; set; }
        public string Faculty { get;  set; }
        public string Career { get;  set; }
        public string AcademicDepartment { get; set; }
    }
}
