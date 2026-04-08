// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class SectionViewModel
    {
        public Guid? SectionId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(140, ErrorMessage = "FieldMaxLength")]
        public string Title { get; set; }

        public string Code { get; set; }

        public string Area { get; set; }

        public IFormFile Silabo { get; set; }

        public bool State { get; set; }

        public List<ENTITIES.Models.Enrollment.Section> LstSection { get; set; }

        private readonly AkdemicContext _context;

        public SectionViewModel() { }

        public SectionViewModel(AkdemicContext context)
        {
            _context = context;
        }

        public async Task LoadAllData(ApplicationUser user)
        {
            LstSection = await _context.Sections.Include(x => x.CourseTerm.Term).Include(x => x.CourseTerm.Course.Career.Faculty).Where(x => x.CourseTerm.Term.Status == 1).ToListAsync();
        }
    }
}
