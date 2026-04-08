using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENROLLMENT.Model;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD)]
    [Area("Admin")]
    [Route("admin/reporte_admision")]
    public class ReportAdmissionController : BaseController
    {
        private readonly IPostulantService _postulantService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IApplicationTermService _applicationTermService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;

        public ReportAdmissionController(UserManager<ApplicationUser> userManager, IPostulantService postulantService,
            IFacultyService facultyService, ICareerService careerService, IAdmissionTypeService admissionTypeService,
            IApplicationTermService applicationTermService, IDepartmentService departmentService, IProvinceService provinceService) : base(userManager)
        {
            _postulantService = postulantService;
            _facultyService = facultyService;
            _careerService = careerService;
            _admissionTypeService = admissionTypeService;
            _applicationTermService = applicationTermService;
            _departmentService = departmentService;
            _provinceService = provinceService;
        }
        /// <summary>
        /// Vista inicial de los reportes de admisión
        /// </summary>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var faculties = (await _facultyService.GetAll())
                .Select(x => new SelectListItem
                {
                    Value = $"{x.Id}",
                    Text = x.Name
                })
                .OrderBy(x => x.Text)
                .ToList();

            var careers = (await _careerService.GetAll())
                .Select(x => new SelectListItem
                {
                    Value = $"{x.Id}",
                    Text = x.Name
                })
                .OrderBy(x => x.Text)
                .ToList();

            if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR))
            {
                var userId = _userManager.GetUserId(User);
                var careersFilter = (await _careerService.GetCareerByUserCoordinatorId(userId)).ToList();

                faculties = faculties.Where(x => careersFilter.Any(c => c.FacultyId.ToString() == x.Value)).ToList();
                careers = careers.Where(x => careersFilter.Any(c => c.Id.ToString() == x.Value)).ToList();
            }

            faculties.Insert(0, new SelectListItem { Text = " Todo ", Value = "" });
            ViewBag.Faculties = faculties;

            careers.Insert(0, new SelectListItem { Text = "Todo", Value = "" });
            ViewBag.Careers = careers;

            var admissionTypes = (await _admissionTypeService.GetAllAdmissionTypes())
                .Select(x => new SelectListItem
                {
                    Value = $"{x.Id}",
                    Text = x.Name
                })
                .OrderBy(x => x.Text)
                .ToList();
            admissionTypes.Insert(0, new SelectListItem { Text = " Todo ", Value = "" });
            ViewBag.AdmissionTypes = admissionTypes;

            var applicationTerms = (await _applicationTermService.GetAllApplicationTermsWithData())
                .Select(x => new SelectListItem
                {
                    Value = $"{x.Id}",
                    Text = x.Term.Name,
                    Selected = (x.Term.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE) ? true : false
                })
                .OrderByDescending(x => x.Text)
                .ToList();
            ViewBag.ApplicationTerms = applicationTerms;

            return View();
        }
        /// <summary>
        /// Retorna la información totalizada de aprobados y desaprobados en formato para elementos ChartJs
        /// </summary>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="applicationtermId">Id del proceso de admisión</param>
        /// <returns>Objeto con total de admitidos y desaprobados</returns>
        [HttpGet("resultado-postulantes/get")]
        public async Task<IActionResult> GetPostulantsResult(Guid? facultyId, Guid? applicationtermId)
        {
            var careers = new List<Career>();

            if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR))
            {
                var userId = _userManager.GetUserId(User);
                careers = (await _careerService.GetCareerByUserCoordinatorId(userId)).ToList();

                if (facultyId.HasValue && facultyId != Guid.Empty)
                    careers = careers.Where(x => x.FacultyId == facultyId).ToList();
            }
            else
            {
                if (facultyId.HasValue && facultyId != Guid.Empty)
                {
                    careers = await _careerService.GetAllByfacultyId(facultyId.Value);
                }
                else
                {
                    careers = (await _careerService.GetAll()).ToList();
                }
            }

            var applicationTermActive = await _applicationTermService.GetActiveTerm();
            var model = new ChartJsModel();
            var datasetAccepted = new Dataset
            {
                Label = "Aprobados"
            };
            var datasetNotAccepted = new Dataset
            {
                Label = "Desaprobados"
            };

            var postulants = new List<Postulant>();

            if (applicationtermId.HasValue)
                postulants = (await _postulantService.GetAllPostulantsByFilters(applicationTermId: applicationtermId.Value)).ToList();
            else
                postulants = (await _postulantService.GetAllPostulantsByFilters(applicationTermId: applicationTermActive.Id)).ToList();

            for (var i = 0; i < careers.Count; i++)
            {
                model.Labels.Add(careers[i].Name);

                var accepted = postulants.Where(x => x.CareerId == careers[i].Id && x.Accepted).Count();
                datasetAccepted.Data.Add(accepted);

                var notAccepted = postulants.Where(x => x.CareerId == careers[i].Id && !x.Accepted).Count();
                datasetNotAccepted.Data.Add(notAccepted);
            }

            model.Datasets.Add(datasetAccepted);
            model.Datasets.Add(datasetNotAccepted);

            return Ok(model);
        }
        /// <summary>
        /// Retorna la lista de los 10 postulantes con mejor puntaje según los filtros del usuario
        /// </summary>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="admissionTypeId">Id de la modalidad de admisión</param>
        /// <param name="applicationTermId">Id del proceso de admisión</param>
        /// <returns>Lista de postulantes</returns>
        [HttpGet("top-por-carrera/get")]
        public async Task<IActionResult> GetTopScoresPerCareer(Guid? facultyId, Guid? careerId, Guid? admissionTypeId, Guid? applicationTermId)
        {
            var topScores = await _postulantService.GetTopScoresPerCareer(facultyId, careerId, admissionTypeId, applicationTermId);
            return Ok(topScores);
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales de una facultad en formato para elementos Select
        /// </summary>
        /// <param name="facultyId">Id de la facultad</param>
        /// <returns>Objeto con lista de escuelas</returns>
        [HttpGet("facultad/{facultyId}/carreras/get")]
        public async Task<IActionResult> GetFacultyCareers(Guid? facultyId)
        {
            var careers = new List<Career>();

            if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR))
            {
                var userId = _userManager.GetUserId(User);
                careers = (await _careerService.GetCareerByUserCoordinatorId(userId)).ToList();

                if (facultyId.HasValue && facultyId != Guid.Empty)
                    careers = careers.Where(x => x.FacultyId == facultyId).ToList();
            }
            else
            {
                if (facultyId.HasValue && facultyId != Guid.Empty)
                {
                    careers = await _careerService.GetAllByfacultyId(facultyId.Value);
                }
                else
                {
                    careers = (await _careerService.GetAll()).ToList();
                }
            }

            var items = careers
                .Select(x => new SelectListItem
                {
                    Value = $"{x.Id}",
                    Text = x.Name
                })
                .OrderBy(x => x.Text)
                .ToList();

            items.Insert(0, new SelectListItem { Value = "", Text = "Todo" });

            return Ok(items);
        }
        /// <summary>
        /// Retorna la lista de modalidades y la cantidad de postulantes por cada una en formato para elementos ChartJs
        /// </summary>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="applicationTermId">Id del proceso de admisión</param>
        /// <returns>Objeto con la lista de modalidades</returns>
        [HttpGet("postulantes-por-tipoadmision/get")]
        public async Task<IActionResult> GetPostulantsPerAdmissionType(Guid? facultyId, Guid? careerId, Guid? applicationTermId)
        {
            if (!applicationTermId.HasValue || applicationTermId == Guid.Empty)
            {
                var applicationTerm = await _applicationTermService.GetActiveTerm();
                if (applicationTerm != null) applicationTermId = applicationTerm.Id;
            }

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, applicationTermId, null, null, null, null, User);

            //if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR))
            //{
            //    var userId = _userManager.GetUserId(User);
            //    careers = (await _careerService.GetCareerByUserCoordinatorId(userId)).ToList();

            //    if (facultyId.HasValue && facultyId != Guid.Empty)
            //        careers = careers.Where(x => x.FacultyId == facultyId).ToList();
            //}

            var postulants = allPostulants.Select(x => x.AdmissionTypeId).ToList();

            var admissionTypes = (await _admissionTypeService.GetAllAdmissionTypes())
                .OrderBy(x => x.Name).ToList();

            var model = new ChartJsModel();
            var dataset = new Dataset();

            foreach (var item in admissionTypes)
            {
                var count = postulants.Count(x => x == item.Id);

                if (count > 0)
                {
                    model.Labels.Add(item.Name);
                    dataset.Label = "Modalidades de Ingreso";
                    dataset.Data.Add(count);
                }
            }

            model.Datasets.Add(dataset);

            return Ok(model);
        }
        /// <summary>
        /// Retorna la cantidad de postulantes inscritos por departamentos del Perú en formato para elementos ChartJs
        /// </summary>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="applicationTermId">Id del proceso de admisión</param>
        /// <returns>Objeto con lista de departamentos</returns>
        [HttpGet("postulantes-por-departamento")]
        public async Task<IActionResult> GetPostulantsByDepartment(Guid? facultyId, Guid? careerId, Guid? applicationTermId)
        {

            var departments = (await _departmentService.GetAll()).OrderBy(x => x.Name).ToList();

            var model = new ChartJsModel();
            var dataset = new Dataset();

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, applicationTermId, null, null, null, null, User);

            var postulants = allPostulants.Select(x => x.DepartmentId).ToList();

            foreach (var department in departments)
            {
                var count = postulants.Count(x => x == department.Id);

                //if (count > 0)
                //{
                model.Labels.Add(department.Name);
                dataset.Data.Add(count);
                //}              
            }
            model.Datasets.Add(dataset);
            return Ok(model);
        }
        /// <summary>
        /// Retorna la cantidad de inscritos por cada provincia de un departamento seleccionado en formato para elementos ChartJs
        /// </summary>
        /// <param name="departmentIndex">Index del departamento</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Objeto con la lista de provincias</returns>
        [HttpGet("postulantes-por-departamento/{departmentIndex}/provincia")]
        public async Task<IActionResult> GetPostulantsByProvince(int departmentIndex, Guid? facultyId, Guid? careerId)
        {
            var departments = (await _departmentService.GetAll()).OrderBy(x => x.Name).ToList();

            var provinces = (await _provinceService.GetAll())
                .Where(x => x.DepartmentId == departments[departmentIndex].Id)
                .ToList();

            var model = new ChartJsModel();
            var dataset = new Dataset();

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, null, null, null, null, null, User); //, applicationTermId);

            var postulants = allPostulants.Select(x => x.ProvinceId).ToList();

            foreach (var province in provinces)
            {
                var count = postulants.Count(x => x == province.Id);

                if (count > 0)
                {
                    model.Labels.Add(province.Name);
                    dataset.Data.Add(count);
                }
            }

            model.Datasets.Add(dataset);
            return Ok(model);
        }
    }
}
