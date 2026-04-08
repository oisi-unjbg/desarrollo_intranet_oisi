using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.ADMISSION.Models;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Report")]
    [Route("reporte/ingresantes")]
    public class IncomingController : BaseController
    {
        private readonly IPostulantService _postulantService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IApplicationTermService _applicationTermService;
        private readonly ITermService _termService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IChannelService _channelService;
        private readonly IVocationalTestAnswerCareerPostulantService _vocationalTestAnswerCareerPostulantService;

        public IncomingController(
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IPostulantService postulantService,
            IFacultyService facultyService,
            ICareerService careerService,
            IAdmissionTypeService admissionTypeService,
            IChannelService channelService,
            IApplicationTermService applicationTermService,
            ITermService termService,
            IDepartmentService departmentService,
            IVocationalTestAnswerCareerPostulantService vocationalTestAnswerCareerPostulantService,
            IProvinceService provinceService) : base(userManager, dataTablesService)
        {
            _vocationalTestAnswerCareerPostulantService=vocationalTestAnswerCareerPostulantService;
            _postulantService = postulantService;
            _facultyService = facultyService;
            _careerService = careerService;
            _admissionTypeService = admissionTypeService;
            _applicationTermService = applicationTermService;
            _termService = termService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _channelService = channelService;
        }

        /// <summary>
        /// Obtiene la vista inicial de los ingresantes
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el resultado de los ingresantes segun filtros
        /// </summary>
        /// <param name="facultyId">Identificador de facultad</param>
        /// <param name="termId">Identificador de periodo académico</param>
        /// <param name="applicationtermId">Perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("resultado-ingresantes/get")]
        public async Task<IActionResult> GetIncomingResult(Guid? facultyId, Guid termId, Guid? applicationtermId)
        {
            var careers = await GetCareersByFacultyId(facultyId);

            //var applicationTermActive = await _applicationTermService.GetActiveTerm();
            var model = new ChartJsModel();
            var datasetAccepted = new Dataset
            {
                Label = "Aprobados"
            };
            var datasetNotAccepted = new Dataset
            {
                Label = "Desaprobados"
            };

            var postulants = new List<ENTITIES.Models.Admission.Postulant>();

            if (termId != Guid.Empty)
                postulants = (await _postulantService.GetAllPostulantsByFilters(facultyId: facultyId, termId: termId, applicationTermId: applicationtermId, admissionState: ConstantHelpers.Postulant.AdmissionState.ADMITTED)).ToList();
            else
            {
                var termActive = await _termService.GetActiveTerm();
                if (termActive == null)
                    termActive = new ENTITIES.Models.Enrollment.Term();
                postulants = (await _postulantService.GetAllPostulantsByFilters(facultyId: facultyId, termId: termActive.Id, applicationTermId: applicationtermId, admissionState: ConstantHelpers.Postulant.AdmissionState.ADMITTED)).ToList();
            }


            for (int i = 0; i < careers.Count; i++)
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
        /// Obtiene una lista de las Escuelas Profesionales segun facultad
        /// </summary>
        /// <param name="facultyId">Identificador de facultad</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        private async Task<List<Career>> GetCareersByFacultyId(Guid? facultyId)
        {
            var careers = new List<Career>();

            if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR))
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

            return careers;
        }

        /// <summary>
        /// Obtiene los 10 primeros resultados del examen de postulacion de los estudiantes admitidos por filtro
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la Escuela Profesional</param>
        /// <param name="admissionTypeId">Identificador del tipo de admision</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("top-por-carrera/get")]
        public async Task<IActionResult> GetTopScoresPerCareer(Guid? termId, Guid? applicationTermId, Guid? facultyId, Guid? careerId, Guid? admissionTypeId)
        {
            var topScores = await _postulantService.GetTopScoresPerCareer(termId, facultyId, careerId, admissionTypeId, applicationTermId, ConstantHelpers.Postulant.AdmissionState.ADMITTED);

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = topScores
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las escuelas profesionales por facultad
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <returns>Retorna una lista de Escuelas profesionales en formato para el select</returns>
        [HttpGet("facultad/{facultyId}/carreras/get")]
        public async Task<IActionResult> GetFacultyCareers(Guid? facultyId)
        {
            var careers = await GetCareersByFacultyId(facultyId);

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
        /// Obtiene el reporte  ingresantes por tipo de admision y filtros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("ingresantes-por-tipoadmision/get")]
        public async Task<IActionResult> GetIncomingPerAdmissionType(Guid? termId, Guid? facultyId, Guid? careerId, Guid? applicationTermId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term =await _termService.GetActiveTerm();
                if (term == null)
                    term =new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, applicationTermId, termId, ConstantHelpers.Postulant.AdmissionState.ADMITTED, null, null, User);

            var postulants = allPostulants.Select(x => x.AdmissionTypeId).ToList();

            var admissionTypes = (await _admissionTypeService.GetAllAdmissionTypes())
                .OrderBy(x => x.Name).ToList();

            var model = new ChartJsModel();
            var dataset = new Dataset();

            foreach (var item in admissionTypes)
            {
                var count = postulants.Count(x => x == item.Id);

                model.Labels.Add(item.Name);
                dataset.Label = "Modalidades de Ingreso";
                dataset.Data.Add(count);
            }

            model.Datasets.Add(dataset);

            return Ok(model);
        }

        /// <summary>
        /// Obtiene el reporte  ingresantes asociados por departamentos
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("ingresantes-por-departamento")]
        public async Task<IActionResult> GetIncomingByDepartment(Guid? termId, Guid? facultyId, Guid? careerId, Guid? applicationTermId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    term =new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }

            var departments = (await _departmentService.GetAll()).OrderBy(x => x.Name).ToList();

            var model = new ChartJsModel();
            var dataset = new Dataset();

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, applicationTermId, termId, ConstantHelpers.Postulant.AdmissionState.ADMITTED, null, null, User);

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
        /// Obtiene el reporte de ingresantes asociados por provincia
        /// </summary>
        /// <param name="departmentIndex">Indicador del departamento</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("ingresantes-por-departamento/{departmentIndex}/provincia")]
        public async Task<IActionResult> GetIncomingByProvince(int departmentIndex, Guid? termId, Guid? applicationTermId, Guid? facultyId, Guid? careerId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    term =new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }

            var departments = (await _departmentService.GetAll()).OrderBy(x => x.Name).ToList();

            var provinces = (await _provinceService.GetAll())
                .Where(x => x.DepartmentId == departments[departmentIndex].Id)
                .ToList();

            var model = new ChartJsModel();
            var dataset = new Dataset();

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, applicationTermId, termId, ConstantHelpers.Postulant.AdmissionState.ADMITTED, null, null, User); //, applicationTermId);

            var postulants = allPostulants.Select(x => x.ProvinceId).ToList();

            foreach (var province in provinces)
            {
                var count = postulants.Count(x => x == province.Id);

                model.Labels.Add(province.Name);
                dataset.Data.Add(count);
            }

            model.Datasets.Add(dataset);
            return Ok(model);
        }

        /// <summary>
        /// Obtiene el reporte ingresantes por Sexo
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("ingresantes-por-sexo/get")]
        public async Task<IActionResult> GetIncomingPerSexType(Guid? termId, Guid? facultyId, Guid? careerId, Guid? applicationTermId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    term =new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, applicationTermId, termId, ConstantHelpers.Postulant.AdmissionState.ADMITTED, null, null, User);

            var postulants = allPostulants.Select(x => x.Sex).ToList();


            var model = new ChartJsModel();
            var dataset = new Dataset();

            dataset.Label = "Modalidades de Ingreso";

            model.Labels.Add(CORE.Helpers.ConstantHelpers.SEX.VALUES[CORE.Helpers.ConstantHelpers.SEX.MALE]);
            dataset.Data.Add(postulants.Count(x => x == CORE.Helpers.ConstantHelpers.SEX.MALE));

            model.Labels.Add(CORE.Helpers.ConstantHelpers.SEX.VALUES[CORE.Helpers.ConstantHelpers.SEX.FEMALE]);
            dataset.Data.Add(postulants.Count(x => x == CORE.Helpers.ConstantHelpers.SEX.FEMALE));

            model.Datasets.Add(dataset);

            return Ok(model);
        }

        /// <summary>
        /// Obtiene el reporte ingresantes por Escuela Profesional
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("ingresantes-por-carrera/get")]
        public async Task<IActionResult> GetIncomingPerCareer(Guid? termId, Guid? facultyId, Guid? applicationTermId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    term =new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, null, applicationTermId, termId, ConstantHelpers.Postulant.AdmissionState.ADMITTED, null, null, User);

            var postulants = allPostulants.Select(x => x.CareerId).ToList();

            var careers = (await _careerService.GetAll())
                .OrderBy(x => x.Name).ToList();

            if (facultyId.HasValue && facultyId != Guid.Empty)
            {
                careers = careers.Where(x => x.FacultyId == facultyId).ToList();
            }

            var model = new ChartJsModel();
            var dataset = new Dataset();

            dataset.Label = "Escuelas Profesionales";

            foreach (var item in careers)
            {
                var count = postulants.Count(x => x == item.Id);

                model.Labels.Add(item.Name);
                dataset.Data.Add(count);
            }

            model.Datasets.Add(dataset);
            return Ok(model);
        }

        /// <summary>
        /// Obtiene el reporte ingresantes por canal
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("ingresantes-por-canal/get")]
        public async Task<IActionResult> GetIncomingPerChannel(Guid? facultyId, Guid? careerId, Guid? applicationTermId)
        {
            if (!applicationTermId.HasValue || applicationTermId == Guid.Empty)
            {
                var applicationTerm = await _applicationTermService.GetActiveTerm();
                if (applicationTerm != null) applicationTermId = applicationTerm.Id;
            }

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, applicationTermId, null, ConstantHelpers.Postulant.AdmissionState.ADMITTED, null, null, User);

            var postulants = allPostulants.Select(x => x.ChannelId).ToList();

            var channels = (await _channelService.GetAll())
                .OrderBy(x => x.Name).ToList();

            var model = new ChartJsModel();
            var dataset = new Dataset();

            dataset.Label = "Canales";

            foreach (var item in channels)
            {
                var count = postulants.Count(x => x == item.Id);

                model.Labels.Add(item.Name);
                dataset.Data.Add(count);
            }

            model.Datasets.Add(dataset);
            return Ok(model);
        }

        /// <summary>
        /// Obtiene el reporte ingresantes por tipo de educación escolar
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("ingresantes-por-colegio/get")]
        public async Task<IActionResult> GetIncomingPerSchoolType(Guid? facultyId, Guid termId, Guid? applicationtermId)
        {
            var careers = await GetCareersByFacultyId(facultyId);

            var model = new ChartJsModel();
            var datasetpublic = new Dataset
            {
                Label =ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC]
            };
            var datasetprivate = new Dataset
            {
                Label = ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE]
            };
            var datasetparochial = new Dataset
            {
                Label = ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[ConstantHelpers.SECONDARY_EDUCATION_TYPE.PAROCHIAL]
            };
            var datasetother = new Dataset
            {
                Label = ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[ConstantHelpers.SECONDARY_EDUCATION_TYPE.OTHER]
            };

            var postulants = new List<ENTITIES.Models.Admission.Postulant>();

            if (termId != Guid.Empty)
                postulants = (await _postulantService.GetAllPostulantsByFilters(facultyId: facultyId, termId: termId, applicationTermId: applicationtermId)).ToList();
            else
            {
                var termActive = await _termService.GetActiveTerm();
                if (termActive == null)
                    termActive = new ENTITIES.Models.Enrollment.Term();
                postulants = (await _postulantService.GetAllPostulantsByFilters(facultyId: facultyId, termId: termActive.Id, applicationTermId: applicationtermId)).ToList();
            }


            for (int i = 0; i < careers.Count; i++)
            {
                model.Labels.Add(careers[i].Name);

                var publics = postulants.Where(x => x.CareerId == careers[i].Id&& x.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC).Count();
                datasetpublic.Data.Add(publics);

                var privates = postulants.Where(x => x.CareerId == careers[i].Id&& x.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE).Count();
                datasetprivate.Data.Add(privates);

                var parochials = postulants.Where(x => x.CareerId == careers[i].Id&& x.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.PAROCHIAL).Count();
                datasetparochial.Data.Add(parochials);

                var others = postulants.Where(x => x.CareerId == careers[i].Id&&x.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.OTHER).Count();
                datasetother.Data.Add(others);
            }

            model.Datasets.Add(datasetpublic);
            model.Datasets.Add(datasetprivate);
            model.Datasets.Add(datasetparochial);
            model.Datasets.Add(datasetother);

            return Ok(model);
        }

        /// <summary>
        /// Obtiene el reporte ingresantes por edad
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("ingresantes-por-edad/get")]
        public async Task<IActionResult> GetIncomingByAgeRange(Guid? facultyId, Guid termId, Guid? applicationtermId)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    term =new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }

            return Ok(await _postulantService.GetPostulantByAgeRangeChart(facultyId, termId, applicationtermId, ConstantHelpers.Postulant.AdmissionState.ADMITTED));
        }
    }
}
