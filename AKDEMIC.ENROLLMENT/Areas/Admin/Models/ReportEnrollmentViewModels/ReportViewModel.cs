using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ReportEnrollmentViewModels
{
    public class ReportViewModel
    {
        public List<FacultyViewModel> Faculties { get; set; }
        public string Term { get; set; }
        public int Pages { get; set; }
        public string Date { get; set; }
        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }
    }

    public class ReportByCurriculumViewModel
    {
        public string CurriculumName { get; set; }
        public int Semester1 { get; set; }
        public int Semester2 { get; set; }
        public int Semester3 { get; set; }
        public int Semester4 { get; set; }
        public int Semester5 { get; set; }
        public int Semester6 { get; set; }
        public int Semester7 { get; set; }
        public int Semester8 { get; set; }
        public int Semester9 { get; set; }
        public int Semester10 { get; set; }
        public int Semester11 { get; set; }
        public int Semester12 { get; set; }
        public int Semester13 { get; set; }
        public int Semester14 { get; set; }
        public int Semester15 { get; set; }
    }
    public class AcademicSummaryByCareerViewModel
    {
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string AcademicProgram { get; set; }

        public int SS { get; set; }
        public int Semester1 { get; set; }
        public int Semester2 { get; set; }
        public int Semester3 { get; set; }
        public int Semester4 { get; set; }
        public int Semester5 { get; set; }
        public int Semester6 { get; set; }
        public int Semester7 { get; set; }
        public int Semester8 { get; set; }
        public int Semester9 { get; set; }
        public int Semester10 { get; set; }
        public int Semester11 { get; set; }
        public int Semester12 { get; set; }
        public int Semester13 { get; set; }
        public int Semester14 { get; set; }
        public int Semester15 { get; set; }
        public int Total => Semester1 + Semester2 + Semester3 + Semester4 + Semester5 + Semester6 + Semester7 + Semester8 + Semester9 + Semester10 + Semester11 + Semester12 + Semester13 + Semester14 + Semester15;
        //public List<AcademicSummaryByCareerDetailViewModel> AcademicYears { get; set; } = new List<AcademicSummaryByCareerDetailViewModel>();

    }
    public class AcademicSummaryByModalityViewModel
    {
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string AcademicYear => (intAcademicYear == 0) ? "-" : ConstantHelpers.ACADEMIC_YEAR.TEXT[intAcademicYear];
        public int intAcademicYear { get; set; }
        public string GroupName { get; set; }

        public int Regular { get; set; }
        public int Observed { get; set; }
        public int Reserved { get; set; }
        public int Third { get; set; }
        public int Fourth { get; set; }
        public int Fifth { get; set; }
        public int Sixth { get; set; }
        public int Seventh { get; set; }
        public int Eighth { get; set; }
        public int Ninth { get; set; }
        public int Tenth { get; set; }
        public int Eleventh { get; set; }
        public int Twelfth { get; set; }
        public int Thirteenth { get; set; }
        public int Fourteenth { get; set; }
        public int Fifteenth { get; set; }

        public int Dir { get; set; }
        public string Esp { get; set; }

        public string GroupingName => "NIVEL: -SEMESTRE: " + AcademicYear + " -GRUPO: " + GroupName;
        public int Total => Regular + Observed + Reserved + Third + Fourth + Fifth + Sixth + Seventh + Eighth + Ninth + Tenth + Eleventh + Twelfth + Thirteenth + Fourteenth + Fifteenth;
    }
    public class AcademicSummaryByCareerDetailViewModel
    {
        public List<AcademicSummaryByCareerViewModel> Details { get; set; }
        public string Term { get; set; }

        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }
    }


    ////
    /// <summary>
    /// 
    /// </summary>
    public class EnrolledByGroupsDataReportViewModel
    {
        public List<EnrolledByGroupsDataViewModel> Details { get; set; }
        public string Term { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string PrintingDate { get; set; }

        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }
    }
    public class EnrolledByGroupsDataViewModel
    {
        public List<CourseTermsViewModel> StudentSectionByGroup { get; set; }
        public List<SectionCode> Codes { get; set; }
        public CurriculumViewModel Curriculum { get; set; }
        public byte CodeAcademicYear { get; set; }
    }
    public class CurriculumViewModel
    {
        public int Year { get; set; }
        public string Code { get; set; }
        public string TextCurriculum { get; set; }
    }
    public class SectionDataViewModel
    {
        public string Code { get; set; }
        public int students { get; set; }
    }
    public class CourseTermsViewModel
    {
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public byte AcademicYear { get; set; }
        public string strAcademicYear => "NIVEL: -SEMESTRE: " + (AcademicYear > 0 ? ConstantHelpers.ACADEMIC_YEAR.TEXT[AcademicYear] : "");

        public List<SectionDataViewModel> Sections { get; set; }
        public string Esp { get; set; }
        public string AcademicProgram { get; set; }
    }

    public class AcademicSummaryByModalityDetailViewModel
    {
        public List<AcademicSummaryByModalityViewModel> Details { get; set; }
        public string Term { get; set; }
        public string Career { get; set; }
        public string Faculty { get; set; }

        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }
    }
}
