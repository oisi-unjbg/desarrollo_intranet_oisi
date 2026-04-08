using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.Faculty
{
    public class FacultyDetailedIncomeTemplate
    {
        public Guid Id { get; set; }
        public string Series { get; set; }
        public string Number { get; set; }
        public string Classifier { get; set; }
        public string Document { get; set; }
        public string FullName { get; set; }
        public string Date { get; set; }
        public decimal Total { get; set; }
        public string Description { get; set; }
        public string FacultyCode { get; set; }
        public string FacultyName { get; set; }
        public string Cashier { get; set; }
    }
}
