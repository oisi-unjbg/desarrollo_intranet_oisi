using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.CurriculumViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("estudiante/curriculum")]
    public class CurriculumController : BaseController
    {
        private readonly IConverter _dinkConverter;
        protected readonly AkdemicContext _context;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IStudentService _studentService;
        private readonly ICurriculumVitaeService _curriculumVitaeService;
        private readonly IRegistryPatternService _registryPatternService;
        private readonly IStudentExperienceService _studentExperienceService;
        private readonly ICompanyService _companyService;
        private readonly IStudentAcademicEducationService _studentAcademicEducationService;
        private readonly IStudentAbilityService _studentAbilityService;
        private readonly IStudentCertificateService _studentCertificateService;
        private readonly IStudentLanguageService _studentLanguageService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public CurriculumController(
            IViewRenderService viewRenderService,
            AkdemicContext context,
            IWebHostEnvironment environment,
            IConverter dinkConverter,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            IUserService userService,
            IStudentService studentService,
            ICurriculumVitaeService curriculumVitaeService,
            IStudentExperienceService studentExperienceService,
            ICompanyService companyService,
            IStudentAcademicEducationService studentAcademicEducationService,
            IStudentCertificateService studentCertificateService,
            IRegistryPatternService registryPatternService,
            IStudentLanguageService studentLanguageService,
            IStudentAbilityService studentAbilityService
            ) : base(userManager, userService)
        {
            _context = context;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _storageCredentials = storageCredentials;
            _studentService = studentService;
            _curriculumVitaeService = curriculumVitaeService;
            _companyService = companyService;
            _studentExperienceService = studentExperienceService;
            _studentAcademicEducationService = studentAcademicEducationService;
            _studentAbilityService = studentAbilityService;
            _studentCertificateService = studentCertificateService;
            _studentLanguageService = studentLanguageService;
            _registryPatternService = registryPatternService;
        }

        /// <summary>
        /// Obtiene la vista inicial del curriculum del estudiante
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            string userId = _userManager.GetUserId(User);
            var student = await _studentService.GetStudentByUser(userId);

            if (student == null)
                return RedirectToAction("Index", "Home");

            var curriculumVitae = await _curriculumVitaeService.GetCurriculumVitaeByStudentId(student.Id);

            if (curriculumVitae == null)
            {
                var newCurriculumVitae = new CurriculumVitae
                {
                    StudentId = student.Id
                };

                await _curriculumVitaeService.Insert(newCurriculumVitae);
                curriculumVitae = await _curriculumVitaeService.GetCurriculumVitaeByStudentId(student.Id);
            }

            var model = new CurriculumViewModel
            {
                CurriculumVitaeId = curriculumVitae.Id,
                Career = curriculumVitae.Career,
                Birthday = curriculumVitae.Birthday,
                Description = curriculumVitae.Description,
                Linkedin = curriculumVitae.Linkedin,
                Name = curriculumVitae.Name,
                MaternalSurName = curriculumVitae.MaternalSurName,
                PaternalSurName = curriculumVitae.PaternalSurName,
                Dni = curriculumVitae.Dni,
                PhoneNumber = curriculumVitae.PhoneNumber,
                Sex = curriculumVitae.Sex,
                CivilStatus = curriculumVitae.CivilStatus,
                Department = curriculumVitae.Department,
                Province = curriculumVitae.Province,
                District = curriculumVitae.District,
                DisabilityCertificatePath = curriculumVitae.DisabilityCertificatePath,
                DriverLicenseCategory = curriculumVitae.DriverLicenseCategory,
                DriverLicenseCode = curriculumVitae.DriverLicenseCode,
                TiutionNumber = curriculumVitae.TiutionNumber,
                TiutionStatus = curriculumVitae.TiutionStatus
            };


            if (string.IsNullOrEmpty(curriculumVitae.File))
            {
                model.HasDocument = false;
                model.Document = "Seleccione un archivo";
                model.File = "";
            }
            else
            {
                model.HasDocument = true;
                model.Document = "Cambiar archivo";
                model.File = curriculumVitae.Id.ToString();
            }


            return View(model);
        }

        [HttpGet("informacion")]
        public async Task<IActionResult> StudentInformation()
        {
            string userId = _userManager.GetUserId(User);
            var student = await _studentService.GetStudentByUser(userId);

            if (student == null)
                return RedirectToAction("Index", "Home");

            var curriculumVitae = await _curriculumVitaeService.GetCurriculumVitaeByStudentId(student.Id);

            if (curriculumVitae == null)
            {
                var newCurriculumVitae = new CurriculumVitae
                {
                    StudentId = student.Id
                };

                await _curriculumVitaeService.Insert(newCurriculumVitae);
                curriculumVitae = await _curriculumVitaeService.GetCurriculumVitaeByStudentId(student.Id);
            }

            var model = new CurriculumStudentInformationViewModel
            {
                CurriculumVitaeId = curriculumVitae.Id,
                StudentId = student.Id
            };

            return View(model);
        }

        #region Datos Generales

        [HttpGet("datos-generales/{curriculumVitaeId}/obtener")]
        public async Task<IActionResult> _GeneralDataCv(Guid curriculumVitaeId)
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return BadRequest("Sucedio un error");

            var curriculumVitae = await _curriculumVitaeService.GetCurriculumVitaeByStudentId(student.Id);

            if (curriculumVitae == null)
                return BadRequest("Sucedio un error");

            if (curriculumVitae.StudentId != student.Id)
                return BadRequest("Sucedio un error");

            var result = new CurriculumGeneralInformationViewModel
            {
                CurriculumVitaeId = curriculumVitae.Id,
                Career = curriculumVitae.Career,
                Birthday = curriculumVitae.Birthday,
                Description = curriculumVitae.Description,
                Linkedin = curriculumVitae.Linkedin,
                Name = curriculumVitae.Name,
                MaternalSurName = curriculumVitae.MaternalSurName,
                PaternalSurName = curriculumVitae.PaternalSurName,
                Dni = curriculumVitae.Dni,
                PhoneNumber = curriculumVitae.PhoneNumber,
                Sex = curriculumVitae.Sex,
                CivilStatus = curriculumVitae.CivilStatus,
                Department = curriculumVitae.Department,
                Province = curriculumVitae.Province,
                District = curriculumVitae.District,
                DisabilityCertificatePath = curriculumVitae.DisabilityCertificatePath,
                DriverLicenseCategory = curriculumVitae.DriverLicenseCategory,
                DriverLicenseCode = curriculumVitae.DriverLicenseCode,
                TiutionNumber = curriculumVitae.TiutionNumber,
                TiutionStatus = curriculumVitae.TiutionStatus
            };

            return PartialView("Partials/_GeneralDataCv", result);
        }

        [HttpPost("datos-generales/guardar")]
        public async Task<IActionResult> SaveGeneralDataCV(CurriculumSaveGeneralInformationViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return BadRequest("Sucedio un error");

            var curriculumVitae = await _curriculumVitaeService.Get(viewModel.CurriculumVitaeId);

            if (curriculumVitae == null)
                return BadRequest("Sucedio un error");

            if (curriculumVitae.StudentId != student.Id)
                return BadRequest("Sucedio un error");



            curriculumVitae.Description = viewModel.Description;
            curriculumVitae.Linkedin = viewModel.LinkedIn;
            curriculumVitae.TiutionNumber = viewModel.TiutionNumber;
            curriculumVitae.TiutionStatus = viewModel.TiutionStatus;
            curriculumVitae.DriverLicenseCategory = viewModel.DriverLicenseCategory;
            curriculumVitae.DriverLicenseCode = viewModel.DriverLicenseCode;
            user.PhoneNumber = viewModel.PhoneNumber;

            if (viewModel.DisabilityCertificateFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                curriculumVitae.DisabilityCertificatePath = await storage.UploadFile(viewModel.DisabilityCertificateFile.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.DISABILITYCERTIFICATE, Path.GetExtension(viewModel.DisabilityCertificateFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            await _curriculumVitaeService.Update(curriculumVitae);

            return Ok();
        }
        #endregion

        #region FormacionAcademica

        [HttpGet("formacion-academica/{studentId}/obtener")]
        public async Task<IActionResult> _AcademicFormation(Guid studentId)
        {
            var result = await _context.StudentCertificates
                .Where(x => x.StudentId == studentId)
                .Select(x => new CurriculumAcademicFormationViewModel
                {
                    StudentCertificateId = x.Id,
                    StudentCertificateInstitution = x.Institution,
                    StudentCertificateDescription = x.Description,
                    StudentCertificateType = ConstantHelpers.STUDENTCERTIFICATE.TYPE.VALUES.ContainsKey(x.Type) ?
                        ConstantHelpers.STUDENTCERTIFICATE.TYPE.VALUES[x.Type] : "",
                    StudentCertificateLevel = ConstantHelpers.STUDENTCERTIFICATE.LEVEL.VALUES.ContainsKey(x.Level) ?
                        ConstantHelpers.STUDENTCERTIFICATE.LEVEL.VALUES[x.Level] : "",
                    StudentCertificateMerit = ConstantHelpers.STUDENTCERTIFICATE.MERIT.VALUES.ContainsKey(x.Merit) ?
                        ConstantHelpers.STUDENTCERTIFICATE.MERIT.VALUES[x.Merit] : "",
                    CertificateDate = x.CertificateDate != null ? x.CertificateDate.ToLocalDateFormat() : ""
                })
                .ToListAsync();

            return PartialView("Partials/_AcademicFormation", result);
        }

        [HttpPost("formacion-academica/guardar")]
        public async Task<IActionResult> SaveAcademicFormationCV(CurriculumSaveAcademicFormationViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return BadRequest("Sucedio un error");

            var studentCertificate = new StudentCertificate
            {
                StudentId = student.Id,
                Description = viewModel.StudentCertificateDescription,
                Institution = viewModel.StudentCertificateInstitution,
                Type = viewModel.StudentCertificateType,
                Level = viewModel.StudentCertificateLevel,
                Merit = viewModel.StudentCertificateMerit,
            };

            if (!string.IsNullOrEmpty(viewModel.CertificateDate))
            {
                studentCertificate.CertificateDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.CertificateDate);
            }

            var storage = new CloudStorageService(_storageCredentials);

            if (viewModel.MeritFile != null)
            {
                studentCertificate.MeritFilePath = await storage.UploadFile(viewModel.MeritFile.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.STUDENTCERTIFICATE_FILE, Path.GetExtension(viewModel.MeritFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            if (viewModel.CertificateFile != null)
            {
                studentCertificate.CertificateFilePath = await storage.UploadFile(viewModel.CertificateFile.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.STUDENTCERTIFICATE_FILE, Path.GetExtension(viewModel.CertificateFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            await _context.StudentCertificates.AddAsync(studentCertificate);
            await _context.SaveChangesAsync();

            return Ok();
        }

        #endregion

        #region Estudios Complementarios - Cursos Congresos Talleres

        [HttpGet("estudios-complementarios/{studentId}/obtener")]
        public async Task<IActionResult> _ComplementaryStudy(Guid studentId)
        {
            var result = await _context.StudentComplementaryStudies
                .Where(x => x.StudentId == studentId)
                .Select(x => new CurriculumComplementaryStudyViewModel
                {
                    StudentComplementaryStudyId = x.Id,
                    ComplementaryStudyInstitution = x.Institution,
                    ComplementaryStudyDescription = x.Description,
                    ComplementaryStudyType = ConstantHelpers.STUDENTCOMPLEMENTARYSTUDY.TYPE.VALUES.ContainsKey(x.Type) ?
                        ConstantHelpers.STUDENTCOMPLEMENTARYSTUDY.TYPE.VALUES[x.Type] : "",
                    ComplementaryStudyStartDate = x.StartDate.ToLocalDateFormat(),
                    ComplementaryStudyEndDate = x.EndDate != null ? x.EndDate.ToLocalDateFormat() : "",
                    ComplementaryStudyTotalHours = x.TotalHours
                })
                .ToListAsync();

            return PartialView("Partials/_ComplementaryStudy", result);
        }

        [HttpPost("estudios-complementarios/guardar")]
        public async Task<IActionResult> SaveComplementaryStudyCV(CurriculumSaveComplementaryStudyViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return BadRequest("Sucedio un error");

            var studentComplementaryStudy = new StudentComplementaryStudy
            {
                StudentId = student.Id,
                Description = viewModel.ComplementaryStudyDescription,
                Institution = viewModel.ComplementaryStudyInstitution,
                Type = viewModel.ComplementaryStudyType,
                TotalHours = viewModel.ComplementaryStudyTotalHours,
            };

            if (!string.IsNullOrEmpty(viewModel.ComplementaryStudyStartDate))
            {
                studentComplementaryStudy.StartDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ComplementaryStudyStartDate);
            }

            if (!string.IsNullOrEmpty(viewModel.ComplementaryStudyEndDate))
            {
                studentComplementaryStudy.EndDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ComplementaryStudyEndDate);
            }

            var storage = new CloudStorageService(_storageCredentials);

            if (viewModel.ComplementaryStudyCertificateFile != null)
            {
                studentComplementaryStudy.CertificateFilePath = await storage.UploadFile(viewModel.ComplementaryStudyCertificateFile.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.STUDENTCERTIFICATE_FILE, Path.GetExtension(viewModel.ComplementaryStudyCertificateFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            await _context.StudentComplementaryStudies.AddAsync(studentComplementaryStudy);
            await _context.SaveChangesAsync();

            return Ok();
        }
        #endregion

        #region Certificaciones de especialidad

        [HttpGet("certificaciones-especialidad/{studentId}/obtener")]
        public async Task<IActionResult> _SpecialityCertificate(Guid studentId)
        {
            var result = await _context.StudentSpecialityCertificates
                .Where(x => x.StudentId == studentId)
                .Select(x => new CurriculumSpecialityCertificateViewModel
                {
                    StudentSpecialityCertificateId = x.Id,
                    SpecialityCertificateInstitution = x.Institution,
                    SpecialityCertificateDescription = x.Description,
                    SpecialityCertificateStartDate = x.StartDate != null ? x.StartDate.ToLocalDateFormat() : "",
                    SpecialityCertificateEndDate = x.EndDate != null ? x.EndDate.ToLocalDateFormat() : "",
                })
                .ToListAsync();

            return PartialView("Partials/_SpecialityCertificate", result);
        }

        [HttpPost("certificaciones-especialidad/guardar")]
        public async Task<IActionResult> SaveSpecialityCertificateCV(CurriculumSaveSpecialityCertificateViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return BadRequest("Sucedio un error");

            var studentSpecialityCertificate = new StudentSpecialityCertificate
            {
                StudentId = student.Id,
                Description = viewModel.SpecialityCertificateDescription,
                Institution = viewModel.SpecialityCertificateInstitution,
                HasExpirationDate = viewModel.HasExpirationDate,
            };

            if (!string.IsNullOrEmpty(viewModel.SpecialityCertificateStartDate))
            {
                studentSpecialityCertificate.StartDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.SpecialityCertificateStartDate);
            }

            if (!string.IsNullOrEmpty(viewModel.SpecialityCertificateEndDate))
            {
                studentSpecialityCertificate.EndDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.SpecialityCertificateEndDate);
            }

            var storage = new CloudStorageService(_storageCredentials);

            if (viewModel.SpecialityCertificateFile != null)
            {
                studentSpecialityCertificate.SpecialityCertificateFilePath = await storage.UploadFile(viewModel.SpecialityCertificateFile.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.STUDENTCERTIFICATE_FILE, Path.GetExtension(viewModel.SpecialityCertificateFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            await _context.StudentSpecialityCertificates.AddAsync(studentSpecialityCertificate);
            await _context.SaveChangesAsync();

            return Ok();
        }

        #region Habilidades Ofimatica - Dialectos/Idiomas

        [HttpGet("ofimatica-idioma/{studentId}/obtener")]
        public async Task<IActionResult> _AbilityLanguage(Guid studentId)
        {
            var abilities = await _context.StudentAbilities
                .Where(x => x.StudentId == studentId)
                .Select(x => new CurriculumAbilityLanguageViewModel
                {
                    StudentId = x.StudentId,
                    Id = x.AbilityId,
                    AbilityLanguageLevel = ConstantHelpers.LEVEL_EXPERIENCE.VALUES.ContainsKey(x.Level) ?
                            ConstantHelpers.LEVEL_EXPERIENCE.VALUES[x.Level] : "",
                    AbilityLanguageType = ConstantHelpers.STUDENTABILITYLANGUAGE.TYPE.SOFTWARE,
                    AbilityLanguageTypeText = ConstantHelpers.STUDENTABILITYLANGUAGE.TYPE.VALUES[ConstantHelpers.STUDENTABILITYLANGUAGE.TYPE.SOFTWARE],
                    Name = x.Ability.Description
                })
                .ToListAsync();

            var languages = await _context.StudentLanguages
                .Where(x => x.StudentId == studentId)
                .Select(x => new CurriculumAbilityLanguageViewModel
                {
                    StudentId = x.StudentId,
                    Id = x.LanguageId,
                    AbilityLanguageLevel = ConstantHelpers.LEVEL_EXPERIENCE.VALUES.ContainsKey(x.Level) ?
                            ConstantHelpers.LEVEL_EXPERIENCE.VALUES[x.Level] : "",
                    AbilityLanguageType = ConstantHelpers.STUDENTABILITYLANGUAGE.TYPE.LANGUAGE,
                    AbilityLanguageTypeText = ConstantHelpers.STUDENTABILITYLANGUAGE.TYPE.VALUES[ConstantHelpers.STUDENTABILITYLANGUAGE.TYPE.LANGUAGE],
                    Name = x.Language.Name
                })
                .ToListAsync();

            var result = new List<CurriculumAbilityLanguageViewModel>();

            result.AddRange(abilities);
            result.AddRange(languages);

            return PartialView("Partials/_AbilityLanguage", result);
        }

        [HttpPost("ofimatica-idioma/guardar")]
        public async Task<IActionResult> SaveAbilityLanguageCV(CurriculumSaveAbilityLanguageViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return BadRequest("Sucedio un error");

            var storage = new CloudStorageService(_storageCredentials);

            //Si es software - ofimatica - habilidad
            if (viewModel.AbilityLanguageType == ConstantHelpers.STUDENTABILITYLANGUAGE.TYPE.SOFTWARE)
            {
                var ability = await _context.Abilities.Where(x => x.Id == viewModel.AbilityId).FirstOrDefaultAsync();
                if (ability == null)
                {
                    return BadRequest("Sucedio un error al seleccionar el conocimiento");
                }

                var studentAbility = await _context.StudentAbilities.Where(x => x.StudentId == student.Id && x.AbilityId == ability.Id).FirstOrDefaultAsync();

                if (studentAbility != null)
                {
                    return Ok("Este conocimiento ya estaba agregado");
                }

                var newStudentAbility = new StudentAbility
                {
                    AbilityId = ability.Id,
                    StudentId = student.Id,
                    Level = viewModel.AbilityLanguageLevel,
                };

                if (viewModel.AbilityLanguageDocumentFile != null)
                {
                    newStudentAbility.DocumentFilePath = await storage.UploadFile(viewModel.AbilityLanguageDocumentFile.OpenReadStream(),
                        ConstantHelpers.CONTAINER_NAMES.STUDENTABILITYLANGUAGE_FILE, Path.GetExtension(viewModel.AbilityLanguageDocumentFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
                }

                await _context.StudentAbilities.AddAsync(newStudentAbility);
            }
            else if (viewModel.AbilityLanguageType == ConstantHelpers.STUDENTABILITYLANGUAGE.TYPE.LANGUAGE)
            {
                var language = await _context.Languages.Where(x => x.Id == viewModel.LanguageId).FirstOrDefaultAsync();
                if (language == null)
                {
                    return BadRequest("Sucedio un error al seleccionar el conocimiento");
                }

                var studentLanguage = await _context.StudentLanguages.Where(x => x.StudentId == student.Id && x.LanguageId == language.Id).FirstOrDefaultAsync();

                if (studentLanguage != null)
                {
                    return Ok("Este conocimiento ya estaba agregado");
                }

                var newStudentLanguage = new StudentLanguage
                {
                    LanguageId = language.Id,
                    StudentId = student.Id,
                    Level = viewModel.AbilityLanguageLevel,
                };

                if (viewModel.AbilityLanguageDocumentFile != null)
                {
                    newStudentLanguage.DocumentFilePath = await storage.UploadFile(viewModel.AbilityLanguageDocumentFile.OpenReadStream(),
                        ConstantHelpers.CONTAINER_NAMES.STUDENTABILITYLANGUAGE_FILE, Path.GetExtension(viewModel.AbilityLanguageDocumentFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
                }

                await _context.StudentLanguages.AddAsync(newStudentLanguage);
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        #endregion

        #region Experiencia Laboral

        [HttpGet("experiencia-laboral/{studentId}/obtener")]
        public async Task<IActionResult> _StudentExperience(Guid studentId)
        {
            var result = await _context.StudentExperiences
                .Where(x => x.StudentId == studentId)
                .Select(x => new CurriculumStudentExperienceViewModel
                {
                    Id = x.Id,
                    StudentExperienceCompanyName = x.CompanyName,
                    StudentExperienceArea = x.Area,
                    StudentExperienceIsPrivate = x.IsPrivate ? "Privado" : "Público",
                    StudentExperiencePosition = x.Position,
                    StudentExperienceStartDate = x.StartDate != null ? x.StartDate.ToLocalDateFormat() : "",
                    StudentExperienceEndDate = x.EndDate != null ? x.EndDate.ToLocalDateFormat() : "",
                })
                .ToListAsync();

            return PartialView("Partials/_StudentExperience", result);
        }

        [HttpPost("experiencia-laboral/guardar")]
        public async Task<IActionResult> SaveStudentExperienceCV(CurriculumSaveStudentExperienceViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return BadRequest("Sucedio un error");

            var studentExperience = new StudentExperience
            {
                StudentId = student.Id,
                CompanyName = viewModel.StudentExperienceCompanyName,
                Area = viewModel.StudentExperienceArea,
                Position = viewModel.StudentExperiencePosition,
                Description = viewModel.StudentExperienceDescription,
                IsPrivate = viewModel.StudentExperienceIsPrivate
            };

            if (!string.IsNullOrEmpty(viewModel.StudentExperienceStartDate))
            {
                studentExperience.StartDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.StudentExperienceStartDate);
            }

            if (!string.IsNullOrEmpty(viewModel.StudentExperienceEndDate))
            {
                studentExperience.EndDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.StudentExperienceEndDate);
            }

            await _context.StudentExperiences.AddAsync(studentExperience);
            await _context.SaveChangesAsync();

            return Ok();
        }
        #endregion

        #endregion


        [HttpGet("obtener-detalle-cv/{id}")]
        public async Task<IActionResult> GetStudentCV(Guid id)
        {
            string userId = _userManager.GetUserId(User);
            var student = await _studentService.GetStudentByUser(userId);

            if (student == null)
                return BadRequest("Sucedio un error");

            var curriculumVitae = await _curriculumVitaeService.GetCurriculumVitae(id);

            if (curriculumVitae == null)
                return BadRequest("Sucedio un error");

            if (curriculumVitae.StudentId != student.Id)
                return BadRequest("Sucedio un error");

            var result = new
            {
                Career = curriculumVitae.Career,
                Birthday = curriculumVitae.Birthday,
                Description = curriculumVitae.Description,
                Linkedin = curriculumVitae.Linkedin,
                Name = curriculumVitae.Name,
                MaternalSurName = curriculumVitae.MaternalSurName,
                PaternalSurName = curriculumVitae.PaternalSurName,
                Dni = curriculumVitae.Dni,
                PhoneNumber = curriculumVitae.PhoneNumber,
                Sex = curriculumVitae.Sex,
                CivilStatus = curriculumVitae.CivilStatus,
                Department = curriculumVitae.Department,
                Province = curriculumVitae.Province,
                District = curriculumVitae.District,
                DisabilityCertificatePath = curriculumVitae.DisabilityCertificatePath,
                DriverLicenseCategory = curriculumVitae.DriverLicenseCategory,
                DriverLicenseCode = curriculumVitae.DriverLicenseCode,
                TiutionNumber = curriculumVitae.TiutionNumber,
                TiutionStatus = curriculumVitae.TiutionStatus
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene las empresas en formato de select
        /// </summary>
        /// <returns>Retorna una lista de empresas en formato de select</returns>
        [HttpGet("obtener-empresas")]
        public async Task<IActionResult> Companies()
        {
            var companies = await _companyService.GetCompaniesSelect2();
            return Ok(companies);
        }

        /// <summary>
        /// Guarda la experiencia laboral del estudiante
        /// </summary>
        /// <param name="model">Modelo que contiene la experiencia laboral</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-experiencia-laboral")]
        public async Task<IActionResult> SaveStudentExperience(WorkExperienceViewModel model)
        {
            string userId = _userManager.GetUserId(User);
            var student = await _studentService.GetStudentByUser(userId);
            if (Guid.Empty != model.Enterprise)
            {
                if (await _studentExperienceService.ExistStudentExperienceByCompany(model.Enterprise, student.Id))
                {
                    return BadRequest("Ya se encuentra trabajando en la empresa seleccionada");
                }
            }


            StudentExperience newStudentExperience = new StudentExperience();

            newStudentExperience.Area = model.Area;
            if (Guid.Empty != model.Enterprise)
            {
                newStudentExperience.CompanyId = model.Enterprise;
            }
            newStudentExperience.CurrentWork = model.CurrentWork;
            newStudentExperience.Description = model.Description;
            newStudentExperience.Position = model.Position;
            newStudentExperience.CompanyName = model.OtherCompany;
            newStudentExperience.StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            newStudentExperience.IsPrivate = model.IsPrivate;

            if (!String.IsNullOrEmpty(model.EndDate))
            {
                newStudentExperience.EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            }
            newStudentExperience.StudentId = student.Id;

            if (model.CurrentWork == true)
            {
                if (ConvertHelpers.DatepickerToUtcDateTime(model.StartDate).Date > DateTime.UtcNow.Date)
                {
                    return BadRequest("La fecha de inicio no puede sobrepasar el día actual");
                }
            }

            await _studentExperienceService.Insert(newStudentExperience);
            return Ok();
        }
        /// <summary>
        /// Obtiene una lista de eexperiencias laborales del estudiante
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-estudiantes-experiencias-laborales")]
        public async Task<IActionResult> GetStudentExperiences()
        {
            string userId = _userManager.GetUserId(User);
            var student = await _studentService.GetStudentByUser(userId);
            var lstStudentExperiences = await _studentExperienceService.GetStudentExperiencesByStudent(student.Id);
            return Ok(lstStudentExperiences);
        }
        /// <summary>
        /// Elimina una experiencia laboral
        /// </summary>
        /// <param name="model">Modelo que contiene el identificador de la experiencia laboral a eliminar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-experiencia-laboral")]
        public async Task<IActionResult> DeleteStudentExpierence(WorkExperienceViewModel model)
        {
            var studentExperience = await _studentExperienceService.FirstOrDefaultById(model.Id);

            if (studentExperience == null)
                return BadRequest("No se encontró la experiencia laboral");
            await _studentExperienceService.Remove(studentExperience);
            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de la experiencia laboral especificada
        /// </summary>
        /// <param name="sid">Identificador de la experiencia laboral del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-experiencia-laboral/{sid}")]
        public async Task<IActionResult> GetStudentExperience(Guid sid)
        {
            var studentExperience = await _studentExperienceService.GetStudentExperiencesById(sid);
            return Ok(studentExperience);
        }

        /// <summary>
        /// Edita la experiencia laboral
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros a editar de la experiencia laboral</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-experiencia-laboral")]
        public async Task<IActionResult> EditStudentExperience(WorkExperienceViewModel model)
        {
            var studentExperience = await _studentExperienceService.FirstOrDefaultById(model.Id);
            if (studentExperience == null)
            {
                return BadRequest("No existe registro seleccionado");
            }
            else
            {
                if (Guid.Empty != model.Enterprise)
                {
                    if (await _studentExperienceService.ExistStudentExperienceByCompany(model.Enterprise, studentExperience.StudentId))
                    {
                        return BadRequest("Ya se encuentra trabajando en la empresa seleccionada");
                    }
                }

                if (Guid.Empty != model.Enterprise)
                {
                    studentExperience.CompanyId = model.Enterprise;
                }
                studentExperience.Area = model.Area;
                studentExperience.CurrentWork = model.CurrentWork;
                studentExperience.Description = model.Description;
                studentExperience.Position = model.Position;
                studentExperience.CompanyName = model.OtherCompany;
                studentExperience.StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
                studentExperience.IsPrivate = model.IsPrivate;

                if (!String.IsNullOrEmpty(model.EndDate))
                {
                    studentExperience.EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
                }

                if (ConvertHelpers.DatepickerToUtcDateTime(model.StartDate).Date > DateTime.UtcNow.Date)
                {
                    return BadRequest("La fecha de inicio no puede sobrepasar el día actual");
                }




                await _studentExperienceService.Update(studentExperience);
                return Ok();
            }
        }
        /// <summary>
        /// Edita la descripcion del CV
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros a editar del CV</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-descripcion-cv")]
        public async Task<IActionResult> EditDescriptionCV(CurriculumVitaeDataViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return BadRequest("Sucedio un error");

            var curriculumVitae = await _curriculumVitaeService.Get(model.CurriculumVitaeId);

            if (curriculumVitae == null)
                return BadRequest("Sucedio un error");

            if (curriculumVitae.StudentId != student.Id)
                return BadRequest("Sucedio un error");



            curriculumVitae.Description = model.Description;
            curriculumVitae.Linkedin = model.LinkedIn;
            curriculumVitae.TiutionNumber = model.TiutionNumber;
            curriculumVitae.TiutionStatus = model.TiutionStatus;
            curriculumVitae.DriverLicenseCategory = model.DriverLicenseCategory;
            curriculumVitae.DriverLicenseCode = model.DriverLicenseCode;
            user.PhoneNumber = model.PhoneNumber;

            if (model.DisabilityCertificateFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                curriculumVitae.DisabilityCertificatePath = await storage.UploadFile(model.DisabilityCertificateFile.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.DISABILITYCERTIFICATE, Path.GetExtension(model.DisabilityCertificateFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            await _curriculumVitaeService.Update(curriculumVitae);

            return Ok();
        }

        /// <summary>
        /// Genera un CV en pdf
        /// </summary>
        /// <param name="cv_type">Indicador del tipo de PDF</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("generar-cv/{cv_type}")]
        public async Task<IActionResult> GetDescriptionCV(int cv_type)
        {
            string userId = _userManager.GetUserId(User);
            var student = await _context.Students
                .Where(x => x.UserId == userId)
                .Select(x => new
                {
                    x.UserId,
                    x.Id,
                    x.User.Picture,
                    x.User.FullName,
                    x.User.BirthDate,
                    Career = x.Career.Name,
                    x.User.PhoneNumber,
                    x.User.Address,
                    x.User.Dni,
                    x.User.Email,
                    x.User.CivilStatus,
                    x.User.Sex
                })
                .FirstOrDefaultAsync();

            var lstStudentAcademicEducations = await _studentAcademicEducationService.GetAllByStudentTemplate(student.Id);
            var lstStudentExperiences = await _studentExperienceService.GetAllByStudentTemplate(student.Id);
            var lstStudentAbilities = await _studentAbilityService.GetAllByStudentTemplate(student.Id);
            var lstFormationDegrees = await _registryPatternService.GetAllByStudentTemplate(student.Id);
            var lstStudentCertificates = await _studentCertificateService.GetAllByStudentTemplate(student.Id);
            var lstStudentLanguages = await _studentLanguageService.GetAllByStudentTemplate(student.Id);
            //var lstStudentWorkExperiences = await _studentExperienceService.GetAllByStudentTemplate(student.Id);
            var lstStudentWorkExperiences = lstStudentExperiences;

            var curriculumVitae = await _curriculumVitaeService.GetByStudent(student.Id);
            var model = new AKDEMIC.REPOSITORY.Repositories.JobExchange.Templates.ProfileDetailTemplate.TemplateDataCV();

            /*****************************/
            model.Image = string.IsNullOrEmpty(student.Picture) ? Path.Combine(_hostingEnvironment.WebRootPath, $@"images/demo/user.png") : await GeneralHelpers.GetImageForStringPartialView(_storageCredentials, student.Picture);
            /****************************/

            model.FullName = student.FullName;
            model.Birthday = student.BirthDate.ToLocalDateFormat();
            model.Career = student.Career;
            model.Phone = student.PhoneNumber;
            model.Address = student.Address;
            model.Email = student.Email;
            model.DNI = student.Dni;
            model.CivilStatus = ConstantHelpers.CIVIL_STATUS.VALUES[student.CivilStatus];
            model.Sex = ConstantHelpers.SEX.VALUES.ContainsKey(student.Sex) ? ConstantHelpers.SEX.VALUES[student.Sex] : "";
            model.Description = (curriculumVitae != null) ? curriculumVitae.Description : "";
            model.LinkedIn = (curriculumVitae != null) ? curriculumVitae.Linkedin : "";
            model.LstAcademicFormationDates = lstStudentAcademicEducations;
            model.LstDegreeDates = lstFormationDegrees;
            model.LstCertificateDates = lstStudentCertificates;
            model.LstAbilityDates = lstStudentAbilities;
            model.LstLanguageDates = lstStudentLanguages;
            model.LstExperienceDates = lstStudentWorkExperiences;

            GlobalSettings globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 },
                DocumentTitle = "Mi CV"
            };

            string viewToString = await _viewRenderService.RenderToStringAsync($"/Areas/Student/Views/Curriculum/CV{cv_type}.cshtml", model);
            ObjectSettings objectSettings = new ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css\areas\student\curriculum\fontawesome.css"), },
            };
            HtmlToPdfDocument pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            byte[] fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=false; path=/";
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Guarda un cv
        /// </summary>
        /// <param name="model">Modelo que contiene el CV</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-cv")]
        public async Task<IActionResult> SaveCV(WorkExperienceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Formato inválido para la subida de archivo");
            }
            var userId = _userManager.GetUserId(User);
            var student = await _studentService.GetStudentWithDataByUserId(userId);
            var curriculum = await _curriculumVitaeService.GetByStudent(student.Id);
            var storage = new CloudStorageService(_storageCredentials);
            int MaxContentLength = 1024 * 1024 * 10; // max 10MB
            if (model.Document.Length > MaxContentLength)
                return BadRequest($"El archivo '{model.Document.FileName}' tiene un peso mayor a 10MB");
            if (curriculum == null)
            {
                CurriculumVitae entity = new CurriculumVitae()
                {
                    StudentId = student.Id
                };
                entity.File = await storage.UploadFile(model.Document.OpenReadStream(),ConstantHelpers.CONTAINER_NAMES.CURRICULUM, Path.GetExtension(model.Document.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
                entity.UpdateFileDate = DateTime.UtcNow;
                await _curriculumVitaeService.Insert(entity);
                return Ok(entity.Id);
            }
            else
            {
                if (!string.IsNullOrEmpty(curriculum.File))
                    await storage.TryDelete(curriculum.File, ConstantHelpers.CONTAINER_NAMES.CURRICULUM);
                curriculum.File = await storage.UploadFile(model.Document.OpenReadStream(),ConstantHelpers.CONTAINER_NAMES.CURRICULUM, Path.GetExtension(model.Document.FileName));
                curriculum.UpdateFileDate = DateTime.UtcNow;
                await _curriculumVitaeService.Update(curriculum);
                return Ok(curriculum.Id);
            }
        }

        /// <summary>
        /// Descarga el CV segun el identificador
        /// </summary>
        /// <param name="id">Identificador de CV</param>
        /// <returns>Retorna el CV en archivo</returns>
        [HttpGet("descargar-cv-subido/{id}")]
        public async Task DowndloadPostFile(Guid? id)
        {
            var post = await _curriculumVitaeService.Get(id.Value);
            var fileName = post.File;
            await GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.CURRICULUM, fileName);
        }
    }
}
