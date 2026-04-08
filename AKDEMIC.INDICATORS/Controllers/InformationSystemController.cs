using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INDICATORS.Helpers;
using AKDEMIC.INDICATORS.Report;
using AKDEMIC.INDICATORS.Report.DegreeReports.ReportModels;
using AKDEMIC.INDICATORS.Report.LibraryReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Route("sistemas-de-informacion")]
    public class InformationSystemController : Controller
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly IReportService _reportService;
        private readonly AkdemicContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public InformationSystemController(IReportService reportService, AkdemicContext context, UserManager<ApplicationUser> userManager)
        {
            _reportService = reportService;
            _context = context;
            _userManager = userManager;
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("{system}")]
        public IActionResult System(string system)
        {
            if (string.IsNullOrEmpty(system))
                return RedirectToAction("Index");

            if (!ConstantHelpers.InformationSystems.MAIN_DICTIONARY.ContainsKey(ConstantHelpers.GENERAL.Institution.Value))
            {
                return RedirectToAction("Index");
            }

            if (!ConstantHelpers.InformationSystems.MAIN_DICTIONARY[ConstantHelpers.GENERAL.Institution.Value].ContainsKey(system))
            {
                return RedirectToAction("Index");
            }


            ViewBag.SystemUrl = system;
            ViewBag.SystemName = ConstantHelpers.InformationSystems.MAIN_DICTIONARY[ConstantHelpers.GENERAL.Institution.Value][system];
            var reports = ConstantHelpers.InformationSystems.SYSTEMS_REPORTS[system];

            return View(reports);
        }

        [HttpGet("carreras/{careerId}/cursos")]
        public async Task<IActionResult> GetCoursesByCareerId(Guid careerId)
        {
            var courses = await _context.Courses
                .Where(x => x.CareerId == careerId)
                .Select(
                    x => new
                    {
                        Id = x.Id,
                        Text = x.Name
                    }
                )
                .ToListAsync();

            return Ok(courses);
        }

        #region  - Intranet -

        private const string INTRANET_REPORT1 = ConstantHelpers.InformationSystems.Intranet.URL + "/" + ConstantHelpers.InformationSystems.Intranet.CANTIDAD_TOTAL_DE_ALUMNOS_APROBADOS;

        [HttpGet(INTRANET_REPORT1)]
        public async Task<IActionResult> GetQuantityOfAllPassingStudentsAsView()
        {
            return await _reportService.IntranetReports.ReportViews.GetQuantityOfAllPassingStudentsAsView();
        }

        [HttpGet(INTRANET_REPORT1 + "/todos-los-periodos")]
        public async Task<IActionResult> GetQuantityOfAllPassingStudentsByAllTermsAsData()
        {
            return await _reportService.IntranetReports.ReportViews.GetQuantityOfAllPassingStudentsByAllTermsAsData();
        }

        [HttpGet(INTRANET_REPORT1 + "/por-periodo")]
        public async Task<IActionResult> GetQuantityOfAllPassingStudentsByTermIdAsData(Guid termId)
        {
            return await _reportService.IntranetReports.ReportViews.GetQuantityOfAllPassingStudentsByTermIdAsData(termId);
        }

        [HttpGet(INTRANET_REPORT1 + "/por-periodo-y-facultad")]
        public async Task<IActionResult> GetQuantityOfAllPassingStudentsByTermIdAndFacultyIdAsData(Guid termId, Guid facultyId)
        {
            return await _reportService.IntranetReports.ReportViews.GetQuantityOfAllPassingStudentsByTermIdAndFacultyIdAsData(termId, facultyId);
        }

        [HttpGet(INTRANET_REPORT1 + "/todos-los-periodos/download-pdf")]
        public async Task<IActionResult> DownloadQuantityOfAllPassingStudentsByAllTermsReportAsPdf()
        {
            return await _reportService.IntranetReports.ReportDownloadableFiles.DownloadQuantityOfAllPassingStudentsByAllTermsReportAsPdf();
        }

        [HttpGet(INTRANET_REPORT1 + "/por-periodo/download-pdf")]
        public async Task<IActionResult> DownloadQuantityOfAllPassingStudentsByTermIdReportAsPdf(Guid termId)
        {
            return await _reportService.IntranetReports.ReportDownloadableFiles.DownloadQuantityOfAllPassingStudentsByTermIdReportAsPdf(termId);
        }

        [HttpGet(INTRANET_REPORT1 + "/por-periodo-y-facultad/download-pdf")]
        public async Task<IActionResult> DownloadQuantityOfAllPassingStudentsByTermIdAndFacultyIdReportAsPdf(Guid termId, Guid facultyId)
        {
            return await _reportService.IntranetReports.ReportDownloadableFiles.DownloadQuantityOfAllPassingStudentsByTermIdAndFacultyIdReportAsPdf(termId, facultyId);
        }


        private const string INTRANET_REPORT2 = ConstantHelpers.InformationSystems.Intranet.URL + "/" + ConstantHelpers.InformationSystems.Intranet.CANTIDAD_TOTAL_DE_ENCUESTAS_DE_EVALUACION_DEL_DOCENTE_POR_ESCUELA;

        [HttpGet(INTRANET_REPORT2)]
        public IActionResult GetSurveyTeacherSatisfactionAsView()
        {
            return _reportService.IntranetReports.ReportViews.GetSurveyTeacherSatisfactionAsView();
        }

        [HttpGet(INTRANET_REPORT2 + "/chart")]
        public async Task<IActionResult> GetSurveyTeacherSatisfactionAsData(Guid? careerId)
        {
            return await _reportService.IntranetReports.ReportViews.GetSurveyTeacherSatisfactionAsData(careerId);
        }



        #endregion

        #region - Laurassia -

        private const string LAURASSIA_REPORT1 = ConstantHelpers.InformationSystems.AulaVirtual.URL + "/" + ConstantHelpers.InformationSystems.AulaVirtual.CANTIDAD_TOTAL_DE_ACTIVIDADES;

        [HttpGet(LAURASSIA_REPORT1)]
        public IActionResult GetQuantityOfAllActivitiesAsView()
        {
            return _reportService.LaurassiaReports.ReportViews.GetQuantityOfAllActivitiesAsView();
        }

        [HttpGet(LAURASSIA_REPORT1 + "/por-carrera-y-curso")]
        public async Task<IActionResult> GetQuantityOfAllActivitiesAsView(Guid? careerId, Guid? courseId, Guid? termId)
        {
            return await _reportService.LaurassiaReports.ReportViews.GetQuantityOfAllActivitiesByCareerIdAndCourseIdAsData(careerId, courseId, termId);
        }

        [HttpGet(LAURASSIA_REPORT1 + "/por-carrera-y-curso/download-pdf")]
        public async Task<IActionResult> DownloadQuantityOfAllActivitiesByCareerIdAndCourseIdReportAsPdf(Guid? careerId, Guid? courseId, Guid? termId)
        {
            return await _reportService.LaurassiaReports.ReportDownloadableFiles.DownloadQuantityOfAllActivitiesByCareerIdAndCourseIdReportAsPdf(careerId, courseId, termId);
        }

        #endregion

        #region - Degree - 

        private const string DEGREE_REPORT1 = ConstantHelpers.InformationSystems.Degree.URL + "/" + ConstantHelpers.InformationSystems.Degree.CANTIDAD_TOTAL_DE_BACHILLERES;

        [HttpGet(DEGREE_REPORT1)]
        public async Task<IActionResult> GetTotalNumberOfBachelorsAsView()
        {
            return await _reportService.DegreeReports.ReportViewService.GetTotalNumberOfBachelorsAsView();
        }

        [HttpPost(DEGREE_REPORT1 + "/reporte-cantidad-bachilleres")]
        public async Task<IActionResult> GetBachelorsAsData(TotalNumberOfBachelorsDataViewModel model)
        {
            return await _reportService.DegreeReports.ReportViewService.GetBachelorsAsData(model);
        }

        [HttpGet(DEGREE_REPORT1 + "/reporte-cantidad-bachilleres/carrera/{cid}")]
        public async Task<IActionResult> GetBachelorsByCareerAsData(Guid cid)
        {
            return await _reportService.DegreeReports.ReportViewService.GetBachelorsByCareerAsData(cid);
        }

        [HttpGet(DEGREE_REPORT1 + "/programas-academicos/{cid}")]
        public async Task<IActionResult> GetAcademicProgramsAsData(Guid cid)
        {
            return await _reportService.DegreeReports.ReportViewService.GetAcademicProgramsAsData(cid);
        }

        [HttpGet(DEGREE_REPORT1 + "/facultades/get")]
        public async Task<IActionResult> GetFacultiesAsData(string q)
        {
            return await _reportService.DegreeReports.ReportViewService.GetFacultiesAsData(q);
        }

        [HttpGet(DEGREE_REPORT1 + "/carreras/{faculyId}")]
        public async Task<IActionResult> GetCareersByFacultyAsData(Guid faculyId)
        {
            return await _reportService.DegreeReports.ReportViewService.GetCareersByFacultyAsData(faculyId);
        }

        /***************REPORTE 2*********************/
        private const string DEGREE_REPORT2 = ConstantHelpers.InformationSystems.Degree.URL + "/" + ConstantHelpers.InformationSystems.Degree.CANTIDAD_TOTAL_DE_TITULADOS_SEGUN_MODALIDAD_DE_TRAMITE;

        [HttpGet(DEGREE_REPORT2)]
        public async Task<IActionResult> GetTotalAmountOfDegreesAccordingToProcedureModeAsView()
        {
            return await _reportService.DegreeReports.ReportViewService.GetTotalAmountOfDegreesAccordingToProcedureModeAsView();
        }

        [HttpGet(DEGREE_REPORT2 + "/reporte-titulados-segun-modalidad")]
        public async Task<IActionResult> GetTotalAmountOfDegreesAccordingToProcedureModeAsData(Guid careerId)
        {
            var userIsInRoleSuperadmin = User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN) || User.IsInRole(ConstantHelpers.ROLES.INDICATORS_ADMIN);
            var user = await _userManager.GetUserAsync(HttpContext.User);
            return await _reportService.DegreeReports.ReportViewService.GetTotalAmountOfDegreesAccordingToProcedureModeAsData(userIsInRoleSuperadmin, careerId);
        }

        private const string DEGREE_REPORT3 = ConstantHelpers.InformationSystems.Degree.URL + "/" + ConstantHelpers.InformationSystems.Degree.CANTIDAD_TOTAL_DE_EGRESADOS;

        [HttpGet(DEGREE_REPORT3)]
        public IActionResult GetGraduatedReport()
        {
            return _reportService.DegreeReports.ReportViewService.GetGraduatedReport();
        }

        [HttpGet(DEGREE_REPORT3 + "/chart")]
        public async Task<IActionResult> GetGraduatedReportChart(string careers)
        {
            var selectedCareers = JsonConvert.DeserializeObject<List<Guid>>(careers);

            return await _reportService.DegreeReports.ReportViewService.GetGraduatedReportChart(selectedCareers);
        }

        #endregion

        #region - Economic Management -

        private const string ECONOMICMANAGEMENT_REPORT1 = ConstantHelpers.InformationSystems.EconomicManagement.URL + "/" + ConstantHelpers.InformationSystems.EconomicManagement.INGRESO_POR_CENTROS_DE_COSTO;

        [HttpGet(ECONOMICMANAGEMENT_REPORT1)]
        public IActionResult IncomeByCostCenters()
            =>  _reportService.EconomicManagementReports.ReportViews.IncomeByCostCenters();
        [HttpGet(ECONOMICMANAGEMENT_REPORT1 + "/get")]
        public async Task<IActionResult> IncomeByCostCentersData(string startSearchDate, string endSearchDate)
            => await _reportService.EconomicManagementReports.ReportViews.IncomeByCostCentersData(startSearchDate, endSearchDate);

        [HttpGet(ECONOMICMANAGEMENT_REPORT1 + "/chart")]
        public async Task<IActionResult> IncomeByCostCentersChart(string startSearchDate, string endSearchDate)
            => await _reportService.EconomicManagementReports.ReportViews.IncomeByCostCentersChart(startSearchDate, endSearchDate);

        private const string ECONOMICMANAGEMENT_REPORT2 = ConstantHelpers.InformationSystems.EconomicManagement.URL + "/" + ConstantHelpers.InformationSystems.EconomicManagement.SALDO_PRESUPUESTAL_POR_CENTRO_DE_COSTO;

        [HttpGet(ECONOMICMANAGEMENT_REPORT2)]
        public IActionResult BudgetBalanceByCostCenters()
            =>  _reportService.EconomicManagementReports.ReportViews.BudgetBalanceByCostCenters();

        [HttpGet(ECONOMICMANAGEMENT_REPORT2 + "/get")]
        public async Task<IActionResult> BudgetBalanceByCostCentersData(string startSearchDate, string endSearchDate)
            => await _reportService.EconomicManagementReports.ReportViews.BudgetBalanceByCostCentersData(startSearchDate, endSearchDate);

        [HttpGet(ECONOMICMANAGEMENT_REPORT2 + "/chart")]
        public async Task<IActionResult> BudgetBalanceByCostCentersChart(string startSearchDate, string endSearchDate)
            => await _reportService.EconomicManagementReports.ReportViews.BudgetBalanceByCostCentersChart(startSearchDate, endSearchDate);

        #endregion

        #region - Escalafon -

        private const string ESCALAFON_REPORT1 = ConstantHelpers.InformationSystems.Escalafon.URL + "/" + ConstantHelpers.InformationSystems.Escalafon.CANTIDAD_TOTAL_DE_DOCENTES;

        //TURKKILLAH
        [HttpGet(ESCALAFON_REPORT1)]
        public async Task<IActionResult> QuantityOfAllTeachers()
        {
            return await _reportService.EscalafonReports.ReportViews.GetQuantityOfAllTeachersAsView();
        }

        [HttpGet(ESCALAFON_REPORT1 + "/datatable")]
        public async Task<IActionResult> GetQuantityOfAllTeachersByTermIdAsData(Guid? termId = null,Guid? academicDepartmentId = null , Guid? dedicationId = null, Guid? categoryId = null, Guid? conditionId = null)
        {
            return await _reportService.EscalafonReports.ReportViews.GetQuantityOfAllTeachersByTermIdAsData(termId, academicDepartmentId , dedicationId, categoryId, conditionId);
        }

        [HttpGet(ESCALAFON_REPORT1 + "/chart")]
        public async Task<IActionResult> GetQuantityOfAllTeachersByTermIdAsChart(Guid? termId = null , Guid? academicDepartmentId = null , Guid? dedicationId = null, Guid? categoryId = null, Guid? conditionId = null)
        {
            return await _reportService.EscalafonReports.ReportViews.GetQuantityOfAllTeachersByTermIdAsChart(termId, academicDepartmentId, dedicationId, categoryId, conditionId);
        }

        private const string ESCALAFON_REPORT2 = ConstantHelpers.InformationSystems.Escalafon.URL + "/" + ConstantHelpers.InformationSystems.Escalafon.CANTIDAD_TOTAL_DE_DOCENTES_CONTRATADOS;

        [HttpGet(ESCALAFON_REPORT2)]
        public async Task<IActionResult> QuantityOfAllHiredTeachers()
        {
            return await _reportService.EscalafonReports.ReportViews.GetQuantityOfAllHiredTeachersAsView();
        }

        [HttpGet(ESCALAFON_REPORT2 + "/chart-data")]
        public async Task<IActionResult> GetQuantityOfAllHiredTeachersByTermIdAsData(Guid termId)
        {
            return await _reportService.EscalafonReports.ReportViews.GetQuantityOfAllHiredTeachersByTermIdAsData(termId);
        }

        private const string ESCALAFON_REPORT3 = ConstantHelpers.InformationSystems.Escalafon.URL + "/" + ConstantHelpers.InformationSystems.Escalafon.CANTIDAD_TOTAL_DE_DOCENTES_POR_GRADO_ACADEMICO;

        [HttpGet(ESCALAFON_REPORT3)]
        public IActionResult QuantityOfAllTeachersByAcademicDegreeAsView()
        {
            return _reportService.EscalafonReports.ReportViews.GetQuantityOfAllTeachersByAcademicDegreeAsView();
        }

        [HttpGet(ESCALAFON_REPORT3 + "/chart-data")]
        public async Task<IActionResult> GetQuantityOfAllTeachersByAcademicDegreeAsData(Guid? academicDepartmentId, Guid? termId)
        {
            return await _reportService.EscalafonReports.ReportViews.GetQuantityOfAllTeachersByAcademicDegreeAsData(termId, academicDepartmentId);
        }

        private const string ESCALAFON_REPORT4 = ConstantHelpers.InformationSystems.Escalafon.URL + "/" + ConstantHelpers.InformationSystems.Escalafon.CANTIDAD_TOTAL_DE_DOCENTES_POR_DEDICACION;

        [HttpGet(ESCALAFON_REPORT4)]
        public IActionResult GetAllTeacherByDedicationAsView()
        {
            return _reportService.EscalafonReports.ReportViews.GetAllTeacherByDedicationAsView();
        }

        [HttpGet(ESCALAFON_REPORT4 + "/chart")]
        public async Task<IActionResult> GetAllTeacherByDedicationAsData(Guid? academicDepartmentId = null,Guid? regimeId = null)
        {
            return await _reportService.EscalafonReports.ReportViews.GetAllTeacherByDedicationAsData(academicDepartmentId,regimeId);
        }

        private const string ESCALAFON_REPORT5 = ConstantHelpers.InformationSystems.Escalafon.URL + "/" + ConstantHelpers.InformationSystems.Escalafon.CANTIDAD_TOTAL_DE_DOCENTES_CON_ESTUDIOS_EN_INSTITUCIONES_TOP1000;

        [HttpGet(ESCALAFON_REPORT5)]
        public IActionResult GetAllTeacherByInstitutionTopAsView()
        {
            return _reportService.EscalafonReports.ReportViews.GetAllTeacherByInstitutionTopAsView();
        }

        [HttpGet(ESCALAFON_REPORT5 + "/chart")]
        public async Task<IActionResult> GetAllTeacherByInstitutionTopAsData(Guid? academicDepartmentId = null)
        {
            return await _reportService.EscalafonReports.ReportViews.GetAllTeacherByInstitutionTopAsData(academicDepartmentId);
        }
        #endregion

        #region - Investigation -

        private const string INVESTIGATION_REPORT1 = ConstantHelpers.InformationSystems.Investigation.URL + "/" + ConstantHelpers.InformationSystems.Investigation.CANTIDAD_TOTAL_DE_INVESTIGACIONES_EN_EJECUCION;

        [HttpGet(INVESTIGATION_REPORT1)]
        public IActionResult OnGoingInvestigations()
        {
            return _reportService.InvestigationReports.ReportViews.GetOnGoingInvestigationsAsView();
        }

        [HttpGet(INVESTIGATION_REPORT1 + "/chart-data")]
        public async Task<IActionResult> OnGoingInvestigationsAsData(int investigationType , Guid? academicProgramId)
        {
            return await _reportService.InvestigationReports.ReportViews.GetOnGoingInvestigationsAsData(investigationType , academicProgramId);
        }

        //private const string INVESTIGATION_REPORT2 = ConstantHelpers.InformationSystems.Investigation.URL + "/" + ConstantHelpers.InformationSystems.Investigation.CANTIDAD_TOTAL_DE_INVESTIGADORES_REGISTRADOS_AL_MOMENTO;

        //[HttpGet(INVESTIGATION_REPORT2)]
        //public IActionResult RegisteredResearchers()
        //{
        //    return  _reportService.InvestigationReports.ReportViews.GetRegisteredResearchersAsView();
        //}

        //[HttpGet(INVESTIGATION_REPORT2 + "/chart-data")]
        //public async Task<IActionResult> GetRegisteredResearchersAsData(string startSearchDate, string endSearchDate)
        //{
        //    return await _reportService.InvestigationReports.ReportViews.GetRegisteredResearchersAsData(startSearchDate, endSearchDate);
        //}

        #endregion

        #region - Evaluations -

        private const string EVALUATIONS_REPORT1 = ConstantHelpers.InformationSystems.ProyeccionExtension.URL + "/" + ConstantHelpers.InformationSystems.ProyeccionExtension.CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO;

        [HttpGet(EVALUATIONS_REPORT1)]
        public IActionResult AllOfProjectsByStatus()
        {
            return  _reportService.EvaluationReports.ReportViews.GetAllOfProjectsByStatusAsView();
        }

        [HttpGet(EVALUATIONS_REPORT1 + "/chart")]
        public IActionResult AllOfProjectsByStatusAsData(int year = 0)
        {
            return  _reportService.EvaluationReports.ReportViews.GetAllOfProjectsByStatusAsData(year);
        }

        #endregion

        #region - Tutoring -

        private const string TUTORING_REPORT1 = ConstantHelpers.InformationSystems.Tutoring.URL + "/" + ConstantHelpers.InformationSystems.Tutoring.CANTIDAD_TOTAL_DE_TUTORES_POR_ESCUELA;

        [HttpGet(TUTORING_REPORT1)]
        public IActionResult AllTutors()
        {
            return _reportService.TutoringReports.ReportViews.GetAllTutorsAsView();
        }

        [HttpGet(TUTORING_REPORT1 + "/chart")]
        public async Task<IActionResult> GetAllTutorsAsData(Guid? termId)
        {
            return await _reportService.TutoringReports.ReportViews.GetAllTutorsAsData(termId);
        }

        private const string TUTORING_REPORT2 = ConstantHelpers.InformationSystems.Tutoring.URL + "/" + ConstantHelpers.InformationSystems.Tutoring.CANTIDAD_TOTAL_DE_TUTORADOS_POR_ESCUELA;

        [HttpGet(TUTORING_REPORT2)]
        public IActionResult AllTutorings()
        {
            return _reportService.TutoringReports.ReportViews.GetAllTutoringsAsView();
        }

        [HttpGet(TUTORING_REPORT2 + "/chart")]
        public async Task<IActionResult> GetAllTutoringsAsData(Guid? termId)
        {
            return await _reportService.TutoringReports.ReportViews.GetAllTutoringsAsData(termId);
        }

        private const string TUTORING_REPORT3 = ConstantHelpers.InformationSystems.Tutoring.URL + "/" + ConstantHelpers.InformationSystems.Tutoring.CANTIDAD_TOTAL_DE_TUTORIAS_EFECTUADAS_POR_DOCENTES_TUTORES_POR_ESCUELA_PROFESIONAL;

        [HttpGet(TUTORING_REPORT3)]
        public async Task<IActionResult> AllTutoringsMadeByTutorByFacultyId()
        {
            return await _reportService.TutoringReports.ReportViews.GetAllTutoringsMadeByTutorByFacultyIdAsView();
        }
        
        [HttpGet(TUTORING_REPORT3 + "/datatable")]
        public async Task<IActionResult> GetAllTutoringsMadeByTutorByFacultyIdAsDataTable(Guid? careerId)
        {
            //Obtener lista de tutores por Escuela
            return await _reportService.TutoringReports.ReportViews.GetAllTutoringsMadeByTutorByFacultyIdAsDataTable(careerId);
        }

        [HttpGet(TUTORING_REPORT3 + "/chart")]
        public async Task<IActionResult> GetAllTutoringsMadeByTutorByFacultyIdAsData(int tutoringSessionType ,Guid? careerId, Guid? termId)
        {
            return await _reportService.TutoringReports.ReportViews.GetAllTutoringsMadeByTutorByFacultyIdAsData(tutoringSessionType, careerId, termId);
        }

        #endregion

        #region - Interest Group -

        private const string INTERST_GROUP_REPORT1 = ConstantHelpers.InformationSystems.InterestGroup.URL + "/" + ConstantHelpers.InformationSystems.InterestGroup.CANTIDAD_TOTAL_DE_ENCUESTAS_APLICADAS_A_LOS_USUARIOS;

        [HttpGet(INTERST_GROUP_REPORT1)]
        public async Task<IActionResult> GetSurveyReportAsView()
        {
            return await _reportService.InterestGroupReports.ReportViews.GetSurveyReportAsView();
        }

        [HttpGet(INTERST_GROUP_REPORT1 + "/get/{interestGroupId}")]
        public async Task<IActionResult> GetSurveyReportAsData(Guid interestGroupId)
        {
            return await _reportService.InterestGroupReports.ReportViews.GetSurveyReportAsData(interestGroupId);
        }

        private const string INTERST_GROUP_REPORT2 = ConstantHelpers.InformationSystems.InterestGroup.URL + "/" + ConstantHelpers.InformationSystems.InterestGroup.CANTIDAD_TOTAL_DE_VIDEOCONFERENCIAS;

        [HttpGet(INTERST_GROUP_REPORT2)]
        public IActionResult GetVideoConferenceReportAsView()
        {
            return _reportService.InterestGroupReports.ReportViews.GetVideoConferenceReportAsView();
        }

        [HttpGet(INTERST_GROUP_REPORT2 + "/chart")]
        public async Task<IActionResult> GetVideoConferenceReportAsData(Guid? careerId)
        {
            return await _reportService.InterestGroupReports.ReportViews.GetVideoConferenceReportAsData(careerId);
        }

        #endregion

        #region - Biblioteca -

        private const string BIBLIOTECA_REPORT1 = ConstantHelpers.InformationSystems.Biblioteca.URL + "/" + ConstantHelpers.InformationSystems.Biblioteca.REPORTE_GENERAL_DE_BIBLIOTECA;

        [HttpGet(BIBLIOTECA_REPORT1)]
        public IActionResult GetLibraryGeneralReport()
        {
            return _reportService.LibraryReports.ReportViews.GetGeneralReportAsView();
        }

        private const string BIBLIOTECA_REPORT2 = ConstantHelpers.InformationSystems.Biblioteca.URL + "/" + ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS;

        [HttpGet(BIBLIOTECA_REPORT2)]
        public IActionResult GetLibraryQuantityItemsBorrowing()
        {
            return View("Report/Library/ReportViews/QuantityItemsBorrowing");
        }

        [HttpGet(BIBLIOTECA_REPORT2 + "/data")]
        public async Task<IActionResult> GetLibraryQuantityItemsBorrowingData(string startDate = null, string endDate = null, string careers = null , string librarys = null)
        {
            if (startDate == null)
            {
                startDate = "1980-01-01";
            }
            else
            {
                var startDateTemp = CORE.Helpers.ConvertHelpers.DatepickerToDatetime(startDate);
                startDate = startDateTemp.ToString("yyyy-MM-dd");
            }
            if (endDate == null)
            {
                endDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
            }
            else
            {
                var endDateTemp = CORE.Helpers.ConvertHelpers.DatepickerToDatetime(endDate);
                endDate = endDateTemp.ToString("yyyy-MM-dd");
            }

            var requestUrl = ConstantHelpers.InformationSystems.Biblioteca.REPORT_DICTIONARY[ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS];
            var httpContentForm = new MultipartFormDataContent
            {
                { new StringContent(startDate) , "date_start" },
                { new StringContent(endDate) , "date_end" },
                { new StringContent(careers), "careers"},
                { new StringContent(librarys), "librarys"},
            };
            var response = await _httpClient.PostAsync(requestUrl, httpContentForm);
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var jsonitem = JsonConvert.DeserializeObject<ItemJsonResult>(jsonString);
                return Ok(jsonitem.result);
            }
            else
            {
                return BadRequest("No se pudo conseguir la data de Biblioteca");
            }

        }

        private const string BIBLIOTECA_REPORT3 = ConstantHelpers.InformationSystems.Biblioteca.URL + "/" + ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS;

        [HttpGet(BIBLIOTECA_REPORT3)]
        public IActionResult GetLibraryAdquiredTitle()
        {
            return View("Report/Library/ReportViews/QuantityAdquiredTitles");
        }


        [HttpGet(BIBLIOTECA_REPORT3 + "/data")]
        public async Task<IActionResult> GetLibraryAdquiredTitleData(string startDate = null, string endDate = null)
        {
            if (startDate == null)
            {
                startDate = "1980-01-01";
            }
            else
            {
                var startDateTemp = CORE.Helpers.ConvertHelpers.DatepickerToDatetime(startDate);
                startDate = startDateTemp.ToString("yyyy-MM-dd");
            }
            if (endDate == null)
            {
                endDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
            }
            else
            {
                var endDateTemp = CORE.Helpers.ConvertHelpers.DatepickerToDatetime(endDate);
                endDate = endDateTemp.ToString("yyyy-MM-dd");
            }

            var requestUrl = ConstantHelpers.InformationSystems.Biblioteca.REPORT_DICTIONARY[ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_TITULOS_ADQUIRIDOS_POR_BIBLIOTECAS];
            var httpContentForm = new MultipartFormDataContent
            {
                { new StringContent(startDate) , "date_start" },
                { new StringContent(endDate) , "date_end" }
            };
            var response = await _httpClient.PostAsync(requestUrl, httpContentForm);
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var jsonitem = JsonConvert.DeserializeObject<ItemJsonResult>(jsonString);
                return Ok(jsonitem.result);
            }
            else
            {
                return BadRequest("No se pudo conseguir la data de Biblioteca");
            }
        }

        private const string BIBLIOTECA_REPORT4 = ConstantHelpers.InformationSystems.Biblioteca.URL + "/" + ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES;

        [HttpGet(BIBLIOTECA_REPORT4)]
        public IActionResult GetLibraryAvailable()
        {
            return View("Report/Library/ReportViews/QuantityTitleAvailables");
        }


        [HttpGet(BIBLIOTECA_REPORT4 + "/data")]
        public async Task<IActionResult> GetLibraryAvailableData()
        {
            DateTime timeNow = DateTime.UtcNow;
            var endDate = timeNow.AddDays(1);

            var startDateString = "1980-01-01";
            var endDateString = endDate.ToString("yyyy-MM-dd");
            int result = 0;
            int disponibles = 0;
            int prestados = 0;

            var requestUrl = ConstantHelpers.InformationSystems.Biblioteca.REPORT_DICTIONARY[ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_TITULOS_DISPONIBLES];
            var httpContentForm = new MultipartFormDataContent
            {
                { new StringContent(startDateString) , "date_start" },
                { new StringContent(endDateString) , "date_end" }
            };
            var response = await _httpClient.PostAsync(requestUrl, httpContentForm);
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var jsonitem = JsonConvert.DeserializeObject<ItemJsonResult>(jsonString);
                disponibles = jsonitem.result;
            }

            requestUrl = ConstantHelpers.InformationSystems.Biblioteca.REPORT_DICTIONARY[ConstantHelpers.InformationSystems.Biblioteca.CANTIDAD_TOTAL_DE_PRESTAMOS_REALIZADOS];
            var careers = "[]";
            var librarys = "[]";
            var httpContentForm2 = new MultipartFormDataContent
            {
                { new StringContent(startDateString) , "date_start" },
                { new StringContent(endDateString) , "date_end" },
                { new StringContent(careers), "careers"},
                { new StringContent(librarys), "librarys"},
            };

            var response2 = await _httpClient.PostAsync(requestUrl, httpContentForm2);
            if (response2.IsSuccessStatusCode)
            {
                var jsonString = await response2.Content.ReadAsStringAsync();
                var jsonitem = JsonConvert.DeserializeObject<ItemJsonResult>(jsonString);
                prestados = jsonitem.result;
            }

            result = disponibles - prestados;

            return Ok(result);
        }



        #endregion

        #region - Matricula -

        private const string MATRICULA_REPORT1 = ConstantHelpers.InformationSystems.Matricula.URL + "/" + ConstantHelpers.InformationSystems.Matricula.CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_ESCUELA_POR_PERIODO_ACADEMICO;

        [HttpGet(MATRICULA_REPORT1)]
        public async Task<IActionResult> GetTotalNumberOfStudentsEnrolledByCareerPerAcademicPeriodAsView()
        {
            return await _reportService.MatriculaReports.ReportViews.GetTotalNumberOfStudentsEnrolledByCareerPerAcademicPeriodAsView();
        }

        [HttpGet(MATRICULA_REPORT1 + "/get/{termId}")]
        public async Task<IActionResult> GetTotalNumberOfStudentsEnrolledByCareerPerAcademicPeriodAsData(Guid termId)
        {
            return await _reportService.MatriculaReports.ReportViews.GetTotalNumberOfStudentsEnrolledByCareerPerAcademicPeriodAsData(termId);
        }

        private const string MATRICULA_REPORT2 = ConstantHelpers.InformationSystems.Matricula.URL + "/" + ConstantHelpers.InformationSystems.Matricula.CANTIDAD_TOTAL_DE_INGRESANTES_DEL_EXAMEN_DE_ADMISION_POR_ESCUELA;

        [HttpGet(MATRICULA_REPORT2)]
        public IActionResult GetTotalNumberOfEntrantsOfTheAdmissionExamByFacultyAsView()
        {
            return  _reportService.MatriculaReports.ReportViews.GetTotalNumberOfEntrantsOfTheAdmissionExamByCareerAsView();
        }

        [HttpGet(MATRICULA_REPORT2 + "/chart")]
        public async Task<IActionResult> GetTotalNumberOfEntrantsOfTheAdmissionExamByCareerAsData(Guid? termId , Guid? careerId, Guid? admissionTypeId, Guid? academicProgramId)
        {
            //Ingresantes son los postulantes admitidos
            return await _reportService.MatriculaReports.ReportViews.GetTotalNumberOfEntrantsOfTheAdmissionExamByCareerAsData(termId,careerId,admissionTypeId,academicProgramId);
        }

        //private const string MATRICULA_REPORT3 = ConstantHelpers.InformationSystems.Matricula.URL + "/" + ConstantHelpers.InformationSystems.Matricula.CANTIDAD_TOTAL_DE_POSTULANTES_INSCRITOS_PARA_EL_EXAMEN_DE_ADMISION;

        //[HttpGet(MATRICULA_REPORT3)]
        //public IActionResult GetTotalNumberOfPostulantsOfTheAdmissionExamByCareerAsView()
        //{
        //    return  _reportService.MatriculaReports.ReportViews.GetTotalNumberOfPostulantsOfTheAdmissionExamByCareerAsView();
        //}

        //[HttpGet(MATRICULA_REPORT3 + "/chart")]
        //public async Task<IActionResult> GetTotalNumberOfPostulantsOfTheAdmissionExamByCareerAsData(Guid? termId, Guid? careerId, Guid? admissionTypeId, Guid? academicProgramId)
        //{
        //    return await _reportService.MatriculaReports.ReportViews.GetTotalNumberOfPostulantsOfTheAdmissionExamByCareerAsData(termId, careerId, admissionTypeId,academicProgramId);
        //}

        private const string MATRICULA_REPORT4 = ConstantHelpers.InformationSystems.Matricula.URL + "/" + ConstantHelpers.InformationSystems.Matricula.CANTIDAD_TOTAL_DE_ALUMNOS_MATRICULDOS_POR_CICLO;

        [HttpGet(MATRICULA_REPORT4)]
        public IActionResult GetStudentsEnrolledByTermAsView()
        {
            return _reportService.MatriculaReports.ReportViews.GetStudentsEnrolledByTermAsView();
        }

        [HttpGet(MATRICULA_REPORT4 + "/chart")]
        public async Task<IActionResult> GetStudentsEnrolledByTermAsData(Guid? termId, Guid? careerId , Guid? academicProgramId)
        {
            return await _reportService.MatriculaReports.ReportViews.GetStudentsEnrolledByTermAsData(termId, careerId,academicProgramId);
        }


        #endregion

        #region - Bolsa -

        private const string BOLSA_REPORT1 = ConstantHelpers.InformationSystems.Bolsa.URL + "/" + ConstantHelpers.InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_OFERTAS_POR_EMPRESA;

        [HttpGet(BOLSA_REPORT1)]
        public IActionResult GetJobsOffersForCompaniesAsView()
        {
            return _reportService.BolsaReports.ReportViews.GetJobsOffersForCompaniesAsView();
        }

        [HttpGet(BOLSA_REPORT1+"/chart")]
        public async Task<IActionResult> GetJobsOffersForCompaniesAsData(string startSearchDate, string endSearchDate)
        {
            return await _reportService.BolsaReports.ReportViews.GetJobsOffersForCompaniesAsData(startSearchDate, endSearchDate);
        }

        private const string BOLSA_REPORT2 = ConstantHelpers.InformationSystems.Bolsa.URL + "/" + ConstantHelpers.InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_ALUMNOS_Y_EGRESADOS_LABORANDO;

        [HttpGet(BOLSA_REPORT2)]
        public IActionResult GetWorkingBachelorsAsView()
        {
            return _reportService.BolsaReports.ReportViews.GetWorkingBachelorsAsView();
        }

        [HttpGet(BOLSA_REPORT2 + "/chart")]
        public async Task<IActionResult> GetWorkingBachelorsAsData(string startSearchDate, string endSearchDate)
        {
            return await _reportService.BolsaReports.ReportViews.GetWorkingBachelorsAsData();
        }

        private const string BOLSA_REPORT3 = ConstantHelpers.InformationSystems.Bolsa.URL + "/" + ConstantHelpers.InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_ESTUDIANTES_EGRESADOS_Y_TITULADOS;

        [HttpGet(BOLSA_REPORT3)]
        public async Task<IActionResult> GetStudentsGraduatedAndQualifiedAsView()
        {
            return await _reportService.BolsaReports.ReportViews.GetStudentsGraduatedAndQualifiedAsView();
        }

        [HttpGet(BOLSA_REPORT3 + "/datatable")]
        public async Task<IActionResult> GetStudentsGraduatedAndQualifiedDatatable(Guid? careerId, string startSearchDate, string endSearchDate, int studentState = 0)
        {
            return await _reportService.BolsaReports.ReportViews.GetStudentsGraduatedAndQualifiedDatatable(studentState, careerId, startSearchDate, endSearchDate);
        }

        [HttpGet(BOLSA_REPORT3 + "/chart")]
        public async Task<IActionResult> GetStudentsGraduatedAndQualifiedAsData(Guid? careerId , string startSearchDate, string endSearchDate , int studentState = 0)
        {
            return await _reportService.BolsaReports.ReportViews.GetStudentsGraduatedAndQualifiedAsData(studentState,careerId,startSearchDate,endSearchDate);
        }

        private const string BOLSA_REPORT4 = ConstantHelpers.InformationSystems.Bolsa.URL + "/" + ConstantHelpers.InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_ALUMNOS_EGRESADOS_EN_CINCO_ANIOS_O_MENOS;

        [HttpGet(BOLSA_REPORT4)]
        public IActionResult GetStudentsGraduatedInLessThan5YearsAsView()
        {
            return _reportService.BolsaReports.ReportViews.GetStudentsGraduatedInLessThan5YearsAsView();
        }

        [HttpGet(BOLSA_REPORT4 + "/chart")]
        public async Task<IActionResult> GetStudentsGraduatedInLessThan5YearsAsData(Guid? termId)
        {
            return await _reportService.BolsaReports.ReportViews.GetStudentsGraduatedInLessThan5YearsAsData(termId);
        }

        private const string BOLSA_REPORT5 = ConstantHelpers.InformationSystems.Bolsa.URL + "/" + ConstantHelpers.InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_OFERTAS_LABORALES_POR_ESCUELAS;

        [HttpGet(BOLSA_REPORT5)]
        public async Task<IActionResult> GetJobOfferByFacultiesAsView()
        {
            return await _reportService.BolsaReports.ReportViews.GetJobOfferByCareersAsView();
        }

        [HttpGet(BOLSA_REPORT5 + "/chart")]
        public async Task<IActionResult> GetJobOfferByFacultiesAsData(Guid? careerId , string startSearchDate, string endSearchDate)
        {
            return await _reportService.BolsaReports.ReportViews.GetJobOfferByCareersAsData(careerId,startSearchDate,endSearchDate);
        }

        private const string BOLSA_REPORT6 = ConstantHelpers.InformationSystems.Bolsa.URL + "/" + ConstantHelpers.InformationSystems.Bolsa.CANTIDAD_TOTAL_DE_BACHILLERES_Y_TITULADOS_SUNEDU;
        //Bachiller y Titulado por Sunedu
        [HttpGet(BOLSA_REPORT6)]
        public IActionResult GetBachelorAndQualifiedBySuneduAsView()
        {
            return _reportService.BolsaReports.ReportViews.GetBachelorAndQualifiedBySuneduAsView();
        }

        [HttpGet(BOLSA_REPORT6 + "/chart")]
        public async Task<IActionResult> GetBachelorAndQualifiedBySuneduAsData(Guid? careerId, string startSearchDate, string endSearchDate)
        {
            return await _reportService.BolsaReports.ReportViews.GetBachelorAndQualifiedBySuneduAsData(careerId, startSearchDate, endSearchDate);
        }

        #endregion

        #region - Teaching Management -

        private const string TEACHING_REPORT1 = ConstantHelpers.InformationSystems.TeachingManagement.URL + "/" + ConstantHelpers.InformationSystems.TeachingManagement.CANTIDAD_TOTAL_DE_DOCENTES_POR_DEPARTAMENTO_ACADEMICO;

        [HttpGet(TEACHING_REPORT1)]
        public IActionResult GetTeacherByCareerAsView()
        {
            return _reportService.TeachingManagementReports.ReportViews.GetTeacherByAcademicDepartmentAsView();
        }

        [HttpGet(TEACHING_REPORT1 + "/datatable")]
        public async Task<IActionResult> GetTeacherByCareerAsDatatable(Guid? academicDepartmentId = null)
        {
            return await _reportService.TeachingManagementReports.ReportViews.GetTeacherByAcademicDepartmentAsDatatable(academicDepartmentId);
        }

        [HttpGet(TEACHING_REPORT1 + "/chart")]
        public async Task<IActionResult> GetTeacherByCareerAsChart(Guid? academicDepartmentId = null)
        {
            return await _reportService.TeachingManagementReports.ReportViews.GetTeacherByAcademicDepartmentAsChart(academicDepartmentId);
        }

        private const string TEACHING_REPORT2 = ConstantHelpers.InformationSystems.TeachingManagement.URL + "/" + ConstantHelpers.InformationSystems.TeachingManagement.CANTIDAD_TOTAL_DE_INFORMES_SUBIDOS_A_TIEMPO_POR_TIPO;

        [HttpGet(TEACHING_REPORT2)]
        public IActionResult GetTermInformsAsView()
        {
            return _reportService.TeachingManagementReports.ReportViews.GetTermInformsAsView();
        }

        [HttpGet(TEACHING_REPORT2 + "/datatable")]
        public async Task<IActionResult> GetTermInformsAsDatatable(int? type = null)
        {
            if (type != null && type == 0) type = null;
            return await _reportService.TeachingManagementReports.ReportViews.GetTermInformsAsDatatable(type);
        }

        [HttpGet(TEACHING_REPORT2 + "/chart")]
        public async Task<IActionResult> GetTermInformsAsChart(int? type = null)
        {
            if (type != null && type == 0) type = null;
            return await _reportService.TeachingManagementReports.ReportViews.GetTermInformsAsChart(type);
        }

        #endregion
    }
}
