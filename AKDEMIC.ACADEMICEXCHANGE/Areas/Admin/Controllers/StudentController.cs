using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.StudentViewModels;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ConstantHelpers = AKDEMIC.CORE.Helpers.ConstantHelpers;
using ConvertHelpers = AKDEMIC.CORE.Helpers.ConvertHelpers;
using System.Collections.Generic;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;

namespace AKDEMIC.INTRANET.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR)]
    [Area("Admin")]
    [Route("admin/alumnos")]
    public class StudentController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IStudentService _studentService;
        private readonly ITermService _termService;
        private readonly IAcademicAgreementService _academicAgreementService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly ICurriculumService _curriculumService;
        public StudentController(IUserService userService,
            UserManager<ApplicationUser> userManager,
            IStudentService studentService,
            IDataTablesService dataTablesService,
            ITermService termService,
            IAcademicAgreementService academicAgreementService,
             IAdmissionTypeService admissionTypeService,
             ICurriculumService curriculumService,
            IOptions<CloudStorageCredentials> storageCredentials) : base(userManager, userService, dataTablesService)
        {
            _storageCredentials = storageCredentials;
            _studentService = studentService;
            _termService = termService;
            _admissionTypeService = admissionTypeService;
            _academicAgreementService=academicAgreementService;
            _curriculumService = curriculumService;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? facultyId = null, Guid? careerId = null, Guid? programId = null, string search = null)
        {
            var sentParameters = GetSentParameters();
            var result = await _studentService.GetAgreementStudentsDatatable(sentParameters, search, facultyId, careerId, academicProgramId: programId);
            return Ok(result);
        }

        #region --- JSON ---
       

        [Route("{id}/carrera/get")]
        public async Task<IActionResult> GetStudentCareer(Guid id)
        {
            var student = await _studentService.Get(id);
            var result = new
            {
                id = student.Career.Id,
                name = student.Career.Name
            };


            return Ok(result);
        }
        #endregion

        #region --- ACTIONS ---

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [Route("agregar")]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(StudentViewModel model)
        {
            var ids = ModelState.Where(x => x.Key.Equals("Id"));
            foreach (var item in ids)
            {
                ModelState[item.Key].Errors.Clear();
                ModelState[item.Key].ValidationState = ModelValidationState.Valid;
            }
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate) > DateTime.UtcNow)
                return BadRequest("La Fecha de Nacimiento ingresada no es válida.");

            if (string.IsNullOrEmpty(model.Password))
                ModelState.AddModelError(nameof(model.Password), "La contraseña es obligatoria.");
            else if (model.Password.Length < 6)
                ModelState.AddModelError(nameof(model.Password), "La contraseña debe tener 6 caracteres como mínimo.");
            else
            {
                var passwordValidator = new PasswordValidator<ApplicationUser>();
                var passwordIsValid = passwordValidator.ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                if (!passwordIsValid)
                    ModelState.AddModelError(nameof(model.Password), "La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
            }

            var anotherUserName = await _userService.GetByUserName(model.UserName);
            if (anotherUserName != null)
                ModelState.AddModelError(nameof(model.UserName), "El usuario especificado ya se encuentra registrado.");

            var anotherEmail = await _userService.GetByEmail(model.Email);
            if (anotherEmail != null)
                ModelState.AddModelError(nameof(model.Email), "El correo electrónico especificado ya se encuentra registrado.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new ApplicationUser();

            FillApplicationUser(ref user, model);
            await _userService.Insert(user);

            // Update user roles
            await _userManager.AddToRolesAsync(user, new List<string>() { ConstantHelpers.ROLES.STUDENTS });

            // Upload Picture
            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(user.Picture))
                    await storage.TryDelete(user.Picture, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);

                user.Picture = await storage.UploadFile(model.Picture.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE,
                    Path.GetExtension(model.Picture.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.INTRANET);
            }

            await _userService.Update(user);
            //SendConfirmationEmail(user);
            var term = await _termService.GetActiveTerm();

            var qry = await _academicAgreementService.Get(model.SelectedAcademicAgreement.Value);
            var admType = await _admissionTypeService.GetAdmissionTypeById(qry.AdmissionTypeId);
            var curriculum = await _curriculumService.GetActiveByCareer(model.SelectedCareer);
            await _studentService.Insert(new Student
            {
                UserId  = user.Id,
                AdmissionTermId = term.Id,
                AdmissionTypeId=admType.Id,
                CareerId = model.SelectedCareer,
                AcademicProgramId = model.SelectedAcademicProgram,
                AcademicAgreementId = model.SelectedAcademicAgreement,
                CurriculumId = curriculum.Id,                
            });

            return Ok();
        }

        [Route("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            if (id == Guid.Empty)
                throw new ApplicationException($"No se pudo encontrar el usuario con el id {id}.");
            var student = await _studentService.GetStudentWithCareerAndUser(id);
            var model = new StudentViewModel()
            {
                Id = student.Id,
                Email = student.User.Email,
                PhoneNumber = student.User.PhoneNumber,
                UserName = student.User.UserName,
                PaternalSurname = student.User.PaternalSurname,
                MaternalSurname = student.User.MaternalSurname,
                Name = student.User.Name,
                Address = student.User.Address,
                Dni = student.User.Dni,
                PictureUrl = student.User.Picture,
                Sex = student.User.Sex,
                BirthDate = student.User.BirthDate.ToLocalDateFormat(),
                FacultyId = student.Career.FacultyId,
                SelectedCareer = student.CareerId,
                SelectedAcademicProgram = student.AcademicProgramId,
                SelectedAcademicAgreement = student.AcademicAgreementId
            };

            return View(model);
        }

        [Route("editar/{id}")]
        [HttpPost]
        public async Task<IActionResult> Edit(StudentViewModel model, Guid id)
        {
            var ids = ModelState.Where(x => x.Key.Equals("Name") || x.Key.Equals("MaternalSurname") || x.Key.Equals("PaternalSurname") || x.Key.Equals("UserName"));
            foreach (var item in ids)
            {
                ModelState[item.Key].Errors.Clear();
                ModelState[item.Key].ValidationState = ModelValidationState.Valid;
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate) > DateTime.UtcNow)
                return BadRequest("La Fecha de Nacimiento ingresada no es válida.");

            var passwordIsValid = false;

            if (!string.IsNullOrEmpty(model.Password))
            {
                if (model.Password.Length < 6)
                    ModelState.AddModelError(nameof(model.Password), "La contraseña debe tener 6 caracteres como mínimo.");
                else
                {
                    var passwordValidator = new PasswordValidator<ApplicationUser>();
                    passwordIsValid = passwordValidator
                        .ValidateAsync(_userManager, new ApplicationUser(), model.Password).Result.Succeeded;
                    if (!passwordIsValid)
                        ModelState.AddModelError(nameof(model.Password),
                            "La contraseña debe contener al menos 1 letra mayúscula, 1 letra minúscula, 1 dígito y un caracter no alfanumérico.");
                }
            }

            var student = await _studentService.Get(model.Id);
            var user = await _userService.Get(student.UserId);

            var studentUsername = await _userService.GetByUserName(user.UserName);
            if (studentUsername != null && studentUsername.Id != user.Id)
                ModelState.AddModelError(nameof(user.UserName), "El usuario especificado ya se encuentra registrado.");

            var studentEmail = await _userService.GetByEmail(model.Email);
            if (studentEmail != null && studentEmail.Id != user.Id)
                ModelState.AddModelError(nameof(model.Email), "El correo electrónico especificado ya se encuentra registrado.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            user.Email = model.Email;
            user.NormalizedEmail = model.Email.ToUpper();
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;
            user.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate);
            user.Sex = model.Sex;
            user.Dni = model.Dni;

            if (passwordIsValid)
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);

            student.UserId = user.Id;
            student.CareerId = student.CareerId;
            student.AcademicProgramId = student.AcademicProgramId;
            student.AcademicAgreementId = student.AcademicAgreementId;
            // Upload Picture
            if (model.Picture != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                if (!string.IsNullOrEmpty(user.Picture))
                    await storage.TryDelete(user.Picture, ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);

                user.Picture = await storage.UploadFile(model.Picture.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE,
                    Path.GetExtension(model.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.INTRANET);
            }

            await _userService.Update(user);
            return Ok();
        }

        private void FillApplicationUser(ref ApplicationUser user, StudentViewModel model)
        {
            user.Email = model.Email;
            user.NormalizedEmail = model.Email.ToUpper();
            user.PhoneNumber = model.PhoneNumber;
            user.UserName = model.UserName;
            //user.NormalizedUserName = model.UserName.ToUpper();
            user.Name =model.Name;
            user.FullName =$"{model.Name} {model.PaternalSurname} {model.MaternalSurname}";
            user.MaternalSurname = model.MaternalSurname;
            user.PaternalSurname = model.PaternalSurname;
            user.Address = model.Address;
            user.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate);
            user.Sex = model.Sex;
            user.Dni = model.Dni;
        }
        #endregion
    }
}
