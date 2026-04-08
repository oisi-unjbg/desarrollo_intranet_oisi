using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentIncomingViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/matricula-ingresantes")]
    public class EnrollmentIncomingController : BaseController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IStudentFamilyService _studentFamilyService;
        private readonly IConverter _dinkConverter;
        private readonly IYearInformationService _yearInformationService;
        private readonly ITermService _termService;
        private readonly IStudentService _studentService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IPostulantService _postulantService;
        private readonly IStudentInformationService _studentInformationService;

        public EnrollmentIncomingController(
            IDataTablesService dataTablesService,
            IStudentFamilyService studentFamilyService,
            IYearInformationService yearInformationService,
            IConverter dinkConverter,
            UserManager<ApplicationUser> userManager,
            IStudentService studentService,
            ITermService termService,
            IWebHostEnvironment environment,
            IEnrollmentTurnService enrollmentTurnService,
            IViewRenderService viewRenderService,
            IStudentSectionService studentSectionService,
            IPostulantService postulantService,
            IStudentInformationService studentInformationService) : base(dataTablesService, userManager)
        {
            _termService = termService;
            _dinkConverter = dinkConverter;
            _studentService = studentService;
            _yearInformationService = yearInformationService;
            _studentFamilyService = studentFamilyService;
            _hostingEnvironment = environment;
            _viewRenderService = viewRenderService;
            _enrollmentTurnService = enrollmentTurnService;
            _studentSectionService = studentSectionService;
            _postulantService = postulantService;
            _studentInformationService = studentInformationService;
        }
        /// <summary>
        /// Vista inicial de la gestión de matrícula de ingresantes
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de nuevos ingresantes
        /// </summary>
        /// <param name="term">Id del periodo</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="type">Tipo</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Lista de ingresantes</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid faculty, Guid career, int? type, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsWithCreditsIncomingDataDatatable(sentParameters, term, faculty, career, type, search, null, User);
            return Ok(result);
        }
        /// <summary>
        /// Método para buscar ingresantes por código o nombre y retornarlos en formato para elementos Select2
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("buscar")]
        public async Task<IActionResult> Search(string term)
        {
            var students = await _studentService.SearchIncomingStudentByTerm(term, null, User);
            return Ok(new { items = students });
        }
        /// <summary>
        /// Retorna la vista de matrícula del estudiante ingresante
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Vista de matrícula</returns>
        [HttpGet("alumno/editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var term = await _termService.GetActiveTerm();

            var student = await _studentService.GetStudentWithCareerAndUser(id);
            var studentSections = await _studentSectionService.GetAll(id, term.Id);

            var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(id, term.Id);

            var postulant = await _postulantService.GetByStudent(student.Id);
            var picturPostulantRequirement = "";
            var picturControlRequirement = "";
            if (postulant != null)
            {
                picturPostulantRequirement = postulant.PostulantPhotoPath;
                picturControlRequirement = postulant.ControlPhotoPath;
            }

            var hasStudentInformation = false;
            if (student.StudentInformationId.HasValue)
            {
                var studentInformation = await _studentInformationService.Get(student.StudentInformationId.Value);
                if (studentInformation.TermId == term.Id) hasStudentInformation = true;
            }

            var model = new EditViewModel
            {
                Id = student.Id,
                //Picture = string.IsNullOrEmpty(student.User.Picture) ? "/images/demo/user.png" : student.User.Picture,
                Picture = student.User.Picture,
                FullName = string.IsNullOrEmpty(student.User.FullName) ? $"{(string.IsNullOrEmpty(postulant.PaternalSurname) ? "" : $"{postulant.PaternalSurname} ")}{(string.IsNullOrEmpty(postulant.MaternalSurname) ? "" : $"{postulant.MaternalSurname}")}, {(string.IsNullOrEmpty(postulant.Name) ? "" : $"{postulant.Name}")}"
                : student.User.FullName,
                StudentCode = student.User.UserName,
                Career = student.Career.Name,
                Term = term.Name,
                AcademicYear = student.CurrentAcademicYear,
                HasEnrolledCourses = studentSections.Any(),
                MaxCredits = enrollmentTurn != null ? enrollmentTurn.CreditsLimit : 0,
                AcademicProgram = student.AcademicProgramId.HasValue ? student.AcademicProgram.Name : "-",
                Dni = student.User.Dni,
                PictureControl = picturControlRequirement,
                PicturePostulant = picturPostulantRequirement,
                HasStudentInformation = hasStudentInformation,
                StudentInformationId = student.StudentInformationId.HasValue ? student.StudentInformationId : null,
                HasMedicalInformation = student.MedicalRecordId.HasValue,
                CareerNumber = student.CareerNumber <= 0 ? 1 : student.CareerNumber
            };

            return View(model);
        }
        /// <summary>
        /// Método para generar la ficha médica del estudiante previamente llenada en formato PDF
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("imprimir/ficha-medica/estudiante/{id}")]
        public async Task<IActionResult> PrintMedicalRecord(Guid id)
        {

            var student = await _studentService.GetWithIncludes(id);
            var model = new MedicalRecordViewModel();

            var executeQR = GenerarQR(student.Id);
            model.ImageQR = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(executeQR));

            model.FullName = student.User.FullName;
            model.Age = student.User.Age.ToString();
            model.Sex = AKDEMIC.CORE.Helpers.ConstantHelpers.SEX.VALUES.ContainsKey(student.User.Sex) ? AKDEMIC.CORE.Helpers.ConstantHelpers.SEX.VALUES[student.User.Sex] : "--";
            model.Phone = student.User.PhoneNumber;
            model.Dni = student.User.Dni;
            model.UserName = student.User.UserName;
            model.Career = student.Career.Name;

            model.Religion = student.MedicalRecord.Religion;
            model.HasDrugAllergy = student.MedicalRecord.HasDrugAllergy;
            model.DrugAllergyDescription = student.MedicalRecord.DrugAllergyDescription;
            model.BloodTypeKnowledge = student.MedicalRecord.BloodTypeKnowledge;
            model.BloodType = student.MedicalRecord.BloodType;
            model.RhFactor = student.MedicalRecord.RhFactor;

            model.Smoke = student.MedicalRecord.Smoke;
            model.Liqueur = student.MedicalRecord.Liqueur;
            model.BloodTransfusions = student.MedicalRecord.BloodTransfusions;
            model.InfectiousDiseases = student.MedicalRecord.InfectiousDiseases;
            model.CompleteVaccinations = student.MedicalRecord.CompleteVaccinations;
            model.ChronicDiseases = student.MedicalRecord.ChronicDiseases;
            model.Disability = student.MedicalRecord.Disability;
            model.Accidents = student.MedicalRecord.Accidents;
            model.Intoxications = student.MedicalRecord.Intoxications;
            model.SurgeryOrHospitalization = student.MedicalRecord.SurgeryOrHospitalization;
            model.TakeMedication = student.MedicalRecord.TakeMedication;
            model.PsychologicalProblems = student.MedicalRecord.PsychologicalProblems;
            model.OtherDiseaseDescription = student.MedicalRecord.OtherDiseaseDescription;

            model.Diabetes = student.MedicalRecord.Diabetes;
            model.Obesity = student.MedicalRecord.Obesity;
            model.Cardiovascular = student.MedicalRecord.Cardiovascular;
            model.Allergy = student.MedicalRecord.Allergy;
            model.Infections = student.MedicalRecord.Infections;
            model.Cancer = student.MedicalRecord.Cancer;
            model.HomePsychologicalProblems = student.MedicalRecord.HomePsychologicalProblems;
            model.AlcoholOrDrugs = student.MedicalRecord.AlcoholOrDrugs;
            model.DomesticViolence = student.MedicalRecord.DomesticViolence;
            model.HomeOtherDiseaseDescription = student.MedicalRecord.HomeOtherDiseaseDescription;

            model.SadEmotionalLevel = student.MedicalRecord.SadEmotionalLevel;
            model.FeelMorningLevel = student.MedicalRecord.FeelMorningLevel;
            model.CryEmotionalLevel = student.MedicalRecord.CryEmotionalLevel;
            model.NightDreamProblemLevel = student.MedicalRecord.NightDreamProblemLevel;
            model.SameEmotionLevel = student.MedicalRecord.SameEmotionLevel;
            model.SexEnjoyLevel = student.MedicalRecord.SexEnjoyLevel;
            model.WeightKnowledgeLevel = student.MedicalRecord.WeightKnowledgeLevel;
            model.ConstipationProblemLevel = student.MedicalRecord.ConstipationProblemLevel;
            model.HeartProblemLevel = student.MedicalRecord.HeartProblemLevel;
            model.TirednessLevel = student.MedicalRecord.TirednessLevel;
            model.ClearMindLevel = student.MedicalRecord.ClearMindLevel;
            model.RythmChangeLevel = student.MedicalRecord.RythmChangeLevel;
            model.AgitatedLevel = student.MedicalRecord.AgitatedLevel;
            model.HopefulLevel = student.MedicalRecord.HopefulLevel;
            model.IrritationLevel = student.MedicalRecord.IrritationLevel;
            model.VelocityDecisionLevel = student.MedicalRecord.VelocityDecisionLevel;
            model.UsefulLevel = student.MedicalRecord.UsefulLevel;
            model.SatisfactionLevel = student.MedicalRecord.SatisfactionLevel;
            model.SuicideLevel = student.MedicalRecord.SuicideLevel;
            model.EnjoymentLevel = student.MedicalRecord.EnjoymentLevel;

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Pdf/PrintMedicalReport.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/studentinformation/printsocioeconomicrecord.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPath }

            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename= ficha_medica_{student.User.UserName}.pdf";
            return File(fileByte, "application/octet-stream");
        }
        /// <summary>
        /// Método para generar la ficha socioeconómica del estudiante en formato PDF
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("imprimir/ficha-socioeconomica/estudiante/{id}")]
        public async Task<IActionResult> PrintSocioEconomicRecord(Guid id)
        {

            var student = await _studentService.GetStudentIncludeInformationGeoCareer2(id);

            var LstStudentFamily = await _studentFamilyService.GetStudentFamilyByStudentId(student.Id);
            var term = await _termService.GetActiveTerm();
            var year = await _yearInformationService.GetNameByYear(DateTime.Now.Year);
            var model = GetModel(student, LstStudentFamily, term, year);
            var viewToString = "";
            var cssPath = "";

            viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Student/Views/StudentInformation/PrintSocioEconomicRecord2.cshtml", model);
            cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/student/studentinformation/printsocioeconomicrecord.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPath }

            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename= {model.UserName}.pdf";
            return File(fileByte, "application/octet-stream");
        }
        /// <summary>
        /// Método privado para generar el modelo con la información de la ficha socioeconómica del estudiante
        /// </summary>
        /// <param name="student"></param>
        /// <param name="LstStudentFamily"></param>
        /// <param name="term"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        private AKDEMIC.ENROLLMENT.ViewModels.StudentInformationViewModels.IndexViewModel GetModel(ENTITIES.Models.Generals.Student student, List<StudentFamily> LstStudentFamily, ENTITIES.Models.Enrollment.Term term, string year)
        {
            return new AKDEMIC.ENROLLMENT.ViewModels.StudentInformationViewModels.IndexViewModel()
            {
                YearInformation = year,
                QrImage = GetImageQR(student.Id),
                UserName = student.User.UserName,
                Career = student.Career.Name,
                Faculty = student.Career.Faculty.Name,
                Term = term.Name,
                CurrentAcademicYear = student.CurrentAcademicYear,
                DNI = student.User.Dni,
                Email = string.IsNullOrEmpty(student.User.Email) ? "" : student.User.Email,
                Name = student.User.FullName,
                Sex = student.User.Sex,
                Birthdate = student.User.BirthDate.ToLocalDateFormat(),
                Age = student.StudentInformation.Age.ToString(),
                CivilStatus = student.User.CivilStatus,
                PlaceOriginDepartmentDescription = student.StudentInformation.PlaceOriginDistrict.Province.Department.Name,
                PlaceOriginProvinceDescription = student.StudentInformation.PlaceOriginDistrict.Province.Name,
                PlaceOriginDistrictDescription = student.StudentInformation.PlaceOriginDistrict.Name,
                CurrentAddress = student.User.Address,
                CurrentPhoneNumber = student.User.PhoneNumber,
                CurrentDistrictDescription = student.User.District.Name,
                CurrentProvinceDescription = student.User.District.Province.Name,
                CurrentDepartmentDescription = student.User.District.Province.Department.Name,
                FullNameExternalPerson = student.StudentInformation.FullNameExternalPerson,
                AddressExternalPerson = student.StudentInformation.AddressExternalPerson,
                PhoneExternalPerson = student.StudentInformation.PhoneExternalPerson,
                EmailExternalPerson = student.StudentInformation.EmailExternalPerson,
                OriginSchool = student.StudentInformation.OriginSchool,
                OriginSchoolPlace = student.StudentInformation.OriginSchoolPlace,
                SchoolType = student.StudentInformation.SchoolType,
                UniversityPreparationId = student.StudentInformation.UniversityPreparationId,
                ListStudentFamilyOnlyRead = LstStudentFamily,

                PrincipalPerson = student.StudentInformation.PrincipalPerson,
                EconomicMethodFatherTutor = student.StudentInformation.EconomicMethodFatherTutor,
                DSectorFatherTutor = student.StudentInformation.DSectorFatherTutor,
                DWorkConditionFatherTutor = student.StudentInformation.DWorkConditionFatherTutor,
                DEspecificActivityFatherTutor = student.StudentInformation.DEspecificActivityFatherTutor,
                DBusyFatherTutor = student.StudentInformation.DBusyFatherTutor,
                ISectorFatherTutor = student.StudentInformation.ISectorFatherTutor,
                IWorkConditionFatherTutor = student.StudentInformation.IWorkConditionFatherTutor,
                IEspecificActivityFatherTutor = student.StudentInformation.IEspecificActivityFatherTutor,
                EconomicMethodMother = student.StudentInformation.EconomicMethodMother,
                DSectorMother = student.StudentInformation.DSectorMother,
                DWorkConditionMother = student.StudentInformation.DWorkConditionMother,
                DEspecificActivityMother = student.StudentInformation.DEspecificActivityMother,
                DBusyMother = student.StudentInformation.DBusyMother,
                ISectorMother = student.StudentInformation.ISectorMother,
                IWorkConditionMother = student.StudentInformation.IWorkConditionMother,
                IEspecificActivityMother = student.StudentInformation.IEspecificActivityMother,
                EconomicExpensesFeeding = student.StudentInformation.EconomicExpensesFeeding,
                EconomicExpensesBasicServices = student.StudentInformation.EconomicExpensesBasicServices,
                EconomicExpensesEducation = student.StudentInformation.EconomicExpensesEducation,
                EconomicExpensesOthers = student.StudentInformation.EconomicExpensesOthers,
                FatherRemuneration = student.StudentInformation.FatherRemuneration,
                MotherRemuneration = student.StudentInformation.MotherRemuneration,
                StudentRemuneration = student.StudentInformation.StudentRemuneration,
                OtherRemuneration = student.StudentInformation.OtherRemuneration,
                TotalRemuneration = student.StudentInformation.TotalRemuneration,
                StudentDependency = student.StudentInformation.StudentDependency,
                StudentCoexistence = student.StudentInformation.StudentCoexistence,
                FamilyRisk = student.StudentInformation.FamilyRisk,
                StudentWorkDedication = student.StudentInformation.StudentWorkDedication,
                StudentWorkDescription = student.StudentInformation.StudentWorkDescription,
                StudentWorkCondition = student.StudentInformation.StudentWorkCondition,
                AuthorizeCheck = student.StudentInformation.AuthorizeCheck,
                AuthorizedPersonFullName = student.StudentInformation.AuthorizedPersonFullName,
                AuthorizedPersonAddress = student.StudentInformation.AuthorizedPersonAddress,
                AuthorizedPersonPhone = student.StudentInformation.AuthorizedPersonPhone,
                Tenure = student.StudentInformation.Tenure,
                ContructionType = student.StudentInformation.ContructionType,
                ZoneType = student.StudentInformation.ZoneType,
                BuildType = student.StudentInformation.BuildType,
                OtherTypeLivingPlace = student.StudentInformation.OtherTypeLivingPlace,
                NumberFloors = student.StudentInformation.NumberFloors,
                NumberRooms = student.StudentInformation.NumberRooms,
                NumberKitchen = student.StudentInformation.NumberKitchen,
                NumberBathroom = student.StudentInformation.NumberBathroom,
                NumberLivingRoom = student.StudentInformation.NumberLivingRoom,
                NumberDinningRoom = student.StudentInformation.NumberDinningRoom,
                Water = student.StudentInformation.Water,
                Drain = student.StudentInformation.Drain,
                LivingPlacePhone = student.StudentInformation.LivingPlacePhone,
                Light = student.StudentInformation.Light,
                Internet = student.StudentInformation.Internet,
                TV = student.StudentInformation.TV,
                HasPhone = student.StudentInformation.HasPhone,
                Radio = student.StudentInformation.Radio,
                Stereo = student.StudentInformation.Stereo,
                Iron = student.StudentInformation.Iron,
                EquipPhone = student.StudentInformation.EquipPhone,
                Laptop = student.StudentInformation.Laptop,
                Closet = student.StudentInformation.Closet,
                Fridge = student.StudentInformation.Fridge,
                PersonalLibrary = student.StudentInformation.PersonalLibrary,
                EquipComputer = student.StudentInformation.EquipComputer,

                BreakfastHome = student.StudentInformation.BreakfastHome,
                BreakfastPension = student.StudentInformation.BreakfastPension,
                BreakfastRelativeHome = student.StudentInformation.BreakfastRelativeHome,
                BreakfastOther = student.StudentInformation.BreakfastOther,
                LunchHome = student.StudentInformation.LunchHome,
                LunchPension = student.StudentInformation.LunchPension,
                LunchRelativeHome = student.StudentInformation.LunchRelativeHome,
                LunchOther = student.StudentInformation.LunchOther,
                DinnerHome = student.StudentInformation.DinnerHome,
                DinnerPension = student.StudentInformation.DinnerPension,
                DinnerRelativeHome = student.StudentInformation.DinnerRelativeHome,
                DinnerOther = student.StudentInformation.DinnerOther,

                IsSick = student.StudentInformation.IsSick,
                TypeParentIllness = student.StudentInformation.TypeParentIllness,
                HaveInsurance = student.StudentInformation.HaveInsurance,
                InsuranceDescription = student.StudentInformation.InsuranceDescription
            };
        }

        /// <summary>
        /// Método privado para generar el código QR
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <returns>Arreglo de bytes</returns>
        private byte[] GenerarQR(Guid studentId)
        {
            var qrGenerator = new QRCoder.QRCodeGenerator();
            var URLAbsolute = $"Ficha_medica_{studentId}";
            //URLAbsolute = HttpContext.Request.Host + "/ficha-socioeconomica/ver/" + studentId;
            var qrCodeData = qrGenerator.CreateQrCode(URLAbsolute, QRCoder.QRCodeGenerator.ECCLevel.Q);
            var qrCode = new QRCoder.PngByteQRCode(qrCodeData);
            //var stream = new MemoryStream();
            //qrCode.GetGraphic(5).Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
            //return stream.ToArray();
            return qrCode.GetGraphic(5);
        }

        /// <summary>
        /// Método privado para generar el código QR v2
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <returns>Arreglo de bytes</returns>
        private byte[] GenerarQv2(Guid studentId)
        {
            var qrGenerator = new QRCoder.QRCodeGenerator();
            var URLAbsolute = HttpContext.Request.Host + "/ficha-socioeconomica/ver/" + studentId;
            var qrCodeData = qrGenerator.CreateQrCode(URLAbsolute, QRCoder.QRCodeGenerator.ECCLevel.Q);
            var qrCode = new QRCoder.PngByteQRCode(qrCodeData);
            //var stream = new MemoryStream();
            //qrCode.GetGraphic(5).Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
            //return stream.ToArray();
            return qrCode.GetGraphic(5);
        }

        /// <summary>
        /// Método privado para obtener el código QR en formato string
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <returns>Cadena de texto</returns>
        private string GetImageQR(Guid studentId)
        {
            var bitMap = GenerarQv2(studentId);
            var finalQR = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(bitMap));
            return finalQR;
        }
    }
}
