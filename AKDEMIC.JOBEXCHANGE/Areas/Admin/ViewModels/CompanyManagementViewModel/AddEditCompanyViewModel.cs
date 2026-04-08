using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.CompanyManagementViewModel
{
    public class AddEditCompanyViewModel
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        public string ConfirmedPassword { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string OrganizationName { get; set; }
        public string FormationTime { get; set; }
        public string Description { get; set; }
        public Guid CompanyType { get; set; }
        public string RUC { get; set; }
        [Required]
        public Guid Sector { get; set; }
        public string Entry { get; set; }
        public Guid CompanySize { get; set; }
        public Guid EconomicActivity { get; set; }
        public string Url { get; set; }
        public string Phone { get; set; }
        public bool IsExternalRequest { get; set; }
        //public bool IsActive { get; set; }
        public string Address { get; set; }
        public Guid? AgreementId { get; set; }

    }
}
