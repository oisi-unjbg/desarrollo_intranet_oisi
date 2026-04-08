using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TUTORING.ViewModels.AcademicSituationViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.ViewComponents
{
    [ViewComponent(Name = "AcademicSituation")]
    public class AcademicSituationViewComponent : ViewComponent
    {
        private readonly IUserService _userService;
        private readonly IStudentService _studentService;
        private readonly ICurriculumService _curriculumService;

        public AcademicSituationViewComponent(IUserService userService, IStudentService studentService, ICurriculumService curriculumService)
        {
            _userService = userService;
            _studentService = studentService;
            _curriculumService = curriculumService;
        }

        public async Task<IViewComponentResult> InvokeAsync(Guid? studentId = null)
        {
            Student student = studentId.HasValue
                ? await _studentService.Get(studentId.Value)
                : await _studentService.GetStudentByUser(_userService.GetUserIdByClaim(UserClaimsPrincipal));
            List<byte> academicYears = await _curriculumService.GetAllAcademicYears(student.CurriculumId);

            var model = academicYears
                .Select(x => new AcademicYearViewModel()
                {
                    Id = x,
                    Number = x
                }).ToList();
            return View(model);
        }
    }
}
