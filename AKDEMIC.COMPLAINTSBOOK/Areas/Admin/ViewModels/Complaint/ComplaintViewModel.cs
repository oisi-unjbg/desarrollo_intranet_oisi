// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Office2013.Excel;

namespace AKDEMIC.COMPLAINTSBOOK.Areas.Admin.ViewModels.Complaint
{
    public class ComplaintViewModel
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public Guid? DependencyId { get; set; }
        public string DependencyName { get; set; }
        public ExternalUserViewModel ExternalUser { get; set; }
        public string HiredType { get; set; }
        public decimal ReclaimedAmount { get; set; }
        public string Description { get; set; }
        public string UnitName { get; set; }
        public string Campus { get; set; }
        public string ComplaintTypeName { get; set; }
        public string Detail { get; set; }
        public string Request { get; set; }
        public byte Status { get; set; }
        public string UserResponse { get; set; }
        public string Image { get; set; }
    }
}
