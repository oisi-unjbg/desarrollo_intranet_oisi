using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.ViewModels.StudentInformationViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DinkToPdf.Contracts;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;

namespace AKDEMIC.INSTITUTIONALWELFARE.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Route("ficha-socioeconomica")]
    public class StudentInformationController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITermService _termService;
        private readonly IStudentService _studentService;
        private readonly IStudentFamilyService _studentFamilyService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public StudentInformationController(AkdemicContext context, UserManager<ApplicationUser> userManager,
            IStudentService studentService,
            IConverter dinkConverter,
             IViewRenderService viewRenderService,
            IStudentFamilyService studentFamilyService,
            IWebHostEnvironment hostingEnvironment,
            ITermService termService,
            IUserService userService) : base(context, userManager, userService)
        {
            _studentService = studentService;
            _studentFamilyService = studentFamilyService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _termService = termService;
            _hostingEnvironment = hostingEnvironment;
        }

        /// <summary>
        /// Obtiene la vista inicial de la ficha socioeconomica por estudiante
        /// </summary>
        /// <param name="username">Usuario</param>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {

            var user = await GetCurrentUserAsync();

            if (user == null)
            {
                return BadRequest($"No se encontro un estudiante para el código {user.UserName}");

            }


            var query = _studentService.GetStudentIncludeInformationGeoCareer(user.Id);
            var xstudent = await _studentService.GetStudentByUser(user.Id);
            var student = await _studentService.GetWithIncludes(xstudent.Id);

            var model = new IndexViewModel();

            model.Name = student.User.Name;
            model.PaternalSurname = student.User.PaternalSurname;
            model.MaternalSurname = student.User.MaternalSurname;
            model.DNI = student.User.Dni;
            model.UserName = student.User.UserName;
            model.UserNameParameter = (String.IsNullOrEmpty(user.UserName)) ? "" : user.UserName;
            model.Career = student.Career.Name;
            model.CurrentAcademicYear = student.CurrentAcademicYear;
            model.Birthdate = student.User.BirthDate.ToLocalDateFormat();
            model.Age = (DateTime.UtcNow.Year - student.User.BirthDate.Year).ToString();
            model.Sex = student.User.Sex;
            model.CivilStatus = student.User.CivilStatus;
            model.Email = student.User.Email;
            model.OriginAddress = (student.StudentInformationId.HasValue) ? student.StudentInformation.OriginAddress : "";
            model.OriginPhoneNumber = (student.StudentInformationId.HasValue) ? student.StudentInformation.OriginPhoneNumber : "";
            model.CurrentAddress = student.User.Address;
            model.CurrentPhoneNumber = student.User.PhoneNumber;
            model.FullNameExternalPerson = (student.StudentInformationId.HasValue) ? student.StudentInformation.FullNameExternalPerson : "";
            model.AddressExternalPerson = (student.StudentInformationId.HasValue) ? student.StudentInformation.AddressExternalPerson : "";
            model.EmailExternalPerson = (student.StudentInformationId.HasValue) ? student.StudentInformation.EmailExternalPerson : "";
            model.PhoneExternalPerson = (student.StudentInformationId.HasValue) ? student.StudentInformation.PhoneExternalPerson : "";
            model.OriginSchool = (student.StudentInformationId.HasValue) ? student.StudentInformation.OriginSchool : "";
            model.OriginSchoolPlace = (student.StudentInformationId.HasValue) ? student.StudentInformation.OriginSchoolPlace : "";
            model.SchoolType = (student.StudentInformationId.HasValue) ? student.StudentInformation.SchoolType : byte.MinValue;
            model.UniversityPreparationId = (student.StudentInformationId.HasValue) ? student.StudentInformation.UniversityPreparationId : 0;

            model.CurrentLivingRuralArea = (student.StudentInformationId.HasValue) ? student.StudentInformation.CurrentLivingRuralArea : false;
            model.CurrentCommunity = (student.StudentInformationId.HasValue) ? student.StudentInformation.CurrentCommunity : "";
            model.CurrentPartiality = (student.StudentInformationId.HasValue) ? student.StudentInformation.CurrentPartiality : "";
            model.CurrentPopulatedCenter = (student.StudentInformationId.HasValue) ? student.StudentInformation.CurrentPopulatedCenter : "";

            model.LivingRuralAreaExternalPerson = (student.StudentInformationId.HasValue) ? student.StudentInformation.LivingRuralAreaExternalPerson : false;
            model.CommunityExternalPerson = (student.StudentInformationId.HasValue) ? student.StudentInformation.CommunityExternalPerson : "";
            model.PartialityExternalPerson = (student.StudentInformationId.HasValue) ? student.StudentInformation.PartialityExternalPerson : "";
            model.PopulatedCenterExternalPerson = (student.StudentInformationId.HasValue) ? student.StudentInformation.PopulatedCenterExternalPerson : "";



            model.YearCompletion = (student.StudentInformationId.HasValue) ? student.StudentInformation.YearCompletion : 0;
            model.ApplicationAttempts = (student.StudentInformationId.HasValue) ? student.StudentInformation.ApplicationAttempts : 0;
            model.StudyingOtherProfessionalSchool = (student.StudentInformationId.HasValue) ? student.StudentInformation.StudyingOtherProfessionalSchool : false;
            model.UniversityChoose = (student.StudentInformationId.HasValue) ? student.StudentInformation.UniversityChoose : byte.MinValue;
            model.ProfessionalSchoolChoose = (student.StudentInformationId.HasValue) ? student.StudentInformation.ProfessionalSchoolChoose : byte.MinValue;
            model.StudyingOtherUniversity = (student.StudentInformationId.HasValue) ? student.StudentInformation.StudyingOtherUniversity : false;
            model.Aymara = (student.StudentInformationId.HasValue) ? student.StudentInformation.Aymara : false;
            model.AymaraTalk = (student.StudentInformationId.HasValue) ? student.StudentInformation.AymaraTalk : false;
            model.AymaraRead = (student.StudentInformationId.HasValue) ? student.StudentInformation.AymaraRead : false;
            model.AymaraWrite = (student.StudentInformationId.HasValue) ? student.StudentInformation.AymaraWrite : false;
            model.Quechua = (student.StudentInformationId.HasValue) ? student.StudentInformation.Quechua : false;
            model.QuechuaTalk = (student.StudentInformationId.HasValue) ? student.StudentInformation.QuechuaTalk : false;
            model.QuechuaRead = (student.StudentInformationId.HasValue) ? student.StudentInformation.QuechuaRead : false;
            model.QuechuaWrite = (student.StudentInformationId.HasValue) ? student.StudentInformation.QuechuaWrite : false;
            model.English = (student.StudentInformationId.HasValue) ? student.StudentInformation.English : false;
            model.EnglishTalk = (student.StudentInformationId.HasValue) ? student.StudentInformation.EnglishTalk : false;
            model.EnglishRead = (student.StudentInformationId.HasValue) ? student.StudentInformation.EnglishRead : false;
            model.EnglishWrite = (student.StudentInformationId.HasValue) ? student.StudentInformation.EnglishWrite : false;
            model.German = (student.StudentInformationId.HasValue) ? student.StudentInformation.German : false;
            model.GermanTalk = (student.StudentInformationId.HasValue) ? student.StudentInformation.GermanTalk : false;
            model.GermanRead = (student.StudentInformationId.HasValue) ? student.StudentInformation.GermanRead : false;
            model.GermanWrite = (student.StudentInformationId.HasValue) ? student.StudentInformation.GermanWrite : false;
            model.French = (student.StudentInformationId.HasValue) ? student.StudentInformation.French : false;
            model.FrenchTalk = (student.StudentInformationId.HasValue) ? student.StudentInformation.FrenchTalk : false;
            model.FrenchRead = (student.StudentInformationId.HasValue) ? student.StudentInformation.FrenchRead : false;
            model.FrenchWrite = (student.StudentInformationId.HasValue) ? student.StudentInformation.FrenchWrite : false;
            model.Italian = (student.StudentInformationId.HasValue) ? student.StudentInformation.Italian : false;
            model.ItalianTalk = (student.StudentInformationId.HasValue) ? student.StudentInformation.ItalianTalk : false;
            model.ItalianRead = (student.StudentInformationId.HasValue) ? student.StudentInformation.ItalianRead : false;
            model.ItalianWrite = (student.StudentInformationId.HasValue) ? student.StudentInformation.ItalianWrite : false;
            model.Portuguese = (student.StudentInformationId.HasValue) ? student.StudentInformation.Portuguese : false;
            model.PortugueseTalk = (student.StudentInformationId.HasValue) ? student.StudentInformation.PortugueseTalk : false;
            model.PortugueseRead = (student.StudentInformationId.HasValue) ? student.StudentInformation.PortugueseRead : false;
            model.PortugueseWrite = (student.StudentInformationId.HasValue) ? student.StudentInformation.PortugueseWrite : false;



            model.PrincipalPerson = (student.StudentInformationId.HasValue) ? student.StudentInformation.PrincipalPerson : 0;
            model.EconomicMethodFatherTutor = (student.StudentInformationId.HasValue) ? student.StudentInformation.EconomicMethodFatherTutor : 0;
            model.DSectorFatherTutor = (student.StudentInformationId.HasValue) ? student.StudentInformation.DSectorFatherTutor : 0;
            model.DWorkConditionFatherTutor = (student.StudentInformationId.HasValue) ? student.StudentInformation.DWorkConditionFatherTutor : 0;
            model.DEspecificActivityFatherTutor = (student.StudentInformationId.HasValue) ? student.StudentInformation.DEspecificActivityFatherTutor : "";
            model.DBusyFatherTutor = (student.StudentInformationId.HasValue) ? student.StudentInformation.DBusyFatherTutor : 0;
            model.ISectorFatherTutor = (student.StudentInformationId.HasValue) ? student.StudentInformation.ISectorFatherTutor : 0;
            model.IWorkConditionFatherTutor = (student.StudentInformationId.HasValue) ? student.StudentInformation.IWorkConditionFatherTutor : 0;
            model.IEspecificActivityFatherTutor = (student.StudentInformationId.HasValue) ? student.StudentInformation.IEspecificActivityFatherTutor : "";
            model.EconomicMethodMother = (student.StudentInformationId.HasValue) ? student.StudentInformation.EconomicMethodMother : 0;
            model.DSectorMother = (student.StudentInformationId.HasValue) ? student.StudentInformation.DSectorMother : 0;
            model.DWorkConditionMother = (student.StudentInformationId.HasValue) ? student.StudentInformation.DWorkConditionMother : 0;
            model.DEspecificActivityMother = (student.StudentInformationId.HasValue) ? student.StudentInformation.DEspecificActivityMother : "";
            model.DBusyMother = (student.StudentInformationId.HasValue) ? student.StudentInformation.DBusyMother : 0;
            model.ISectorMother = (student.StudentInformationId.HasValue) ? student.StudentInformation.ISectorMother : 0;
            model.IWorkConditionMother = (student.StudentInformationId.HasValue) ? student.StudentInformation.IWorkConditionMother : 0;
            model.IEspecificActivityMother = (student.StudentInformationId.HasValue) ? student.StudentInformation.IEspecificActivityMother : "";
            model.EconomicExpensesFeeding = (student.StudentInformationId.HasValue) ? student.StudentInformation.EconomicExpensesFeeding : 0;
            model.EconomicExpensesBasicServices = (student.StudentInformationId.HasValue) ? student.StudentInformation.EconomicExpensesBasicServices : 0;
            model.EconomicExpensesEducation = (student.StudentInformationId.HasValue) ? student.StudentInformation.EconomicExpensesEducation : 0;
            model.EconomicExpensesOthers = (student.StudentInformationId.HasValue) ? student.StudentInformation.EconomicExpensesOthers : 0;
            model.FatherRemuneration = (student.StudentInformationId.HasValue) ? student.StudentInformation.FatherRemuneration : 0;
            model.MotherRemuneration = (student.StudentInformationId.HasValue) ? student.StudentInformation.MotherRemuneration : 0;
            model.StudentRemuneration = (student.StudentInformationId.HasValue) ? student.StudentInformation.StudentRemuneration : 0;
            model.OtherRemuneration = (student.StudentInformationId.HasValue) ? student.StudentInformation.OtherRemuneration : 0;
            model.TotalRemuneration = (student.StudentInformationId.HasValue) ? student.StudentInformation.TotalRemuneration : 0;
            model.StudentDependency = (student.StudentInformationId.HasValue) ? student.StudentInformation.StudentDependency : 0;
            model.StudentCoexistence = (student.StudentInformationId.HasValue) ? student.StudentInformation.StudentCoexistence : 0;
            model.FamilyRisk = (student.StudentInformationId.HasValue) ? student.StudentInformation.FamilyRisk : 0;
            model.StudentWorkDedication = (student.StudentInformationId.HasValue) ? student.StudentInformation.StudentWorkDedication : 0;
            model.StudentWorkDescription = (student.StudentInformationId.HasValue) ? student.StudentInformation.StudentWorkDescription : "";
            model.StudentWorkCondition = (student.StudentInformationId.HasValue) ? student.StudentInformation.StudentWorkCondition : 1;
            model.AuthorizeCheck = (student.StudentInformationId.HasValue) ? student.StudentInformation.AuthorizeCheck : false;
            model.AuthorizedPersonFullName = (student.StudentInformationId.HasValue) ? student.StudentInformation.AuthorizedPersonFullName : "";
            model.AuthorizedPersonAddress = (student.StudentInformationId.HasValue) ? student.StudentInformation.AuthorizedPersonAddress : "";
            model.AuthorizedPersonPhone = (student.StudentInformationId.HasValue) ? student.StudentInformation.AuthorizedPersonPhone : "";




            model.IsSick = (student.StudentInformationId.HasValue) ? student.StudentInformation.IsSick : byte.MinValue;
            model.TypeParentIllness = (student.StudentInformationId.HasValue) ? student.StudentInformation.TypeParentIllness : "";
            model.HaveInsurance = (student.StudentInformationId.HasValue) ? student.StudentInformation.HaveInsurance : byte.MinValue;
            model.InsuranceDescription = (student.StudentInformationId.HasValue) ? student.StudentInformation.InsuranceDescription : byte.MinValue;

            model.BreakfastHome = (student.StudentInformationId.HasValue) ? student.StudentInformation.BreakfastHome : false;
            model.BreakfastPension = (student.StudentInformationId.HasValue) ? student.StudentInformation.BreakfastPension : false;
            model.BreakfastRelativeHome = (student.StudentInformationId.HasValue) ? student.StudentInformation.BreakfastRelativeHome : false;
            model.BreakfastOther = (student.StudentInformationId.HasValue) ? student.StudentInformation.BreakfastOther : false;
            model.LunchHome = (student.StudentInformationId.HasValue) ? student.StudentInformation.LunchHome : false;
            model.LunchPension = (student.StudentInformationId.HasValue) ? student.StudentInformation.LunchPension : false;
            model.LunchRelativeHome = (student.StudentInformationId.HasValue) ? student.StudentInformation.LunchRelativeHome : false;
            model.LunchOther = (student.StudentInformationId.HasValue) ? student.StudentInformation.LunchOther : false;
            model.DinnerHome = (student.StudentInformationId.HasValue) ? student.StudentInformation.DinnerHome : false;
            model.DinnerPension = (student.StudentInformationId.HasValue) ? student.StudentInformation.DinnerPension : false;
            model.DinnerRelativeHome = (student.StudentInformationId.HasValue) ? student.StudentInformation.DinnerRelativeHome : false;
            model.DinnerOther = (student.StudentInformationId.HasValue) ? student.StudentInformation.DinnerOther : false;

            model.Tenure = (student.StudentInformationId.HasValue) ? student.StudentInformation.Tenure : byte.MinValue;
            model.ContructionType = (student.StudentInformationId.HasValue) ? student.StudentInformation.ContructionType : byte.MinValue;
            model.ZoneType = (student.StudentInformationId.HasValue) ? student.StudentInformation.ZoneType : byte.MinValue;
            model.BuildType = (student.StudentInformationId.HasValue) ? student.StudentInformation.BuildType : byte.MinValue;
            model.OtherTypeLivingPlace = (student.StudentInformationId.HasValue) ? student.StudentInformation.OtherTypeLivingPlace : "";
            model.NumberFloors = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberFloors : byte.MinValue;
            model.NumberRooms = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberRooms : byte.MinValue;
            model.NumberKitchen = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberKitchen : byte.MinValue;
            model.NumberBathroom = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberBathroom : byte.MinValue;
            model.NumberLivingRoom = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberLivingRoom : byte.MinValue;
            model.NumberDinningRoom = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberDinningRoom : byte.MinValue;
            model.Water = (student.StudentInformationId.HasValue) ? student.StudentInformation.Water : false;
            model.Drain = (student.StudentInformationId.HasValue) ? student.StudentInformation.Drain : false;
            model.LivingPlacePhone = (student.StudentInformationId.HasValue) ? student.StudentInformation.LivingPlacePhone : false;
            model.Light = (student.StudentInformationId.HasValue) ? student.StudentInformation.Light : false;
            model.Internet = (student.StudentInformationId.HasValue) ? student.StudentInformation.Internet : false;
            model.TV = (student.StudentInformationId.HasValue) ? student.StudentInformation.TV : false;
            model.HasPhone = (student.StudentInformationId.HasValue) ? student.StudentInformation.HasPhone : false;
            model.Radio = (student.StudentInformationId.HasValue) ? student.StudentInformation.Radio : false;
            model.Stereo = (student.StudentInformationId.HasValue) ? student.StudentInformation.Stereo : false;
            model.Iron = (student.StudentInformationId.HasValue) ? student.StudentInformation.Iron : false;
            model.EquipPhone = (student.StudentInformationId.HasValue) ? student.StudentInformation.EquipPhone : false;
            model.Laptop = (student.StudentInformationId.HasValue) ? student.StudentInformation.Laptop : false;
            model.Closet = (student.StudentInformationId.HasValue) ? student.StudentInformation.Closet : false;
            model.Fridge = (student.StudentInformationId.HasValue) ? student.StudentInformation.Fridge : false;
            model.PersonalLibrary = (student.StudentInformationId.HasValue) ? student.StudentInformation.PersonalLibrary : false;
            model.EquipComputer = (student.StudentInformationId.HasValue) ? student.StudentInformation.EquipComputer : false;



            model.Cohabitant = (student.StudentInformationId.HasValue) ? student.StudentInformation.Cohabitant : byte.MinValue;
            model.Tenure2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.Tenure2 : byte.MinValue;
            model.ContructionType2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.ContructionType2 : byte.MinValue;
            model.ZoneType2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.ZoneType2 : byte.MinValue;
            model.BuildType2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.BuildType2 : byte.MinValue;
            model.OtherTypeLivingPlace2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.OtherTypeLivingPlace2 : "";
            model.NumberFloors2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberFloors2 : byte.MinValue;
            model.NumberRooms2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberRooms2 : byte.MinValue;
            model.NumberKitchen2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberKitchen2 : byte.MinValue;
            model.NumberBathroom2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberBathroom2 : byte.MinValue;
            model.NumberLivingRoom2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberLivingRoom2 : byte.MinValue;
            model.NumberDinningRoom2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.NumberDinningRoom2 : byte.MinValue;
            model.Water2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.Water2 : false;
            model.Drain2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.Drain2 : false;
            model.LivingPlacePhone2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.LivingPlacePhone2 : false;
            model.Light2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.Light2 : false;
            model.Internet2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.Internet2 : false;
            model.TV2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.TV2 : false;
            model.HasPhone2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.HasPhone2 : false;
            model.Radio2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.Radio2 : false;
            model.Stereo2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.Stereo2 : false;
            model.Iron2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.Iron2 : false;
            model.EquipPhone2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.EquipPhone2 : false;
            model.Laptop2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.Laptop2 : false;
            model.Closet2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.Closet2 : false;
            model.Fridge2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.Fridge2 : false;
            model.PersonalLibrary2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.PersonalLibrary2 : false;
            model.EquipComputer2 = (student.StudentInformationId.HasValue) ? student.StudentInformation.EquipPhone2 : false;


            model.PlaceOriginDepartmentId = (student.StudentInformationId.HasValue) ? student.StudentInformation.PlaceOriginDistrict?.Province?.DepartmentId :
                    Guid.Empty;
            model.PlaceOriginProvinceId = (student.StudentInformationId.HasValue) ? student.StudentInformation?.PlaceOriginDistrict?.ProvinceId :
                Guid.Empty;
            model.PlaceOriginDistrictId = (student.StudentInformationId.HasValue) ? student.StudentInformation?.PlaceOriginDistrictId :
                Guid.Empty;

            model.CurrentDistrictId = student.User.DepartmentId.HasValue ? student.User.DistrictId : null;
            model.CurrentProvinceId = student.User.DepartmentId.HasValue ? student.User.ProvinceId : null;
            model.CurrentDepartmentId = student.User.DepartmentId.HasValue ? student.User.DepartmentId : null;

            model.OriginDistrictId = (student.StudentInformationId.HasValue) ? student.StudentInformation?.OriginDistrictId :
                Guid.Empty;
            model.OriginProvinceId = student.StudentInformationId.HasValue ? student.StudentInformation?.OriginDistrict?.ProvinceId :
                Guid.Empty;
            model.OriginDepartmentId = student.StudentInformationId.HasValue ? student.StudentInformation?.OriginDistrict?.Province?.DepartmentId :
                Guid.Empty;


            return View(model);
        }

        /// <summary>
        /// Guarda la informacion de la ficha socioeconomica
        /// </summary>
        /// <param name="model">Modelo que contiene los datos de la ficha socioeconomica</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("/ficha-socioeconomica/guardar/post")]
        public async Task<IActionResult> SaveAll(IndexViewModel model)
        {
            string studentId;
            if (String.IsNullOrEmpty(model.UserNameParameter))
            {
                studentId = _userManager.GetUserId(User);
            }
            else
            {
                var userRoute = await _userService.GetByUserName(model.UserNameParameter);
                studentId = userRoute.Id;
            }

            var studentInformation = new StudentInformation();
            var student = await _studentService.GetStudentIncludeInformationUser(studentId);
            if (!student.StudentInformationId.HasValue)
            {
                student.StudentInformation = studentInformation;
                await _studentService.Update(student);
            }

            //Ficha del estudiante 
            //datos personales                
            student.User.Sex = model.Sex;
            student.User.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.Birthdate);
            student.StudentInformation.Age = Convert.ToInt32(model.Age);

            student.StudentInformation.OriginAddress = model.OriginAddress;
            student.StudentInformation.OriginPhoneNumber = model.OriginPhoneNumber;
            if (model.OriginDistrictId.HasValue)
            {
                student.StudentInformation.OriginDistrictId = model.OriginDistrictId.Value;
            }
            student.User.Address = model.CurrentAddress;
            student.User.PhoneNumber = model.CurrentPhoneNumber;
            if (model.CurrentDistrictId.HasValue)
            {

                student.User.DistrictId = model.CurrentDistrictId.Value;
            }
            if (model.CurrentProvinceId.HasValue)
            {
                student.User.ProvinceId = model.CurrentProvinceId.Value;
            }
            if (model.CurrentDepartmentId.HasValue)
            {
                student.User.DepartmentId = model.CurrentDepartmentId.Value;

            }
            if (model.PlaceOriginDistrictId.HasValue)
            {
                student.StudentInformation.PlaceOriginDistrictId = model.PlaceOriginDistrictId.Value;

            }
            if (model.CurrentDepartmentId.HasValue)
            {
                student.User.DepartmentId = model.CurrentDepartmentId.Value;

            }
            if (model.CurrentDepartmentId.HasValue)
            {
                student.User.DepartmentId = model.CurrentDepartmentId.Value;

            }

            student.StudentInformation.FullNameExternalPerson = model.FullNameExternalPerson;
            student.StudentInformation.AddressExternalPerson = model.AddressExternalPerson;
            student.StudentInformation.EmailExternalPerson = model.EmailExternalPerson;
            student.StudentInformation.PhoneExternalPerson = model.PhoneExternalPerson;

            //

            student.StudentInformation.OriginSchool = model.OriginSchool;
            student.StudentInformation.OriginSchoolPlace = model.OriginSchoolPlace;
            student.StudentInformation.SchoolType = model.SchoolType;
            student.StudentInformation.UniversityPreparationId = model.UniversityPreparationId;

            student.StudentInformation.CurrentLivingRuralArea = model.CurrentLivingRuralArea;
            student.StudentInformation.CurrentCommunity = model.CurrentCommunity ?? "";
            student.StudentInformation.CurrentPartiality = model.CurrentPartiality ?? "";
            student.StudentInformation.CurrentPopulatedCenter = model.CurrentPopulatedCenter ?? "";

            student.StudentInformation.LivingRuralAreaExternalPerson = model.LivingRuralAreaExternalPerson;
            student.StudentInformation.CommunityExternalPerson = model.CommunityExternalPerson ?? "";
            student.StudentInformation.PartialityExternalPerson = model.PartialityExternalPerson ?? "";
            student.StudentInformation.PopulatedCenterExternalPerson = model.PopulatedCenterExternalPerson ?? "";



            student.StudentInformation.YearCompletion = model.YearCompletion;
            student.StudentInformation.ApplicationAttempts = model.ApplicationAttempts;
            student.StudentInformation.StudyingOtherProfessionalSchool = model.StudyingOtherProfessionalSchool;
            student.StudentInformation.UniversityChoose = model.UniversityChoose;
            student.StudentInformation.ProfessionalSchoolChoose = model.ProfessionalSchoolChoose;
            student.StudentInformation.StudyingOtherUniversity = model.StudyingOtherUniversity;
            student.StudentInformation.Aymara = model.Aymara;
            student.StudentInformation.AymaraTalk = model.AymaraTalk;
            student.StudentInformation.AymaraRead = model.AymaraRead;
            student.StudentInformation.AymaraWrite = model.AymaraWrite;
            student.StudentInformation.Quechua = model.Quechua;
            student.StudentInformation.QuechuaTalk = model.QuechuaTalk;
            student.StudentInformation.QuechuaRead = model.QuechuaRead;
            student.StudentInformation.QuechuaWrite = model.QuechuaWrite;
            student.StudentInformation.English = model.English;
            student.StudentInformation.EnglishTalk = model.EnglishTalk;
            student.StudentInformation.EnglishRead = model.EnglishRead;
            student.StudentInformation.EnglishWrite = model.EnglishWrite;
            student.StudentInformation.German = model.German;
            student.StudentInformation.GermanTalk = model.GermanTalk;
            student.StudentInformation.GermanRead = model.GermanRead;
            student.StudentInformation.GermanWrite = model.GermanWrite;
            student.StudentInformation.French = model.French;
            student.StudentInformation.FrenchTalk = model.FrenchTalk;
            student.StudentInformation.FrenchRead = model.FrenchRead;
            student.StudentInformation.FrenchWrite = model.FrenchWrite;
            student.StudentInformation.Italian = model.Italian;
            student.StudentInformation.ItalianTalk = model.ItalianTalk;
            student.StudentInformation.ItalianRead = model.ItalianRead;
            student.StudentInformation.ItalianWrite = model.ItalianWrite;
            student.StudentInformation.Portuguese = model.Portuguese;
            student.StudentInformation.PortugueseTalk = model.PortugueseTalk;
            student.StudentInformation.PortugueseRead = model.PortugueseRead;
            student.StudentInformation.PortugueseWrite = model.PortugueseWrite;


            //

            student.StudentInformation.PrincipalPerson = model.PrincipalPerson;
            student.StudentInformation.EconomicMethodFatherTutor = model.EconomicMethodFatherTutor;
            student.StudentInformation.DSectorFatherTutor = model.DSectorFatherTutor;
            student.StudentInformation.DWorkConditionFatherTutor = model.DWorkConditionFatherTutor;
            student.StudentInformation.DEspecificActivityFatherTutor = model.DEspecificActivityFatherTutor;
            student.StudentInformation.DBusyFatherTutor = model.DBusyFatherTutor;
            student.StudentInformation.ISectorFatherTutor = model.ISectorFatherTutor;
            student.StudentInformation.IWorkConditionFatherTutor = model.IWorkConditionFatherTutor;
            student.StudentInformation.IEspecificActivityFatherTutor = model.IEspecificActivityFatherTutor;
            student.StudentInformation.EconomicMethodMother = model.EconomicMethodMother;
            student.StudentInformation.DSectorMother = model.DSectorMother;
            student.StudentInformation.DWorkConditionMother = model.DWorkConditionMother;
            student.StudentInformation.DEspecificActivityMother = model.DEspecificActivityMother;
            student.StudentInformation.DBusyMother = model.DBusyMother;
            student.StudentInformation.ISectorMother = model.ISectorMother;
            student.StudentInformation.IWorkConditionMother = model.IWorkConditionMother;
            student.StudentInformation.IEspecificActivityMother = model.IEspecificActivityMother;
            student.StudentInformation.EconomicExpensesFeeding = model.EconomicExpensesFeeding;
            student.StudentInformation.EconomicExpensesBasicServices = model.EconomicExpensesBasicServices;
            student.StudentInformation.EconomicExpensesEducation = model.EconomicExpensesEducation;
            student.StudentInformation.EconomicExpensesOthers = model.EconomicExpensesOthers;
            student.StudentInformation.FatherRemuneration = model.FatherRemuneration;
            student.StudentInformation.MotherRemuneration = model.MotherRemuneration;
            student.StudentInformation.StudentRemuneration = model.StudentRemuneration;
            student.StudentInformation.OtherRemuneration = model.OtherRemuneration;
            student.StudentInformation.TotalRemuneration = model.TotalRemuneration;
            student.StudentInformation.StudentDependency = model.StudentDependency;
            student.StudentInformation.StudentCoexistence = model.StudentCoexistence;
            student.StudentInformation.FamilyRisk = model.FamilyRisk;
            student.StudentInformation.StudentWorkDedication = model.StudentWorkDedication;
            student.StudentInformation.StudentWorkDescription = model.StudentWorkDescription;
            student.StudentInformation.StudentWorkCondition = model.StudentWorkCondition;
            student.StudentInformation.AuthorizeCheck = model.AuthorizeCheck;
            student.StudentInformation.AuthorizedPersonFullName = model.AuthorizedPersonFullName;
            student.StudentInformation.AuthorizedPersonAddress = model.AuthorizedPersonAddress;
            student.StudentInformation.AuthorizedPersonPhone = model.AuthorizedPersonPhone;


            student.StudentInformation.IsSick = model.IsSick;
            student.StudentInformation.TypeParentIllness = model.TypeParentIllness;
            student.StudentInformation.HaveInsurance = model.HaveInsurance;
            student.StudentInformation.InsuranceDescription = model.InsuranceDescription;


            student.StudentInformation.BreakfastHome = model.BreakfastHome;
            student.StudentInformation.BreakfastPension = model.BreakfastPension;
            student.StudentInformation.BreakfastRelativeHome = model.BreakfastRelativeHome;
            student.StudentInformation.BreakfastOther = model.BreakfastOther;
            student.StudentInformation.LunchHome = model.LunchHome;
            student.StudentInformation.LunchPension = model.LunchPension;
            student.StudentInformation.LunchRelativeHome = model.LunchRelativeHome;
            student.StudentInformation.LunchOther = model.LunchOther;
            student.StudentInformation.DinnerHome = model.DinnerHome;
            student.StudentInformation.DinnerPension = model.DinnerPension;
            student.StudentInformation.DinnerRelativeHome = model.DinnerRelativeHome;
            student.StudentInformation.DinnerOther = model.DinnerOther;


            student.StudentInformation.Tenure = model.Tenure;
            student.StudentInformation.ContructionType = model.ContructionType;
            student.StudentInformation.ZoneType = model.ZoneType;
            student.StudentInformation.BuildType = model.BuildType;
            student.StudentInformation.OtherTypeLivingPlace = model.OtherTypeLivingPlace;
            student.StudentInformation.NumberFloors = model.NumberFloors;
            student.StudentInformation.NumberRooms = model.NumberRooms;
            student.StudentInformation.NumberKitchen = model.NumberKitchen;
            student.StudentInformation.NumberBathroom = model.NumberBathroom;
            student.StudentInformation.NumberLivingRoom = model.NumberLivingRoom;
            student.StudentInformation.NumberDinningRoom = model.NumberDinningRoom;
            student.StudentInformation.Water = model.Water;
            student.StudentInformation.Drain = model.Drain;
            student.StudentInformation.LivingPlacePhone = model.LivingPlacePhone;
            student.StudentInformation.Light = model.Light;
            student.StudentInformation.Internet = model.Internet;
            student.StudentInformation.TV = model.TV;
            student.StudentInformation.HasPhone = model.HasPhone;
            student.StudentInformation.Radio = model.Radio;
            student.StudentInformation.Stereo = model.Stereo;
            student.StudentInformation.Iron = model.Iron;
            student.StudentInformation.EquipPhone = model.EquipPhone;
            student.StudentInformation.Laptop = model.Laptop;
            student.StudentInformation.Closet = model.Closet;
            student.StudentInformation.Fridge = model.Fridge;
            student.StudentInformation.PersonalLibrary = model.PersonalLibrary;
            student.StudentInformation.EquipComputer = model.EquipComputer;



            student.StudentInformation.Cohabitant = model.Cohabitant;
            student.StudentInformation.Tenure2 = model.Tenure2;
            student.StudentInformation.ContructionType2 = model.ContructionType2;
            student.StudentInformation.ZoneType2 = model.ZoneType2;
            student.StudentInformation.BuildType2 = model.BuildType2;
            student.StudentInformation.OtherTypeLivingPlace2 = model.OtherTypeLivingPlace2;
            student.StudentInformation.NumberFloors2 = model.NumberFloors2;
            student.StudentInformation.NumberRooms2 = model.NumberRooms2;
            student.StudentInformation.NumberKitchen2 = model.NumberKitchen2;
            student.StudentInformation.NumberBathroom2 = model.NumberBathroom2;
            student.StudentInformation.NumberLivingRoom2 = model.NumberLivingRoom2;
            student.StudentInformation.NumberDinningRoom2 = model.NumberDinningRoom2;
            student.StudentInformation.Water2 = model.Water2;
            student.StudentInformation.Drain2 = model.Drain2;
            student.StudentInformation.LivingPlacePhone2 = model.LivingPlacePhone2;
            student.StudentInformation.Light2 = model.Light2;
            student.StudentInformation.Internet2 = model.Internet2;
            student.StudentInformation.TV2 = model.TV2;
            student.StudentInformation.HasPhone2 = model.HasPhone2;
            student.StudentInformation.Radio2 = model.Radio2;
            student.StudentInformation.Stereo2 = model.Stereo2;
            student.StudentInformation.Iron2 = model.Iron2;
            student.StudentInformation.EquipPhone2 = model.EquipPhone2;
            student.StudentInformation.Laptop2 = model.Laptop2;
            student.StudentInformation.Closet2 = model.Closet2;
            student.StudentInformation.Fridge2 = model.Fridge2;
            student.StudentInformation.PersonalLibrary2 = model.PersonalLibrary2;
            student.StudentInformation.EquipComputer2 = model.EquipPhone2;

            await _studentService.Update(student);

            return Ok(new { StudentId = student.Id });
        }


        /// <summary>
        /// Obtiene la informacion familiar de la ficha socioeconomica por estudiante
        /// </summary>
        /// <param name="UserNameParameter">Usuario</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("/ficha-socioeconomica/studentfamily")]
        [HttpGet("/ficha-socioeconomica/studentfamily/{UserNameParameter}")]
        public async Task<IActionResult> GetStudentFamilybyStudentInformation(string UserNameParameter)
        {
            if (string.IsNullOrEmpty(UserNameParameter))
            {
                UserNameParameter = _userManager.GetUserName(User);
            }
            var student = await _studentService.GetStudentByUserName(UserNameParameter);
            var result = (await _studentFamilyService.GetStudentFamilyByStudentId(student.Id))
                .Select(X => new
                {
                    id = X.Id,
                    name = X.Name,
                    paternalname = X.PaternalName,
                    maternalname = X.MaternalName,
                    birthday = X.Birthday.ToLocalDateFormat(),
                    relationship = ConstantHelpers.STUDENT_FAMILY.RELATIONSHIPS.TYPE.Where(x => x.Key == X.RelationshipInt).FirstOrDefault().Value,
                    civilstatus = ConstantHelpers.CIVIL_STATUS.VALUES.Where(x => x.Key == X.CivilStatusInt).FirstOrDefault().Value,
                    degreeinstruction = ConstantHelpers.STUDENT_FAMILY.CERTIFICATES.TYPE.Where(x => x.Key == X.DegreeInstructionInt).FirstOrDefault().Value,
                    certificated = X.Certificated,
                    occupation = X.Occupation,
                    workcenter = X.WorkCenter,
                    location = X.Location,
                    isSick = X.IsSick,
                    diseaseType = X.DiseaseType,
                    surgicalIntervention = X.SurgicalIntervention
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Elimina la información familiar del estudiante
        /// </summary>
        /// <param name="Id">Identificador del registro de la informacion familiar del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("/ficha-socioeconomica/eliminar/studentFamily/{Id}")]
        public async Task<IActionResult> DeleteStudentFamily(Guid Id)
        {
            var result = await _studentFamilyService.GetStudentFamilyById(Id);
            await _studentFamilyService.DeleteStudentFamily(result);
            return Ok();
        }

        /// <summary>
        /// Agrega la información familiar del estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion familiar del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("/ficha-socioeconomica/agregar/studentFamily")]
        public async Task<IActionResult> AddStudentFamily(StudentFamilyViewModel model)
        {
            var student = await _studentService.GetStudentByUserName(model.UserNameParameter);

            if (!ModelState.IsValid) return BadRequest();
            var result = new StudentFamily
            {
                StudentId = student.Id,
                Name = model.Name,
                PaternalName = model.PaternalName,
                MaternalName = model.MaternalName,
                Birthday = ConvertHelpers.DatepickerToUtcDateTime(model.Birthday),
                RelationshipInt = model.RelationshipInt,
                CivilStatusInt = model.CivilStatusInt,
                DegreeInstructionInt = model.DegreeInstructionInt,
                Certificated = model.Certificated,
                Occupation = model.Occupation,
                WorkCenter = model.WorkCenter,
                Location = model.Location,
                Community = model.Community,
                Partiality = model.Partiality,
                PopulatedCenter = model.PopulatedCenter,
                SecondOccupation = model.SecondOccupation,
                LivingRuralArea = model.LivingRuralArea

            };

            await _studentFamilyService.InsertStudentFamily(result);
            return Ok();
        }

        /// <summary>
        /// Edita la información familiar del estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion familiar del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("/ficha-socioeconomica/editar/studentFamily")]
        public async Task<IActionResult> EditStudentFamily(StudentFamilyViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            var studentFamily = await _studentFamilyService.GetStudentFamilyByUsername(model.UserNameParameter);

            studentFamily.Name = model.Name;
            studentFamily.PaternalName = model.PaternalName;
            studentFamily.MaternalName = model.MaternalName;
            studentFamily.Birthday = ConvertHelpers.DatepickerToUtcDateTime(model.Birthday);
            studentFamily.RelationshipInt = model.RelationshipInt;
            studentFamily.CivilStatusInt = model.CivilStatusInt;
            studentFamily.DegreeInstructionInt = model.DegreeInstructionInt;
            studentFamily.Certificated = model.Certificated;
            studentFamily.Occupation = model.Occupation;
            studentFamily.WorkCenter = model.WorkCenter;
            studentFamily.Location = model.Location;
            studentFamily.Community = model.Community;
            studentFamily.Partiality = model.Partiality;
            studentFamily.PopulatedCenter = model.PopulatedCenter;
            studentFamily.SecondOccupation = model.SecondOccupation;
            studentFamily.LivingRuralArea = model.LivingRuralArea;           

            await _studentFamilyService.UpdateStudentFamily(studentFamily);
            return Ok();
        }

        /// <summary>
        /// Agrega la información de salud familiar del estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion familiar del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("/ficha-socioeconomica/editar/studentFamilyHealth")]
        public async Task<IActionResult> EditStudentFamilyHealth(StudentFamilyViewModel model)
        {
            var studentFamily = await _studentFamilyService.GetStudentFamilyById(model.Id);

            studentFamily.IsSick = model.IsSick2;
            studentFamily.SurgicalIntervention = model.SurgicalIntervention2;
            studentFamily.DiseaseType = model.DiseaseType;

            await _studentFamilyService.UpdateStudentFamily(studentFamily);

            return Ok();
        }

        /// <summary>
        /// Obtiene la informacion familiar del estudiante-familia
        /// </summary>
        /// <param name="Id">Identificador del estudiannte-familia</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("/ficha-socioeconomica/studentfamily/get/{Id}")]
        public async Task<IActionResult> GetStudentFamily(Guid Id)
        {
            var result = await _studentFamilyService.GetStudentFamilySelectById(Id);

            return Ok(result);

        }

        /// <summary>
        /// Obtiene un reporte de la ficha socioeconomica del estudiante
        /// </summary>
        /// <param name="StudentId">Identificador del estudiante</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("imprimir/{StudentId}")]
        public async Task<IActionResult> ProofSocioEconomicRecord(Guid StudentId)
        {
            var student = await _studentService.GetStudentIncludeInformationGeoCareer2(StudentId);
            var term = await _termService.GetActiveTerm();

            var model = new ProofSocioEconomicRecord()
            {
                DateInform = DateTime.UtcNow.ToString("dddd dd 'de' MMMM, yyyy", new CultureInfo("es-ES")),
                Faculty = student.Career.Faculty.Name.ToUpper(),
                Career = student.Career.Name.ToUpper(),
                FullName = student.User.FullName.ToUpper(),
                Modality = student.AdmissionType.Name.ToUpper(),
                TermName = term.Name.ToUpper(),
                UserName = student.User.UserName.ToUpper()

            };
            var viewToString = "";
            var cssPath = "";
            viewToString = await _viewRenderService.RenderToStringAsync("/Views/StudentInformation/ProofSocioEconomicRecord.cshtml", model);
            cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/recordofenrollment.css");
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
            //HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename= constancia-{model.UserName}.pdf";
            //return File(fileByte, "application/octet-stream");
            return File(fileByte, "application/pdf", "constancia.pdf");
        }
    }
}
