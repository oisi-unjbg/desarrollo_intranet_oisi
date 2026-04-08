using System;
using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Postulant.ViewModels.InscriptionViewModels
{
    public class VocationalTestAnswerPostulantViewModel
    {
        public Guid Id { get; set; }
        public Guid VocationalTestAnswerId { get; set; }
        public Guid PostulantId { get; set; }
    }

    public class LanguageOriginViewModel
    {
        public int LanguageOriginKey { get; set; }

    }
    public class LanguageOriginLevelViewModel
    {
        public int LanguageOriginKey { get; set; }
        public int LanguageOriginLevelKey { get; set; }
    }
}
