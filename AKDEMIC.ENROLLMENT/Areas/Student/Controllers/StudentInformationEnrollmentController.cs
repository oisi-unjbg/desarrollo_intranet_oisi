using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENROLLMENT.ViewModels.StudentInformationViewModels;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Student.Controllers
{
    [Authorize]
    [Area("Student")]
    [Route("ficha-socioeconomica-matricula")]
    public class StudentInformationEnrollmentController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IStudentService _studentService;
        private readonly IStudentFamilyService _studentFamilyService;
        public StudentInformationEnrollmentController(UserManager<ApplicationUser> userManager,
            IUserService userService,
            IStudentService studentService,
            IStudentFamilyService studentFamilyService) : base(userManager)
        {
            _userService = userService;
            _studentFamilyService = studentFamilyService;
            _studentService = studentService;
        }
        /// <summary>
        /// Vista inicial del formulario de la ficha socioeconómica a ser llenada por primera vez por el estudiante
        /// </summary>
        /// <param name="username">Código de usuario del estudiante</param>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index(string username)
        {
            string userId;
            if (string.IsNullOrEmpty(username))
            {
                userId = _userManager.GetUserId(User);
            }
            else
            {
                var userRoute = await _userService.GetByUserName(username);

                if (userRoute == null)
                {
                    return BadRequest($"No se encontro un estudiante para el código {username}");
                }
                else
                {
                    userId = userRoute.Id;
                }

            }

            var query = _studentService.GetStudentIncludeInformationGeoCareer(userId);
            var SearchStudent = query.FirstOrDefault();

            try
            {
                var data = await query.Select(s => new IndexViewModel
                {
                    UserNameParameter = (String.IsNullOrEmpty(username)) ? "" : username,
                    CurrentAddress = s.User.Address,
                    Name = s.User.Name,
                    CurrentAcademicYear = s.CurrentAcademicYear,
                    PaternalSurname = s.User.PaternalSurname,
                    MaternalSurname = s.User.MaternalSurname,
                    CivilStatus = s.User.CivilStatus,
                    DNI = s.User.Dni,
                    UserName = s.User.UserName,
                    Career = s.Career.Name,
                    Birthdate = s.User.BirthDate.ToLocalDateFormat(),
                    Sex = s.User.Sex,
                    Email = s.User.Email

                }).FirstOrDefaultAsync();

                return View(data);
            }
            catch (Exception)
            {
                throw;
            }
        }
        /// <summary>
        /// Método para guardar los datos completos de la ficha socioeconómica
        /// </summary>
        /// <param name="model">Objeto con la información del estudiante</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("guardar/post")]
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
            var studentInformation = new StudentInformation() { };
            var student = await _studentService.GetStudentIdString(studentId);
            student.StudentInformation = studentInformation;
            await _studentService.Update(student);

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
            student.StudentInformation.FullNameExternalPerson = model.FullNameExternalPerson;
            student.StudentInformation.AddressExternalPerson = model.AddressExternalPerson;
            student.StudentInformation.EmailExternalPerson = model.EmailExternalPerson;
            student.StudentInformation.PhoneExternalPerson = model.PhoneExternalPerson;

            //

            student.StudentInformation.OriginSchool = model.OriginSchool;
            student.StudentInformation.OriginSchoolPlace = model.OriginSchoolPlace;
            student.StudentInformation.SchoolType = model.SchoolType;
            student.StudentInformation.UniversityPreparationId = model.UniversityPreparationId;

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


            //FAMILIA DEL ALUMNO 
            var lstFamilia = JsonConvert.DeserializeObject<IEnumerable<StudentFamilyViewModel>>(model.List);

            foreach (var temp in lstFamilia.ToList())
            {
                var studentFamily = new StudentFamily
                {
                    StudentId = student.Id,
                    Name = temp.Name,
                    PaternalName = temp.PaternalName,
                    MaternalName = temp.MaternalName,
                    Birthday = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(temp.Birthday),
                    RelationshipInt = temp.RelationshipInt,
                    CivilStatusInt = temp.CivilStatusInt,
                    DegreeInstructionInt = temp.DegreeInstructionInt,
                    Certificated = temp.Certificated,
                    Occupation = temp.Occupation,
                    WorkCenter = temp.WorkCenter,
                    Location = temp.Location
                };
                await _studentFamilyService.AddAsync(studentFamily);
            }
            await _studentService.Update(student);

            return Ok();
        }
        /// <summary>
        /// Retorna la lista de familiares del estudiante
        /// </summary>
        /// <param name="IdStudentInformation">Id de la información del estudiante</param>
        /// <returns>Lista de familiares</returns>
        [HttpGet("studentfamily/{IdStudentInformation}")]
        public async Task<IActionResult> GetStudentFamilybyStudentInformation(Guid IdStudentInformation)
        {
            var student = await _studentService.GetStudentByStudentInformationId(IdStudentInformation);
            var result = await _studentFamilyService.GetStudentFamilyByStudentIdSelect(student.Id);


            return Ok(result);
        }
        /// <summary>
        /// Método para eliminar un familiar del estudiante
        /// </summary>
        /// <param name="Id">Id del familiar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar/studentFamily/{Id}")]
        public async Task<IActionResult> DeleteStudentFamily(Guid Id)
        {
            var result = await _studentFamilyService.GetStudentFamilyById(Id);
            await _studentFamilyService.DeleteStudentFamily(result);
            return Ok();
        }
        /// <summary>
        /// Método para agregar un nuevo familiar del estudiante
        /// </summary>
        /// <param name="model">Parámetros del familiar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("agregar/studentFamily")]
        public async Task<IActionResult> AddStudentFamily(StudentFamilyViewModel model)
        {
            var student = await _studentService.GetStudentByStudentInformationId(model.Id);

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
                Location = model.Location
            };

            await _studentFamilyService.InsertStudentFamily(result);
            return Ok();
        }
        /// <summary>
        /// Método para actualizar la información de un familiar del estudiante
        /// </summary>
        /// <param name="model">Parámetros actualizados del familiar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/studentFamily")]
        public async Task<IActionResult> EditStudentFamily(StudentFamilyViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            var studentFamily = await _studentFamilyService.GetStudentFamilyByStudentInformationInclude(model.Id);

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

            await _studentFamilyService.UpdateStudentFamily(studentFamily);
            return Ok();
        }
        /// <summary>
        /// Método para actualizar los datos de salud del familiar
        /// </summary>
        /// <param name="model">Parámetros de salud del familiar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/studentFamilyHealth")]
        public async Task<IActionResult> EditStudentFamilyHealth(StudentFamilyViewModel model)
        {
            var studentFamily = await _studentFamilyService.GetStudentFamilyByStudentInformationInclude(model.Id);

            studentFamily.IsSick = model.IsSick2;
            studentFamily.SurgicalIntervention = model.SurgicalIntervention2;
            studentFamily.DiseaseType = model.DiseaseType;

            await _studentFamilyService.UpdateStudentFamily(studentFamily);
            return Ok();
        }
        /// <summary>
        /// Retorna la información detallada de un familiar
        /// </summary>
        /// <param name="Id">Id del familiar</param>
        /// <returns>Información del familiar</returns>
        [HttpGet("studentfamily/get/{Id}")]
        public async Task<IActionResult> GetStudentFamily(Guid Id)
        {
            var result = await _studentFamilyService.GetStudentFamilySelecByIdInformation(Id);

            return Ok(result);

        }
    }


}
