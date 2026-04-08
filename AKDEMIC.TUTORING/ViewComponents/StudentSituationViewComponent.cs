using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.TUTORING.ViewModels.AcademicSituationViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INTRANET.ViewComponents
{
    [ViewComponent(Name = "StudentSituation")]
    public class StudentSituationViewComponent : ViewComponent
    {
        private readonly ITermService _termService;
        private readonly IUserService _userService;
        private readonly IStudentService _studentService;
        private readonly IAcademicSummariesService _academicSummariesService;

        public StudentSituationViewComponent(IUserService userService,
            ITermService termService,
            IStudentService studentService,
            IAcademicSummariesService academicSummariesService)
        {
            _userService = userService;
            _termService = termService;
            _studentService = studentService;
            _academicSummariesService = academicSummariesService;
        }

        public async Task<IViewComponentResult> InvokeAsync(Guid? studentId = null)
        {
            Term term = await _termService.GetActiveTerm();
            Student student = studentId.HasValue
                ? await _studentService.GetStudentWithCareerAndUser(studentId.Value)
                : await _studentService.GetStudentByUser(_userService.GetUserIdByClaim(UserClaimsPrincipal));

            IEnumerable<AcademicSummary> studentSummaries = await _academicSummariesService.GetAllByStudent(student.Id);
            AcademicSummary lastStudentTerm = studentSummaries.OrderByDescending(x => x.Term.StartDate).FirstOrDefault();

            var model = new StudentInfoViewModel()
            {
                Id = student.Id,
                AcademicYear = student.CurrentAcademicYear,
                Dni = student.User.Dni,
                FullName = student.User.FullName,
                UserName = student.User.UserName,
                CareerName = student.Career.Name,
                Order = lastStudentTerm?.MeritOrder ?? 0,
                Term = lastStudentTerm?.Term.Name ?? "---",
                Observations = lastStudentTerm == null ? "-" : lastStudentTerm.MeritType > 0 ? CORE.Helpers.ConstantHelpers.ACADEMIC_ORDER.VALUES[lastStudentTerm.MeritType] : "-",
                Status = student.Status > 0 ? CORE.Helpers.ConstantHelpers.Student.States.VALUES[student.Status] : "-",
                WeightedFinalGrade = lastStudentTerm?.WeightedAverageGrade ?? 0.00M,
                CumulativeWeightedFinalGrade = (studentSummaries.Sum(t => t.TotalCredits) != 0)
                    ? (studentSummaries.Sum(t => t.TotalCredits * t.WeightedAverageGrade) /
                       studentSummaries.Sum(t => t.TotalCredits))
                    : 0,
                ApprovedCredits = studentSummaries.Count() > 0 ? studentSummaries.DefaultIfEmpty().Sum(x => x.ApprovedCredits) : 0.00M
            };
            model.CumulativeWeightedFinalGrade = Math.Round(model.CumulativeWeightedFinalGrade, 2);

            return View(model);
        }
    }
}
