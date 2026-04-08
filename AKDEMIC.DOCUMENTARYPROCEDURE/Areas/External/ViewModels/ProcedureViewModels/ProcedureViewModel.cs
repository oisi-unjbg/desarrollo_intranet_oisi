using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.External.ViewModels.ProcedureViewModels
{
    public class ProcedureViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool StartDependencyEqualToDepedency { get; set; }
        public string LegalBase { get; set; }
        public string Code { get; set; }
        public string StartDependency { get; set; }
        public string Dependency { get; set; }
        public string Concept { get; set; }
        public decimal? ConceptAmount { get; set; }
        public int Duration { get; set; }
        public bool NeedImage { get; set; }
        public ConfigurationViewModel Configuration { get; set; }

        public List<ProcedureRequirementViewModel> Requirements { get; set; }

        //
        public string Comment { get; set; }
        public string UserCroppedImage { get; set; }
        public PaymentViewModel Payment { get; set; }
        public ExternalUserViewModel ExternalUser { get; set; }
        public List<UserProcedureFileViewModel> UserProcedureFiles { get; set; }
    }
}
