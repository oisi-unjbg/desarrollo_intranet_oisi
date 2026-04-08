using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseRecognitionViewModels
{
    public class CourseDetailViewModel
    {
        public Guid Id { get; set; }
        public int? Qualification { get; set; }
        public int Action { get; set; }//1: agregar nuevo/ 2: Modificar / 3:eliminar
        public Guid AcademicHistoryId { get; set; }
        public Guid? TermId { get; set; }
        public Guid? EvaluationReportId { get; set; }
        public string Observations { get; set; }
    }
}
