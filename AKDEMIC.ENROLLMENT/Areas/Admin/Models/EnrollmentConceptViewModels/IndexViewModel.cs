namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentConceptViewModels
{
    public class IndexViewModel : EnrollmentConceptViewModel
    {
        public string Term { get; set; }

        public bool ActiveTermExist { get; set; }

        public bool ApplyConcepts { get; set; }

        public bool ShowGenerateButton { get; set; }
    }
}
