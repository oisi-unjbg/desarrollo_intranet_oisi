using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Templates.TeachingLoadType;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeachingLoadTypeViewModels
{
    public class TeachingLoadTypeReportPDF
    {
        public string HeaderText { get; set; }
        public string Term { get; set; }
        public string Img { get; set; }
        public string AcademicDepartment { get; set; }
        public string LoadType { get; set; }
        public List<TeachingLoadTypeReportV2Template> Details { get; set; }
    }
}
