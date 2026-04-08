// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.Education.ViewModels.LanguageStudy
{
    public class LanguageStudyViewModel
    {
        public Guid? StudyId { get; set; }
        public string FullName { get; set; }
        public string UserId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        public string InstitutionName { get; set; }

        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        [Display(Name = "Document", Prompt = "Document")]

        public Guid LanguageId { get; set; }
        public string LanguageName { get; set; }
        public int? Level { get; set; } // AKDEMIC.CORE.Helpers.ConstantHelpers.WORKERLANGUAGESTUDY.LEVEL
        public string LevelText { get; set; }
        public int? WorkerStudyModality { get; set; } //AKDEMIC.CORE.Helpers.ConstantHelpers.SCALE_WORKER_STUDY_MODALITY
        public string WorkerStudyModalityText { get; set; }
        public IFormFile Document { get; set; }
        public string DocumentUrl { get; set; }
    }
}
