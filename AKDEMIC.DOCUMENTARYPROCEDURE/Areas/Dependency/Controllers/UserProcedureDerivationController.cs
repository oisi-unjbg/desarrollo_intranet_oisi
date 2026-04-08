using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Degree;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.ENTITIES.Models.ResolutiveActs;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Models;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize]
    [Area("Dependency")]
    [Route("dependencia/tramites/usuarios/derivaciones")]
    public class UserProcedureDerivationController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _cloudStorageCredentials;
        private readonly IProcedureDependencyService _procedureDependencyService;
        private readonly IProcedureTaskService _procedureTaskService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IUserProcedureDerivationService _userProcedureDerivationService;
        private readonly IUserProcedureDerivationFileService _userProcedureDerivationFileService;
        private readonly IUserProcedureFileService _userProcedureFileService;
        private readonly IUserDependencyService _userDependencyService;
        private readonly AkdemicContext _context;
        private readonly IStudentUserProcedureService _studentUserProcedureService;
        private readonly IRegistryPatternService _registryPatternService;
        private readonly IStudentService _studentService;
        private readonly ITermService _termService;
        private readonly ICareerEnrollmentShiftService _careerEnrollmentShiftService;
        private readonly IPaymentService _paymentService;
        private readonly IFacultyService _facultyService;
        private readonly IEmailSender _emailSender;
        private readonly IConfigurationService _configurationService;
        private readonly IUniversityAuthorityService _universityAuthorityService;
        private readonly IProcedureService _procedureService;

        public UserProcedureDerivationController(
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> cloudStorageCredentials,
            IProcedureDependencyService procedureDependencyService,
            IProcedureTaskService procedureTaskService,
            IUserProcedureService userProcedureService,
            IEnrollmentTurnService enrollmentTurnService,
            IUserProcedureDerivationService userProcedureDerivationService,
            IUserProcedureDerivationFileService userProcedureDerivationFileService,
            IUserProcedureFileService userProcedureFileService,
            IUserDependencyService userDependencyService,
            AkdemicContext context,
            IStudentUserProcedureService studentUserProcedureService,
            IRegistryPatternService registryPatternService,
            IStudentService studentService,
            ITermService termService,
            ICareerEnrollmentShiftService careerEnrollmentShiftService,
            IPaymentService paymentService,
            IFacultyService facultyService,
            IEmailSender emailSender,
            IConfigurationService configurationService,
            IUniversityAuthorityService universityAuthorityService,

            IProcedureService procedureService
            ) : base(userManager)
        {
            _cloudStorageCredentials = cloudStorageCredentials;
            _procedureDependencyService = procedureDependencyService;
            _procedureTaskService = procedureTaskService;
            _userProcedureService = userProcedureService;
            _enrollmentTurnService = enrollmentTurnService;
            _userProcedureDerivationService = userProcedureDerivationService;
            _userProcedureDerivationFileService = userProcedureDerivationFileService;
            _userProcedureFileService = userProcedureFileService;
            _userDependencyService = userDependencyService;
            _context = context;
            _studentUserProcedureService = studentUserProcedureService;
            _registryPatternService = registryPatternService;
            _studentService = studentService;
            _termService = termService;
            _careerEnrollmentShiftService = careerEnrollmentShiftService;
            _paymentService = paymentService;
            _facultyService = facultyService;
            _emailSender = emailSender;
            _configurationService = configurationService;
            _universityAuthorityService = universityAuthorityService;
            _procedureService = procedureService;
        }

        /// <summary>
        /// Método para obtener el listado de las derivaciones del trámite del usuario
        /// </summary>
        /// <param name="upid">Identificador del trámite del usuario</param>
        /// <returns>Listado de las derivaciones</returns>
        [Route("{upid}/get")]
        public async Task<IActionResult> GetUserProcedureDerivationsByUserProcedure(Guid upid)
        {
            var result = await _userProcedureDerivationService.GetUserProcedureDerivationsByUserProcedure(upid);

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de trámites del usuario finalizados
        /// </summary>
        /// <param name="upid">Identificador del trámite del usuario</param>
        /// <returns>Listado de trámites finalizados</returns>
        [Route("finalizado/{upid}/get")]
        public async Task<IActionResult> GetUserProcedureByUserProcedureFinish(Guid upid)
        {
            var result = await _userProcedureService.GetFinishByUserProcedure(upid);

            return Ok(result);
        }

        /// <summary>
        /// Método para crear una derivacion del trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite a derivar</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateUserProcedureDerivation(UserProcedureDerivationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var user = await _userManager.GetUserAsync(User);
            var userProcedure = await _userProcedureService.Get(model.UserProcedureId);
            userProcedure.DependencyId = model.DependencyId;

            await _userProcedureService.Update(userProcedure);

            var userProcedureDerivation = new UserProcedureDerivation
            {
                DependencyId = model.DependencyId,
                UserId = user.Id,
                DependencyFromId = model.DependencyFromId,
                UserProcedureId = model.UserProcedureId,
                Observation = model.Observation,
                UserTargetId = model.UserDependencyId,
                ProcedureTaskId = model.ActivityProcedureId
            };

            await _userProcedureDerivationService.Insert(userProcedureDerivation);

            var documentFiles = model.DocumentFiles;

            if (documentFiles != null)
            {
                foreach (var documentFile in documentFiles)
                {
                    var fileName = documentFile.FileName;

                    if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                    {
                        return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                    }

                    if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                    {
                        return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                    }
                }

                var cloudStorageService = new CloudStorageService(_cloudStorageCredentials);
                var userProcedureDerivationFiles = new List<UserProcedureDerivationFile>();

                foreach (var documentFile in documentFiles)
                {
                    try
                    {
                        var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_PROCEDURE_DERIVATION_DOCUMENT,
                            Path.GetExtension(documentFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);

                        userProcedureDerivationFiles.Add(new UserProcedureDerivationFile
                        {
                            UserProcedureDerivationId = userProcedureDerivation.Id,
                            FileName = documentFile.FileName,
                            Path = uploadFilePath,
                            Size = documentFile.Length
                        });
                    }
                    catch (Exception)
                    {
                        return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
                    }
                }

                // TODO: In case of emergency, use Transaction in .NET Core 2.1
                await _userProcedureDerivationFileService.InsertRange(userProcedureDerivationFiles);
            }

            return Ok();
        }

        /// <summary>
        /// Método para finalizar u observar un trámite del usuario
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite del usuario</param>
        /// <returns>Código de estado HTTP</returns>
        //FINALIZAR U OBSERVAR
        [Route("estado/post")]
        [HttpPost]
        public async Task<IActionResult> StatusUserProcedure(UserProcedureDerivationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var user = await _userManager.GetUserAsync(User);
            var userProcedure = await _userProcedureService.Get(model.UserProcedureId);
            var procedure = await _procedureService.Get(userProcedure.ProcedureId);

            userProcedure.Status = model.Status;
            userProcedure.ObservationStatus = model.Observation;

            if (userProcedure.Status == ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED && userProcedure.StudentUserProcedureId.HasValue && procedure.Score == ConstantHelpers.PROCEDURES.SCORE.SEMIAUTOMATIC)
            {
                var studentUserProcedure = await _studentUserProcedureService.Get(userProcedure.StudentUserProcedureId.Value);
                var result = new REPOSITORY.Repositories.Generals.Templates.Student.StudentProcedureResult();

                switch (studentUserProcedure.ActivityType)
                {
                    case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.JOB_TITLE_REQUEST:
                    case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.BACHELOR_REQUEST:
                        {
                            var student = await _context.Students.Where(x => x.Id == studentUserProcedure.StudentId)
                                .Include(x => x.User)
                                .Include(x => x.Curriculum)
                                .Include(x => x.Career)
                                .FirstOrDefaultAsync();

                            var universityAuthorities = await _universityAuthorityService.GetUniversityAuthoritiesList();
                            var credits = await _studentService.GetApprovedCreditsByStudentId(student.Id);

                            var institutionGradeCode = await _configurationService.GetByKey(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_GRADE_CODE);

                            var entityRegistryPattern = new RegistryPattern();
                            entityRegistryPattern.StudentId = student.Id;

                            if (studentUserProcedure.ActivityType == ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.BACHELOR_REQUEST)
                            {
                                entityRegistryPattern.GradeType = ConstantHelpers.GRADE_INFORM.DegreeType.BACHELOR;
                                entityRegistryPattern.GradeAbbreviation = "B";
                                entityRegistryPattern.AcademicDegreeDenomination = student.Curriculum.AcademicDegreeBachelor;
                                entityRegistryPattern.RegistryNumber = $"{(await _registryPatternService.CurrentCountByGradeType(ConstantHelpers.GRADE_INFORM.DegreeType.BACHELOR) + 1).ToString():000}";
                            }
                            else if (studentUserProcedure.ActivityType == ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.JOB_TITLE_REQUEST)
                            {
                                entityRegistryPattern.GradeType = ConstantHelpers.GRADE_INFORM.DegreeType.PROFESIONAL_TITLE;
                                entityRegistryPattern.AcademicDegreeDenomination = student.Curriculum.AcademicDegreeProfessionalTitle;
                                entityRegistryPattern.RegistryNumber = $"{(await _registryPatternService.CurrentCountByGradeType(ConstantHelpers.GRADE_INFORM.DegreeType.PROFESIONAL_TITLE) + 1).ToString():000}";
                                entityRegistryPattern.GradeAbbreviation = "T";
                            }

                            entityRegistryPattern.DocumentType = student.User.DocumentType;
                            entityRegistryPattern.BussinesSocialReason = CORE.Helpers.GeneralHelpers.GetInstitutionName();
                            entityRegistryPattern.UniversityCode = institutionGradeCode != null ? institutionGradeCode.Value : "00000";
                            entityRegistryPattern.AcademicProgram = student.Career.Name;
                            entityRegistryPattern.ObtainingDegreeModality = ConstantHelpers.DEGREE_OBTENTION_MOD.VALUES[CORE.Helpers.ConstantHelpers.DEGREE_OBTENTION_MOD.AUTOMATIC_BACHELOR];
                            entityRegistryPattern.AcademicDegreeDenomination = student.Curriculum.AcademicDegreeBachelor;
                            entityRegistryPattern.Credits = credits;
                            entityRegistryPattern.AcademicResponsible = "DECANO";
                            entityRegistryPattern.GeneralSecretary = "SECRETARIO GENERAL";
                            entityRegistryPattern.ManagingDirector = "RECTOR";

                            if (universityAuthorities.Count == 0)
                            {
                                entityRegistryPattern.GeneralSecretaryFullName = "";
                                entityRegistryPattern.ManagingDirectorFullName = "";
                            }
                            else
                            {
                                var generalSecretary = universityAuthorities.Where(x => x.Type == ConstantHelpers.UNIVERSITY_AUTHORITY.TYPE.GENERAL_SECRETARY).FirstOrDefault();
                                var rector = universityAuthorities.Where(x => x.Type == ConstantHelpers.UNIVERSITY_AUTHORITY.TYPE.RECTOR).FirstOrDefault();
                                if (generalSecretary != null)
                                {
                                    entityRegistryPattern.GeneralSecretaryFullName = generalSecretary.User.Name;
                                }
                                if (rector != null)
                                {
                                    entityRegistryPattern.ManagingDirectorFullName = rector.User.Name;
                                }

                            }

                            var deanFaculty = await _facultyService.GetDeanById(student.Career.FacultyId);

                            if (deanFaculty != null)
                            {
                                entityRegistryPattern.AcademicResponsibleFullName = deanFaculty;
                            }

                            await _context.RegistryPatterns.AddAsync(entityRegistryPattern);
                        }
                        break;
                    default:
                        await _studentService.ExecuteProcedureActivity(User, userProcedure, studentUserProcedure);
                        break;

                }
            }

            var cloudStorageService = new CloudStorageService(_cloudStorageCredentials);

            if (model.RecordHistoryTaskId != null)
            {
                var recordHistory = await _context.RecordHistories.Where(x => x.Id == model.RecordHistoryTaskId).FirstOrDefaultAsync();
                recordHistory.FileURL = await cloudStorageService.UploadFile(model.FinalDocumentTask.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.RECORD_HISTORIES_FILES,
                            Path.GetExtension(model.FinalDocumentTask.FileName));
            }

            await _userProcedureService.Update(userProcedure);

            var documentFiles = model.DocumentFiles;


            if (documentFiles != null)
            {
                foreach (var documentFile in documentFiles)
                {
                    var fileName = documentFile.FileName;

                    if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.TEXT.GENERIC)
                    {
                        return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.TEXT.GENERIC / 1024 / 1024}MB");
                    }

                    if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                    {
                        return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                    }
                }

                var createUserProcedureFiles = new List<UserProcedureFile>();

                foreach (var documentFile in documentFiles)
                {
                    try
                    {
                        var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_PROCEDURE_FILE,
                            Path.GetExtension(documentFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);

                        createUserProcedureFiles.Add(new UserProcedureFile
                        {
                            UserProcedureId = userProcedure.Id,
                            FileName = documentFile.FileName,
                            Path = uploadFilePath,
                            Size = documentFile.Length,
                            Status = CORE.Helpers.ConstantHelpers.USER_PROCEDURES.FILE.STATUS.RESOLVED
                        });
                    }
                    catch (Exception)
                    {
                        return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
                    }
                }

                await _userProcedureFileService.InsertRange(createUserProcedureFiles);
            }

            try
            {
                if (userProcedure.Status == ConstantHelpers.USER_PROCEDURES.STATUS.OBSERVED)
                {
                    var emailHelper = new EmailHelpers();
                    var message = emailHelper.EmailFormat(
                        GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.DocumentaryProcedure, false),
                        GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.DocumentaryProcedure, false),
                        ConstantHelpers.Solution.Values[ConstantHelpers.Solution.DocumentaryProcedure],
                        "Trámite Observado",
                        $"Se le han registrado observaciones al trámite {procedure.Name}.",
                        $"Observaciones : {userProcedure.ObservationStatus}",
                        "Ingresar al sistema"
                        );

                    var tryParsePortResult = int.TryParse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_SMTP_PORT), out var smtpPort);

                    var emailCredentials = new EmailCredentialModel
                    {
                        Email = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_USERNAME),
                        Password = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_PASSWORD),
                        SmtpHost = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_SMTP_DOMAIN),
                        SmtpPort = tryParsePortResult ? smtpPort : 587
                    };

                    _emailSender.SendEmail("cnemenza@enchufate.pe", "Trámite Observado", message, emailCredentials, ConstantHelpers.Solution.Values[ConstantHelpers.Solution.DocumentaryProcedure]);
                }

                if (userProcedure.Status == ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED)
                {
                    var emailHelper = new EmailHelpers();
                    var message = emailHelper.EmailFormat(
                        GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.DocumentaryProcedure, false),
                        GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.DocumentaryProcedure, false),
                        ConstantHelpers.Solution.Values[ConstantHelpers.Solution.DocumentaryProcedure],
                        "Trámite Finalizado",
                        $"El trámite {procedure.Name} ha sido finalizado.",
                        string.Empty,
                        "Ingresar al sistema"
                        );

                    var tryParsePortResult = int.TryParse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_SMTP_PORT), out var smtpPort);

                    var emailCredentials = new EmailCredentialModel
                    {
                        Email = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_USERNAME),
                        Password = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_PASSWORD),
                        SmtpHost = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.EMAIL_SMTP_DOMAIN),
                        SmtpPort = tryParsePortResult ? smtpPort : 587
                    };

                    _emailSender.SendEmail("cnemenza@enchufate.pe", "Trámite Finalizado", message, emailCredentials, ConstantHelpers.Solution.Values[ConstantHelpers.Solution.DocumentaryProcedure]);
                }

            }
            catch (Exception) { }

            return Ok();
        }

        /// <summary>
        /// Método para cambiar el estado del trámite del usuario
        /// </summary>
        /// <param name="id">Identificador del trámite</param>
        /// <param name="status">Identificador del estado</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("estado-change/post")]
        [HttpPost]
        public async Task<IActionResult> StatusChangeUserProcedure(Guid id, int status)
        {
            var user = await _userManager.GetUserAsync(User);
            var userProcedure = await _userProcedureService.Get(id);
            var task = await _procedureTaskService.GetProcedureTasks(userProcedure.ProcedureId);

            userProcedure.Status = status;
            await _userProcedureService.Update(userProcedure);

            return Ok();
        }
    }
}
