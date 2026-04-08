using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Interfaces;
using AKDEMIC.SERVICE.Services.Payroll.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Payroll.Implementations
{
    public class PayrollConceptService : IPayrollConceptService
    {
        private readonly IPayrollConceptRepository _payrollConceptRepository;

        public PayrollConceptService(IPayrollConceptRepository payrollConceptRepository)
        {
            _payrollConceptRepository = payrollConceptRepository;
        }

        public Task<bool> AnyByCode(string code, Guid? id = null)
          => _payrollConceptRepository.AnyByCode(code, id);
  

        public Task Delete(PayrollConcept payrollConcept)
            => _payrollConceptRepository.Delete(payrollConcept);

        public Task<PayrollConcept> Get(Guid id)
            => _payrollConceptRepository.Get(id);

        public Task<IEnumerable<PayrollConcept>> GetAll()
            => _payrollConceptRepository.GetAll();

        public Task<DataTablesStructs.ReturnedData<object>> GetAllPayrollConceptsDatatable(DataTablesStructs.SentParameters sentParameters, int type, string searchValue = null)
            => _payrollConceptRepository.GetAllPayrollConceptsDatatable(sentParameters, type, searchValue);

        public Task<List<PayrollConcept>> GetAllFilter(int? type = null, bool? isActive = null, string search = null)
            => _payrollConceptRepository.GetAllFilter(type, isActive, search);

        public Task Insert(PayrollConcept payrollConcept)
            => _payrollConceptRepository.Insert(payrollConcept);

        public Task Update(PayrollConcept payrollConcept)
            => _payrollConceptRepository.Update(payrollConcept);
    }
}
