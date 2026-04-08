using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Store.ViewModels
{
    public class DetailOrderViewModel
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public string Code { get; set; }
        [Display(Name = "Título")]
        public string Title { get; set; }

        [Display(Name = "Necesidad")]
        public string Need { get; set; }

        [Display(Name = "Descripción")]
        public string Description { get; set; }

        public SupplierViewModel FinancialSource { get; set; }

        [Display(Name = "Área Usuaria")]
        public string Dependency { get; set; }

        [Display(Name = "Costo")]
        public decimal Cost { get; set; }

        
        public string Status { get; set; }

        public string TypeString { get; set; }
    }

    public class SupplierViewModel
    {
        [Display(Name = "RUC")]
        public string RUC { get; set; }

        [Display(Name = "Razón Social")]
        public string Name { get; set; }
    }

    public class EditOrderViewModel
    {
        public Guid RequirementId { get; set; }

        [Required]
        [Display(Name = "Título")]
        public string Title { get; set; }

        [Display(Name = "Necesidad")]
        public string Need { get; set; }

        [Required]
        [Display(Name = "Descripción")]
        public string Description { get; set; }

        public SupplierViewModel FinancialSource { get; set; }

        [Display(Name = "Área Usuaria")]
        public string Dependency { get; set; }

        [Required]
        [Display(Name = "Costo")]
        public decimal Cost { get; set; }

        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.DOCUMENTS)]
        public IEnumerable<IFormFile> DocumentFiles { get; set; }

        public List<Guid> LstDeleteds { get; set; }

        public OrderChangeViewModel OrderChange { get; set; }

    }

    public class OrderChangeViewModel
    {
        public string Description { get; set; }
    }

    public class OrderChangeFilesViewModel
    {
        public Guid OrderChangeId { get; set; }

        public string FileName { get; set; }
        public string Path { get; set; }
        public long Size { get; set; }
    }
}
