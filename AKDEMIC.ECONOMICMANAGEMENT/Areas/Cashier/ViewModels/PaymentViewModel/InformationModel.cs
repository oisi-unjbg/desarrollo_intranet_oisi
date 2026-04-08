// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel
{
    public class InformationModel
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Document { get; set; }

        public bool HasDebts { get; set; }
    }

    public class SelectModel
    {
        public string Id { get; set; }
        public string Text { get; set; }
    }
}
