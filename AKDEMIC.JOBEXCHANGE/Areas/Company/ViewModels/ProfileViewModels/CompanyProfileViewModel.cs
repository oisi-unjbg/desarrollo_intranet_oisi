using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.ProfileViewModels
{
    public class CompanyProfileViewModel
    {
        public string FullName { get; set; }
        public string Description { get; set; }
        public string UserId { get; set; }
        public Guid EnterpriseId { get; set; }
        public string RUC { get; set; }
        public string FormationTime { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string EnterpriseSize { get; set; }
        public string EnterpriseType { get; set; }
        public string EconomicActivity { get; set; }
        public string Sector { get; set; }
        public string ImagePath { get; set; }
        public Guid SectorId { get; set; }
        public Guid EnterpriseSizeId { get; set; }
        public Guid EnterpriseTypeId { get; set; }
        public Guid EconomicActivityId { get; set; }
        [DataType(DataType.Upload)]
        [Extensions("jpg,jpeg,png", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Foto")]
        public IFormFile Picture { get; set; }
    }
}
