using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Admission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Admission.Interfaces
{
    public interface IPostulantBenefitService
    {
        Task DeleteById(Guid id);
        Task<PostulantBenefit> Get(Guid id);
        Task Insert(PostulantBenefit postulantBenefit);
        Task Update(PostulantBenefit postulantBenefit);
        Task<PostulantBenefit> GetByDocument(string document);
        Task<DataTablesStructs.ReturnedData<object>> GetDatatable(DataTablesStructs.SentParameters sentParameters, string search = null);
    }
}
