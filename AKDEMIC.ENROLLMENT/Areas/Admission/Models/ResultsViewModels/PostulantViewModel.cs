namespace AKDEMIC.ENROLLMENT.Areas.Admission.Models.ResultsViewModels
{
    public class PostulantViewModel
    {
        public string Dni { get; set; }

        public string Fullname { get; set; }

        public decimal Score { get; set; }

        public int MeritOrder { get; set; }

        public string Condition { get; set; }
    }
}
