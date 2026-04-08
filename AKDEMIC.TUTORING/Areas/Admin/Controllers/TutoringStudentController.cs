using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringStudentViewModels;
using AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringStudentViewModels;
using AKDEMIC.TUTORING.Controllers;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN + "," + ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN)]
    [Area("Admin")]
    [Route("admin/tutorados")]
    public class TutoringStudentController : BaseController
    {
        private readonly IMapper _mapper;
        private readonly IStudentSectionService _studentSectionService;

        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly IStudentService _studentService;
        private readonly ITutorTutoringStudentService _tutorTutoringStudentService;
        public TutoringStudentController(
            IMapper mapper,
            ITutoringStudentService tutoringStudentService,
            ITutorTutoringStudentService tutorTutoringStudentService,
            IDataTablesService dataTablesService,
            ITermService term,
            IStudentSectionService studentSectionService,
            IStudentService studentService) : base(term, dataTablesService)
        {
            _mapper = mapper;
            _studentSectionService = studentSectionService;

            _tutoringStudentService = tutoringStudentService;
            _studentService = studentService;
            _tutorTutoringStudentService = tutorTutoringStudentService;
        }

        /// <summary>
        /// Obtiene la vista inicial de tutorados
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de los tutorados según los filtros
        /// </summary>
        /// <param name="term">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTutoringStudents(Guid? term = null, Guid? careerId = null, string search = null)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringStudentService.GetTutoringStudentsDatatable(sentParameters, null, term, search, careerId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de un tutorado
        /// </summary>
        /// <param name="id">Identificador del tutorado</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id, Guid termId)
        {
            var model = await _studentService.GetStudentinformationById(id);
            var result = _mapper.Map<StudentViewModel>(model);

            var term = await _termService.Get(termId);
            result.CurrentTermId = termId;
            result.CurrentTerm = term.Name;

            var studentSections = await _studentSectionService.GetByStudentAndTerm(termId, id);
            result.Disapproved = studentSections.Any(x => x.Try == 2);
            result.Risk = studentSections.Any(x => x.Try > 2);

            return View(result);
        }
    }
}
