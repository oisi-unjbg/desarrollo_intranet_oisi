using AKDEMIC.PDF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.PDF.Services.CreditConstancyGenerator
{
    public interface ICreditConstancyGeneratorService
    {
        Task<Result> GeneratePdf(Guid recordHistoryId);
    }
}
