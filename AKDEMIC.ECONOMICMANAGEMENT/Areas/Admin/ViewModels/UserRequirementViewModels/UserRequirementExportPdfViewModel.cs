using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.UserRequirementViewModels
{
    public class UserRequirementExportPdfViewModel
    {
        public string Day { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string Logo { get; set; }
        public string JsPath { get; set; }
        public DateTime Today { get; set; }
        public UserRequirementTemplateViewModel[] UsersRequirementTemplate { get; set; }

        public UserRequirementExportPdfViewModel()
        {
            UsersRequirementTemplate = new UserRequirementTemplateViewModel[] { };
        }
    }

    public class UserRequirementTemplateViewModel
    {
        public string Code { get; set; }
        public string Subject { get; set; }
        public string UpdatedAt { get; set; }
        public string Area { get; set; }
        public string Dependency { get; set; }
        public string Status { get; set; }
        public string Item { get; set; }
        public string Meta { get; set; }
        public string SecFunction { get; set; }
        public string Program { get; set; }
        public string ProdPry { get; set; }
        public string ActWork { get; set; }
        public string Function { get; set; }
        public string DivisionFunc { get; set; }
        public string CommentItem { get; set; }
    }
}
