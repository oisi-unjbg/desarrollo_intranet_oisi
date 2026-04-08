using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.ScaleReport;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/escalafonario")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin+","+Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class ScaleReportController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IDependencyService _dependencyService;
        private readonly ITeacherService _teacherService;
        private readonly IWorkerTechnicalStudyService _workerTechnicalStudyService;
        private readonly IWorkerBachelorDegreeService _workerBachelorDegreeService;
        private readonly IWorkerProfessionalTitleService _workerProfessionalTitleService;
        private readonly IWorkerSecondSpecialtyService _workerSecondSpecialtyService;
        private readonly IWorkerMasterDegreeService _workerMasterDegreeService;
        private readonly IWorkerDoctoralDegreeService _workerDoctoralDegreeService;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IScaleExtraBenefitFieldService _scaleExtraBenefitFieldService;
        private readonly IScaleExtraInvestigationFieldService _scaleExtraInvestigationFieldService;
        private readonly IScaleExtraDisplacementFieldService _scaleExtraDisplacementFieldService;
        private readonly IScaleExtraContractFieldService _scaleExtraContractFieldService;
        private readonly IScaleExtraMeritFieldService _scaleExtraMeritFieldService;
        private readonly IScaleExtraDemeritFieldService _scaleExtraDemeritFieldService;
        private readonly IScaleLicenseAuthorizationService _scaleLicenseAuthorizationService;
        private readonly IConverter _dinkConverter;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IWorkerRetirementSystemHistoryService _workerRetirementSystemHistoryService;
        private readonly IScaleReportProfileDetailService _scaleReportProfileDetailService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IScaleReportHistoryService _scaleReportHistoryService;

        public ScaleReportController(IUserService userService,
            IDependencyService dependencyService,
            IDataTablesService dataTablesService,
            IWorkerLaborInformationService workerLaborInformationService,
            IWorkerTechnicalStudyService workerTechnicalStudyService,
            IWorkerBachelorDegreeService workerBachelorDegreeService,
            IWorkerProfessionalTitleService workerProfessionalTitleService,
            IWorkerSecondSpecialtyService workerSecondSpecialtyService,
            IWorkerMasterDegreeService workerMasterDegreeService,
            IWorkerDoctoralDegreeService workerDoctoralDegreeService,
            IScaleSectionService scaleSectionService,
            IScaleExtraDisplacementFieldService scaleExtraDisplacementFieldService,
            IScaleExtraBenefitFieldService scaleExtraBenefitFieldService,
            IScaleExtraInvestigationFieldService scaleExtraInvestigationFieldService,
            IScaleResolutionService scaleResolutionService,
            IScaleExtraContractFieldService scaleExtraContractFieldService,
            IScaleExtraMeritFieldService scaleExtraMeritFieldService,
            IScaleExtraDemeritFieldService scaleExtraDemeritFieldService,
            IScaleLicenseAuthorizationService scaleLicenseAuthorizationService,
            ITeacherService teacherService,
            IConverter dinkConverter, 
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            IStringLocalizer<SharedResource> sharedLocalizer, 
            IWorkerRetirementSystemHistoryService workerRetirementSystemHistoryService,
            IScaleReportProfileDetailService scaleReportProfileDetailService,
            IScaleReportHistoryService scaleReportHistoryService,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials,dataTablesService)
        {
            _userService = userService;
            _dependencyService = dependencyService;
            _workerLaborInformationService = workerLaborInformationService;
            _workerTechnicalStudyService = workerTechnicalStudyService;
            _workerBachelorDegreeService = workerBachelorDegreeService;
            _workerProfessionalTitleService = workerProfessionalTitleService;
            _workerSecondSpecialtyService = workerSecondSpecialtyService;
            _workerMasterDegreeService = workerMasterDegreeService;
            _workerDoctoralDegreeService = workerDoctoralDegreeService;
            _scaleExtraContractFieldService = scaleExtraContractFieldService;
            _scaleExtraInvestigationFieldService = scaleExtraInvestigationFieldService;
            _scaleExtraDisplacementFieldService = scaleExtraDisplacementFieldService;
            _scaleExtraBenefitFieldService = scaleExtraBenefitFieldService;
            _scaleExtraMeritFieldService = scaleExtraMeritFieldService;
            _scaleExtraDemeritFieldService = scaleExtraDemeritFieldService;
            _scaleLicenseAuthorizationService = scaleLicenseAuthorizationService;
            _teacherService = teacherService;
            _scaleSectionService = scaleSectionService;
            _scaleResolutionService = scaleResolutionService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _workerRetirementSystemHistoryService = workerRetirementSystemHistoryService;
            _scaleReportProfileDetailService = scaleReportProfileDetailService;
            _scaleReportHistoryService = scaleReportHistoryService;
        }
        /// <summary>
        /// Calcula el tiempo entre dos fechas
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha de Fin</param>
        /// <returns>Retorna en string el tiempo que paso entre ambas fechas</returns>
        private string CalculateTimeLeftString(DateTime? startDate, DateTime? endDate)
        {
            string result;
            if (startDate == null || endDate == null)
            {
                result = "No se pudo calcular";
            }
            else
            {
                var TimeLeft = endDate.Value.Subtract(startDate.Value);
                int days = (int)TimeLeft.TotalDays;
                int years = days / 360;
                days = days % 360;
                int months = days / 30;
                days = days % 30;
                result = $"{years} años, {months} meses y {days} dias";
            }
            return result;
        }

        /// <summary>
        /// Obtiene la lista de Usuarios que no son estudiantes
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("users/datatable")]
        public async Task<IActionResult> GetUsersButStudents(string searchValue = null, int userTypeId = -1)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            int? userType = null;

            if (userTypeId != -1)
            {
                userType = userTypeId;
            }
            var result = await _userService.GetScaleUsersDatatable(sentParameters, searchValue, userType);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista con el historial del reporte escalafonario generado para el usuario
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("historial/datatable")]
        public async Task<IActionResult> GetScaleReportHistoryDatatable(string userId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _scaleReportHistoryService.GetScaleReportHistoryDatatable(parameters, userId);
            return Ok(result);
        }


        /// <summary>
        /// Obtiene el reporte PDF
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <param name="name">Nombre de la persona que genera el reporte</param>
        /// <param name="charge">Cargo de la persona que genera el reporte</param>
        /// <param name="destiny">Destino del reporte</param>
        /// <param name="sectionId">Identificador Perfil del reporte escalafonario</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("{userId}/v2/pdf")]
        public async Task<IActionResult> GetUserReportV(string userId, string name, string charge, string destiny,Guid? sectionId = null)
        {
            if (sectionId == null) return BadRequest("Debe escoger un perfil para el reporte");
            var sectionsIndex = await _scaleReportProfileDetailService.GetSectionsByProfile(sectionId.Value);

            var model = new UserScaleReportPdfViewModelV2();

            #region Secciones Activadas
            if (sectionsIndex.Contains(1)) model.PERSONALINFO = true;
            if (sectionsIndex.Contains(2)) model.STUDY = true;
            if (sectionsIndex.Contains(3)) model.WORKEXPERIENCE = true;
            if (sectionsIndex.Contains(4)) model.WORKSITUATION = true;
            if (sectionsIndex.Contains(5)) model.CONTRACT = true;
            if (sectionsIndex.Contains(6)) model.NOMINATION = true;
            if (sectionsIndex.Contains(7)) model.PROMOTION = true;
            if (sectionsIndex.Contains(8)) model.DISPLACEMENT = true;
            if (sectionsIndex.Contains(9)) model.CHARGE = true;
            if (sectionsIndex.Contains(10)) model.MERITDEMERIT = true;
            if (sectionsIndex.Contains(11)) model.PAYEDLICENSE = true;
            if (sectionsIndex.Contains(12)) model.LICENSE = true;
            if (sectionsIndex.Contains(13)) model.COMMISSION = true;
            if (sectionsIndex.Contains(14)) model.ADMBORROWING = true;
            if (sectionsIndex.Contains(15)) model.FAMILYBONO = true;
            if (sectionsIndex.Contains(16)) model.OTHERBONO = true;
            if (sectionsIndex.Contains(17)) model.SCHOLARSHIP = true;
            if (sectionsIndex.Contains(18)) model.CESSATION = true;
            if (sectionsIndex.Contains(19)) model.INVESTIGATION = true;
            if (sectionsIndex.Contains(20)) model.QUINQUENIUM = true;
            #endregion


            var user = await _userService.Get(userId);


            var teacher = await _teacherService.GetTeacherWithData(userId);
            var dependencies = await _dependencyService.GetAll();

            var workerInformation = await _workerLaborInformationService.GetByUserId(userId);
            if (workerInformation != null)
            {
                workerInformation.LastPdfDownloadDate = DateTime.UtcNow;
                model.FullName = user.FullName;


                model.JoinDate = workerInformation.EntryDate?.ToLocalDateFormat();
                model.TeacherCondition = workerInformation.WorkerLaborCondition?.Name;
                model.Category = workerInformation.WorkerLaborCategory?.Name;
                model.Regime = workerInformation.WorkerLaborRegime?.Name;
                model.RegimeLegalRegulation = workerInformation.WorkerLaborRegime?.LegalRegulation;
                model.Faculty = teacher?.Career?.Faculty?.Name;
                model.RetirementSystemName = "No especificado";

            }
            else
            {
                var nuevoWorkerInformation = new WorkerLaborInformation
                {
                    UserId = userId,
                    LastPdfDownloadDate = DateTime.UtcNow
                };

                await _workerLaborInformationService.Add(nuevoWorkerInformation);
            }

            var activeRetirementSystem = await _workerRetirementSystemHistoryService.GetActiveRetirementSystem(userId);
            if (activeRetirementSystem != null)
            {
                if (ConstantHelpers.RETIREMENT_SYSTEM.VALUES.ContainsKey(activeRetirementSystem.RetirementSystem))
                {
                    if (activeRetirementSystem.RetirementSystem == ConstantHelpers.RETIREMENT_SYSTEM.AFP)
                    {
                        var afpName = activeRetirementSystem.PrivateManagementPensionFund != null ? activeRetirementSystem.PrivateManagementPensionFund.Name : "No Especificado";
                        model.RetirementSystemName = $"(AFP) {afpName}";
                    }
                    else
                    {
                        model.RetirementSystemName = "ONP";
                    }
                }
            }

            #region Estudios

            if (model.STUDY)
            {
                model.TechnicalStudies = (await _workerTechnicalStudyService.GetAllByUserId(userId))
               .Select(x => new StudyViewModel
               {
                   Specialty = x.Specialty,
                   Institution = x.Institution.Name ?? "-",
                   ExpeditionDate = x.ExpeditionDate.ToLocalDateFormat()
               }).ToList();

                model.BachelorDegrees = (await _workerBachelorDegreeService.GetAllByUserId(userId))
                    .Select(x => new StudyViewModel
                    {
                        Specialty = x.Specialty,
                        Institution = x.Institution.Name ?? "-",
                        ExpeditionDate = x.ExpeditionDate.ToLocalDateFormat()
                    }).ToList();

                model.ProfessionalTitles = (await _workerProfessionalTitleService.GetAllByUserId(userId))
                    .Select(x => new StudyViewModel
                    {
                        Specialty = x.Specialty,
                        Institution = x.Institution.Name ?? "-",
                        ExpeditionDate = x.ExpeditionDate.ToLocalDateFormat()
                    }).ToList();

                model.SecondSpecialties = (await _workerSecondSpecialtyService.GetAllByUserId(userId))
                    .Select(x => new StudyViewModel
                    {
                        Specialty = x.Specialty,
                        Institution = x.Institution.Name ?? "-",
                        ExpeditionDate = x.ExpeditionDate.ToLocalDateFormat()
                    }).ToList();

                model.MasterDegrees = (await _workerMasterDegreeService.GetAllByUserId(userId))
                    .Select(x => new StudyViewModel
                    {
                        Specialty = x.Specialty,
                        Institution = x.Institution.Name ?? "-",
                        ExpeditionDate = x.ExpeditionDate.ToLocalDateFormat()
                    }).ToList();

                model.DoctoralDegrees = (await _workerDoctoralDegreeService.GetAllByUserId(userId))
                    .Select(x => new StudyViewModel
                    {
                        Specialty = x.Specialty,
                        Institution = x.Institution.Name ?? "-",
                        ExpeditionDate = x.ExpeditionDate.ToLocalDateFormat()
                    }).ToList();
            }
            #endregion

            if (model.WORKEXPERIENCE)
            {
                var sectionExperience = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.PROFESSIONAL_EXPERIENCE);
                var laborExperience = await _scaleResolutionService.GetScaleResolutionsBySectionUserId(userId, sectionExperience.Id);
                model.ExperienciasLaborales = laborExperience
                        .Select(x => new ExperienciaLaboralAnterior
                        {
                            ResolutionNumber = x.ResolutionNumber,
                            ExpeditionDate = x.ExpeditionDate.ToLocalDateFormat(),
                            BeginDate = x.BeginDate.ToLocalDateFormat(),
                            EndDate = x.EndDate.ToLocalDateFormat(),
                            Institution = x.IssueAgency
                        }).ToList();
            }

            var sectionContract = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
            var laborRecord = await _scaleResolutionService.GetScaleResolutionsBySectionUserId(userId, sectionContract.Id);

            if (model.CONTRACT)
            {
                model.Contratos = (await _scaleExtraContractFieldService.GetByScaleResolutionTypeAndUser(userId, "Contratos"))
                    .Select(x => new Contrato
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        TeacherDedication = x.TeacherDedication?.Name,
                        Category = x.WorkerLaborCategory?.Name,
                        Observation = x.ScaleResolution.Observation,
                        BeginDate = x.ScaleResolution.BeginDate.ToLocalDateFormat(),
                        EndDate = x.ScaleResolution.EndDate.ToLocalDateFormat(),
                        Position = x.LaborPosition
                    }).ToList();
            }

            if (model.NOMINATION)
            {
                model.Nombramientos = (await _scaleExtraContractFieldService.GetByScaleResolutionTypeAndUser(userId, "Nombramientos"))
                    .Select(x => new Contrato
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        TeacherDedication = x.TeacherDedication?.Name,
                        Category = x.WorkerLaborCategory?.Name,
                        Observation = x.ScaleResolution.Observation,
                        BeginDate = x.ScaleResolution.BeginDate.ToLocalDateFormat(),
                        EndDate = x.ScaleResolution.EndDate.ToLocalDateFormat(),
                        Position = x.LaborPosition
                    }).ToList();
            }


            if (model.PROMOTION)
            {
                var ascensos = (await _scaleExtraContractFieldService.GetByScaleResolutionTypeAndUser(userId, "Ascensos"))
                    .Select(x => new Contrato
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        TeacherDedication = x.TeacherDedication?.Name,
                        Category = x.WorkerLaborCategory?.Name,
                        Observation = x.ScaleResolution.Observation,
                        BeginDate = x.ScaleResolution.BeginDate.ToLocalDateFormat(),
                        EndDate = x.ScaleResolution.EndDate.ToLocalDateFormat(),
                        Position = x.LaborPosition
                    }).ToList();


                var promociones = (await _scaleExtraContractFieldService.GetByScaleResolutionTypeAndUser(userId, "Promociones"))
                    .Select(x => new Contrato
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        TeacherDedication = x.TeacherDedication?.Name,
                        Category = x.WorkerLaborCategory?.Name,
                        Observation = x.ScaleResolution.Observation,
                        BeginDate = x.ScaleResolution.BeginDate.ToLocalDateFormat(),
                        EndDate = x.ScaleResolution.EndDate.ToLocalDateFormat(),
                        Position = x.LaborPosition
                    }).ToList();

                model.Ascensos = new List<Contrato>();

                model.Ascensos.AddRange(ascensos);
                model.Ascensos.AddRange(promociones);

            }


            if (model.DISPLACEMENT)
            {
                model.Desplazamientos = (await _scaleExtraDisplacementFieldService.GetByScaleResolutionTypeAndUser(userId, "Desplazamiento de Encargaturas"))
                    .Select(x => new Desplazamiento
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        FromDependency = (dependencies.Where(y => y.Id == x.OriginDependencyId).FirstOrDefault())?.Name,
                        ToDependency = (dependencies.Where(y => y.Id == x.DestinationDependencyId).FirstOrDefault())?.Name,
                        BeginDate = x.ScaleResolution.BeginDate.ToLocalDateFormat(),
                        EndDate = x.ScaleResolution.EndDate.ToLocalDateFormat(),
                        Reason = x.ScaleResolution.Observation //Razon ??
                    }).ToList();
            }

            if (model.CHARGE)
            {

                model.Encargaturas = (await _scaleExtraContractFieldService.GetByScaleResolutionTypeAndUser(userId, "Encargaturas"))
                    .Select(x => new Encargatura
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        ExpeditionDate = x.ScaleResolution.ExpeditionDate.ToLocalDateFormat(),
                        Position = x.LaborPosition,
                        Dependency = (dependencies.Where(y => y.Id == x.DependencyId).FirstOrDefault())?.Name,
                        BeginDate = x.ScaleResolution.BeginDate.ToLocalDateFormat(),
                        EndDate = x.ScaleResolution.EndDate.ToLocalDateFormat()
                    }).ToList();

            }

            model.MeritosDemeritos = new List<MeritosDemerito>();

            if (model.MERITDEMERIT)
            {
                //Meritos
                var merits = (await _scaleExtraMeritFieldService.GetByUserId(userId))
                    .Select(x => new MeritosDemerito
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        ExpeditionDate = x.ScaleResolution.ExpeditionDate.ToLocalDateFormat(),
                        Dependency = (dependencies.Where(y => y.Id == x.DependencyId).FirstOrDefault())?.Name,
                    //Amount = x.MeritAmount.HasValue ? x.MeritAmount.Value.ToString("0.##") : "0",                   
                }).ToList();

                //Demeritos
                var demerits = (await _scaleExtraDemeritFieldService.GetByUserId(userId))
                    .Select(x => new MeritosDemerito
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        ExpeditionDate = x.ScaleResolution.ExpeditionDate.ToLocalDateFormat(),
                        Dependency = (dependencies.Where(y => y.Id == x.DependencyId).FirstOrDefault())?.Name,
                    //Amount = x.MeritAmount.HasValue ? x.MeritAmount.Value.ToString("0.##") : "0",  
                }).ToList();

                model.MeritosDemeritos.AddRange(merits);
                model.MeritosDemeritos.AddRange(demerits);
            }

            if (model.PAYEDLICENSE)
            {
                model.LicenciasConGoze = (await _scaleLicenseAuthorizationService.GetAllByUserIdAndRemunerateState(userId, true))
                    .Select(x => new Licencia
                    {
                        ResolutionNumber = x.ResolutionNumber,
                        ExpeditionDate = x.ExpeditionDate.ToLocalDateFormat(),
                        BeginDate = x.BeginDate.ToLocalDateFormat(),
                        EndDate = x.EndDate.ToLocalDateFormat(),
                        Duration = CalculateTimeLeftString(x.BeginDate, x.EndDate),
                        Observation = x.Observation
                    }).ToList();
            }


            if (model.LICENSE)
            {
                model.LicenciasSinGoze = (await _scaleLicenseAuthorizationService.GetAllByUserIdAndRemunerateState(userId, false))
                    .Select(x => new Licencia
                    {
                        ResolutionNumber = x.ResolutionNumber,
                        ExpeditionDate = x.ExpeditionDate.ToLocalDateFormat(),
                        BeginDate = x.BeginDate.ToLocalDateFormat(),
                        EndDate = x.EndDate.ToLocalDateFormat(),
                        Duration = CalculateTimeLeftString(x.BeginDate, x.EndDate),
                        Observation = x.Observation
                    }).ToList();
            }

            if (model.COMMISSION)
            {
                model.Comisiones = (await _scaleExtraDisplacementFieldService.GetByScaleResolutionTypeAndUser(userId, "Comisiones de servicios"))
                    .Select(x => new Comision
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        ExpeditionDate = x.ScaleResolution.ExpeditionDate.ToLocalDateFormat(),
                        Reason = x.ScaleResolution.Observation,
                        IssueAgency = x.ScaleResolution.IssueAgency,
                        Duration = CalculateTimeLeftString(x.ScaleResolution.BeginDate, x.ScaleResolution.EndDate)
                    }).ToList();
            }

            if (model.FAMILYBONO)
            {
                model.RemuneracionesFamiliares = (await _scaleExtraBenefitFieldService.GetByScaleResolutionTypeAndUser(userId, "Bonificación Familiar"))
                    .Select(x => new RemuneracionFamiliar
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        ExpeditionDate = x.ScaleResolution.ExpeditionDate.ToLocalDateFormat(),
                        //Familiares??
                    }).ToList();
            }

            if (model.CESSATION)
            {

                var cesesType = new List<string>()
                {
                    "Cese temporal" , "Cese definitivo" , "Cese por fallecimiento"
                };

                model.Ceses = (await _scaleExtraContractFieldService.GetByScaleResolutionTypeAndUser(userId, cesesType))
                    .Select(x => new Cese
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        ExpeditionDate = x.ScaleResolution.ExpeditionDate.ToLocalDateFormat(),
                        Reason = x.ScaleResolution.Observation,
                        Vigency = $"{x.ScaleResolution.BeginDate.ToLocalDateFormat()} - {x.ScaleResolution.EndDate.ToLocalDateFormat()}",
                        RegimePension = model.RetirementSystemName
                    }).ToList();
            }

            if (model.INVESTIGATION)
            {
                model.Investigaciones = (await _scaleExtraInvestigationFieldService.GetAllByUserId(userId))
                    .Select(x => new Investigacion
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        ExpeditionDate = x.ScaleResolution.ExpeditionDate.ToLocalDateFormat(),
                        Title = x.WorkTitle,
                        ParticipationType = x.InvestigationParticipationType?.Name,
                        Type = x.ScaleResolution.ScaleSectionResolutionType.ScaleResolutionType.Name
                    }).ToList();
            }

            if (model.QUINQUENIUM)
            {
                model.Quinquenios = (await _scaleExtraBenefitFieldService.GetByScaleResolutionTypeAndUser(userId, "Quinquenios"))
                    .Select(x => new Quinquenio
                    {
                        ResolutionNumber = x.ScaleResolution.ResolutionNumber,
                        Observation = x.ScaleResolution.Observation,
                        Amount = x.AmountGranted.ToString(),
                        ExpeditionDate = x.ScaleResolution.ExpeditionDate.ToLocalDateFormat(),
                        IssueAgency = x.ScaleResolution.IssueAgency,
                        Vigency = $"{x.ScaleResolution.BeginDate.ToLocalDateFormat()} - {x.ScaleResolution.EndDate.ToLocalDateFormat()}"
                    })
                    .ToList();
            }


            var totalDays = 0.0;

            foreach (var item in laborRecord)
            {
                if (item.BeginDate.HasValue && item.EndDate.HasValue)
                {
                    totalDays += (item.EndDate.Value - item.BeginDate.Value).TotalDays;
                }
            }


            var totalYears = Math.Truncate(totalDays / 365);
            var totalMonths = Math.Truncate((totalDays % 365) / 30);
            var remainingDays = Math.Truncate((totalDays % 365) % 30);

            //Edad
            var today = DateTime.Today;
            var birthDay = user.BirthDate;

            var age = today.Year - birthDay.Year;
            if (today.Month < birthDay.Month || (today.Month == birthDay.Month && today.Day < birthDay.Day)) age--;

            model.Charge = charge;
            model.Name = name;
            model.Destiny = destiny;
            model.Today = DateTime.UtcNow.ToLocalDateFormat();
            model.ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images\themes\{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png");
            model.TotalYears = totalYears;
            model.TotalMonths = totalMonths;
            model.RemainingDays = remainingDays;

            var cantidadReportes = (await _scaleReportHistoryService.Count()) + 1;
            model.Title = $"INFORME ESCALAFONARIO N° {cantidadReportes:00000}";

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/SystemReport/Views/ScaleReport/UserScaleReportPdfV2.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\report\scale\scale-report-pdf.css");

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPath },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);


            var record = new ScaleReportHistory
            {
                Charge = charge,
                Destiny = destiny,
                Name = name,
                Code = model.Title,
                UserId = userId
            };

            try
            {
                var storage = new CloudStorageService(_storageCredentials);
                using (var stream = new MemoryStream(fileByte))
                {
                    record.Url = await storage.UploadFile(stream, ConstantHelpers.CONTAINER_NAMES.SCALE_REPORT_HISTORIES,
                        ".pdf", CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
                }
            }
            catch (Exception e)
            {
                return BadRequest("No se pudo subir el archivo");
            }

            await _scaleReportHistoryService.Insert(record);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "reporte_escalafonario.pdf");
        }

    }
}
