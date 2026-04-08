namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Postulation
{
    public class PostulationPdfViewModel
    {
        public string PostulationDateTime { get; set; }
        public string ScholarshipName { get; set; }
        public string Programs { get; set; }
        public string TargetName { get; set; }
        public QuestionnaireResolutionViewModel Questionnaire { get; set; }
    }
}
