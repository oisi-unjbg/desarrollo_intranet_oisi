// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.LAURASSIA.ViewModels.Evaluations
{
    public class ExamViewModel
    {
        public Guid? ExamId { get; set; }

        public String StudentId { get; set; }

        public String Name { get; set; }

        public String Question { get; set; }

        public String Title { get; set; }

        public String Answer { get; set; }

        public Decimal? Score { get; set; }

        public String Code { get; set; }

        public String State { get; set; }

        public List<VExamDetail> LstQuestion { get; set; }

        private readonly AkdemicContext _context;

        public ExamViewModel()
        {

        }

        public ExamViewModel(AkdemicContext context)
        {
            _context = context;
        }


        public async Task LoadData()
        {
            LstQuestion = await _context.VExamDetails.Include(x => x.VQuestion).Where(x => x.VExamId == ExamId && x.StudentId == StudentId).ToListAsync();
        }
    }


}
