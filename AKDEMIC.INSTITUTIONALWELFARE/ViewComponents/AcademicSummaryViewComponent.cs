using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.INSTITUTIONALWELFARE.ViewModels.AcademicSummaryViewModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using System.Collections.Generic;

namespace AKDEMIC.INSTITUTIONALWELFARE.ViewComponents
{
    [ViewComponent(Name = "AcademicSummary")]
    public class AcademicSummaryViewComponent : ViewComponent
    {
        private readonly IUserService _userService;
        private readonly IStudentService _studentService;
        private readonly ITermService _termService;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly IStudentSectionService _studentSectionService;

        public AcademicSummaryViewComponent(
            IUserService userService,
            ITermService termService,
            IStudentService studentService,
            IStudentSectionService studentSectionService,
            IAcademicSummariesService academicSummariesService)
        {
            _userService = userService;
            _termService = termService;
            _studentService = studentService;
            _studentSectionService = studentSectionService;
            _academicSummariesService = academicSummariesService;
        }

        public async Task<IViewComponentResult> InvokeAsync(Guid? studentId = null)
        {
            var student = studentId.HasValue
                ? await _studentService.GetWithIncludes(studentId.Value)
                : await _studentService.GetStudentByUser(_userService.GetUserIdByClaim(UserClaimsPrincipal));
            var terms = (await _termService.GetTermsByStudentSections(student.Id)).OrderBy(x => x.Name);

            var cumulative = 0.00M;
            var credits = 0.0M;

            var model = new List<StudentTermViewModel>();

            foreach (var t in terms)
            {
                var ac = await _academicSummariesService.GetByStudentAndTerm(student.Id, t.Id); // Si es activo será NULL

                if (ac != null)
                    cumulative = cumulative == 0 ? ac.WeightedAverageGrade
                        : (credits + ac.TotalCredits != 0
                            ? ((cumulative * credits) + (ac.WeightedAverageGrade * ac.TotalCredits)) / (credits + ac.TotalCredits) : cumulative);

                var studentTerm = new StudentTermViewModel();

                studentTerm.TermId = ac?.TermId ?? t.Id;

                studentTerm.TermName = ac?.Term.Name ?? t.Name;

                studentTerm.CareerName = ac?.Career.Name ?? student.Career.Name;

                studentTerm.AcademicSummary = new SummaryViewModel
                {
                    TotalCredits = ac?.TotalCredits.ToString("0.0")
                        ?? (await _studentSectionService.GetAll(student.Id, t.Id))
                        .Sum(x => x.Section.CourseTerm.Course.Credits).ToString("0.0"),
                    ApprovedCredits = ac?.ApprovedCredits ?? 0.0M,
                    WeightedFinalGrade = !ac?.TermHasFinished ?? true ? "-" : Math.Round(ac.WeightedAverageGrade, 2).ToString(),
                    CumulativeWeightedFinalGrade = !ac?.TermHasFinished ?? true ? "-" : Math.Round(cumulative, 2).ToString(),
                    Order = !ac?.TermHasFinished ?? true ? "-" : ac.MeritOrder.ToString(),
                    MeritOrder = !ac?.TermHasFinished ?? true ? "-" : ac.MeritType >= 0 ? CORE.Helpers.ConstantHelpers.ACADEMIC_ORDER.VALUES[ac.MeritType] : "",
                    Observations = !ac?.TermHasFinished ?? true ? "---" : string.IsNullOrEmpty(ac.Observations) ? "---" : ac.Observations,
                    StudentAcademicYear = ac?.StudentAcademicYear ?? student.CurrentAcademicYear
                };

                credits += ac?.TotalCredits ?? 0;

                model.Add(studentTerm);
            }

            return View(model.OrderByDescending(m => m.TermName).ToList());
        }
    }
}
