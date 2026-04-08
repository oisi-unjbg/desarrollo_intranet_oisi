using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INDICATORS.Areas.Admin.Models.IndicatorViewModels;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Evaluation.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.Indicators.Interfaces;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("admin/indicadores")]
    public class IndicatorController : BaseController
    {
        private readonly IPostulantService _postulantService;
        private readonly IPostulationService _postulationService;
        private readonly IStudentService _studentService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly ITeacherDedicationService _teacherDedicationService;
        private readonly IWorkerDinaService _workerDinaService;
        private readonly ITeacherService _teacherService;
        private readonly IVacantService _vacantService;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly IAcademicAgreementService _academicAgreementService;
        private readonly IProjectService _projectService;
        private readonly IRegistryPatternService _registryPatternService;
        private readonly IResearchPerYearService _researchPerYearService;

        public IndicatorController(
            IRegistryPatternService registryPatternService,
            ICloudStorageService cloudStorageService,
            IPostulationService postulationService,
            IPostulantService postulantService,
            IVacantService vacantService,
            IStudentService studentService,
            IWorkerDinaService workerDinaService,
            IStudentSectionService studentSectionService,
            IDataTablesService dataTablesService,
            IAcademicSummariesService academicSummariesService,
            ITeacherService teacherService,
            ITeacherDedicationService teacherDedicationService,
            IAcademicAgreementService academicAgreementService,
            IProjectService projectService,
            IResearchPerYearService researchPerYearService
        ) : base(dataTablesService)
        {
            _postulantService = postulantService;
            _postulationService = postulationService;
            _studentService = studentService;
            _studentSectionService = studentSectionService;
            _teacherService = teacherService;
            _vacantService = vacantService;
            _academicSummariesService = academicSummariesService;
            _teacherDedicationService = teacherDedicationService;
            _academicAgreementService = academicAgreementService;
            _projectService = projectService;
            _registryPatternService = registryPatternService;
            _workerDinaService = workerDinaService;
            _researchPerYearService = researchPerYearService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public IActionResult ReportTable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var reports = new List<IndicatorViewModel>();

            var recordsFiltered = reports.Count();
            //Agregamos todos los Reportes

            //Reporte 1
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Ingresantes por Escuela Profesional según modalidad de ingreso - Año",
                ReportUrl = "ingresantes-segun-modalidad-de-ingreso"
            });
            //Reporte 3
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Ingresantes por Programa Académico de Segunda Especialidad - Año",
                ReportUrl = "ingresanstes-segunda-especialidad"
            });
            //Reporte 4
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Numero de postulantes por Escuela Profesional de Pregrado, según modalidad de ingreso - Año",
                ReportUrl = "postulantes-segun-modalidad-de-ingreso"
            });
            //Reporte 6
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Numero de Postulantes por Programa Académico de Segunda Especialidad - Año",
                ReportUrl = "postulantes-segunda-especialidad"
            });
            //Reporte 7
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Vacantes por Escuela Profesional de Pregrado, según modalidad de ingreso - Año",
                ReportUrl = "vacantes-segun-modalidad-de-ingreso"
            });
            //Reporte 8
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Numero de Postulantes por Programa Académico de Posgrado - Año",
                ReportUrl = "postulantes-posgrado"
            });
            //Reporte 10
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Ingresantes por Escuela Profesional según modalidad de ingreso y puntaje - Año",
                ReportUrl = "ingresantes-segun-modalidad-de-ingreso-y-puntaje"
            });
            //Reporte 12
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Porcentaje de egresados que culminan sus estudios según la duración del programa curricular establecido",
                ReportUrl = "egresados-por-programa-curricular"
            });
            //Reporte 14
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Porcentaje de egresados que obtienen el grado de bachiller dentro del año de egreso",
                ReportUrl = "egresados-que-obtienen-bachiller"
            });
            //Reporte 15
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de egresados en tiempo por Escuela Profesional de pregrado - Año ",
                ReportUrl = "egresados-por-escuela-profesional"
            });
            //Reporte 18
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Constancias de Egresado por Escuela Profesional de pregrado - Año",
                ReportUrl = "constancias-egresados-por-escuela-profesional"
            });
            //Reporte 23
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de matriculados por ciclo y sexo según Escuela Profesional de Pregrado",
                ReportUrl = "alumnos-matriculados-por-escuela-profesional"
            });
            //Reporte 26
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de matriculados por sexo y procedencia de Institución Educativa según Escuela Profesional de Pregrado",
                ReportUrl = "alumnos-matriculados-por-procedencia-institucion"
            });
            //Reporte 27
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de matriculados por nota promedio y sexo según Escuela Profesional de Pregrado",
                ReportUrl = "alumnos-segun-promedio-por-escuela-profesional"
            });
            //Reporte 38
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Porcentaje de deserción de los estudiantes durante los dos primeros años académicos de la universidad",
                ReportUrl = "desercion-de-alumnos"
            });
            //Report 41 + Report 42
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de estudiantes participantes en movilidad internacional/nacional",
                ReportUrl = "estudiantes-movilidad-internacional-o-nacional"
            });
            //Report 45
            //reports.Add(new IndicatorViewModel
            //{
            //    ReportName = "Porcentaje de Investigaciones publicadas en revistas indexadas",
            //    ReportUrl = "investigaciones-indexadas"
            //});
            //Report 51
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Investigaciones ganadoras de concurso",
                ReportUrl = "investigacion-ganadora-de-concurso"
            });
            //Report 56
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de mejoras tecnológicas implementadas para la gestión en los procesos de la institución",
                ReportUrl = "mejoras-tecnologicas"
            });
            //Reporte 61
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de docentes de la universidad por categoria",
                ReportUrl = "docentes-por-categoria"
            });
            //Reporte 62
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Porcentaje de docentes internacionales",
                ReportUrl = "docentes-por-paises"
            });
            //Reporte 64
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Docentes por regimen de dedicación",
                ReportUrl = "docentes-por-regimen-dedicacion"
            });
            //Reporte 65
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de docentes de la universidad que realizan investigación",
                ReportUrl = "docentes-investigacion"
            });
            //Reporte 66
            reports.Add(new IndicatorViewModel
            {
                ReportName = "cantidad de docentes inscritos en DINA/REGINA",
                ReportUrl = "docentes-inscritos-en-dina-o-regina"
            });
            //Reporte 67
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Docentes con estudio de Magister",
                ReportUrl = "docentes-estudios-magister"
            });
            //Reporte 68
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Docentes con estudio de Doctor",
                ReportUrl = "docentes-estudios-doctor"
            });
            //Reporte 69
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Docentes con estudio de Segunda Especialidad",
                ReportUrl = "docentes-estudios-segunda-especialidad"
            });
            //Reporte 76
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Estudiantes por Facultad y Periodo Académico",
                ReportUrl = "estudiantes-matriculados-facultad"
            });
            //Reporte 77-78-79
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Proporción de Docentes, Doctores, Magister por estudiante matriculado",
                ReportUrl = "docentes-por-alumno-matriculado"
            });
            //Reporte 82
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Porcentaje de Bachilleres que obtuvieron su título profesional",
                ReportUrl = "bachiller-titulado"
            });
            //Reporte 83
            //reports.Add(new IndicatorViewModel
            //{
            //    ReportName = "Porcentaje de egresados que obtuvieron el grado de bachiller",
            //    ReportUrl = "egresado-bachiller"
            //});
            //Reporte 84
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Porcentaje de personas que postularon y lograron ingresar",
                ReportUrl = "ingresantes-postulantes"
            });
            //Reporte 85
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Tesis de pregrado presentadas",
                ReportUrl = "tesis-presentadas"
            });
            //Reporte 86
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de Trabajos de suficiencia de pregrado presentadas",
                ReportUrl = "trabajos-suficiencia-presentadas"
            });
            //Reporte 92
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de bachilleres por Escuela Profesional",
                ReportUrl = "bachilleres-escuela-profesional"
            });
            //Reporte 93
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Número de titulados por Escuela Profesional",
                ReportUrl = "titulados-escuelas-profesional"
            });

            //Reporte 201 Manky
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Porcentaje de docentes de la universidad que realizan investigación",
                ReportUrl = "porcentaje-docentes-investigacion"
            });

            //Reporte 322
            reports.Add(new IndicatorViewModel
            {
                ReportName = "Porcentaje de Investigaciones Publicadas en Revistas Indexadas",
                ReportUrl = "porcentaje-investigaciones-en-revistas"
            });

            var recordsTotal = recordsFiltered;
            var result = new
            {
                Data = reports,
                sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
            return Ok(result);
        }

        #region IndicadoresNuevosReportes
        //Número de Ingresantes por Escuela Profesional según modalidad de ingreso - Año
        [HttpGet("ingresantes-segun-modalidad-de-ingreso")]
        public IActionResult NewReport1() => View();

        [HttpGet("datatable-r1")]
        public async Task<IActionResult> DatatableR1(Guid termId, Guid? applicationTermId = null, Guid? careerId = null, Guid? admissionTypeId = null)
        {
            //Número de Ingresantes por Programa Académico de Pregrado según modalidad de ingreso - Año

            //Todos los postulantes,         -Enrollment.Postulants  - AdmissionState , para saber si fue admitido o no.
            //a que carrera se presentaron 
            //Modalidad de Ingreso           - Enrollment.AdmissionTypes
            //Año                            - Enrollment.ApplicationTerms
            //Programa Académico             - Generals.AcademicPrograms - Vinculado a una Carrera

            var sentParameters = _dataTablesService.GetSentParameters();
            byte admissionState = ConstantHelpers.POSTULANTS.ApplicationStatus.ADMITTED;
            var result = await _postulantService.GetPostulantByAdmissionStateDatatable(sentParameters, termId, admissionState, applicationTermId, careerId, admissionTypeId);

            return Ok(result);
        }

        [HttpGet("chart-r1")]
        public async Task<IActionResult> ChartR1(Guid termId, Guid? applicationTermId, Guid? careerId, Guid? admissionTypeId)
        {
            byte admissionState = ConstantHelpers.POSTULANTS.ApplicationStatus.ADMITTED;
            var result = await _postulantService.GetPostulantByAdmissionStateChart(termId, admissionState, applicationTermId, careerId, admissionTypeId);

            return Ok(result);
        }

        //Número de Ingresantes por Programa Académico de Segunda Especialidad - Año
        [HttpGet("ingresanstes-segunda-especialidad")]
        public IActionResult NewReport3() => View();

        [HttpGet("datatable-r3")]
        public async Task<IActionResult> DatatableR3(Guid termId, Guid? applicationTermId, Guid? academicProgramId)
        {
            //Todos los postulantes,         -Enrollment.Postulants  - AdmissionState , para saber si fue admitido o no.
            //a que carrera se presentaron 

            var sentParameters = _dataTablesService.GetSentParameters();
            byte admissionState = ConstantHelpers.POSTULANTS.ApplicationStatus.ADMITTED;
            //bool secondarySpecialization = true;Cambiar en caso de implementar segunda especialidad
            var result = await _postulantService.GetPostulantByAdmissionStateDatatable(sentParameters, termId, admissionState, applicationTermId, academicProgramId, null);

            return Ok(result);
        }

        [HttpGet("chart-r3")]
        public async Task<IActionResult> ChartR3(Guid termId, Guid? applicationTermId, Guid? academicProgramId)
        {
            byte admissionState = ConstantHelpers.POSTULANTS.ApplicationStatus.ADMITTED;
            //bool secondarySpecialization = true;Cambiar en caso de implementar segunda especialidad
            var result = await _postulantService.GetPostulantByAdmissionStateChart(termId, admissionState, applicationTermId, academicProgramId,null);

            return Ok(result);
        }

        //Numero de postulantes por Escuela Profesional de Pregrado, según modalidad de ingreso - Año
        [HttpGet("postulantes-segun-modalidad-de-ingreso")]
        public IActionResult NewReport4() => View();

        [HttpGet("datatable-r4")]
        public async Task<IActionResult> DatatableR4(Guid termId, Guid? applicationTermId, Guid? careerId, Guid? admissionTypeId)
        {
            //Todos los postulantes asi, fueron acceptados o rechazados o esten en pendiente por año
            var sentParameters = _dataTablesService.GetSentParameters();
            //postulantes incluye admitidos pendientes o rechazados
            var result = await _postulantService.GetPostulantByAdmissionStateDatatable(sentParameters, termId, null, applicationTermId, careerId, admissionTypeId);

            return Ok(result);
        }

        [HttpGet("chart-r4")]
        public async Task<IActionResult> ChartR4(Guid termId, Guid? applicationTermId, Guid? careerId, Guid? admissionTypeId)
        {
            //postulantes incluye admitidos pendientes o rechazados
            var result = await _postulantService.GetPostulantByAdmissionStateChart(termId, null, applicationTermId, careerId, admissionTypeId);

            return Ok(result);
        }

        //Numero de postulantes por Programa Académico de Segunda Especialidad - Año
        [HttpGet("postulantes-segunda-especialidad")]
        public IActionResult NewReport6() => View();

        [HttpGet("datatable-r6")]
        public async Task<IActionResult> DatatableR6(Guid termId, Guid? applicationTermId, Guid? academicProgramId)
        {
            //Todos los postulantes asi, fueron acceptados o rechazados o esten en pendiente por año
            var sentParameters = _dataTablesService.GetSentParameters();
            //postulantes incluye admitidos pendientes o rechazados
            //bool secondarySpecialization = true;Cambiar en caso de implementar segunda especialidad
            var result = await _postulantService.GetPostulantByAdmissionStateDatatable(sentParameters, termId, null, applicationTermId, academicProgramId, null );

            return Ok(result);
        }

        [HttpGet("chart-r6")]
        public async Task<IActionResult> ChartR6(Guid termId, Guid? applicationTermId, Guid? academicProgramId)
        {
            //postulantes incluye admitidos pendientes o rechazados
            //bool secondarySpecialization = true; Cambiar en caso de implementar segunda especialidad
            var result = await _postulantService.GetPostulantByAdmissionStateChart(termId, null, applicationTermId, academicProgramId, null);

            return Ok(result);
        }

        //Número de Vacantes por Escuela Profesional de Pregrado, según modalidad de ingreso - Año
        [HttpGet("vacantes-segun-modalidad-de-ingreso")]
        public IActionResult NewReport7() => View();

        [HttpGet("datatable-r7")]
        public async Task<IActionResult> DatatableR7(int? year, Guid? applicationTermId, Guid? careerId, Guid? admissionTypeId)
        {
            //Número de Vacantes por Programa Académico de Pregrado, según modalidad de ingreso - Año
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _vacantService.GetCareerTermsVacanciesDatatable(sentParameters, year, applicationTermId, careerId, admissionTypeId);

            return Ok(result);
        }

        [HttpGet("chart-r7")]
        public async Task<IActionResult> ChartR7(int? year, Guid? applicationTermId, Guid? careerId, Guid? admissionTypeId)
        {
            var result = await _vacantService.GetCareerTermsVacanciesChart(year, applicationTermId, careerId, admissionTypeId);

            return Ok(result);
        }

        //Numero de Postulantes por Programa Académico de Posgrado - Año
        [HttpGet("postulantes-posgrado")]
        public IActionResult NewReport8() => View();


        [HttpGet("datatable-r8")]
        public async Task<IActionResult> DatatableR8(Guid termId, Guid? applicationTermId, Guid? academicProgramId)
        {
            //Todos los postulantes asi, fueron acceptados o rechazados o esten en pendiente por año
            var sentParameters = _dataTablesService.GetSentParameters();
            //postulantes incluye admitidos pendientes o rechazados
            //bool secondarySpecialization = true;Cambiar en caso de implementar segunda especialidad
            var result = await _postulantService.GetPostulantByAdmissionStateDatatable(sentParameters, termId, null, applicationTermId, academicProgramId, null);

            return Ok(result);
        }

        [HttpGet("chart-r8")]
        public async Task<IActionResult> ChartR8(Guid termId, Guid? applicationTermId, Guid? academicProgramId)
        {
            //postulantes incluye admitidos pendientes o rechazados
            //bool secondarySpecialization = true; Cambiar en caso de implementar segunda especialidad
            var result = await _postulantService.GetPostulantByAdmissionStateChart(termId, null, applicationTermId, academicProgramId, null);

            return Ok(result);
        }

        //Número de Ingresantes por Programa Académico de Pregrado según modalidad de ingreso y puntaje - Año
        [HttpGet("ingresantes-segun-modalidad-de-ingreso-y-puntaje")]
        public IActionResult NewReport10() => View();

        [HttpGet("datatable-r10")]
        public async Task<IActionResult> DatatableR10(Guid termId, Guid? applicationTermId, Guid? careerId, Guid? admissionTypeId)
        {
            //Número de Ingresantes por Programa Académico de Pregrado según modalidad de ingreso y puntaje - Año
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _postulantService.GetAcceptedPostulantByResultDatatable(sentParameters, termId, applicationTermId, careerId, admissionTypeId);

            return Ok(result);
        }

        [HttpGet("chart-r10")]
        public async Task<IActionResult> ChartR10(Guid termId, Guid? applicationTermId, Guid? careerId, Guid? admissionTypeId)
        {
            var result = await _postulantService.GetAcceptedPostulantByResultChart(termId, applicationTermId, careerId, admissionTypeId);
          
            return Ok(result);
        }

        //Porcentaje de egresados que culminan sus estudios según la duración del programa curricular establecido 
        [HttpGet("egresados-por-programa-curricular")]
        public IActionResult NewReport12() => View();

        [HttpGet("datatable-r12")]
        public async Task<IActionResult> DatatableR12()
        {
            //Porcentaje de egresados que culminan sus estudios según la duración del programa curricular establecido 

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicSummariesService.GetGraduatedInTimeDatatable(sentParameters);

            return Ok(result);
        }

        [HttpGet("chart-r12")]
        public async Task<IActionResult> ChartR12()
        {
            var result = await _academicSummariesService.GetGraduatedInTimeChart();

            return Ok(result);
        }

        //Porcentaje de egresados que obtienen el grado de bachiller dentro del año de egreso
        [HttpGet("egresados-que-obtienen-bachiller")]
        public IActionResult NewReport14() => View();

        [HttpGet("datatable-r14")]
        public async Task<IActionResult> DatatableR14()
        {
            //Porcentaje de egresados que obtienen el grado de bachiller dentro del año de egreso

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetBachillerInTimeDatatable(sentParameters);

            return Ok(result);
        }

        [HttpGet("chart-r14")]
        public async Task<IActionResult> ChartR14()
        {
            var result = await _studentService.GetBachillerInTimeChart();

            return Ok(result);
        }

        //Número de egresados por Escuela Profesional de pregrado - Año 
        //N° egresados que culminan en el tiempo establecido por el programa curricular en el semestre t del año anterior al cálculo de este indicador 
        [HttpGet("egresados-por-escuela-profesional")]
        public IActionResult NewReport15() => View();

        [HttpGet("datatable-r15")]
        public async Task<IActionResult> DatatableR15(Guid? careerId = null, Guid? graduationTermId = null)
        {
            //N° egresados que culminan en el tiempo establecido por el programa curricular en el semestre t del año anterior al cálculo de este indicador 

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetGraduatedStudentInTimeDatatable(sentParameters, careerId, graduationTermId);
            return Ok(result);
        }

        [HttpGet("chart-r15")]
        public async Task<IActionResult> ChartR15(Guid? careerId = null, Guid? graduationTermId = null)
        {
            var result = await _studentService.GetGraduatedStudentInTimeChart(careerId, graduationTermId);
            return Ok(result);
        }

        //Número de Constancias de Egresado por Escuela Profesional de Pregrado - Año
        [HttpGet("constancias-egresados-por-escuela-profesional")]
        public IActionResult NewReport18() => View();

        [HttpGet("datatable-r18")]
        public async Task<IActionResult> DatatableR18(Guid? careerId = null, Guid? graduationTermId = null)
        {
            //Número de Constancias de Egresado por Escuela Profesional de Pre Grado - Año
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetGraduatedStudentDatatable(sentParameters, careerId, graduationTermId);
            return Ok(result);
        }

        [HttpGet("chart-r18")]
        public async Task<IActionResult> ChartR18(Guid? careerId = null, Guid? graduationTermId = null)
        {
            var result = await _studentService.GetGraduatedStudentChart(careerId, graduationTermId);
            return Ok(result);
        }

        //Número de matriculados por ciclo y sexo según Escuela Profesional de Pregrado
        [HttpGet("alumnos-matriculados-por-escuela-profesional")]
        public IActionResult NewReport23() => View();

        [HttpGet("datatable-r23")]
        public async Task<IActionResult> DatatableR23(int sex, Guid? careerId = null, Guid? termId = null)
        {
            //Número de Constancias de Egresado por Programa Académico de Pre Grado - Año
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetStudentEnrolledReportDatatable(sentParameters, sex, careerId, termId);
            return Ok(result);
        }

        [HttpGet("chart-r23")]
        public async Task<IActionResult> ChartR23(int sex, Guid? careerId = null, Guid? termId = null)
        {
            var result = await _studentSectionService.GetStudentEnrolledReportChart(sex, careerId, termId);
            return Ok(result);
        }

        //Número de matriculados por sexo y procedencia de Institución Educativa según Escuela Profesional de Pregrado
        [HttpGet("alumnos-matriculados-por-procedencia-institucion")]
        public IActionResult NewReport26() => View();

        [HttpGet("datatable-r26")]
        public async Task<IActionResult> DatatableR26(int sex, string originSchool, Guid? careerId = null, Guid? termId = null)
        {
            //Número de matriculados por sexo y procedencia de Institución Educativa según Programa Académico de Pregrado
            var sentParameters = _dataTablesService.GetSentParameters();
            string schoolString = null;
            if (originSchool != "0") schoolString = originSchool;

            var result = await _studentSectionService.GetStudentEnrolledByInstitutionReportDatatable(sentParameters, sex, schoolString, careerId, termId);
            return Ok(result);
        }

        [HttpGet("chart-r26")]
        public async Task<IActionResult> ChartR26(int sex, string originSchool, Guid? careerId = null, Guid? termId = null)
        {
            string schoolString = null;
            if (originSchool != "0") schoolString = originSchool;

            var result = await _studentSectionService.GetStudentEnrolledByInstitutionReportChart(sex, schoolString, careerId, termId);
            return Ok(result);
        }

        //Número de matriculados por nota promedio y sexo según Escuela Profesional de Pregrado
        [HttpGet("alumnos-segun-promedio-por-escuela-profesional")]
        public IActionResult NewReport27() => View();

        [HttpGet("datatable-r27")]
        public async Task<IActionResult> DatatableR27(int sex,Guid? careerId = null, Guid? termId = null)
        {
            //Número de matriculados por sexo y procedencia de Institución Educativa según Programa Académico de Pregrado
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicSummariesService.GetAverageGradesByConditionsDatatable(sentParameters, sex, termId, careerId);
            return Ok(result);
        }

        [HttpGet("chart-r27")]
        public async Task<IActionResult> ChartR27(int sex, Guid? careerId = null, Guid? termId = null)
        {
            var result = await _academicSummariesService.GetAverageGradesByConditionsChart(sex, termId, careerId);
            return Ok(result);
        }

        //Porcentaje de deserción de los estudiantes durante los dos primeros años académicos de la universidad.
        [HttpGet("desercion-de-alumnos")]
        public IActionResult NewReport38() => View();

        [HttpGet("datatable-r38")]
        public async Task<IActionResult> DatatableR38()
        {
            //Porcentaje de deserción de los estudiantes durante los dos primeros años académicos de la universidad.
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetDeserterStudentReportDatatable(sentParameters);
            return Ok(result);
        }

        [HttpGet("chart-r38")]
        public async Task<IActionResult> ChartR38()
        {
            var result = await _studentService.GetDeserterStudentReportChart();
            return Ok(result);
        }

        //DER BKLIND-036
        //Numero de Docentes por Régimen de dedicación
        [HttpGet("docentes-por-regimen-de-dedicacion")]
        public IActionResult NewReport36() => View();

        [HttpGet("chart-r36")]
        public async Task<IActionResult> ChartR36(Guid? id)
        {
            var result = await _teacherDedicationService.GetTeacherDedicationChart(id);
            return Ok(result);
        }

        //Número de estudiantes participantes en movilidad internacional/nacional. (41+42)
        [HttpGet("estudiantes-movilidad-internacional-o-nacional")]
        public async Task<IActionResult> NewReport41() 
        {
            var totalStduent = await _studentService.Count();
            return View(totalStduent);
        }

        [HttpGet("chart-r41")]
        public async Task<IActionResult> ChartR41()
        {
            var data = await _academicAgreementService.GetAcademicAgreementChart();
            return Ok(data);
        }

        //Porcentaje de Investigaciones publicadas en revistas indexadas
        [HttpGet("investigaciones-indexadas")]
        public IActionResult NewReport45() => View();

        [HttpGet("chart-r45")]
        public async Task<IActionResult> ChartR45()
        {
            var data = await _projectService.GetProjectsChart();
            return Ok(data);
        }

        //Número de proyectos de investigación ganadores de concurso
        [HttpGet("investigacion-ganadora-de-concurso")]
        public IActionResult NewReport51() => View();

        [HttpGet("chart-r51")]
        public async Task<IActionResult> ChartR51()
        {
            var data = await _projectService.GetProjectsChart();
            return Ok(data);
        }

        //Número de mejoras tecnológicas implementadas para la gestión en los procesos de la institución.
        [HttpGet("mejoras-tecnologicas")]
        public IActionResult NewReport56() => View();

        [HttpGet("chart-r56")]
        public IActionResult ChartR56()
        {
            var data = new
            {
                improvement = 5
            };
            return Ok(data);
        }

        //Numero de Docentes por regimen de dedicación
        [HttpGet("docentes-por-regimen-dedicacion")]
        public IActionResult NewReport64() => View();

        [HttpGet("datatable-r64")]
        public async Task<IActionResult> DatatableR64(Guid? termId = null, Guid? dedicationId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeacherByDedicationDatatable(sentParameters, termId, dedicationId);

            return Ok(result);
        }

        [HttpGet("chart-r64")]
        public async Task<IActionResult> ChartR64(Guid? termId = null, Guid? dedicationId = null)
        {
            var result = await _teacherService.GetTeacherByDedicationChart(termId, dedicationId);

            return Ok(result);
        }

        [HttpGet("docentes-inscritos-en-dina-o-regina")]
        public async Task<IActionResult> NewReport66()
        {
            var docentes = await _teacherService.Count();
            return View(docentes);
        }

        [HttpGet("chart-r66")]
        public async Task<IActionResult> ChartR66()
        {
            var docentesEnDina = await _workerDinaService.GetTeacherInDinaCount();


            var teacherData = new List<dynamic>
            {
                new { name = "Dina" , count = docentesEnDina},
                new { name = "Regina", count = 0}
            };

            var result = new
            {
                categories = teacherData.Select(x => x.name).ToList(),
                data = teacherData.Select(x => x.count).ToList()
            };

            return Ok(result);
        }

        [HttpGet("titulados-escuelas-profesional")]
        public IActionResult NewReport93() => View();

        [HttpGet("datatable-r93")]
        public async Task<IActionResult> DatatableR93(Guid? careerId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetQualifiedStudentsDatatable(sentParameters, careerId);

            return Ok(result);
        }

        [HttpGet("chart-r93")]
        public async Task<IActionResult> ChartR93(Guid? careerId = null)
        {
            var result = await _studentService.GetQualifiedStudentsChart(careerId);
            return Ok(result);
        }

        [HttpGet("bachilleres-escuela-profesional")]
        public IActionResult NewReport92() => View();

        [HttpGet("datatable-r92")]
        public async Task<IActionResult> DatatableR92(Guid? careerId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetBachelorStudentsDatatable(sentParameters, careerId);
            return Ok(result);
        }

        [HttpGet("chart-r92")]
        public async Task<IActionResult> ChartR92(Guid? careerId = null)
        {
            var result = await _studentService.GetBachelorStudentsChart(careerId);
            return Ok(result);
        }

        [HttpGet("ingresantes-postulantes")]
        public IActionResult NewReport84() => View();

        [HttpGet("datatable-r84")]
        public async Task<IActionResult> DatatableR84(Guid? applicationTermId)
        {
            //Resgistro de postulantes aceptados

            //Periodo de Postulación                              - Enrollment.ApplicationTerm

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _postulantService.GetPostulantAcceptedDatatable(sentParameters, applicationTermId);
            return Ok(result);
        }

        [HttpGet("chart-r84")]
        public async Task<IActionResult> ChartR84(Guid? applicationTermId)
        {
            //Número de postulantes aceptados y no aceptados por periodo de postulación.
            var result = await _postulantService.GetPostulantAcceptedPieChartByApplicationTerm(applicationTermId);
            return Ok(result);
        }

        [HttpGet("egresado-bachiller")]
        public IActionResult NewReport83() => View();

        [HttpGet("datatable-r83")]
        public async Task<IActionResult> DatatableR83(Guid? termId)
        {
            //Registro de egresados con estado Egresado - Bachiller

            //Periodo                           - Enrollment.Term
            var sentParameters = _dataTablesService.GetSentParameters();
            var status = new List<int>
            {
                ConstantHelpers.Student.States.BACHELOR,
                ConstantHelpers.Student.States.GRADUATED,
            };

            var result = await _studentService.GetStudentByStatusListDatatable(sentParameters, status, termId);
            return Ok(result);
        }

        [HttpGet("chart-r83")]
        public async Task<IActionResult> ChartR83(Guid? termId)
        {
            //Número de estudiantes con estado Egresado y Bachiller.
            var result = await _studentService.GetGraduatedAndBachelorStudentPieChart(termId);
            return Ok(result);
        }

        [HttpGet("bachiller-titulado")]
        public IActionResult NewReport82() => View();


        [HttpGet("datatable-r82")]
        public async Task<IActionResult> DatatableR82(Guid? termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var status = new List<int>
            {
                ConstantHelpers.Student.States.BACHELOR,
                ConstantHelpers.Student.States.QUALIFIED,
            };

            var result = await _studentService.GetStudentByStatusListDatatable(sentParameters, status, termId);
            return Ok(result);
        }

        [HttpGet("chart-r82")]
        public async Task<IActionResult> ChartR82(Guid? termId)
        {
            var result = await _studentService.GetBachelorAndQualifiedStudentPieChart(termId);
            return Ok(result);
        }

        [HttpGet("docentes-por-alumno-matriculado")]
        public IActionResult NewReport77_78_79() => View();

        /// <summary>
        /// Numero de profesores con el grado magister inscritos y alumnos matriculados
        /// </summary>
        /// <param name="termId">Periodo Academico</param>
        /// <returns></returns>
        [HttpGet("chart-r79")]
        public async Task<IActionResult> ChartR79(Guid termId)
        {
            var studentEnrolled = await _studentService.GetStudentsEnrolledCountByTerm(termId);
            var masters = await _teacherService.GetTeachersEnrolledCountByTermIdAndLevelStudie(termId, ConstantHelpers.STUDIES_LEVEL.MASTER);
            return Ok(new { studentEnrolled, masters });
        }

        /// <summary>
        /// Numero de profesores con el grado doctor inscritos y alumnos matriculados
        /// </summary>
        /// <param name="termId">Periodo Academico</param>
        /// <returns></returns>
        [HttpGet("chart-r78")]
        public async Task<IActionResult> ChartR78(Guid termId)
        {
            var studentEnrolled = await _studentService.GetStudentsEnrolledCountByTerm(termId);
            var doctorates = await _teacherService.GetTeachersEnrolledCountByTermIdAndLevelStudie(termId, ConstantHelpers.STUDIES_LEVEL.DOCTORAL);
            return Ok(new { studentEnrolled, doctorates });
        }

        [HttpGet("chart-r77")]
        public async Task<IActionResult> ChartR77(Guid termId)
        {
            var studentEnrolled = await _studentService.GetStudentsEnrolledCountByTerm(termId);
            var teachers = await _teacherService.GetTeachersEnrolledCountByTermId(termId);
            return Ok(new { studentEnrolled, teachers });
        }

        [HttpGet("docentes-por-categoria")]
        public IActionResult NewReport61() => View();

        [HttpGet("datatable-r61")]
        public async Task<IActionResult> DatatableR61(Guid? termId = null , Guid? categoryId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetByCategoryAndTermDatatable(sentParameters, termId, categoryId);
            return Ok(result);
        }

        [HttpGet("chart-r61")]
        public async Task<IActionResult> ChartR61(Guid? termId = null, Guid? categoryId = null)
        {
            var result = await _teacherService.GetByCategoryAndTermChart(termId, categoryId);
            return Ok(result);
        }

        [HttpGet("docentes-por-paises")]
        public IActionResult NewReport62() => View();

        [HttpGet("datatable-r62")]
        public async Task<IActionResult> DatatableR62(Guid? termId = null, Guid? countryId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            bool? foreign = null;
            if (countryId != null)
            {
                if (countryId.Value != Guid.Empty) foreign = false;
                else foreign = true;
            }

            var result = await _teacherService.GetTeacherForeignDatatable(sentParameters, termId, foreign);
            return Ok(result);
        }

        [HttpGet("chart-r62")]
        public async Task<IActionResult> ChartR62(Guid? termId = null, Guid? countryId = null)
        {
            bool? foreign = null;
            if (countryId != null)
            {
                if (countryId.Value != Guid.Empty) foreign = false;
                else foreign = true;
            }

            var result = await _teacherService.GetTeacherForeignChart(termId, foreign);
            return Ok(result);
        }

        [HttpGet("docentes-estudios-magister")]
        public IActionResult NewReport67() => View();

        [HttpGet("chart-r67")]
        public async Task<IActionResult> ChartR67(Guid? academicDepartmentId = null)
        {
            var result = await _teacherService.GetMagisterByAcademicDepartmentChart(academicDepartmentId);
            return Ok(result);
        }

        [HttpGet("docentes-estudios-doctor")]
        public IActionResult NewReport68() => View();

        [HttpGet("chart-r68")]
        public async Task<IActionResult> ChartR68(Guid? academicDepartmentId = null)
        {
            var result = await _teacherService.GetDoctorsByAcademicDepartmentChart(academicDepartmentId);
            return Ok(result);
        }

        [HttpGet("docentes-estudios-segunda-especialidad")]
        public IActionResult NewReport69() => View();

        [HttpGet("chart-r69")]
        public async Task<IActionResult> ChartR69(Guid? academicDepartmentId = null)
        {
            var result = await _teacherService.GetSecondSpecialityByAcademicDepartmentChart(academicDepartmentId);
            return Ok(result);
        }

        [HttpGet("docentes-investigacion")]
        public IActionResult NewReport65() => View();

        [HttpGet("datatable-r65")]
        public async Task<IActionResult> DatatableR65()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeachersWithInvestigationProjectDatatable(sentParameters);
            return Ok(result);
        }

        [HttpGet("porcentaje-docentes-investigacion")]
        public IActionResult NewReport201() => View();

        [HttpGet("datatable-r201")]
        public async Task<IActionResult> DatatableR201()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetPercentageTeachersInvestigationProjectDatatable(sentParameters);
            return Ok(result);
        }


        [HttpGet("chart-r201")]
        public async Task<IActionResult> ChartR201()
        {
            var result = await _teacherService.GetPercentageTeachersInvestigationProjectChart();

            return Ok(result);
        }

        [HttpGet("tesis-presentadas")]
        public IActionResult NewReport85() => View();

        [HttpGet("datatable-r85")]
        public async Task<IActionResult> DatatableR85()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _registryPatternService.GetDiplomasByDegreeModality(sentParameters, ConstantHelpers.DEGREE_OBTENTION_MOD.SUPPORTING_TESIS);
            return Ok(result);
        }

        [HttpGet("chart-r85")]
        public async Task<IActionResult> ChartR85()
        {
            var result = await _registryPatternService.GetDiplomasByDegreeModalityChart(ConstantHelpers.DEGREE_OBTENTION_MOD.SUPPORTING_TESIS);
            return Ok(result);
        }

        [HttpGet("trabajos-suficiencia-presentadas")]
        public IActionResult NewReport86() => View();

        [HttpGet("datatable-r86")]
        public async Task<IActionResult> DatatableR86()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _registryPatternService.GetDiplomasByDegreeModality(sentParameters, ConstantHelpers.DEGREE_OBTENTION_MOD.SUFFIENCY_EXAM);
            return Ok(result);
        }

        [HttpGet("chart-r86")]
        public async Task<IActionResult> ChartR86()
        {
            var result = await _registryPatternService.GetDiplomasByDegreeModalityChart(ConstantHelpers.DEGREE_OBTENTION_MOD.SUFFIENCY_EXAM);
            return Ok(result);
        }

        [HttpGet("estudiantes-matriculados-facultad")]
        public IActionResult NewReport76() => View();

        [HttpGet("datatable-r76")]
        public async Task<IActionResult> DatatableR76(Guid? termId = null, Guid? facultyId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetEnrolledByFacultyAndTermDatatable(sentParameters, termId, facultyId);
            return Ok(result);
        }

        [HttpGet("chart-r76")]
        public async Task<IActionResult> ChartR76(Guid? termId = null, Guid? facultyId = null)
        {
            var result = await _studentService.GetEnrolledByFacultyAndTermChart(termId, facultyId);
            return Ok(result);
        }

        [HttpGet("porcentaje-investigaciones-en-revistas")]
        public IActionResult NewReport322() => View();

        [HttpGet("chart-r322")]
        public async Task<IActionResult> ChartR322(int year)
        {
            var result = await _researchPerYearService.GetReportPieChart(year);
            return Ok(result);
        }

        #endregion
    }
}
