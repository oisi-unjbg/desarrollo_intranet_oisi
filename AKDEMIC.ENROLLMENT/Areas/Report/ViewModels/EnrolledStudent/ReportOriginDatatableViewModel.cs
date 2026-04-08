using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrolledStudent
{
    public class ReportOriginDatatableViewModel
    {
        public string DepartmentName { get; set; }
        public List<ProvinceOriginViewModel> Provinces { get; set; }

    }
    public class ProvinceOriginViewModel
    {
        public string ProvinceName { get; set; }
        public List<DistrictOriginViewModel> Districts { get; set; }
    }
    public class DistrictOriginViewModel
    {
        public string DistrictName { get; set; }
        public int Total { get; set; }
        public List<StudentReportOriginViewModel> Students { get; set; }
    }
    public class StudentReportOriginViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Career { get; set; }
        public string PhoneNumber { get; set; }
        public string Department { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
    }
}
