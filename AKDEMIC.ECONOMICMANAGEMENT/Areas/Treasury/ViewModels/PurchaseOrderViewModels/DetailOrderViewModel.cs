// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.PurchaseOrderViewModels
{
    public class DetailOrderViewModel
    {
        public Guid Id { get; set; }
        public Guid RequirementId { get; set; }

        [Display(Name = "Fecha de inicio")]
        public string StartDate { get; set; }

        [Display(Name = "Fecha de fin")]
        public string EndDate { get; set; }

        [Display(Name = "Título")]
        public string Title { get; set; }

        [Display(Name = "Necesidad")]
        public string Need { get; set; }

        [Display(Name = "Item")]
        public string Item { get; set; }

        [Display(Name = "Descripción")]
        public string Description { get; set; }

        public SupplierViewModel FinancialSource { get; set; }

        [Display(Name = "Área Usuaria")]
        public string Dependency { get; set; }

        [Display(Name = "Costo")]
        public decimal Cost { get; set; }

        [Display(Name = "Estado de Entrega")]
        public bool IsDelivered { get; set; }

        [Display(Name = "Tipo de Orden")]
        public bool Type { get; set; }

        [Display(Name = "Estado de la orden")]
        public int Status { get; set; }

        [Display(Name = "Fuente de financiamiento")]
        public int FundingSource { get; set; }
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
        public Guid Id { get; set; }
        [Display(Name = "Item")]
        public string Item { get; set; }
        public Guid RequirementId { get; set; }

        [Display(Name = "Número")]
        public int Number { get; set; }

        [Required]
        [Display(Name = "Título")]
        public string Title { get; set; }

        [Display(Name = "Estado de la orden")]
        public int Status { get; set; }

        [Display(Name = "Necesidad")]
        public string Need { get; set; }

        [Required]
        [Display(Name = "Descripción")]
        public string Description { get; set; }

        public SupplierViewModel SupplierSource { get; set; }

        [Display(Name = "Área Usuaria")]
        public string Dependency { get; set; }

        [Required]
        [Display(Name = "Costo")]
        public decimal Cost { get; set; }

        [Required]
        [Display(Name = "Estado de Entrega")]
        public bool IsDelivered { get; set; }

        [Display(Name = "Fecha de inicio")]
        public string StartDate { get; set; }

        [Display(Name = "Fecha de fin")]
        public string EndDate { get; set; }

        [Display(Name = "Fuente de financiamiento")]
        public int FundingSource { get; set; }

        [Required]
        [Display(Name = "Tipo de Orden")]
        public bool Type { get; set; }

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
    public class OrderViewModel
    {
        public Guid Id { get; set; }
        public int StatusOrder { get; set; }
    }
}
