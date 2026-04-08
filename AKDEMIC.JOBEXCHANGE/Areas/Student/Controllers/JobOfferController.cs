using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.JobOfferViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.JOBEXCHANGE.Models;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("alumno/ofertas-laborales")]
    public class JobOfferController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IJobOfferApplicationService _jobOfferApplicationService;
        private readonly IJobOfferService _jobOfferService;
        private readonly AkdemicContext _context;

        public JobOfferController(
            IStudentService studentService,
            IJobOfferApplicationService jobOfferApplicationService,
            IJobOfferService jobOfferService,
            UserManager<ApplicationUser> userManager,
            AkdemicContext context
        ) : base(userManager)
        {
            _studentService = studentService;
            _jobOfferApplicationService = jobOfferApplicationService;
            _jobOfferService = jobOfferService;
            _context = context;
        }

        /// <summary>
        /// Obtiene la vista inicial de las ofertas laborales
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la vista inicial de mis postulaciones a ofertas laborales
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("mis-postulaciones")]
        public IActionResult MyPostulations()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de mis postulaciones a ofertas laborales
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("mi-reporte-de-postulaciones")]
        public IActionResult MyPostulationReports()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la informacion de mis postulaciones a ofertas laborales
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("mis-postulaciones/get")]
        public async Task<IActionResult> GetPostulations()
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            var jobOfferApplications = await _jobOfferApplicationService.GetAllWithIncludesByStudent(student.Id);
            try
            {


                var result = jobOfferApplications
                    .OrderBy(x => x.Date)
                    .Select(x => new
                    {
                        status = ConstantHelpers.JobOfferApplication.Status.VALUES[x.Status],
                        company = x.JobOffer.Company.User.Name,
                        image = x.JobOffer.Company.User.Picture,
                        sector = x.JobOffer.Company.Sector.Description,
                        area = x.JobOffer.Area,
                        description = x.JobOffer.Functions,
                        type = ConstantHelpers.JobOffer.WorkType.VALUES[x.JobOffer.WorkType],
                        time = x.JobOffer.EndDate.Subtract(DateTime.Now).Days,
                        id = x.JobOfferId,
                        location = x.JobOffer.Location
                    }).ToList();

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest("Sucedio un error");
            }

        }

        /// <summary>
        /// Obtiene un json con el formato de una tabla de mis postulaciones
        /// </summary>
        /// <param name="draw">Cantidad de registros a traer</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpPost("mi-reporte-de-postulaciones/get")]
        public async Task<IActionResult> GetPostulationReport(int draw)
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            var jobOfferApplications = await _jobOfferApplicationService.GetAllWithIncludesByStudent(student.Id);

            var result = jobOfferApplications
                .OrderBy(x => x.Date)
                .Select(x => new
                {
                    company = x.JobOffer.Company.User.Name,
                    position = x.JobOffer.Position,
                    status = ConstantHelpers.JobOfferApplication.Status.VALUES[x.Status],
                    postulation = x.Date.ToString("dd/MM/yyyy")
                }).ToList();
            int total = result.Count();
            string filter = Request.Form.ElementAt(27).Value.ToString().ToLower();
            if (filter != "")
                result = result.Where(x => x.company.ToLower().Contains(filter) || x.position.ToLower().Contains(filter) || x.postulation.ToLower().Contains(filter) || x.status.ToLower().Contains(filter)).ToList();
            int filteredcount = result.Count();
            return Json(new { draw, data = result, recordsTotal = total, recordsFiltered = filteredcount });
        }

        /// <summary>
        /// Obtiene una vista parcial de las lista de ofertas laborales
        /// </summary>
        /// <param name="page">Indicador de la pagina</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("lista")]
        public async Task<IActionResult> _JobOfferList(int? page)
        {
            var pageNumber = page ?? 1;
            var pageSize = 6;

            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");

            var query = _jobOfferService.GetAllIQueryable();
            var result = query
                .Where(x => x.Status == ConstantHelpers.JobOffer.Status.ACTIVE)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new JobOfferViewModel
                {
                    Id = x.Id,
                    Position = x.Position,
                    Company = x.Company.User.Name,
                    CompanyImage = string.IsNullOrEmpty(x.Company.User.Picture) ? "/images/demo/company.jpg" : x.Company.User.Picture,
                    PublishDate = x.CreatedAt.Value.ToDefaultTimeZone().ToLongDateString(),
                    Salary = x.Salary,
                    Type = ConstantHelpers.JobOffer.Type.VALUES[x.Type],
                    WorkType = ConstantHelpers.JobOffer.WorkType.VALUES[x.WorkType],
                    Functions = x.Functions,
                    Location = x.Location
                }).AsNoTracking();


            return PartialView(await PaginatedList<JobOfferViewModel>.CreateAsync(result, pageNumber, pageSize));
        }

        /// <summary>
        /// Obtiene el detalle de una oferta laboral
        /// </summary>
        /// <param name="id">Identificador de la oferta laboral</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var userId = _userManager.GetUserId(User);
            var student = await _studentService.GetStudentByUser(userId);

            var jobOffer = await _jobOfferService.GetWithIncludes(id);
            var model = new DetailViewModel
            {
                Id = jobOffer.Id,
                Position = jobOffer.Position,
                Address = jobOffer.Company.User.Address,
                Functions = jobOffer.Functions,
                TimeLeft = (jobOffer.EndDate.ToDefaultTimeZone() - DateTime.UtcNow.ToDefaultTimeZone()).Days,
                Salary = jobOffer.Salary,
                Type = ConstantHelpers.JobOffer.Type.VALUES[jobOffer.Type],
                WorkType = ConstantHelpers.JobOffer.WorkType.VALUES[jobOffer.WorkType],
                MinimunFormationRequired = ConstantHelpers.JobOffer.MinimumFormationRequired.VALUES[jobOffer.MinimumFormationRequired],
                PublishDate = jobOffer.CreatedAt.Value.ToDefaultTimeZone().ToLongDateString(),
                Careers = string.Join(", ", jobOffer.JobOfferCareers.Select(c => c.Career.Name).ToList()),
                Abilities = string.Join(", ", jobOffer.JobOfferAbilities.Select(a => $"{a.Ability.Description} ({ConstantHelpers.AbilityLevel.VALUES[a.Level]})").ToList()),
                Languages = string.Join(", ", jobOffer.JobOfferLanguages.Select(l => $"{l.Language.Name} ({ConstantHelpers.LanguageLevel.VALUES[l.Level]})").ToList()),
                CompanyImage = string.IsNullOrEmpty(jobOffer.Company.User.Picture) ? "/images/demo/company.jpg" : jobOffer.Company.User.Picture,
                CompanyDescription = jobOffer.Company.Description,
                CompanyRUC = jobOffer.Company.RUC,
                Company = jobOffer.Company.User.Name,
                Applied = jobOffer.JobOfferApplications.Any(a => a.StudentId == student.Id),
                Location = jobOffer.Location,
            };

            return View(model);
        }

        /// <summary>
        /// Aplica a una oferta laboral
        /// </summary>
        /// <param name="id">Identificador de la oferta laboral</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("aplicar")]
        public async Task<IActionResult> Apply(Guid id)
        {
            var userId = _userManager.GetUserId(User);

            var student = await _studentService.GetStudentByUser(userId);

            if (student == null) return BadRequest("Ocurrió un problema en el servidor");

            if (await _context.JobOfferApplications.AnyAsync(x => x.StudentId == student.Id && x.JobOfferId == id))
            {
                return BadRequest("Ya se encuentra su postulación realizada");
            }

            if (!await _context.CurriculumVitaes.AnyAsync(x => x.StudentId == student.Id))
            {
                return BadRequest("Asegúrese que tenga un curriculum para poder postular a la oferta laboral");
            }

            try
            {
                var jobOfferApplication = new JobOfferApplication
                {
                    Date = DateTime.UtcNow,
                    JobOfferId = id,
                    StudentId = student.Id,
                    Status = ConstantHelpers.JobOfferApplication.Status.PENDING
                };
                await _jobOfferApplicationService.Insert(jobOfferApplication);

                return Ok();
            }
            catch (Exception e)
            {

                return BadRequest("Sucedio un error");
            }


        }

        [HttpPost("cancelar-postulacion")]
        public async Task<IActionResult> CancelJobOfferApplication(Guid id)
        {
            var userId = _userManager.GetUserId(User);

            var student = await _studentService.GetStudentByUser(userId);

            var jobOffer = await _context.JobOffers
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (jobOffer == null || student == null)
                return BadRequest("Sucedio un error");

            var jobOfferApplication = await _context.JobOfferApplications
                .Where(x => x.StudentId == student.Id && x.JobOfferId == jobOffer.Id)
                .FirstOrDefaultAsync();

            if (jobOfferApplication == null)
                return BadRequest("Sucedio un error");

            if (jobOfferApplication.Status != ConstantHelpers.JobOfferApplication.Status.PENDING)
                return BadRequest("La postulación no se puede cancelar, ya que no se encuentra pendiente");

            if (jobOffer.EndDate < DateTime.UtcNow)
                return BadRequest("Se ha terminado el tiempo para poder postular o cancelar");

            await _jobOfferApplicationService.Delete(jobOfferApplication);

            return Ok();
        }
    }
}
