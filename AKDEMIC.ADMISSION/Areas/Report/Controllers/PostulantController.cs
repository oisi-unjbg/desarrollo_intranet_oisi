using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.ADMISSION.Models;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Report")]
    [Route("reporte/postulantes")]
    public class PostulantController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IPostulantService _postulantService;
        private readonly ICareerService _careerService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IApplicationTermService _applicationTermService;
        private readonly ITermService _termService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IChannelService _channelService;
        private readonly IVocationalTestAnswerCareerPostulantService _vocationalTestAnswerCareerPostulantService;
        private readonly AkdemicContext _context;
        private IWebHostEnvironment _hostingEnvironment;
        public PostulantController(
            IDataTablesService dataTablesService,
            AkdemicContext context,
            IWebHostEnvironment hostingEnvironment,
            UserManager<ApplicationUser> userManager,
            IPostulantService postulantService,
            ICareerService careerService,
            IAdmissionTypeService admissionTypeService,
            IChannelService channelService,
            IApplicationTermService applicationTermService,
            ITermService termService,
            IDepartmentService departmentService,
            IVocationalTestAnswerCareerPostulantService vocationalTestAnswerCareerPostulantService,
            IProvinceService provinceService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService) : base(userManager, dataTablesService)
        {
            _vocationalTestAnswerCareerPostulantService = vocationalTestAnswerCareerPostulantService;
            _postulantService = postulantService;
            _careerService = careerService;
            _admissionTypeService = admissionTypeService;
            _applicationTermService = applicationTermService;
            _termService = termService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _channelService = channelService;
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
        }

        /// <summary>
        /// Obtiene la vista inicial de reporte de postulantes
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los postulantes segun el filtro, con los parametros del siries
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("siries/get")]
        public async Task<IActionResult> GetSiriesResult(string applicationTermsId, Guid termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var applicationTerms = JsonConvert.DeserializeObject<List<Guid>>(applicationTermsId);
            var result = await _postulantService.GetSiriesResult(sentParameters, Guid.Empty, termId, applicationTerms);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el reporte siries en formato excel según los filtros
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un archivo en formato excel</returns>
        [HttpGet("siries/excel/get")]
        public async Task<IActionResult> GetSiriesExcel(Guid applicationTermId, Guid termId)
        {

            var data = await _postulantService.GetSiriesExcelResult(applicationTermId, termId);

            var dt = new DataTable
            {
                TableName = "Reporte Siries"
            };
            var cont = 0;
            dt.Columns.Add("Tipo de documento");
            dt.Columns.Add("Nro Documento");
            dt.Columns.Add("Apellido paterno");
            dt.Columns.Add("Apellido materno");
            dt.Columns.Add("Nombres");
            dt.Columns.Add("Género");
            dt.Columns.Add("Fecha de nacimiento");
            dt.Columns.Add("¿Discap.?");
            dt.Columns.Add("Tipo discapacidad");
            dt.Columns.Add("Periodo postulacion");
            dt.Columns.Add("Local");
            dt.Columns.Add("Escuela de primera opción");
            dt.Columns.Add("Escuela de segunda opción");
            dt.Columns.Add("Modalidad admisión");
            dt.Columns.Add("Modalidad de estudios");
            dt.Columns.Add("Puntaje postulante");
            dt.Columns.Add("¿Es ingresante?");
            dt.Columns.Add("Escuela de ingreso");
            dt.Columns.Add("Identidad étnica");
            dt.Columns.Add("Correo institucional");
            dt.Columns.Add("Correo personal");
            dt.Columns.Add("Teléfono");
            dt.Columns.Add("Celular");

            foreach (var item in data)
                dt.Rows.Add(
                     //cont++,
                     ConstantHelpers.DOCUMENT_TYPES.VALUES[item.DocumentType],
                    item.Document,
                    item.PaternalSurname,
                    item.MaternalSurname,
                    item.Name,
                     ConstantHelpers.SEX.VALUES.ContainsKey(item.Sex) ? ConstantHelpers.SEX.VALUES[item.Sex] : "--",
                    item.BirthDate.ToLocalDateFormat(),
                    item.HasDiscapacity ? "SI" : "NO",
                    item.DiscapacityType ?? "--",
                    item.ApplicationTerm.Name,
                    item.Campus.Name,
                    item.Career.Name.ToUpper(),
                    "",
                    item.AdmissionType.Name,
                    "",
                    item.FinalScore,
                    item.AdmissionState == ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED ? "SI" : "NO",
                    item.AdmissionState == ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED ? item.Career.Name : "--",
                    ConstantHelpers.Student.RacialIdentity.VALUES.ContainsKey(item.RacialIdentity) ? ConstantHelpers.Student.RacialIdentity.VALUES[item.RacialIdentity] : ConstantHelpers.Student.RacialIdentity.VALUES[ConstantHelpers.Student.RacialIdentity.OTHER],
                    "",
                    item.Email,
                    item.Phone1,
                    item.Phone2
                    );

            dt.AcceptChanges();

            string fileName = $"Reporte siries.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("sunedu-excel")]
        public async Task<IActionResult> GetSuneduExcel(Guid applicationTermId, Guid termId)
        {
            var data = await _postulantService.GetSiriesExcelResult(applicationTermId, termId);

            var dt = new DataTable
            {
                TableName = "POSTULANTES"
            };


            dt.Columns.Add("CODIGO_SEDE_FILIAL");
            dt.Columns.Add("TIPO_PROCESO");
            dt.Columns.Add("PROCESO_ADMISION");
            dt.Columns.Add("NUMERO_CONVOCATORIA");
            dt.Columns.Add("TIPO_DOCUMENTO");
            dt.Columns.Add("NRO_DOCUMENTO");
            dt.Columns.Add("NOMBRES");
            dt.Columns.Add("PRIMER_APELLIDO");
            dt.Columns.Add("SEGUNDO_APELLIDO");
            dt.Columns.Add("APELLIDO_CASADA");
            dt.Columns.Add("SOLO_UN_APELLIDO");
            dt.Columns.Add("SEXO");
            dt.Columns.Add("FECHA_NACIMIENTO");
            dt.Columns.Add("PAIS_NACIMIENTO");
            dt.Columns.Add("NACIONALIDAD");
            dt.Columns.Add("UBIGEO_NACIMIENTO");
            dt.Columns.Add("UBIGEO_DOMICILIO");
            dt.Columns.Add("CONDICION_DISCAPACIDAD");
            dt.Columns.Add("TIPO_DISCAPACIDAD");
            dt.Columns.Add("CELULAR");
            dt.Columns.Add("CORREO_PERSONAL");
            dt.Columns.Add("CODIGO_FACULTAD_UNIDAD");
            dt.Columns.Add("CODIGO_PROGRAMA_OPCIONES");
            dt.Columns.Add("FECHA_POSTULACION");
            dt.Columns.Add("PUNTAJE_OBTENIDO");
            dt.Columns.Add("MODALIDAD_ADMISION");
            dt.Columns.Add("MODALIDAD_ESTUDIO");
            dt.Columns.Add("ES_INGRESANTE");
            dt.Columns.Add("CODIGO_FACULTAD_UNIDAD_INGRESO");
            dt.Columns.Add("CODIGO_PROGRAMA_INGRESO");
            dt.Columns.Add("CORREO_INSTITUCIONAL");
            dt.Columns.Add("CODIGO_ORCID");

            foreach (var item in data)
            {
                var documentType = 1;
                switch (item.DocumentType)
                {
                    case ConstantHelpers.DOCUMENT_TYPES.PASSPORT: documentType = 2; break;
                    case ConstantHelpers.DOCUMENT_TYPES.FOREIGN_RESIDENT_IDENTIFICATION_CARD: documentType = 3; break;
                    case ConstantHelpers.DOCUMENT_TYPES.PROVISIONAL_DOCUMENT: documentType = 6; break;
                    case ConstantHelpers.DOCUMENT_TYPES.IDENTITY_CARD: documentType = 7; break;
                    default:
                        break;
                }

                dt.Rows.Add(
                       item.Campus.Code,
                       "",
                       "",
                       "",
                       documentType,
                       item.Document,
                       item.Name,
                       item.PaternalSurname,
                       item.MaternalSurname,
                       "",
                       string.IsNullOrEmpty(item.PaternalSurname) || string.IsNullOrEmpty(item.MaternalSurname) ? 1 : 0,
                       ConstantHelpers.SEX.VALUES.ContainsKey(item.Sex) ? ConstantHelpers.SEX.VALUES[item.Sex] : "--",
                       item.BirthDate.ToLocalDateFormat(),
                       item.BirthCountry.Name,
                       item.NationalityCountry.Name,
                       "",
                       "",
                       item.HasDiscapacity ? "SI" : "NO",
                       "",
                       item.Phone1,
                       item.Email,
                       item.Career.Faculty.Code,
                       item.Career.Code,
                       item.RegisterDate,
                       item.FinalScore,
                       item.AdmissionType.Name,
                       "",
                       item.AdmissionState == ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED ? "SI" : "NO",
                       item.AdmissionState == ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED ? item.Career.Faculty.Code : "",
                       item.AdmissionState == ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED ? item.Career.Code : "",
                       item.StudentId.HasValue ? item.Student.User.Email : "",
                       ""
                       );

            }

            dt.AcceptChanges();

            string fileName = $"POSTULANTES SUNEDU.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.Columns().AdjustToContents();

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }


        /// <summary>
        /// Obtiene el reporte siries en formato PDF según los filtros
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("siries/pdf/get")]
        public async Task<IActionResult> GetSiriesPdf(Guid applicationTermId, Guid termId)
        {
            try
            {
                var viewModel = await _postulantService.GetSiriesExcelResult(applicationTermId, termId);
                string viewToString = "";
                viewToString = await _viewRenderService.RenderToStringAsync($"/Areas/Report/Views/Postulant/GetSiriesPdf.cshtml", viewModel);
                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8" },

                };

                var globalSettings = new DinkToPdf.GlobalSettings();
                globalSettings.ColorMode = DinkToPdf.ColorMode.Color;
                globalSettings.Orientation = DinkToPdf.Orientation.Landscape;
                globalSettings.PaperSize = DinkToPdf.PaperKind.A4;
                globalSettings.Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 30, Left = 3, Right = 3 };

                var pdf = new DinkToPdf.HtmlToPdfDocument
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                var fileByte = _dinkConverter.Convert(pdf);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                return File(fileByte, "application/pdf", "Reporte siries.pdf");

            }
            catch (Exception e)
            {
                return BadRequest("No se pudo descargar el archivo");
            }
        }


        /// <summary>
        /// Obtiene el reporte de los postulantes aprobados y desaprobados
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("resultado-postulantes/get")]
        public async Task<IActionResult> GetPostulantsResult(Guid? facultyId, Guid termId, string applicationtermsId)
        {
            var careers = await GetCareersByFacultyId(facultyId);
            var applicationTerms = JsonConvert.DeserializeObject<List<Guid>>(applicationtermsId);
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
                postulants = (await _postulantService.GetAllPostulantsByFilters(facultyId: facultyId, termId: termId, applicationTermsId: applicationTerms)).ToList();
            else
            {
                var termActive = await _termService.GetActiveTerm();
                if (termActive == null)
                    termActive = new ENTITIES.Models.Enrollment.Term();
                postulants = (await _postulantService.GetAllPostulantsByFilters(facultyId: facultyId, termId: termActive.Id, applicationTermsId: applicationTerms)).ToList();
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
        /// Obtiene una lista de escuelas por facultad
        /// </summary>
        /// <param name="facultyId">Identificador de facultad</param>
        /// <returns>Retorna una lista de escuelas profesionales</returns>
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
        /// Obtiene los 10 primeros postulantes con puntaje top por Escuela profesional y filtros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <param name="admissionTypeId">Identificador del tipo de admision</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("top-por-carrera/get")]
        public async Task<IActionResult> GetTopScoresPerCareer(Guid? termId, string applicationTermsId, Guid? facultyId, Guid? careerId, Guid? admissionTypeId)
        {
            var applicationTerms = JsonConvert.DeserializeObject<List<Guid>>(applicationTermsId);

            var topScores = await _postulantService.GetTopScoresPerCareer(termId, facultyId, careerId, admissionTypeId, applicationTermsIds: applicationTerms);

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = topScores
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene escuelas profesionales por facultad
        /// </summary>
        /// <param name="facultyId">Identificador de facultad</param>
        /// <returns>Retorna un objeto con formato para select</returns>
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
        /// Obtiene los postulantes por tipo de admision
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>    
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("postulantes-por-tipoadmision/get")]
        public async Task<IActionResult> GetPostulantsPerAdmissionType(Guid? termId, Guid? facultyId, Guid? careerId, string applicationTermsId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    term = new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }
            var applicationTerms = JsonConvert.DeserializeObject<List<Guid>>(applicationTermsId);

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, null, termId, null, null, null, User, applicationTerms);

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
        /// Obtiene el reporte  postulantes asociados por departamentos
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("postulantes-por-departamento")]
        public async Task<IActionResult> GetPostulantsByDepartment(Guid? termId, Guid? facultyId, Guid? careerId, string applicationTermsId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    term = new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }

            var applicationTerms = JsonConvert.DeserializeObject<List<Guid>>(applicationTermsId);

            var departments = (await _departmentService.GetAll()).OrderBy(x => x.Name).ToList();

            var model = new ChartJsModel();
            var dataset = new Dataset();

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, null, termId, null, null, null, User, applicationTerms);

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
        /// Obtiene el reporte de postulantes asociados por provincia
        /// </summary>
        /// <param name="departmentIndex">Indicador del departamento</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("postulantes-por-departamento/{departmentIndex}/provincia")]
        public async Task<IActionResult> GetPostulantsByProvince(int departmentIndex, Guid? termId, string applicationTermsId, Guid? facultyId, Guid? careerId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    term = new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }

            var applicationTerms = JsonConvert.DeserializeObject<List<Guid>>(applicationTermsId);

            var departments = (await _departmentService.GetAll()).OrderBy(x => x.Name).ToList();

            var provinces = (await _provinceService.GetAll())
                .Where(x => x.DepartmentId == departments[departmentIndex].Id)
                .ToList();

            var model = new ChartJsModel();
            var dataset = new Dataset();

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, null, termId, null, null, null, User, applicationTerms); //, applicationTermId);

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
        /// Obtiene el reporte postulantes por Sexo
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("postulantes-por-sexo/get")]
        public async Task<IActionResult> GetPostulantsPerSexType(Guid? termId, Guid? facultyId, Guid? careerId, string applicationTermsId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    term = new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }

            var applicationTerms = JsonConvert.DeserializeObject<List<Guid>>(applicationTermsId);

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, null, termId, null, null, null, User, applicationTerms);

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
        /// Obtiene el reporte postulantes por Escuela Profesional
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("postulantes-por-carrera/get")]
        public async Task<IActionResult> GetPostulantsPerCareer(Guid? termId, Guid? facultyId, string applicationTermsId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    term = new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }
            var applicationTerms = JsonConvert.DeserializeObject<List<Guid>>(applicationTermsId);

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, null, null, termId, null, null, null, User, applicationTerms);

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
        /// Obtiene el reporte postulantes por canal
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("postulantes-por-canal/get")]
        public async Task<IActionResult> GetPostulantsPerChannel(Guid termId, Guid? facultyId, Guid? careerId, string applicationTermsId)
        {
            var applicationTerms = JsonConvert.DeserializeObject<List<Guid>>(applicationTermsId);

            var allPostulants = await _postulantService.GetAllPostulantsByFilters(facultyId, careerId, null, termId, null, null, null, User, applicationTerms);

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
        /// Obtiene el reporte postulantes por tipo de educación escolar
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("postulantes-por-colegio/get")]
        public async Task<IActionResult> GetPostulantsPerSchoolType(Guid? facultyId, Guid termId, string applicationTermsId)
        {
            var careers = await GetCareersByFacultyId(facultyId);

            var applicationTerms = JsonConvert.DeserializeObject<List<Guid>>(applicationTermsId);

            var model = new ChartJsModel
            {
                Datasets = new List<Dataset>()
            };

            var datasetpublic1 = new Dataset
            {
                Label = ConstantHelpers.Admission.School.Type.VALUES[ConstantHelpers.Admission.School.Type.DIRECT_MANAGEMENT_PUBLIC_SCHOOL]
            };
            var datasetpublic2 = new Dataset
            {
                Label = ConstantHelpers.Admission.School.Type.VALUES[ConstantHelpers.Admission.School.Type.PRIVATE_MANAGEMENT_PUBLIC_SCHOOL]
            };
            var datasetprivate = new Dataset
            {
                Label = ConstantHelpers.Admission.School.Type.VALUES[ConstantHelpers.Admission.School.Type.PRIVATE_SCHOOL]
            };

            var postulants = new List<ENTITIES.Models.Admission.Postulant>();

            if (termId != Guid.Empty)
                postulants = (await _postulantService.GetAllPostulantsByFilters(facultyId: facultyId, termId: termId, applicationTermsId: applicationTerms)).ToList();
            else
            {
                var termActive = await _termService.GetActiveTerm();
                if (termActive == null)
                    termActive = new ENTITIES.Models.Enrollment.Term();

                postulants = (await _postulantService.GetAllPostulantsByFilters(facultyId: facultyId, termId: termActive.Id, applicationTermsId: applicationTerms)).ToList();
            }


            for (int i = 0; i < careers.Count; i++)
            {
                model.Labels.Add(careers[i].Name);

                var public1 = postulants.Where(x => x.CareerId == careers[i].Id && x.SecondaryEducationType == ConstantHelpers.Admission.School.Type.DIRECT_MANAGEMENT_PUBLIC_SCHOOL).Count();
                datasetpublic1.Data.Add(public1);

                var public2 = postulants.Where(x => x.CareerId == careers[i].Id && x.SecondaryEducationType == ConstantHelpers.Admission.School.Type.PRIVATE_MANAGEMENT_PUBLIC_SCHOOL).Count();
                datasetpublic2.Data.Add(public2);

                var parochials = postulants.Where(x => x.CareerId == careers[i].Id && x.SecondaryEducationType == ConstantHelpers.Admission.School.Type.PRIVATE_SCHOOL).Count();
                datasetprivate.Data.Add(parochials);
            }

            model.Datasets.Add(datasetpublic1);
            model.Datasets.Add(datasetpublic2);
            model.Datasets.Add(datasetprivate);

            return Ok(model);
        }

        /// <summary>
        /// Obtiene el reporte postulantes por edad
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="applicationTermId">Identificador del perido de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("postulantes-por-edad/get")]
        public async Task<IActionResult> GetPostulantsByAgeRange(Guid? facultyId, Guid termId, string applicationtermsId)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null)
                    term = new ENTITIES.Models.Enrollment.Term();
                termId = term.Id;
            }
            var applicationTerms = JsonConvert.DeserializeObject<List<Guid>>(applicationtermsId);

            return Ok(await _postulantService.GetPostulantByAgeRangeChart(facultyId, termId, null, null, applicationTerms));
        }

        #region TEST VOCACIONAL
        /// <summary>
        /// Obtiene la vista inicial del test vocacional
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("test-vocacional")]
        public IActionResult VocationalTest()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los postulantes por puntaje del test vocacional
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("test-voacional/get")]
        public async Task<IActionResult> GetVocationalTestDataTable(string search = null, Guid? applicationTermId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _vocationalTestAnswerCareerPostulantService.GetVocationalTestAnswerCareerDataTable(sentParameters, applicationTermId, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista del test vocacional por escuela profesional
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("test-vocacional-por-escuela")]
        public IActionResult VocationalTestByCareer()
        {
            return View();
        }
        /// <summary>
        /// Obtiene la información para el grafico del test vocacional
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("test-voacional/get-chart")]
        public async Task<IActionResult> GetVocationalTestCareerChart(Guid applicationTermId)
        {
            var result = await _vocationalTestAnswerCareerPostulantService.GetChart(applicationTermId);
            return Ok(result);
        }

        #endregion

        #region POSTULANT AND ADMITTED
        /// <summary>
        /// Obtiene la vista del detallado del postulante
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detallado")]
        public IActionResult PostulantAdmitted()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los postulantes admitidos según los filtros
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("detallado/get")]
        public async Task<IActionResult> PostulantAdmittedDatatable(Guid applicationTermId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _postulantService.GetPostulantsAdmittedDatatable(parameters, applicationTermId, null, null, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el reporte detallado de los postulantes que ingresaron
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un reporte en excel</returns>
        [HttpGet("detallado/excel")]
        public async Task<IActionResult> GetPostulantExcelReport(Guid applicationTermId, string search)
        {
            var data = await _postulantService.GetPostulantAdmittedData(applicationTermId, null, null, search);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };
            var cont = 0;
            dt.Columns.Add("Nro");
            dt.Columns.Add("Tipo de documento");
            dt.Columns.Add("Nro Documento");
            dt.Columns.Add("Apellido paterno");
            dt.Columns.Add("Apellido materno");
            dt.Columns.Add("Nombres");
            dt.Columns.Add("Género");
            dt.Columns.Add("Fecha de nacimiento");
            dt.Columns.Add("¿Discap.?");
            dt.Columns.Add("Tipo discapacidad");
            dt.Columns.Add("Periodo postulacion");
            dt.Columns.Add("Local");
            dt.Columns.Add("Escuela de primera opción");
            dt.Columns.Add("Escuela de segunda opción");
            dt.Columns.Add("Modalidad admisión");
            dt.Columns.Add("Modalidad de estudios");
            dt.Columns.Add("Puntaje postulante");
            dt.Columns.Add("¿Es ingresante?");
            dt.Columns.Add("Escuela de ingreso");
            dt.Columns.Add("Identidad étnica");
            dt.Columns.Add("Correo institucional");
            dt.Columns.Add("Correo personal");
            dt.Columns.Add("Teléfono");
            dt.Columns.Add("Celular");

            foreach (var item in data)
                dt.Rows.Add(
                    cont++,
                    item.documentType,
                    item.document,
                    item.paternalSurname,
                    item.maternalSurname,
                    item.name,
                    item.sex,
                    item.birthDate,
                    item.discapacity,
                    item.discapacityType,
                    item.applicationTerm,
                    item.campus,
                    item.career,
                    "",
                    item.admissionType,
                    "",
                    item.score,
                    item.accepted,
                    item.acceptedcareer,
                    item.ethnicId,
                    item.email,
                    item.personalemail,
                    item.phone,
                    item.phone2
                    );

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + @"/logo-report.png");

            string fileName = $"Postulantes.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Postulantes", img, 24);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        #endregion

        #region CONSOLIDADO DE POSTULANTES

        /// <summary>
        /// Obtiene la vista para exportar consolidados de postulantes
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet("exportar-consolidado")]
        public IActionResult PostulantConsolidated()
            => View();

        /// <summary>
        /// Obtiene el reporte consolidado de postulantes en formato excel
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="admissionTypeId">Identificador del tipo de admisión</param>
        /// <returns>Retorna un reporte en formato excel</returns>
        [HttpGet("exportar-consolidado-excel")]
        public async Task<IActionResult> GetPostulantConsolidated(Guid applicationTermId, Guid admissionTypeId)
        {
            var applicationTerm = await _context.ApplicationTerms.Where(x => x.Id == applicationTermId).FirstOrDefaultAsync();
            var admissionType = await _context.AdmissionTypes.Where(x => x.Id == admissionTypeId).FirstOrDefaultAsync();

            var sections = await _context.PostulantCardSections.Where(x => x.AdmissionTypeId == admissionType.Id).ToListAsync();

            var postulants = await _context.Postulants.Where(x => x.ApplicationTermId == applicationTermId && x.AdmissionTypeId == admissionTypeId)
                .Select(x => new
                {
                    x.Id,
                    //Datos Personales

                    x.Name,
                    x.PaternalSurname,
                    x.MaternalSurname,
                    documentType = ConstantHelpers.DOCUMENT_TYPES.VALUES[x.DocumentType],
                    x.Document,
                    sex = ConstantHelpers.SEX.VALUES[x.Sex],
                    birthDate = x.BirthDate.ToShortDateString(),
                    x.Age,
                    maritalStatus = ConstantHelpers.MARITAL_STATUS.VALUES[x.MaritalStatus],
                    x.Childrens,
                    nationalityCountry = x.NationalityCountry.Name,

                    //Lugar de nacimiento
                    birthCountry = x.BirthCountry.Name,
                    birthDepartment = x.BirthDepartment.Name,
                    birthProvince = x.BirthProvince.Name,
                    birthDistrict = x.BirthProvince.Name,

                    //Direccion domiciliaria
                    deparment = x.Department.Name,
                    province = x.Province.Name,
                    disctrict = x.District.Name,
                    address = x.Address,

                    //Datos de contacto
                    x.Email,
                    x.Phone1,
                    x.Phone2,

                    //Ocupacion
                    WorkingCurrently = x.WorkingCurrently ? "Sí" : "No",
                    x.Occupation,
                    x.EmploymentStatus,
                    x.Business,

                    //Representantes
                    Representative = ConstantHelpers.REPRESENTATIVE_TYPE.VALUES.ContainsKey(x.Representative) ?
                        ConstantHelpers.REPRESENTATIVE_TYPE.VALUES[x.Representative] : "",
                    x.RepresentativeName,
                    x.RepresentativeRelation,
                    x.RepresentativeOcupation,
                    x.RepresentativeBusiness,
                    x.RepresentativePhone,
                    x.RepresentativeEmail,

                    //Estudios Educacion Secundaria
                    secondaryEducationType = ConstantHelpers.SECONDARY_EDUCATION_TYPE.VALUES[x.SecondaryEducationType],
                    secondaryEducationTypeOther = x.SecondaryEducationTypeOther,
                    secondaryEducationFinished = ConstantHelpers.FINISHED_SECONDARY_EDUCATION.VALUES[x.SecondaryEducationFinished],
                    x.SecondaryEducationFinishedOther,
                    x.SecondaryEducationName,
                    x.SecondaryEducationAddress,
                    secondaryEducationStarts = x.SecondaryEducationStarts.ToShortDateString(),
                    secondaryEducationEnds = x.SecondaryEducationEnds.HasValue ? x.SecondaryEducationEnds.Value.ToShortDateString() : "-",
                    secondaryEducationDepartment = x.SecondaryEducationDepartment.Name,
                    secondaryEducationProvince = x.SecondaryEducationProvince.Name,
                    secondaryEducationDistrict = x.SecondaryEducationDistrict.Name,

                    //Estudios superiores
                    x.SuperiorEducationInstitution1,
                    x.SuperiorEducationInstitution2,
                    x.SuperiorEducationCareer1,
                    x.SuperiorEducationCareer2,
                    SuperiorEducationFinished1 = x.SuperiorEducationFinished1 ? "Si" : "No",
                    SuperiorEducationFinished2 = x.SuperiorEducationFinished2 ? "Sí" : "No",
                    SuperiorEducationStarts1 = x.SuperiorEducationStarts1.ToShortDateString(),
                    SuperiorEducationStarts2 = x.SuperiorEducationStarts2.ToShortDateString(),
                    SuperiorEducationEnds1 = x.SuperiorEducationEnds1.HasValue ? x.SuperiorEducationEnds1.Value.ToShortDateString() : "-",
                    SuperiorEducationEnds2 = x.SuperiorEducationEnds2.HasValue ? x.SuperiorEducationEnds2.Value.ToShortDateString() : "-",
                    x.SuperiorEducationObtainedDegree1,
                    x.SuperiorEducationObtainedDegree2,
                    HasTwoSuperiorEducations = x.HasTwoSuperiorEducations ? "Sí" : "No",
                    HasTwoSuperiorEducationsValidate = x.HasTwoSuperiorEducations,

                    //Informacion Adicional
                    HasDiscapacity = x.HasDiscapacity ? "Sí" : "No",
                    x.DiscapacityType,

                    //Deportista Calificado
                    x.Sport,

                    //Traslado Externo
                    x.OriginUniversity,
                    x.OriginAcademicProgam,
                    x.LastEnrolledTermExternal,
                    x.LastEnrolledYear,
                    x.ApprovedCredits,

                    //traslado INterno
                    x.InternalAcademicProgram,
                    x.InternalLastEnrolledTerm,
                    x.InternalApprovedCredits,

                    //Graduados o Titulados
                    x.GraduationUniversity,
                    x.GraduationAcademicProgam,
                    x.StudyTerm,
                    x.BachelorOrGraduate,

                    //Gradudos de las FFAA y PNP
                    x.GraduationSchool,
                    x.StudyTermPNP,

                    //Preparacion Universitaria
                    UniversityPreparationId = x.UniversityPreparationId.HasValue ? AKDEMIC.ADMISSION.Helpers.ConstantHelpers.STUDENT_INFORMATION.PERSONAL_INFORMATION.PERSONAL_INFORMATION_UNIVERSITY_PREPARATION.UNIVERSITY_PREPARATION[x.UniversityPreparationId.Value] : "-",

                    //Datos de postulacion
                    BroadcastMedium = ConstantHelpers.BROADCAST_MEDIUM.VALUES[x.BroadcastMedium],
                    x.BroadcastMediumOther,
                    campus = x.Campus.Name,
                    examCampus = x.ExamCampus.Name ?? "",
                    channel = x.ChannelId.HasValue ? x.Channel.Name : "-",
                    career = x.Career.Name
                })
                .ToListAsync();

            //SURVEY
            var survey = await _context.ApplicationTermSurveys.Include(x => x.ApplicationTermSurveyQuestions).Where(x => x.ApplicationTermId == applicationTermId).FirstOrDefaultAsync();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            var tableLength = 34;

            dt.Columns.Add("Nombre");
            dt.Columns.Add("Ap. Paterno");
            dt.Columns.Add("Ap. Materno");
            dt.Columns.Add("Tipo Documento");
            dt.Columns.Add("Documento");
            dt.Columns.Add("Sexo");
            dt.Columns.Add("Fec. Nacimiento");
            dt.Columns.Add("Estado Civil");
            dt.Columns.Add("Nº de hijos");
            dt.Columns.Add("Procedencia");

            dt.Columns.Add("Pais");
            dt.Columns.Add("Departamento");
            dt.Columns.Add("Provincia");
            dt.Columns.Add("Distrito");
            dt.Columns.Add("Domicilio Departamento");
            dt.Columns.Add("Domicilio Provincia");
            dt.Columns.Add("Domicilio Distrito");
            dt.Columns.Add("Domicilio Dirección");

            dt.Columns.Add("Correo");
            dt.Columns.Add("Teléfono 1");
            dt.Columns.Add("Teléfono 2");
            dt.Columns.Add("¿Se encuentra trabajando actualmente?");
            dt.Columns.Add("Ocupación");
            dt.Columns.Add("Condición Laboral");
            dt.Columns.Add("Institución o Empresa");

            //Representativos
            dt.Columns.Add("Tipo de Apoderado");
            dt.Columns.Add("Nombre de Apoderado");
            dt.Columns.Add("Relación con el Apoderado");
            dt.Columns.Add("Ocupación del Apoderado");
            dt.Columns.Add("Centro laboral del Apoderado");
            dt.Columns.Add("Teléfono del Apoderado");
            dt.Columns.Add("Correo del Apoderado");

            dt.Columns.Add("Tipo de Educación Secundaria");
            dt.Columns.Add("¿Educación Secundaria Concluida?");
            dt.Columns.Add("Educación Secundaria Nombre Institución");
            dt.Columns.Add("Educación Secundaria Dirección");
            dt.Columns.Add("Educación Secundaria Inicio");
            dt.Columns.Add("Educación Secundaria Fin");
            dt.Columns.Add("Educación Secundaria Departamento");
            dt.Columns.Add("Educación Secundaria Provincia");
            dt.Columns.Add("Educación Secundaria Distrito");

            if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.HIGHER_EDUCATION && y.IsVisible))
            {
                dt.Columns.Add("Estudios Superiores Institución");
                dt.Columns.Add("Estudios Superiores Realizados");
                dt.Columns.Add("¿Estudios Superiores Concluidos?");
                dt.Columns.Add("Estudios Superiores Inicio");
                dt.Columns.Add("Estudios Superiores Fin");
                dt.Columns.Add("Estudios Superiores Grado Obtenido");

                dt.Columns.Add("¿Otros Estudios Superiores?");

                dt.Columns.Add("Otros Estudios Superiores Institución");
                dt.Columns.Add("Otros Estudios Superiores Realizados");
                dt.Columns.Add("¿Otros Estudios Superior Concluidos?");
                dt.Columns.Add("Otros Estudios Superiores Inicio");
                dt.Columns.Add("Otros Estudios Superiores Fin");
                dt.Columns.Add("Otros Estudios Grado Obtenido");
            }

            if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.ADDITIONAL_INFORMATION && y.IsVisible))
            {
                dt.Columns.Add("¿Presenta alguna discapacidad?");
                dt.Columns.Add("Discapacidad");
            }

            if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.QUALIFIED_ATHLETES && y.IsVisible))
            {
                dt.Columns.Add("Deportista Calificado - Deporte");
            }

            if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.EXTERNAL_TRANSFER && y.IsVisible))
            {
                dt.Columns.Add("Traslado Externo - Universidad de Origen");
                dt.Columns.Add("Traslado Externo - Programa de Estudio");
                dt.Columns.Add("Traslado Externo - Último semestre matriculado");
                dt.Columns.Add("Traslado Externo - Año Última matrícula");
                dt.Columns.Add("Traslado Externo - Nro. créditos aprobados");
            }

            if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.GRADUATES && y.IsVisible))
            {
                dt.Columns.Add("Graduados y Titulados - Universidad de Origen");
                dt.Columns.Add("Graduados y Titulados - Programa de Estudio");
                dt.Columns.Add("Graduados y Titulados - Periodo de Estudio");
                dt.Columns.Add("Graduados y Titulados - Bachiller o titulado");
            }

            if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.INTERNAL_TRANSFER && y.IsVisible))
            {
                dt.Columns.Add("Traslado Interno - Programa de Estudio");
                dt.Columns.Add("Traslado Interno - Último Semestre matriculado");
                dt.Columns.Add("Traslado Interno - Nro. de créditos aprobados");
            }

            if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.FFAA_PNP_GRADUATES && y.IsVisible))
            {
                dt.Columns.Add("Graduados de las FF.AA y P.N.P - Escuela de Origen");
                dt.Columns.Add("Graduados de las FF.AA y P.N.P - Periodo de Estudio");
            }

            if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.UNIVERSITY_PREPARATION && y.IsVisible))
            {
                dt.Columns.Add("Preparación Universitaria");
            }

            if (survey != null)
            {
                foreach (var question in survey.ApplicationTermSurveyQuestions)
                {
                    dt.Columns.Add($"{survey.Name} - {question.Description}");
                }
            }
            dt.Columns.Add("Sede para examen");
            dt.Columns.Add("Medio de difusión por el cual te enteraste ");
            dt.Columns.Add("Sede a Postular");
            dt.Columns.Add("Escuela Profesional");

            foreach (var item in postulants)
            {
                var row = new List<object>();
                row.Add(item.Name);
                row.Add(item.PaternalSurname);
                row.Add(item.MaternalSurname);
                row.Add(item.documentType);
                row.Add(item.Document);
                row.Add(item.sex);
                row.Add(item.birthDate);
                row.Add(item.maritalStatus);
                row.Add(item.Childrens);
                row.Add(item.nationalityCountry);

                row.Add(item.birthCountry);
                row.Add(item.birthDepartment);
                row.Add(item.birthProvince);
                row.Add(item.birthDistrict);
                row.Add(item.deparment);
                row.Add(item.province);
                row.Add(item.disctrict);
                row.Add(item.address);
                row.Add(item.Email);

                row.Add(item.Phone1);
                row.Add(item.Phone2);
                row.Add(item.WorkingCurrently);
                row.Add(item.Occupation);
                row.Add(item.EmploymentStatus);
                row.Add(item.Business);

                row.Add(item.Representative);
                row.Add(item.RepresentativeName);
                row.Add(item.RepresentativeRelation);
                row.Add(item.RepresentativeOcupation);
                row.Add(item.RepresentativeBusiness);
                row.Add(item.RepresentativePhone);
                row.Add(item.RepresentativeEmail);

                row.Add(item.secondaryEducationType);
                row.Add(item.secondaryEducationFinished);
                row.Add(item.SecondaryEducationName);
                row.Add(item.SecondaryEducationAddress);
                row.Add(item.secondaryEducationStarts);
                row.Add(item.secondaryEducationEnds);
                row.Add(item.secondaryEducationDepartment);
                row.Add(item.secondaryEducationProvince);
                row.Add(item.secondaryEducationDistrict);

                if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.HIGHER_EDUCATION && y.IsVisible))
                {
                    row.Add(item.SuperiorEducationInstitution1);
                    row.Add(item.SuperiorEducationCareer1);
                    row.Add(item.SuperiorEducationFinished1);
                    row.Add(item.SuperiorEducationStarts1);
                    row.Add(item.SuperiorEducationEnds1);
                    row.Add(item.SuperiorEducationObtainedDegree1);

                    row.Add(item.HasTwoSuperiorEducations);

                    if (item.HasTwoSuperiorEducationsValidate)
                    {
                        row.Add(item.SuperiorEducationInstitution2);
                        row.Add(item.SuperiorEducationCareer2);
                        row.Add(item.SuperiorEducationFinished2);
                        row.Add(item.SuperiorEducationStarts2);
                        row.Add(item.SuperiorEducationEnds2);
                        row.Add(item.SuperiorEducationObtainedDegree2);
                    }
                    else
                    {
                        row.Add("-");
                        row.Add("-");
                        row.Add("-");
                        row.Add("-");
                        row.Add("-");
                        row.Add("-");
                    }
                }

                if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.ADDITIONAL_INFORMATION && y.IsVisible))
                {
                    row.Add(item.HasDiscapacity);
                    row.Add(item.DiscapacityType);
                }

                if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.QUALIFIED_ATHLETES && y.IsVisible))
                {
                    row.Add(item.Sport);
                }

                if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.EXTERNAL_TRANSFER && y.IsVisible))
                {
                    row.Add(item.OriginUniversity);
                    row.Add(item.OriginAcademicProgam);
                    row.Add(item.LastEnrolledTermExternal);
                    row.Add(item.LastEnrolledYear);
                    row.Add(item.ApprovedCredits);
                }


                if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.GRADUATES && y.IsVisible))
                {
                    row.Add(item.OriginUniversity);
                    row.Add(item.OriginAcademicProgam);
                    row.Add(item.LastEnrolledTermExternal);
                    row.Add(item.LastEnrolledYear);
                }

                if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.INTERNAL_TRANSFER && y.IsVisible))
                {
                    var academicProgram = await _context.AcademicPrograms.Where(x => x.Id == item.InternalAcademicProgram).Select(x => x.Name).FirstOrDefaultAsync();
                    var lastEnrolledTerm = await _context.Terms.Where(x => x.Id == item.InternalLastEnrolledTerm).Select(x => x.Name).FirstOrDefaultAsync();

                    row.Add(academicProgram);
                    row.Add(lastEnrolledTerm);
                    row.Add(item.InternalApprovedCredits);
                }

                if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.FFAA_PNP_GRADUATES && y.IsVisible))
                {
                    row.Add(item.GraduationSchool);
                    row.Add(item.StudyTermPNP);
                }

                if (sections.Any(y => y.SectionId == ConstantHelpers.POSTULANT_CARD.SECTION.UNIVERSITY_PREPARATION && y.IsVisible))
                {
                    row.Add(item.UniversityPreparationId);
                }

                if (survey != null)
                {
                    var responses = await _context.ApplicationTermSurveyAnswerByUsers.Where(x => x.ApplicationTermSurveyUser.PostulantId == item.Id && x.ApplicationTermSurveyUser.ApplicationTermSurveyId == survey.Id)
                        .Select(x => new
                        {
                            questionType = x.ApplicationTermSurveyQuestion.Type,
                            x.ApplicationTermSurveyQuestionId,
                            x.Description,
                            applicationTermSurveyAnswer = x.ApplicationTermSurveyAnswer.Description
                        })
                        .ToListAsync();

                    foreach (var question in survey.ApplicationTermSurveyQuestions)
                    {
                        var response = responses.Where(x => question.Id == x.ApplicationTermSurveyQuestionId).Select(x => x.questionType == ConstantHelpers.ADMISSION_APPLICATION_TERM_SURVEY.APPLICATION_TERM_QUESTION_TYPE.TEXT_QUESTION ? x.Description : x.applicationTermSurveyAnswer).FirstOrDefault();
                        row.Add(response);
                    }
                }

                row.Add(item.examCampus);

                row.Add(item.BroadcastMedium);
                row.Add(item.campus);
                row.Add(item.career);

                dt.Rows.Add(row.ToArray());
            }

            dt.AcceptChanges();
            var fileName = $"Consolidado de Postulantes.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Consolidado de Postulantes ({applicationTerm.Name}-{admissionType.Name})", null, tableLength);
                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }

        #endregion
    }
}
