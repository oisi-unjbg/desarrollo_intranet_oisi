using System;
using System.Collections.Generic;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Teacher.ViewModels.PreuniversitaryGradeViewModels
{
    public class GradeViewModel
    {
        public class DataGradeViewModel
        {
            public Guid Id { get; set; }
            public int Grade { get; set; }
        }

        public class ListGradeViewModel
        {
            public List<DataGradeViewModel> ListRendered { get; set; }
        }
    }
}
