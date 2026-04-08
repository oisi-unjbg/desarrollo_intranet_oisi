using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SurveyManagementViewModels
{
    public class ReportTeacherViewModel
    {
        public string TeacherName { get; set; }
        public string Course { get; set; }
        public string Section { get; set; }
        public List<ItemViewModel> Items { get; set; } 
        public decimal FinalAverage { get; set; }
        public int Students { get; set; } 
    }
}
