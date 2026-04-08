using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Generals.Interfaces
{
    public interface IStudentBenefitService
    {
        Task<object> GetDataDatatable(DataTablesStructs.SentParameters sentParameters, string search = null);
        Task<object> GetDataSelect2();
        Task<StudentBenefit> Get(Guid id);
        Task Insert(StudentBenefit benefit);
        Task Update(StudentBenefit benefit);
        Task DeleteById(Guid id);
    }
}
