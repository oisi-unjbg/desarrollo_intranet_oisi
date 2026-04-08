using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.InternalProcedureViewModels
{
    public class DocumentViewModel
    {
        public IFormFile File { get; set; }
        public Guid? SignedDocumentId { get; set; }
    }
}
