// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.SurveyVIewModels
{
    public class SurveyToImportViewModel
    {
        //Id de la encuesta actual
        public Guid SurveyId { get; set; }
        //Encuesta a exportar
        public string SurveyCode { get; set; }
    }
}
