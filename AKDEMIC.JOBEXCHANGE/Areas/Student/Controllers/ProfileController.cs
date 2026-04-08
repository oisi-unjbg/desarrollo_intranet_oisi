using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.Profile;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Implementations;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.Profile.AbilityStudentViewModel;
using static AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.Profile.LanguageStudentViewModel;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("estudiante/perfil")]
    public class ProfileController : BaseController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IStudentService _studentService;
        private readonly IStudentAcademicEducationService _studentAcademicEducationService;
        private readonly IStudentComplementaryStudyService _studentComplementaryStudyService;
        private readonly IRegistryPatternService _registryPatternService;
        private readonly IStudentCertificateService _studentCertificateService;
        private readonly IStudentAbilityService _studentAbilityService;
        private readonly IStudentLanguageService _studentLanguageService;
        private readonly ILanguageService _languageService;
        private readonly IAbilityService _abilityService;
        private readonly IAcademicSummariesService _academicSummariesService;
        


        public ProfileController(
            IStudentService studentService,
            IUserService userService,
            IStudentAcademicEducationService studentAcademicEducationService,
            IStudentComplementaryStudyService studentComplementaryStudyService,
            IRegistryPatternService registryPatternService,
            
            IStudentCertificateService studentCertificateService,
            IStudentAbilityService studentAbilityService,
            IStudentLanguageService studentLanguageService,
            ILanguageService languageService,
            IAbilityService abilityService,
            IAcademicSummariesService academicSummariesService,

            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials
        ) : base(userManager, userService)
        {
            _hostingEnvironment = hostingEnvironment;
            _storageCredentials = storageCredentials;
            _studentService = studentService;
            _studentAcademicEducationService = studentAcademicEducationService;
            _studentComplementaryStudyService = studentComplementaryStudyService;
            _registryPatternService = registryPatternService;
            _studentCertificateService = studentCertificateService;
            _studentAbilityService = studentAbilityService;
            _studentLanguageService = studentLanguageService;
            _languageService = languageService;
            _abilityService = abilityService;
            _academicSummariesService = academicSummariesService;
        }

        /// <summary>
        /// Obtiene la vista iniciall del perfil de estudiante
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ApplicationUser user = await _userManager.GetUserAsync(User);
            ENTITIES.Models.Generals.Student student = await _studentService.GetStudentByUser(user.Id);
            ProfileStudentViewModel model = new ProfileStudentViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                Address = user.Address,
                Birthday = user.BirthDate.ToLocalDateFormat(),
                Career = student.Career.Name,
                CivilStatus = ConstantHelpers.CIVIL_STATUS.VALUES[user.CivilStatus],
                CivilStatusByte = user.CivilStatus,
                DNI = user.Dni,
                Email = user.Email,
                Phone = user.PhoneNumber,
                Sex = ConstantHelpers.SEX.VALUES.ContainsKey(user.Sex) ? ConstantHelpers.SEX.VALUES[user.Sex] : ConstantHelpers.SEX.VALUES[ConstantHelpers.SEX.MALE],
                UniversityName = GeneralHelpers.GetInstitutionName(),
                ImagePath = (string.IsNullOrEmpty(user.Picture) ? $@"\images\demo\user.png" : "/imagenes/"+ user.Picture)
            };
            return View(model);
        }

        /// <summary>
        /// Obtiene una lista de formacion academica del estudiante
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-lista-formación-academica/{userId}")]
        public async Task<IActionResult> GetLstFormationAcademic(string userId)
        {
            ENTITIES.Models.Generals.Student student = await _studentService.GetStudentByUser(userId);
            IEnumerable<StudentAcademicEducation> studentAcademicEducations = await _studentAcademicEducationService.GetAllByStudent(student.Id);

            IEnumerable<StudentAcademicEducation> lstAcademicFormation = await _studentAcademicEducationService.GetAllByStudent(student.Id);

            var result = lstAcademicFormation.Select(x => new
            {
                x.Type,
                x.Description,
                x.EndYear,
                x.StartYear,
                x.IsStudying
            }).ToList();

            return Ok(result);
        }

        [HttpGet("estudios-complementarios/lista")]
        public async Task<IActionResult> GetComplementaryStudy()
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);
            if (student == null)
                return BadRequest("Sucedio un error");
            var studentAcademicEducations = await _studentComplementaryStudyService.GetByStudentId(student.Id);

            var result = studentAcademicEducations.Select(x => new
            {
                x.Id,
                x.Type,
                x.Description,
                x.Institution,
                StartDate = x.StartDate.ToLocalDateFormat(),
                EndDate = x.EndDate != null ? x.EndDate.ToLocalDateFormat() : "Hasta la actualidad",
            }).ToList();

            return Ok(result);
        }

        [HttpPost("estudios-complementarios/agregar")]
        public async Task<IActionResult> AddComplementaryStudy(ComplementaryStudyViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return BadRequest("Sucedio un error");

            if (string.IsNullOrEmpty(viewModel.StartDate))
                return BadRequest("Debe especificar la fecha de inicio");

            var startDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.StartDate);

            var studentComplementaryStudy = new StudentComplementaryStudy
            {
                StudentId = student.Id,
                Institution = viewModel.Institution,
                Type = viewModel.Type,
                StartDate = startDate,
            };

            if (!string.IsNullOrEmpty(viewModel.EndDate))
            {
                studentComplementaryStudy.EndDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate);
            }

            await _studentComplementaryStudyService.Insert(studentComplementaryStudy);

            return Ok();
        }

        [HttpPost("estudios-complementarios/eliminar")]
        public async Task<IActionResult> DeleteComplementaryStudy(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return BadRequest("Sucedio un error");

            var studentComplementaryStudy = await _studentComplementaryStudyService.Get(id);

            if (studentComplementaryStudy == null)
                return BadRequest("Sucedio un error");

            await _studentComplementaryStudyService.Delete(studentComplementaryStudy);

            return Ok();
        }

        /// <summary>
        /// Obtiene una lista de la formacion de grados del estudiante
        /// </summary>
        /// <param name="userId">Identificador de lusuario</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-lista-formación-grados/{userId}")]
        public async Task<IActionResult> GetLstFormationDegree(string userId)
        {
            ENTITIES.Models.Generals.Student student = await _studentService.GetStudentByUser(userId);
            List<ENTITIES.Models.Degree.RegistryPattern> registryPatterns = await _registryPatternService.GetAllByStudent(student.Id);
            var lstFormationDegree = registryPatterns
                                     .Select(x => new
                                     {
                                         Description = (x.GradeAbbreviation == "T") ? $"Titulado en {x.Student.Career.Name}" : $"Bachillerato en {x.Student.Career.Name}",
                                         Institution = GeneralHelpers.GetInstitutionName(),
                                         IsEditable = true,
                                     }).ToList();

            IEnumerable<StudentCertificate> studentCertificates = await _studentCertificateService.GetAllByStudent(student.Id);
            var lstCertificates = studentCertificates
                                    .Select(x => new
                                    {
                                        x.Description,
                                        x.Institution,
                                        IsEditable = false
                                    }).ToList();

            var result = new
            {
                listFormationDegree = lstFormationDegree,
                listCertificates = lstCertificates
            };

            return Ok(result);
        }
        /// <summary>
        /// Registra la formacion academica del usuario
        /// </summary>
        /// <param name="model">Modelo que contiene la formacion academica</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar_formacion_academica/{userId}")]
        public async Task<IActionResult> SaveAcademicFormationAsync(FormationAcademicViewModel model, string userId)
        {
            ENTITIES.Models.Generals.Student student = await _studentService.GetStudentByUser(userId);

            IEnumerable<StudentAcademicEducation> studentAcademicEducations = await _studentAcademicEducationService.GetAllByStudent(student.Id);

            await _studentAcademicEducationService.DeleteRange(studentAcademicEducations);

            List<StudentAcademicEducation> listStudentAcademicEducations = new List<StudentAcademicEducation>();
            if (model.ListRendered != null)
            {
                foreach (DataViewModel item in model.ListRendered)
                {
                    StudentAcademicEducation formationAcademic = new StudentAcademicEducation
                    {
                        Description = item.OrganizationName,
                        Type = item.AcademicLevel,
                        StudentId = student.Id,
                        StartYear = item.DateInit,
                        EndYear = item.DateEnd,
                        IsStudying = item.IsStudying
                    };
                    listStudentAcademicEducations.Add(formationAcademic);
                }
                await _studentAcademicEducationService.InsertRange(listStudentAcademicEducations);

                IEnumerable<StudentAcademicEducation> lstPostRequest = await _studentAcademicEducationService.GetAllByStudent(student.Id);

                var result = lstPostRequest.Select(x => new
                {
                    x.Type,
                    x.Description,
                    x.EndYear,
                    x.StartYear,
                    x.IsStudying
                }).ToList();

                return Ok(result);
            }
            else
            {
                return Ok();
            }
        }

        /// <summary>
        /// Registra un grado o tituo al estudiante
        /// </summary>
        /// <param name="model">Modeo que contiene los grados o titulos a agregar</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar_grados_titulos/{userId}")]
        public async Task<IActionResult> SaveDegreeAsync(DegreeInformationViewModel model, string userId)
        {
            List<StudentCertificate> listStudentCertificates = new List<StudentCertificate>();
            ENTITIES.Models.Generals.Student student = await _studentService.GetStudentByUser(userId);
            if (model.ListRendered != null)
            {

                IEnumerable<StudentCertificate> studentCertificates = await _studentCertificateService.GetAllByStudent(student.Id);
                await _studentCertificateService.DeleteRange(studentCertificates);

                foreach (DataDegreeViewModel item in model.ListRendered.Where(x =>x.ToSend == true).ToList())
                {
                    StudentCertificate degreeInformation = new StudentCertificate
                    {
                        Institution = item.InstitutionDegree,
                        Description = item.DescriptionDegree,
                        StudentId = student.Id
                    };
                    listStudentCertificates.Add(degreeInformation);
                }


                await _studentCertificateService.InsertRange(listStudentCertificates);

                var registryPatterns = await _registryPatternService.GetAllByStudent(student.Id);
                var lst1 = registryPatterns
                                   .Select(x => new DataToReturnPost
                                   {
                                       Description = (x.GradeAbbreviation == "T") ? $"Titulado en {x.Student.Career.Name}" : $"Bachillerato en {x.Student.Career.Name}",
                                       Institution = GeneralHelpers.GetInstitutionName(),
                                       StudentId = student.Id
                                   }).ToList();

                var lstPostRequest = await _studentCertificateService.GetAllByStudent(student.Id);
                var lst2 = lstPostRequest.Select(x => new DataToReturnPost
                {
                    Description = x.Description,
                    Institution = x.Institution,
                    StudentId = x.StudentId
                }).ToList();

                lst1.AddRange(lst2);

                return Ok(lst1);
            }
            else
            {


                var registryPatterns2 = await _registryPatternService.GetAllByStudent(student.Id);
                var lst1_ = registryPatterns2
                                   .Select(x => new DataToReturnPost
                                   {
                                       Description = (x.GradeAbbreviation == "T") ? $"Titulado en {x.Student.Career.Name}" : $"Bachillerato en {x.Student.Career.Name}",
                                       Institution = GeneralHelpers.GetInstitutionName(),
                                       StudentId = student.Id
                                   }).ToList();

                var lstPostRequest2 = await _studentCertificateService.GetAllByStudent(student.Id);
                var lst2_ = lstPostRequest2.Select(x => new DataToReturnPost
                {
                    Description = x.Institution,
                    Institution = x.Description,
                    StudentId = x.StudentId

                }).ToList();

                lst1_.AddRange(lst2_);

                return Ok(lst1_);
            }
        }

        /// <summary>
        /// Registra nuevas  habilidades del usuario
        /// </summary>
        /// <param name="model">Modelo que contiene habilidades para e usuario</param>
        /// <param name="userId">Identificador de usuario</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar_habilidades/{userId}")]
        public async Task<IActionResult> SaveAbilities(AbilityInformationViewModel model, string userId)
        {
            ENTITIES.Models.Generals.Student student = await _studentService.GetStudentByUser(userId);

            IEnumerable<StudentAbility> studentAbilities = await _studentAbilityService.GetAllByStudent(student.Id);

            await _studentAbilityService.DeleteRange(studentAbilities);
            List<StudentAbility> listStudentAbilities = new List<StudentAbility>();
            if (model.ListRendered != null)
            {
                foreach (DataAbilityViewModel item in model.ListRendered)
                {
                    StudentAbility studentAbility = new StudentAbility
                    {
                        AbilityId = item.AbilityId,
                        Level = item.LevelExperienceId,
                        StudentId = student.Id
                    };
                    listStudentAbilities.Add(studentAbility);
                }
                await _studentAbilityService.InsertRange(listStudentAbilities);

                IEnumerable<StudentAbility> lstPostRequest = await _studentAbilityService.GetAllWithIncludesByStudent(student.Id);
                var result = lstPostRequest
                    .Select(x => new
                    {
                        AbilityDescription = x.Ability.Description,
                        x.AbilityId,
                        LevelExperience = ConstantHelpers.LEVEL_EXPERIENCE.VALUES[x.Level],
                        LevelExperienceId = x.Level
                    })
                    .ToList();

                return Ok(result);
            }
            else
            {
                return Ok();
            }
        }

        /// <summary>
        /// Registra idiomas al usuario
        /// </summary>
        /// <param name="model">Modelo que contiene idiomas</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar_idiomas/{userId}")]
        public async Task<IActionResult> SaveLanguages(LanguageInformationViewModel model, string userId)
        {
            ENTITIES.Models.Generals.Student student = await _studentService.GetStudentByUser(userId);
            IEnumerable<StudentLanguage> studentLanguages = await _studentLanguageService.GetAllByStudent(student.Id);
            await _studentLanguageService.DeleteRange(studentLanguages);
            List<StudentLanguage> listStudentLanguages = new List<StudentLanguage>();

            if (model.ListRendered != null)
            {
                foreach (DataLanguageViewModel item in model.ListRendered)
                {
                    StudentLanguage studentLanguage = new StudentLanguage
                    {
                        LanguageId = item.LanguageId,
                        Level = item.LevelExperienceLanguageId,
                        StudentId = student.Id
                    };
                    listStudentLanguages.Add(studentLanguage);
                }
                await _studentLanguageService.InsertRange(listStudentLanguages);

                IEnumerable<StudentLanguage> lstPostRequest = await _studentLanguageService.GetAllWithIncludesByStudent(student.Id);
                var result = lstPostRequest
                    .Select(x => new
                    {
                        LanguageDescription = x.Language.Name,
                        x.LanguageId,
                        LevelExperience = ConstantHelpers.LEVEL_EXPERIENCE.VALUES[x.Level],
                        LevelExperienceId = x.Level
                    })
                    .ToList();

                return Ok(result);
            }
            else
            {
                return Ok();
            }
        }

        /// <summary>
        /// Guarda la informacion basica del perfi lde usuario
        /// </summary>
        /// <param name="model">Contiene el modelo de la informacion basica del perfil</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar_informacion")]
        public async Task<IActionResult> SaveBasicInformation(BasicInformationViewModel model)
        {
            var user = await _userService.Get(model.UserId);
            if (user == null)
                return BadRequest("Sucedio un error");

            bool validateEmail = await _userService.AnyUserByEmail(model.UserId, model.Email);
            if (validateEmail)
                return BadRequest("El correo ingresado ya existe");

            user.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.Birthday);
            user.Email = model.Email;
            user.CivilStatus = model.CivilStatusByte;
            user.PhoneNumber = model.Phone;
            user.Address = model.Address;

            await _userService.Update(user);

            ProfileStudentViewModel modeltoSend = new ProfileStudentViewModel()
            {
                Birthday = user.BirthDate.ToLocalDateFormat(),
                CivilStatus = ConstantHelpers.CIVIL_STATUS.VALUES[user.CivilStatus],
                Email = user.Email,
                Phone = user.PhoneNumber,
                Address = user.Address
            };

            return Ok(modeltoSend);
        }

        /// <summary>
        /// Obtiene una lista de idiomas generales en formato de select
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-lista-idiomas-generales")]
        public async Task<IActionResult> GetLstGeneralLanguages()
        {
            IEnumerable<Language> languages = await _languageService.GetAll();
            var result = languages
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de habilidades en formato de select
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-lista-habilidades")]
        public async Task<IActionResult> GetLstAbilities()
        {
            IEnumerable<Ability> abilities = await _abilityService.GetAll();
            var result = abilities
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Description
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una ista de niveles de experiencia en formato del select
        /// </summary>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("obtener-lista-niveles-de-experiencia")]
        public IActionResult GetLstLevelExperiences()
        {
            var lstLevelExperiences = ConstantHelpers.LEVEL_EXPERIENCE.VALUES.Select(x => new
            {
                id = x.Key,
                text = x.Value
            }).ToList();
            return Ok(lstLevelExperiences);
        }

        /// <summary>
        /// Obtiene una lista de habilidades de conocimientos del usuario
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("obtener-lista-habilidades-conocimientos/{userId}")]
        public async Task<IActionResult> GetLstAbilitiesknowledge(string userId)
        {
            ENTITIES.Models.Generals.Student student = await _studentService.GetStudentByUser(userId);
            IEnumerable<StudentAbility> studentAbilities = await _studentAbilityService.GetAllWithIncludesByStudent(student.Id);
            var result = studentAbilities
                .Select(x => new
                {
                    AbilityDescription = x.Ability.Description,
                    x.AbilityId,
                    LevelExperience = ConstantHelpers.LEVEL_EXPERIENCE.VALUES[x.Level],
                    LevelExperienceId = x.Level
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de idiomas del usuario
        /// </summary>
        /// <param name="model"></param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("obtener-lista-idiomas/{userId}")]
        public async Task<IActionResult> GetLstLanguages(LanguageInformationViewModel model, string userId)
        {
            ENTITIES.Models.Generals.Student student = await _studentService.GetStudentByUser(userId);
            IEnumerable<StudentLanguage> studentLanguages = await _studentLanguageService.GetAllWithIncludesByStudent(student.Id);
            var result = studentLanguages
                .Select(x => new
                {
                    LanguageDescription = x.Language.Name,
                    x.LanguageId,
                    LevelExperience = ConstantHelpers.LEVEL_EXPERIENCE.VALUES[x.Level],
                    LevelExperienceId = x.Level
                }).ToList();

            return Ok(result);

        }
        /// <summary>
        /// Obtiene el estado actual del estudiante
        /// </summary>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("obtener-estado-actual/{userId}")]
        public async Task<IActionResult> GetCurrentStatusStudent(string userId)
        {
            ENTITIES.Models.Generals.Student student = await _studentService.GetStudentByUser(userId);
            IEnumerable<ENTITIES.Models.Intranet.AcademicSummary> academicSumaries = await _academicSummariesService.GetAllWithIncludesByStudent(student.Id);
            var result = academicSumaries
                .OrderByDescending(x => x.Term.Name)
                .Select(x => new
                {
                    CurrentAverageProm = x.WeightedAverageGrade,
                    CurrentSituation = ConstantHelpers.ACADEMIC_ORDER.VALUES[x.MeritType]
                }).FirstOrDefault();

            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return Ok(new
                {
                    CurrentAverageProm = "---",
                    CurrentSituation = "---"
                });
            }

        }

        /// <summary>
        /// Guarda la imagen de perfil de usuario
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion basica del usuario</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("cambiar-imagen")]
        public async Task<IActionResult> SaveImage(BasicInformationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Formato inválido para la subida de archivo");
            }
            if (model.Picture.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC * 2 / 20)
            {
                return BadRequest($"El tamaño del archivo '{model.Picture.FileName}' excede el límite de 2MB");
            }
            ApplicationUser user = await _userService.Get(model.UserId);
            var cloudStorageService = new CloudStorageService(_storageCredentials);

            if (model.Picture != null)
            {
                if (!string.IsNullOrEmpty(user.Picture))
                {
                    await cloudStorageService.TryDelete(user.Picture, ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE);
                }
                user.Picture = await cloudStorageService.UploadFile(model.Picture.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.USER_PROFILE_PICTURE, Path.GetExtension(model.Picture.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
                await _userService.Update(user);
                return Ok("/imagenes/" + user.Picture);
            }
            else
            {
                return BadRequest("Ocurrión un problema");
            }
        }





    }
}
