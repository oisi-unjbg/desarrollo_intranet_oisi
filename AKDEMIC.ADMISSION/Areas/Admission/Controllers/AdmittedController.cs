using AKDEMIC.ADMISSION.Areas.Admission.ViewModels.AdmittedViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.ADMISSION.ViewModels.PdfViewModels;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
//using OpenXmlPowerTools;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.ADMISSION.Areas.Admission.Controllers
{
    [Area("Admission")]
    [Route("admision/admitidos")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.VALIDATE_ADMISSION)]
    public class AdmittedController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        private readonly IApplicationTermService _applicationTermService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly IPostulantService _postulantService;
        private readonly IProcedureService _procedureService;
        private readonly IConceptService _conceptService;
        private readonly ICurriculumService _curriculumService;

        private readonly IStudentService _studentService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IPaymentService _paymentService;
        private readonly ITermService _termService;
        private readonly IUserService _userService;
        private readonly IProcedureDependencyService _procedureDependencyService;
        private readonly IProcedureRequirementService _procedureRequirementService;
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;

        private readonly IAdmissionTypeDescountService _admissionTypeDescountService;
        private readonly IAdmissionRequirementService _admissionRequirementService;
        private readonly IPostulantAdmissionRequirementService _postulantAdmissionRequirementService;
        private readonly ISchoolService _schoolService;
        private readonly AkdemicContext _context;
        private readonly ICampusService _campusService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly ITextSharpService _textSharpService;
        public AdmittedController(UserManager<ApplicationUser> userManager,
            ITextSharpService textSharpService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            IOptions<CloudStorageCredentials> storageCredentials,
            ITermService termService,
            IConfigurationService configurationService,
            IApplicationTermService applicationTermService,
            IFacultyService facultyService,
            ICareerService careerService,
            IPostulantService postulantService,
            IProcedureService procedureService,
            IConceptService conceptService,
            ICurriculumService curriculumService,
            IDataTablesService dataTablesService,
            IStudentService studentService,
            IAdmissionTypeService admissionTypeService,
            IUserProcedureService userProcedureService,
            IPaymentService paymentService,
            IUserService userService,
            IProcedureDependencyService procedureDependencyService,
            IProcedureRequirementService procedureRequirementService,
            ICountryService countryService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            ISchoolService schoolService,
            AkdemicContext context,
            IAdmissionTypeDescountService admissionTypeDescountService,
            IAdmissionRequirementService admissionRequirementService,
            IPostulantAdmissionRequirementService postulantAdmissionRequirementService,

            ICampusService campusService,
            IAcademicProgramService academicProgramService
            ) : base(
            userManager, configurationService, dataTablesService)
        {
            _textSharpService = textSharpService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _storageCredentials = storageCredentials;
            _termService = termService;
            _applicationTermService = applicationTermService;
            _facultyService = facultyService;
            _careerService = careerService;
            _postulantService = postulantService;
            _procedureService = procedureService;
            _conceptService = conceptService;
            _curriculumService = curriculumService;
            _studentService = studentService;
            _admissionTypeService = admissionTypeService;
            _userProcedureService = userProcedureService;
            _paymentService = paymentService;
            _userService = userService;
            _procedureDependencyService = procedureDependencyService;
            _procedureRequirementService = procedureRequirementService;
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _admissionTypeDescountService = admissionTypeDescountService;
            _admissionRequirementService = admissionRequirementService;
            _postulantAdmissionRequirementService = postulantAdmissionRequirementService;
            _schoolService = schoolService;
            _context = context;
            _campusService = campusService;
            _academicProgramService = academicProgramService;
        }

        /// <summary>
        /// Obtiene la vista inicial de admitidos
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// obtiene las facultades
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties()
        {
            var result = await _facultyService.GetAllAsSelect2ClientSide2(false);

            return Ok(new { items = result, selected = Guid.Empty });
        }

        /// <summary>
        /// Obtiene las escuelas profesionales por escuela
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("carreras/{facultyId}")]
        public async Task<IActionResult> GetCareers(Guid facultyId)
        {

            var result = await _careerService.GetAllAsSelect2ClientSide(facultyId: facultyId);
            return Ok(new { items = result, selected = Guid.Empty });
        }

        /// <summary>
        /// Obtiene los postulantes por periodo de aplicación
        /// </summary>
        /// <param name="currentApplicationTermId">Identificador del periodo de aplicación actual</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("postulantes/get")]
        public async Task<IActionResult> GetPostulants(Guid currentApplicationTermId)
        {
            var result = await _postulantService.GetAdmittedPostulantsByCurrentAppTermId(currentApplicationTermId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los postulantes admitidos según los filtros
        /// </summary>
        /// <param name="faculty">Identificador de la facultad</param>
        /// <param name="career">Identificador de Escuela profesional</param>
        /// <param name="type">Identificador del tipo de admisión</param>
        /// <param name="currentApplicationTermId">Identificador del periodo de aplicación actual</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get2")]
        public async Task<IActionResult> GetStudents(Guid faculty, Guid career, Guid type, Guid currentApplicationTermId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _postulantService.GetStudentsDatatableAdmitted(sentParameters, faculty, career, type, currentApplicationTermId);

            return Ok(result);
        }

        /// <summary>
        /// Genera codigo para los estudiantes según el periodo de aplicación
        /// </summary>
        /// <param name="currentApplicationTermId">Identificador del periodo de aplicación actual</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("generar/codigos/{currentApplicationTermId}")]
        public async Task<IActionResult> GenerateUsers(Guid currentApplicationTermId)
        {
            var result = await _postulantService.GenerateStudents(_userManager, currentApplicationTermId);
            if (!result.Item1) return BadRequest(result.Item2);
            return Ok();
        }

        /// <summary>
        /// Obtiene el comprobante de inscripción del postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("comprobante/{id}")]
        public async Task<IActionResult> DownloadComprobantInscriptionPdf(Guid id)
        {
            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var postulant = await _postulantService.GetWithData(id);
            postulant.ProofOfIncomeStatus = ConstantHelpers.PROOF_OF_INCOME_STATUS.GENERATED;
            await _postulantService.UpdatePostulant(postulant);

            {
                var header = await _configurationService.GetByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.HEADER_ADMISSION_RECORD);
                var subheader = await _configurationService.GetByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SUBHEADER_ADMISSION_RECORD);

                var model = new ComprobantInscriptionViewModels
                {
                    Name = postulant.Name,
                    LastNames = $"{(string.IsNullOrEmpty(postulant.PaternalSurname) ? "" : $"{postulant.PaternalSurname} ")}{(string.IsNullOrEmpty(postulant.MaternalSurname) ? "" : $"{postulant.MaternalSurname}")}",
                    Code = postulant.Student != null ? postulant.Student.User.UserName : "-",
                    Faculty = postulant.Career.Faculty.Name,
                    Careers = postulant.Career.Name,
                    Document = postulant.Document,
                    DocumentType = ConstantHelpers.DOCUMENT_TYPES.VALUES[postulant.DocumentType].ToUpper(),
                    ConstanceAdmited = postulant.ApplicationTerm.Term.Year,
                    Modality = postulant.AdmissionType.Name,
                    OrderMeritBySchool = postulant.OrderMeritBySchool > 0 ? postulant.OrderMeritBySchool.ToString() : "--",
                    OrderMeritGeneral = postulant.OrderMerit > 0 ? postulant.OrderMerit.ToString() : "--",
                    Logo = img,
                    Score = postulant.FinalScore > 0 ? postulant.FinalScore.ToString("0.00") : "--",
                    Image = string.IsNullOrEmpty(postulant.Picture) ? Path.Combine(_hostingEnvironment.WebRootPath, $@"images/demo/user.png") : await GeneralHelpers.GetImageForStringPartialView(_storageCredentials, postulant.Picture),
                    Resolution = postulant.AdmissionType.Resolution,
                    LocationDate = $"{CORE.Helpers.GeneralHelpers.GetInstitutionLocation().ToUpper()},{DateTime.Now.Day} {ConstantHelpers.MONTHS.VALUES[DateTime.Now.Month].ToUpper()} {DateTime.Now.Year}",
                    Header = header.Value,
                    SubHeader = subheader.Value
                };

                var Settings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 0, Right = 10 }
                };

                var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Admitted/ComprobantInscription.cshtml", model);
                var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/comprobantinscriptionreport.css");
                var objectSettings = new ObjectSettings()
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings =
                    {
                        DefaultEncoding = "utf-8",
                        UserStyleSheet = cssPtah
                    }
                };

                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = Settings,
                    Objects = { objectSettings }
                };

                var fileByte = _dinkConverter.Convert(pdf);
                _textSharpService.AddWatermarkToAllPages(ref fileByte, ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value], 130, 0);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                return File(fileByte, "application/pdf", "Comprobante de inscripcion.pdf");
            }
        }

        /// <summary>
        /// Obtiene el reporte de ingresantes detallado según filtros
        /// </summary>
        /// <param name="facultyId">Identificador de facultad</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="applicationtermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("reporteIngresantes/{facultyId}/{careerId}/{applicationtermId}")]
        public async Task<IActionResult> DetailReport(Guid facultyId, Guid careerId, Guid applicationtermId)
        {
            try
            {
                var career = await _careerService.Get(careerId);
                var faculty = await _facultyService.Get(facultyId);
                var rowForPage = 18;
                var applicationTerm = await _applicationTermService.GetApplicationTermById(applicationtermId);

                var list = await _studentService.GetAllStudentsWithFacultyAndTerm(faculty.Id, career.Id, applicationTerm.TermId);

                var admittedList = list
                        .Select(x => new AdmittedViewModel
                        {
                            FullName = x.User.FullName,
                            Username = x.User.UserName,
                            Modality = x.AdmissionType.Name
                        })
                        .ToList();

                var pages = admittedList.Count();
                pages /= rowForPage;
                var pagesRes = admittedList.Count() % rowForPage;
                if (pages == 0)
                {
                    pages++;
                }
                else if (pages > 0 && pagesRes > 0)
                {
                    pages++;
                }

                var model = new ReportViewModel
                {

                    Term = applicationTerm.Name,
                    Pages = pages,
                    AdmittedList = admittedList,
                    Career = career.Name,
                    Faculty = faculty.Name,
                    RowForPage = rowForPage,
                    ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png")
                };


                var globalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
                };
                var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Admitted/ReportAdmitted.cshtml", model);
                var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admission/admitted/reportAdmitted.css");

                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPtah }
                };

                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };
                var fileByte = _dinkConverter.Convert(pdf);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                return File(fileByte, "application/pdf", "ReporteIngresantes.pdf");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Obtiene la ficha de inscripción del postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("{id}/ficha")]
        public async Task<IActionResult> InscriptionReport(Guid id)
        {
            var xpostulant = await _postulantService.GetWithData(id);


            await _postulantService.UpdatePostulant(xpostulant);

            var model = new InscriptionReportViewModel
            {
                Id = xpostulant.Id,
                Name = xpostulant.Name,
                PaternalSurname = xpostulant.PaternalSurname,
                MaternalSurname = xpostulant.MaternalSurname,
                Age = xpostulant.Age,
                Email = xpostulant.Email,
                CivilStatus = ConstantHelpers.CIVIL_STATUS.VALUES[Convert.ToByte(xpostulant.MaritalStatus)],
                DocumentType = ConstantHelpers.DOCUMENT_TYPES.VALUES[xpostulant.DocumentType],
                Document = xpostulant.Document,
                Code = xpostulant.Student != null ? xpostulant.Student.User.UserName : "---",
                ApplicationTerm = xpostulant.ApplicationTerm.Term.Name,
                MaritalStatus = xpostulant.MaritalStatus,
                BirthDate = xpostulant.BirthDate,
                Sex = xpostulant.Sex,
                BroadcastMedium = EnumHelpers.GetDescription((ConstantHelpers.BroadcastMedium)xpostulant.BroadcastMedium),
                AdmissionType = xpostulant.AdmissionType.Name,
                Address = xpostulant.Address,
                SecondaryEducationType = xpostulant.SecondaryEducationType,
                BirthCountryName = xpostulant.BirthCountry.Name,
                BirthDepartmentName = xpostulant.BirthDepartment != null ? xpostulant.BirthDepartment.Name : "---",
                BirthProvinceName = xpostulant.BirthProvince != null ? xpostulant.BirthProvince.Name : "---",
                BirthDistrictName = xpostulant.BirthDistrict != null ? xpostulant.BirthDistrict.Name : "---",
                FolderNumber = "0000130",
                BookRegisterNumber = "2007-0000383",
                FacultyName = xpostulant.Career.Faculty.Name,
                CareerName = xpostulant.Career.Name,
                DepartmentName = xpostulant.Department.Name,
                ProvinceName = xpostulant.Province.Name,
                DistrictName = xpostulant.District.Name,
                MilitarCardNumber = "0580700234",
                PhoneNumber = xpostulant.Phone1,
                PhoneNumber2 = xpostulant.Phone2,
                Representative = string.IsNullOrEmpty(xpostulant.RepresentativeName) ? "---" : xpostulant.RepresentativeName,
                RegisterDate = xpostulant.RegisterDate,
                SecondaryEducationName = xpostulant.SecondaryEducationName,
                SecondaryEducationDepartmentName = xpostulant.SecondaryEducationDepartment != null ? xpostulant.SecondaryEducationDepartment.Name : "---",
                SecondaryEducationProvinceName = xpostulant.SecondaryEducationProvince != null ? xpostulant.SecondaryEducationProvince.Name : "---",
                SecondaryEducationDistrictName = xpostulant.SecondaryEducationDistrict != null ? xpostulant.SecondaryEducationDistrict.Name : "---",
                CurrentDate = DateTime.UtcNow.ToDefaultTimeZone(),
                SecondaryEducationEndsYear = xpostulant.SecondaryEducationEnds.HasValue ? xpostulant.SecondaryEducationEnds.Value.Year.ToString() : "---",
                TestDate = DateTime.UtcNow.ToDefaultTimeZone(),
                ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png"),
            };

            var admissionTypes = await _admissionTypeService.GetAdmissionTypeJson();

            model.AdmissionTypes = admissionTypes.Select(x => new Tuple<Guid, string>(x.Id, x.Text)).ToList();
            model.AdmissionTypesCount = admissionTypes.Count;
            model.AdmissionTypesMiddlePoint = admissionTypes.Count % 2 == 0 ? admissionTypes.Count / 2 : (admissionTypes.Count + 1) / 2;
            model.MaritalStatusCount = AKDEMIC.ADMISSION.Helpers.ConstantHelpers.MARITAL_STATUS.VALUES.Count;
            model.MaritalStatusMiddlePoint = model.MaritalStatusCount % 2 == 0 ? model.MaritalStatusCount / 2 : (model.MaritalStatusCount + 1) / 2;

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Pdf/InscriptionReport.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/inscriptionreport.css");

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 0, Right = 10 },
                },
                Objects =
                {
                    new DinkToPdf.ObjectSettings()
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        WebSettings =
                        {
                            DefaultEncoding = "utf-8",
                            UserStyleSheet = cssPath
                        }
                    }
                }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", "Ficha de Inscripcion.pdf");
        }

        /// <summary>
        /// Lee un archivo Excel para subir carga de postulantes
        /// </summary>
        /// <param name="file">Documento excel</param>
        /// <param name="currentApplicationTermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("cargar-cepu/{currentApplicationTermId}")]
        public async Task<IActionResult> UploadCepuPostulants(IFormFile file, Guid currentApplicationTermId)
        {
            var campus = await _campusService.GetFirstCampus();
            var observations = new List<string>();

            var careers = await _careerService.GetAll();
            var academicPrograms = await _academicProgramService.GetAll();
            var admissionTypes = await _admissionTypeService.GetAllAdmissionTypes();

            var countries = await _countryService.GetAll();
            var departments = await _departmentService.GetAll();
            var provinces = await _provinceService.GetAll();
            var districts = (await _districtService.GetAll())
                .Select(x => new
                {
                    x.Id,
                    Name = x.Name.ToUpper(),
                    NameWithoutAccents = x.Name.RemoveAccents().ToUpper(),
                    NameWithoutAccentsSpaces = x.Name.TrimSpaces().RemoveAccents().ToUpper(),
                    x.ProvinceId
                }).ToList();

            var schools = await _schoolService.GetAll();

            var validatePostulants = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.VALIDATE_CEPRE_LOAD));

            var postulants = await _postulantService.GetPostulantApplicationTermId(currentApplicationTermId);

            var newPostulants = new List<ENTITIES.Models.Admission.Postulant>();
            using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                        continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var data = row.ChildElements;

                        var cells = row.Elements<Cell>();
                        var count = cells.Count();
                        if (cells.Count() < 19)
                            continue;

                        var document = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));

                        var careerCode = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                        var academicProgramCode = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                        var admissionTypeName = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));

                        var birthDateCell = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(13));

                        var countryCode = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(14));
                        var departmentName = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10));
                        var provinceName = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11));
                        var districtName = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(12));

                        var career = careers.FirstOrDefault(x => x.Code.ToUpper() == careerCode.ToUpper());
                        if (career == null)
                        {
                            observations.Add($"Error en postulante DNI: {document}, código de escuela incorrecto.");
                            continue;
                        }

                        var academicProgram = academicPrograms.FirstOrDefault(x => x.Code.ToUpper() == academicProgramCode.ToUpper() && x.CareerId == career.Id);
                        if (academicProgram == null)
                        {
                            observations.Add($"Error en postulante DNI: {document}, código de programa académico incorrecto.");
                            continue;
                        }

                        var admissionType = admissionTypes.FirstOrDefault(x => x.Name.ToUpper() == admissionTypeName.ToUpper());
                        if (admissionType == null)
                        {
                            observations.Add($"Error en postulante DNI: {document}, tipo de admisión incorrecto.");
                            continue;
                        }


                        var postulant = postulants.FirstOrDefault(x => x.Document.ToUpper() == document.ToUpper());
                        if (postulant != null)
                        {
                            //observations.Add($"Error en postulante DNI: {document}, el postulante ya se encuentra inscrito.");
                            //continue;
                            postulant.AdmissionState = ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED;
                        }
                        else
                        {
                            if (validatePostulants)
                            {
                                observations.Add($"Error en postulante DNI: {document}, el postulante no se ha registrado por ficha de inscripción.");
                                continue;
                            }


                            var birthDate = DateTime.UtcNow;
                            if (!string.IsNullOrEmpty(birthDateCell) && birthDateCell != "NULL" && birthDateCell != "00/00/0000")
                            {
                                var dateIsNumber = int.TryParse(birthDateCell, out var n);
                                if (dateIsNumber) birthDate = DateTime.FromOADate(int.Parse(birthDateCell));
                                else birthDate = DateTime.ParseExact(birthDateCell, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                                birthDate = birthDate.ToUtcDateTime();
                            }

                            var country = countries.FirstOrDefault(x => x.Code.ToUpper() == countryCode.ToUpper());
                            if (country == null)
                            {
                                observations.Add($"Error en postulante DNI: {document}, código de país [{countryCode}] incorrecto.");
                                continue;
                            }

                            var department = departments.FirstOrDefault(x => (x.Name.ToUpper() == departmentName.ToUpper()
                            || x.Name.RemoveAccents().ToUpper() == departmentName.ToUpper()
                            || x.Name.TrimSpaces().RemoveAccents().ToUpper() == departmentName.TrimSpaces().RemoveAccents().ToUpper())
                            && x.CountryId == country.Id);
                            if (department == null)
                            {
                                observations.Add($"Error en postulante DNI: {document}, nombre de departamento [{departmentName}] incorrecto.");
                                continue;
                            }

                            var province = provinces.FirstOrDefault(x => (x.Name.ToUpper() == provinceName.ToUpper()
                            || x.Name.RemoveAccents().ToUpper() == provinceName.ToUpper()
                            || x.Name.TrimSpaces().RemoveAccents().ToUpper() == provinceName.TrimSpaces().RemoveAccents().ToUpper())
                            && x.DepartmentId == department.Id);
                            if (province == null)
                            {
                                observations.Add($"Error en postulante DNI: {document}, nombre de provincia [{provinceName}] incorrecto.");
                                continue;
                            }

                            var district = districts.FirstOrDefault(x => (x.Name == districtName.ToUpper()
                            || x.NameWithoutAccents == districtName.ToUpper()
                            || x.NameWithoutAccentsSpaces == districtName.TrimSpaces().RemoveAccents().ToUpper())
                            && x.ProvinceId == province.Id);
                            if (district == null)
                            {
                                observations.Add($"Error en postulante DNI: {document}, nombre de distrito [{districtName}] incorrecto.");
                                continue;
                            }

                            var schoolCode = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(16));
                            var school = schools.FirstOrDefault(x => x.ModularCode.ToUpper() == schoolCode.ToUpper());
                            if (school == null)
                            {
                                observations.Add($"Error en postulante DNI: {document}, código modular [{schoolCode}] no encontrado.");
                                continue;
                            }

                            var maritalStatus = ConstantHelpers.MARITAL_STATUS.SINGLE;
                            var tryStatus = int.TryParse(CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(15)), out var excelMaritalStatus);
                            if (tryStatus) maritalStatus = excelMaritalStatus;

                            var sex = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(18)) == "F" ? ConstantHelpers.SEX.FEMALE : ConstantHelpers.SEX.MALE;

                            var meritOrder = -1;
                            var tryMeritOrder = int.TryParse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(19)), out var excelMeritOrder);
                            if (tryMeritOrder)
                                meritOrder = excelMeritOrder;

                            postulant = new ENTITIES.Models.Admission.Postulant
                            {
                                Document = document,
                                Name = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1)),
                                PaternalSurname = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2)),
                                MaternalSurname = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3)),
                                CareerId = career.Id,
                                AdmissionTypeId = admissionType.Id,
                                Email = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)),
                                Phone1 = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8)),
                                Address = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9)),
                                DepartmentId = department.Id,
                                ProvinceId = province.Id,
                                DistrictId = district.Id,
                                BirthDate = birthDate,
                                ApplicationTermId = currentApplicationTermId,
                                BirthCountryId = country.Id,
                                NationalityCountryId = country.Id,
                                Representative = 1,
                                Childrens = 0,
                                BroadcastMedium = ConstantHelpers.BROADCAST_MEDIUM.OTHER,
                                FinalScore = 0,
                                OrderMerit = meritOrder,
                                PaidAdmission = true,
                                RegisterDate = DateTime.UtcNow,
                                HasOtherSuperiorEducation = false,
                                SecondaryEducationType = ConstantHelpers.SECONDARY_EDUCATION_TYPE.OTHER,
                                SecondaryEducationSchoolId = school.Id,
                                SecondaryEducationName = school.Name,
                                SecondaryEducationFinished = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(17)).ToUpper() == "SI" ? 1 : 2,
                                MaritalStatus = maritalStatus,
                                CampusId = campus.Id,
                                AdmissionState = ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED,
                                Sex = sex
                            };

                            newPostulants.Add(postulant);
                        }
                    }
                }
            }
            await _postulantService.AddRangeAsync(newPostulants);
            await _postulantService.SaveChanges();

            return Ok(new { observations = observations, HasError = observations.Count() > 0 });
        }

        /// <summary>
        /// Obtiene la información del postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/requisitos")]
        public async Task<IActionResult> Requirements(Guid id)
        {
            var x = await _postulantService.GetWithData(id);
            var model = new RequirementsViewModel
            {
                Id = x.Id,
                FullName = x.FullName,
                Career = x.Career.Name,
                Faculty = x.Career.Faculty.Name,
                Code = x.StudentId.HasValue ? x.Student.User.UserName : "---"
            };

            if (model == null)
            {
                ErrorToastMessage("El postulante ingresado no existe");
                return RedirectToAction("Index");
            }

            return View(model);
        }

        /// <summary>
        /// Obtiene los requisitos de admisssion del postulante
        /// </summary>
        /// <param name="id">Identificador del postulante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/requisitos/get")]
        public async Task<IActionResult> GetPostulantRequirements(Guid id)
        {
            var postulant = await _postulantService.GetPostulantById(id);

            var result = await _admissionRequirementService.GetPostulantRequiremtns(postulant.AdmissionTypeId, postulant.Id);

            return Ok(result);
        }

        /// <summary>
        /// Carga los requisitos de admision
        /// </summary>
        /// <param name="postulantId">Identificador del postulante</param>
        /// <param name="requirementId">Identificador del requisito</param>
        /// <param name="file">Archivo de los requisitos del postulante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("requisitos/cargar")]
        public async Task<IActionResult> UploadAdmissionRequirement(Guid postulantId, Guid requirementId, IFormFile file)
        {
            var postulantRequirement = await _postulantAdmissionRequirementService.GetPostulantAndAdmissionRequirement(postulantId, requirementId);

            var storage = new CloudStorageService(_storageCredentials);

            if (postulantRequirement != null)
            {
                await storage.TryDelete(postulantRequirement.File, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.POSTULANT_REQUIREMENTS);
            }
            else
            {
                postulantRequirement = new PostulantAdmissionRequirement
                {
                    AdmissionRequirementId = requirementId,
                    PostulantId = postulantId
                };
                await _postulantAdmissionRequirementService.InsertPostulantAdmissionRequirement(postulantRequirement);
            }

            postulantRequirement.File = await storage.UploadFile(file.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.POSTULANT_REQUIREMENTS,
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);

            await _postulantAdmissionRequirementService.UpdatePostulantAdmissionRequirement(postulantRequirement);

            return Ok();
        }

        /// <summary>
        /// Descarga el requisito del postulante
        /// </summary>
        /// <param name="postulantId">Identificador del postulante</param>
        /// <param name="requirementId">Identificador del requisito</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("{postulantId}/requisitos/{requirementId}/descargar")]
        public async Task DownloadAdmissionRequirement(Guid postulantId, Guid requirementId)
        {
            var postulantRequirement = await _postulantAdmissionRequirementService.GetPostulantAndAdmissionRequirement(postulantId, requirementId);

            if (postulantRequirement == null)
            {
                ErrorToastMessage("No presenta archivo para descargar");
            }
            else
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.POSTULANT_REQUIREMENTS, postulantRequirement.File.Split('/').Last()); // term.ResolutionFile.Split('/').Last());

                    // Download file
                    var fileName = $"{postulantRequirement.AdmissionRequirement.Name}{Path.GetExtension(postulantRequirement.File)}";
                    var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";

                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    await mem.CopyToAsync(HttpContext.Response.Body);
                }
            }
        }


        /// <summary>
        /// Job que actualiza el estado del estudiante a no se presento y su estado de prueba de ingresos
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("job/")]
        public async Task<IActionResult> UpdateProofOfIncomeStatus()
        {
            var limittedTime = int.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.PROOF_OF_IMCOME_PICK_UP_TIME));
            var query = await _postulantService.GetAdmittedPostulantsByCurrentAppTermId(Guid.Empty);
            var studentList = new List<ENTITIES.Models.Generals.Student>();
            query.ForEach(post =>
            {
                //no se presento
                if (post.Student != null)
                {
                    if ((post.ProofOfIncomeStatus == ConstantHelpers.PROOF_OF_INCOME_STATUS.NON_PICKED_UP || post.ProofOfIncomeStatus == ConstantHelpers.PROOF_OF_INCOME_STATUS.NOT_GENERATED) && post.Student.CreatedAt < DateTime.Now.AddDays(-limittedTime))
                    {
                        post.Student.Status = ConstantHelpers.Student.States.NONPRESENTED;
                        post.ProofOfIncomeStatus = ConstantHelpers.PROOF_OF_INCOME_STATUS.NON_PICKED_UP;
                        studentList.Add(post.Student);
                    }
                }
            });

            _studentService.RemoveRange(studentList);
            await _postulantService.SaveChanges();
            return Ok();
        }

        [AllowAnonymous]
        [HttpGet("generar-constancias-ingreso/carrera/{code}")]
        public async Task<IActionResult> GenerateProofOfIncomePdf(string code)
        {
            var career = await _context.Careers
                .Where(x => x.Code == code)
                .Select(x => new
                {
                    x.Id,
                    x.Code,
                    x.Name,
                    x.IsActive
                })
                .FirstOrDefaultAsync();

            if (career == null)
                return BadRequest($"La escuela {code} no existe");

            //Todas ApplicationTerms que esten activo
            var query = _context.Postulants
                .Where(x => x.AdmissionState == ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED
                //&& x.ApplicationTerm.Status == ConstantHelpers.TERM_STATES.ACTIVE
                && x.ApplicationTerm.Term.RelationId == "202301"
                && x.CareerId == career.Id
                //&& x.ProofOfIncomeStatus == ConstantHelpers.PROOF_OF_INCOME_STATUS.GENERATED
                )
                .AsQueryable();

            var admitted = await query
                .OrderBy(x => x.Career.Code)
                .ThenBy(x => x.Student.User.FullName)
                .Select(x => new ProofOfIncomeViewModel
                {
                    AdmissionTerm = x.ApplicationTerm.Name,
                    Career = x.Career.Name,
                    Faculty = x.Career.Faculty.Name,
                    BarCodePostulantCode = "",
                    Image = "",
                    MaternalSurname = x.MaternalSurname,
                    MeritOrder = x.OrderMerit > 0 ? x.OrderMerit : 0,
                    Modality = x.AdmissionType.Name,
                    Name = x.Name,
                    Document = x.Student.User.Document,
                    PostulantCode = x.Code,
                    UserName = x.Student.User.UserName,
                    PaternalSurname = x.PaternalSurname,
                    PictureUrl = x.Picture,
                    Score = x.FinalScore > 0 ? x.FinalScore : 0,
                    Term = x.ApplicationTerm.Term.Name,
                })
                .ToListAsync();

            foreach (var data in admitted)
            {
                data.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo_sworn_declaration.png");
                data.BarCodePostulantCode = GetBarCode(data.Document);
                data.PostulantPicture = string.IsNullOrEmpty(data.PictureUrl) ? null : await GeneralHelpers.GetImageForStringPartialView(_storageCredentials, data.PictureUrl);
            }

            if (admitted.Count == 0)
                return BadRequest($"No hay postulantes admitidos en la escuela");
            using (var outPdf = new PdfDocument())
            {
                foreach (var data in admitted)
                {
                    var globalSettings = new DinkToPdf.GlobalSettings
                    {
                        ColorMode = DinkToPdf.ColorMode.Color,
                        Orientation = DinkToPdf.Orientation.Landscape,
                        PaperSize = DinkToPdf.PaperKind.A4,
                        Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 5, Right = 5 },
                        DocumentTitle = $"Constancia de Ingreso",
                    };

                    var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Admitted/ProofOfIncomePdf.cshtml", data);

                    var objectSettings = new DinkToPdf.ObjectSettings
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        WebSettings = { DefaultEncoding = "utf-8" },
                    };

                    var pdf = new DinkToPdf.HtmlToPdfDocument()
                    {
                        GlobalSettings = globalSettings,
                        Objects = { objectSettings },
                    };

                    var fileByte = _dinkConverter.Convert(pdf);
                    var mainPdf = PdfReader.Open(new MemoryStream(fileByte), PdfDocumentOpenMode.Import);

                    CopyPages(mainPdf, outPdf);
                }

                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                var stream = new MemoryStream();
                outPdf.Save(stream, false);
                var bytess = stream.ToArray();
                return File(bytess, "application/pdf", $"Constancias de Ingreso {code}.pdf");
            }
        }

        private string GetBarCode(string str)
        {
            if (string.IsNullOrEmpty(str))
                return null;

            using (var barCode = new BarcodeLib.Barcode())
            {
                using (var barcodeImage = barCode.Encode(BarcodeLib.TYPE.CODE128, str, 300, 40))
                {
                    using (var ms = new MemoryStream())
                    {
                        barcodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        byte[] imageBytes = ms.ToArray();
                        barcodeImage.Dispose();

                        return string.Format("data:image/png;base64,{0}", Convert.ToBase64String(imageBytes));
                    }
                }
            }
        }

        private void CopyPages(PdfDocument from, PdfDocument to)
        {
            for (int i = 0; i < from.PageCount; i++)
            {
                to.AddPage(from.Pages[i]);
            }
        }


        [AllowAnonymous]
        [HttpGet("padron-ingreso")]
        public async Task<IActionResult> DownloadEntrantsRegisterPdf(Guid id, bool cepu = false)
        {
            //var applicationTerm = await _applicationTermService.GetApplicationTermById(id);
            //var postulants = await _postulantService.GetAdmittedPostulantsByCurrentAppTermId(id);
            var term = await _termService.Get(id);
            var postulants = await _postulantService.GetAdmittedPostulantsByTermId(id);
            //postulants = postulants.Where(x => x.ProofOfIncomeStatus == ConstantHelpers.PROOF_OF_INCOME_STATUS.GENERATED).ToList();

            if (cepu)
                postulants = postulants.Where(x => x.AdmissionType.Name.Contains("CEPU")).ToList();
            else
                postulants = postulants.Where(x => !x.AdmissionType.Name.Contains("CEPU")).ToList();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var header = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.HEADER_ADMISSION_RECORD);
            header = "DIRECCIÓN DE ADMISIÓN";
            var subheader = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.SUBHEADER_ADMISSION_RECORD);

            var careers = postulants
                .GroupBy(x => new { x.Career.Code, x.Career.Name })
                .OrderBy(x => x.Key.Code)
                .ToList();

            var date = DateTime.UtcNow.ToLocalDateFormat();
            var footerText = ConstantHelpers.Institution.Abbreviations[ConstantHelpers.GENERAL.Institution.Value];

            var settings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 7, Bottom = 7, Left = 4, Right = 4 },
                DPI = 290
            };

            var objects = new List<ObjectSettings>();

            var pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = settings,
                //Objects = { objects }
            };

            foreach (var career in careers)
            {
                var model = new EntrantRegisterViewModel
                {
                    Term = term.Year.ToString(),
                    Image = img,
                    HeaderText = header,
                    CareerCode = career.Key.Code,
                    CareerName = career.Key.Name,
                    Resolution = "",
                    Year = term.Year.ToString()
                };

                foreach (var postulant in career)
                    model.Postulants.Add(
                        new EntrantRegisterPostulantViewModel
                        {
                            Code = postulant.Student?.User.UserName,
                            Document = postulant.Document,
                            FullName = postulant.FullName,
                            AdmissionType = postulant.AdmissionType.Name,
                            Picture = string.IsNullOrEmpty(postulant.Picture) ? Path.Combine(_hostingEnvironment.WebRootPath, $@"images/demo/user.png") : await CORE.Helpers.GeneralHelpers.GetImageForStringPartialView(_storageCredentials, postulant.Picture),
                            Address = string.IsNullOrEmpty(postulant.Address) ? "" : postulant.Address,
                            PhoneNumber1 = postulant.Phone1,
                            PhoneNumber2 = postulant.Phone2,
                            School = postulant.SecondaryEducationName == "Sin colegio" ? "" : postulant.SecondaryEducationName,
                            SchoolType = postulant.SecondaryEducationName == "Sin colegio" ? 0 : postulant.SecondaryEducationType == ConstantHelpers.Admission.School.Type.DIRECT_MANAGEMENT_PUBLIC_SCHOOL ? 1 : 2
                        });

                model.Postulants = model.Postulants.OrderBy(x => x.FullName).ToList();

                var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admission/Views/Admitted/EntrantsRegisterPdf.cshtml", model);

                var objectSettings = new ObjectSettings()
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    FooterSettings =
                    {
                        FontName = "Arial",
                        FontSize = 11,
                        Line = true,
                        Left = footerText,
                        Right = $"FECHA: {date}",
                        Center = "PAGINA: [page]",
                        Spacing = -8
                    },
                    WebSettings =
                    {
                        DefaultEncoding = "utf-8",
                    }
                };

                pdf.Objects.Add(objectSettings);
            }

            //var fileBytes = _dinkConverter.Convert(pdf);

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            //return File(fileByte, "application/pdf");
            var cepuText = cepu ? " CEPU" : string.Empty;
            return File(fileByte, "application/pdf", $"CONSTANCIA DE INGRESANTES{cepuText} {term.Year}.pdf");
        }

    }
}
