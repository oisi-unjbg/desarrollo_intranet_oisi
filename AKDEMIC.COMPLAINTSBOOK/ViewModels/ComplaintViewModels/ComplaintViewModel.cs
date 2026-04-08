// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.COMPLAINTSBOOK.ViewModels.ComplaintViewModels
{
    public class ComplaintViewModel
    {
        public Guid? Id { get; set; }

        [Display(Name = "Nombre*")]
        public string Name { get; set; }

        [Display(Name = "Apellido Paterno*")]
        public string PaternalSurname { get; set; }

        [Display(Name = "Apellido Materno*")]
        public string MaternalSurname { get; set; }
        [Display(Name = "Dirección*")]
        public string Address { get; set; }
        [Display(Name = "DNI*")]
        public string Document { get; set; }
        [Display(Name = "Teléfono*")]
        public string PhoneNumber { get; set; }
        [Display(Name = "Correo Electrónico*")]
        public string Email { get; set; }
        public byte HiredType { get; set; }
        [Display(Name = "Monto Reclamado*")]
        public decimal ReclaimedAmount { get; set; }
        [Display(Name = "Descripción*")]
        public string Description { get; set; }
        [Display(Name = "Nombre de la Unidad, programa o curso")]
        public string UnitName { get; set; }
        [Display(Name = "Campus")]
        public Guid CampusId { get; set; }
        [Display(Name = "Tipo de reclamo o queja*")]
        public Guid ComplaintTypeId { get; set; }
        [Display(Name = "Detalle*")]
        public string Detail { get; set; }
        [Display(Name = "Dependencia*")]
        public Guid? DependencyId { get; set; }

        [Display(Name = "Pedido*")]
        public string Request { get; set; }

        public byte Status { get; set; }
        [Display(Name = "Detalle*")]
        public string UserResponse { get; set; }
    }
}
