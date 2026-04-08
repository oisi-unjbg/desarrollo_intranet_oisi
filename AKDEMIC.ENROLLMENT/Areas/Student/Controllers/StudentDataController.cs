using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.ENTITIES.Models.Intranet;

namespace AKDEMIC.ENROLLMENT.Areas.Student.Controllers
{
    [AllowAnonymous]
    [Area("Student")]
    [Route("ficha-datos")]
    public class StudentDataController : BaseController
    {

        public IConverter _dinkConverter { get; }
        private readonly IStudentService _studentService;

        public StudentDataController(UserManager<ApplicationUser> userManager,
            IConverter dinkConverter,
            IStudentService studentService) : base(userManager)
        {
            _dinkConverter = dinkConverter;

            _studentService = studentService;
        }
        /// <summary>
        /// Vista inicial de la ficha de datos del estudiante, permite actualizar datos básicos del estudiante como dirección y datos de contacto
        /// </summary>
        /// <returns>Index del controlador</returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var query = _studentService.GetStudentIncludeInformationGeo(userId);
            var SearchStudent = query.FirstOrDefault();

            try
            {
                var data = await query.Select(s => new Models.StudentDataViewModels.IndexViewModel
                {
                    Name = s.User.Name,
                    PaternalSurname = s.User.PaternalSurname,
                    MaternalSurname = s.User.MaternalSurname,
                    DNI = s.User.Dni,
                    UserName = s.User.UserName,
                    Career = s.Career.Name,
                    CurrentAcademicYear = s.CurrentAcademicYear,
                    Birthdate = s.User.BirthDate.ToLocalDateFormat(),
                    Age = (s.StudentInformationId.HasValue) ? s.StudentInformation.Age.ToString() : "",
                    Sex = s.User.Sex,
                    CivilStatus = s.User.CivilStatus,
                    Email = s.User.Email,
                    OriginAddress = (s.StudentInformationId.HasValue) ? s.StudentInformation.OriginAddress : "",
                    OriginPhoneNumber = (s.StudentInformationId.HasValue) ? s.StudentInformation.OriginPhoneNumber : "",
                    CurrentAddress = s.User.Address,
                    CurrentPhoneNumber = s.User.PhoneNumber,
                    FullNameExternalPerson = (s.StudentInformationId.HasValue) ? s.StudentInformation.FullNameExternalPerson : "",
                    AddressExternalPerson = (s.StudentInformationId.HasValue) ? s.StudentInformation.AddressExternalPerson : "",
                    EmailExternalPerson = (s.StudentInformationId.HasValue) ? s.StudentInformation.EmailExternalPerson : "",
                    PhoneExternalPerson = (s.StudentInformationId.HasValue) ? s.StudentInformation.PhoneExternalPerson : "",
                    PlaceOriginDepartmentId = (s.StudentInformationId.HasValue) ? s.StudentInformation.PlaceOriginDistrict.Province.DepartmentId : Guid.Empty,
                    PlaceOriginProvinceId = (s.StudentInformationId.HasValue) ? s.StudentInformation.PlaceOriginDistrict.ProvinceId : Guid.Empty,
                    PlaceOriginDistrictId = (s.StudentInformationId.HasValue) ? s.StudentInformation.PlaceOriginDistrictId : Guid.Empty,
                    CurrentDistrictId = s.User.DepartmentId.HasValue ? s.User.DistrictId : null,
                    CurrentProvinceId = s.User.DepartmentId.HasValue ? s.User.ProvinceId : null,
                    CurrentDepartmentId = s.User.DepartmentId.HasValue ? s.User.DepartmentId : null,
                    OriginDistrictId = (s.StudentInformationId.HasValue) ? s.StudentInformation.OriginDistrictId : Guid.Empty,
                    OriginProvinceId = s.StudentInformationId.HasValue ? s.StudentInformation.OriginDistrict.ProvinceId : Guid.Empty,
                    OriginDepartmentId = s.StudentInformationId.HasValue ? s.StudentInformation.OriginDistrict.Province.DepartmentId : Guid.Empty,
                }).FirstOrDefaultAsync();

                return View(data);
            }
            catch (Exception)
            {
                throw;
            }
        }
        /// <summary>
        /// Método para guardar los datos actualizados ingresados por el estudiante
        /// </summary>
        /// <param name="model">Parámetros actualizados del estudiante</param>
        /// <returns>Id del estudiante</returns>
        [HttpPost("guardar/post")]
        public async Task<IActionResult> SaveAll(Models.StudentDataViewModels.IndexViewModel model)
        {
            string studentId;
            studentId = _userManager.GetUserId(User);

            var studentInformation = new StudentInformation();
            var student = await _studentService.GetStudentIncludeInformationUser(studentId);
            if (!student.StudentInformationId.HasValue)
            {
                student.StudentInformation = studentInformation;
                await _studentService.Update(student);
            }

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

            await _studentService.Update(student);

            return Ok(new { StudentId = student.Id });
        }
    }
}
