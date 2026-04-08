using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.SERVICE.Services.Intranet.Interfaces
{
    public interface IMedicalAppointmentService
    {
        Task<MedicalAppointment> Get(Guid id);
        Task<IEnumerable<MedicalAppointment>> GetAll();
        Task Insert(MedicalAppointment medicalAppointment);
        Task Update(MedicalAppointment medicalAppointment);
        Task<MedicalAppointment> Add(MedicalAppointment medicalAppointment);
        Task Delete(MedicalAppointment medicalAppointment);
        Task<DataTablesStructs.ReturnedData<object>> GetAllByUserDatatable(DataTablesStructs.SentParameters sentParameters, string userId, string searchValue = null);
    }
}
