using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.AdmissionIncomeResultViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("resultados")]
    [Area("Portal")]
    public class AdmissionIncomeResultsController : BaseController
    {
        private readonly ICareerService _careerService;
        private readonly IAdmissionTypeService _admissionTypeService;
        public AdmissionIncomeResultsController(ICareerService careerService,
            IAdmissionTypeService admissionTypeService) : base()
        {
            _careerService = careerService;
            _admissionTypeService = admissionTypeService;
        }   

        public async Task<IActionResult> Index()
        {
            var listAdmissionExam = (await _admissionTypeService.GetAdmissionTypesSelect2ClientSide())
                .Select(x => new AdmissionIncomeResultViewModel
                {
                    Id = x.Id,
                    Name = x.Text
                }).ToList();

            return View(listAdmissionExam);
        }

        [HttpGet("lista/students/{id}/{year}")]
        public async Task<IActionResult> GetListStudents(Guid id, int year)
        {
            var listStudents = await _careerService.GetAllCareerWithStudentQty(id,year);

            return Ok(
                new{
                    data = listStudents
                });
        }
    }
}