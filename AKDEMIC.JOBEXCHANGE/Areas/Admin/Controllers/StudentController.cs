// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Degree;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.StudentViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.CENTRAL_ARCHIVE)]
    [Area("Admin")]
    [Route("admin/listado-alumnos")]
    public class StudentController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentService _studentService;
        private readonly IGradeReportService _gradeReportService;
        private readonly IRegistryPatternService _registryPatternService;
        private readonly IConfigurationService _configurationService;
        private readonly IUniversityAuthorityService _universityAuthorityService;
        private readonly IFacultyService _facultyService;

        public StudentController(
            IDataTablesService dataTablesService,
            IStudentService studentService,
            UserManager<ApplicationUser> userManager,
            ICoordinatorCareerService coordinatorCareerService,
            ICloudStorageService cloudStorageService,
            IGradeReportService gradeReportService,
            IRegistryPatternService registryPatternService,
            IConfigurationService configurationService,
            IUniversityAuthorityService universityAuthorityService,
            IFacultyService facultyService
        ) : base(userManager, coordinatorCareerService, cloudStorageService)
        {
            _dataTablesService = dataTablesService;
            _studentService = studentService;
            _gradeReportService = gradeReportService;
            _registryPatternService = registryPatternService;
            _configurationService = configurationService;
            _universityAuthorityService = universityAuthorityService;
            _facultyService = facultyService;
        }

        public IActionResult Index()
            => View();

        #region Egresados
        [HttpGet("{studentId}/registrar-datos-egresado")]
        public async Task<IActionResult> RegisterGraduated(Guid studentId)
        {
            var student = await _studentService.Get(studentId);

            if (student == null)
            {
                return RedirectToAction("Index", "Student");
            }

            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            if (userRoles.Contains(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
            {
                var coordinatorCareer = await _coordinatorCareerService.GetCoordinatorCareer(user.Id);
                if (!coordinatorCareer.Any(x => x.CareerId == student.CareerId))
                {
                    ErrorToastMessage("El coordinador no esta asociado a la escuela profesional del alumno", ConstantHelpers.MESSAGES.ERROR.TITLE);
                    return RedirectToAction("Index", "Student");
                }
            }

            var gradeReport = await _gradeReportService.GetByStudentIdAndGradeType(studentId, ConstantHelpers.GRADE_INFORM.DegreeType.GRADUATED);

            if (gradeReport == null)
            {
                gradeReport = new ENTITIES.Models.Intranet.GradeReport
                {
                    StudentId = student.Id,
                    Year = DateTime.UtcNow.Year,
                    GradeType = ConstantHelpers.GRADE_INFORM.DegreeType.GRADUATED,
                    Date = DateTime.UtcNow.Date
                };

                await _gradeReportService.Insert(gradeReport);
            }

            var model = new StudentGraduatedViewModel
            {
                StudentId = gradeReport.StudentId,
                GradeReportId = gradeReport.Id,
                CommisionInform = gradeReport.CommisionInform,
                CommisionInformDate = gradeReport.CommisionInformDate == null ? "" : gradeReport.CommisionInformDate.ToLocalDateFormat(),
                DegreeTitleCommision = gradeReport.DegreeTitleCommision,
                GraduatedCertificatePath = gradeReport.GraduatedCertificatePath,
                GraduatedResolution = gradeReport.GraduatedResolution,
                GraduatedResolutionPath = gradeReport.GraduatedResolutionPath,
                GraduatedResolutionDate = gradeReport.GraduatedResolutionDate == null ? "" : gradeReport.GraduatedResolutionDate.ToLocalDateFormat()
            };

            return View(model);
        }

        [HttpPost("registrar-datos-egresado/guardar")]
        public async Task<IActionResult> GraduatedSave(StudentGraduatedViewModel viewModel)
        {
            var gradeReport = await _gradeReportService.Get(viewModel.GradeReportId);

            if (gradeReport == null)
                return BadRequest("Sucedio un error");

            var student = await _studentService.Get(gradeReport.StudentId);

            if (student == null)
            {
                return BadRequest("Sucedio un error");
            }

            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            if (userRoles.Contains(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
            {
                var coordinatorCareer = await _coordinatorCareerService.GetCoordinatorCareer(user.Id);
                if (!coordinatorCareer.Any(x => x.CareerId == student.CareerId))
                {
                    return BadRequest("El coordinador no esta asociado a la escuela profesional del alumno");
                }
            }

            gradeReport.CommisionInform = viewModel.CommisionInform;
            gradeReport.DegreeTitleCommision = viewModel.DegreeTitleCommision;
            gradeReport.GraduatedResolution = viewModel.GraduatedResolution;

            if (!string.IsNullOrEmpty(viewModel.CommisionInformDate))
            {
                gradeReport.CommisionInformDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.CommisionInformDate);
            }

            if (!string.IsNullOrEmpty(viewModel.GraduatedResolutionDate))
            {
                gradeReport.GraduatedResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.GraduatedResolutionDate);
            }

            if (viewModel.GraduatedCertificateFile != null)
            {
                gradeReport.GraduatedCertificatePath = await _cloudStorageService.UploadFile(viewModel.GraduatedCertificateFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.GRADE_REPORT,
                    Path.GetExtension(viewModel.GraduatedCertificateFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            if (viewModel.GraduatedResolutionFile != null)
            {
                gradeReport.GraduatedResolutionPath = await _cloudStorageService.UploadFile(viewModel.GraduatedResolutionFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.GRADE_REPORT,
                    Path.GetExtension(viewModel.GraduatedResolutionFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }
            await _gradeReportService.Update(gradeReport);

            return Ok();
        }


        [HttpGet("egresado/datatable/get")]
        public async Task<IActionResult> GetStudentGraduatedDatatable(Guid? facultyId = null, Guid? careerId = null, string searchValue = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var careers = await GetUserRoleCareers(user);
            var sentParameters = _dataTablesService.GetSentParameters();
            var status = new List<int>
            {
                ConstantHelpers.Student.States.GRADUATED,
                ConstantHelpers.Student.States.BACHELOR,
                ConstantHelpers.Student.States.QUALIFIED
            };
            var result = await _studentService.GetStudentByStatusDatatable(sentParameters, status, searchValue, facultyId, careerId, careers);
            return Ok(result);
        }
        #endregion

        private async Task<List<Guid>> GetUserRoleCareers(ApplicationUser user)
        {
            List<Guid> careers = null;
            var userRoles = await _userManager.GetRolesAsync(user);

            if (userRoles.Contains(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
            {
                var coordinatorCareer = await _coordinatorCareerService.GetCoordinatorCareer(user.Id);
                careers = coordinatorCareer.Select(x => x.CareerId).Distinct().ToList();
            }

            return careers;
        }

        #region Bachiller
        [HttpGet("{studentId}/registrar-datos-bachiller")]
        public async Task<IActionResult> RegisterBachelor(Guid studentId)
        {
            var student = await _studentService.GetWithIncludes(studentId);

            if (student == null)
            {
                return RedirectToAction("Index", "Student");
            }

            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            if (userRoles.Contains(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
            {
                var coordinatorCareer = await _coordinatorCareerService.GetCoordinatorCareer(user.Id);
                if (!coordinatorCareer.Any(x => x.CareerId == student.CareerId))
                {
                    ErrorToastMessage("El coordinador no esta asociado a la escuela profesional del alumno", ConstantHelpers.MESSAGES.ERROR.TITLE);
                    return RedirectToAction("Index", "Student");
                }
            }

            bool entityAdded = false;
            var gradeReport = await _gradeReportService.GetByStudentIdAndGradeType(studentId, ConstantHelpers.GRADE_INFORM.DegreeType.BACHELOR);

            if (gradeReport == null)
            {
                gradeReport = new ENTITIES.Models.Intranet.GradeReport
                {
                    StudentId = student.Id,
                    Year = DateTime.UtcNow.Year,
                    GradeType = ConstantHelpers.GRADE_INFORM.DegreeType.BACHELOR,
                    Date = DateTime.UtcNow.Date
                };

                await _gradeReportService.Add(gradeReport);
                entityAdded = true;
            }

            var registryPattern = await _registryPatternService.GetByStudentIdAndGradeType(studentId, ConstantHelpers.GRADE_INFORM.DegreeType.BACHELOR);
            if (registryPattern == null)
            {
                registryPattern = new RegistryPattern();
                var universityAuthorities = await _universityAuthorityService.GetUniversityAuthoritiesList();
                var universityCode = await _configurationService.GetByKey(ConstantHelpers.Configuration.General.INSTITUTION_GRADE_CODE);
                var dean = await _facultyService.GetDeanById(student.Career.FacultyId);
                registryPattern.UniversityCode = universityCode != null ? universityCode.Value : "0000";
                registryPattern.StudentId = student.Id;
                registryPattern.GradeType = ConstantHelpers.GRADE_INFORM.DegreeType.BACHELOR;
                registryPattern.DocumentType = student.User.DocumentType;
                registryPattern.BussinesSocialReason = GeneralHelpers.GetInstitutionName();
                registryPattern.AcademicProgram = student.Career.Name;
                registryPattern.GradeAbbreviation = "B";
                registryPattern.ObtainingDegreeModality = ConstantHelpers.DEGREE_OBTENTION_MOD.VALUES[ConstantHelpers.DEGREE_OBTENTION_MOD.AUTOMATIC_BACHELOR];
                registryPattern.AcademicResponsible = "DECANO";
                registryPattern.GeneralSecretary = "SECRETARIO GENERAL";
                registryPattern.ManagingDirector = "RECTOR";
                //if (string.IsNullOrEmpty(student.Curriculum.AcademicDegreeBachelor))
                //    return RedirectToAction("Index", "Student");
                //registryPattern.AcademicDegreeDenomination = student.Curriculum.AcademicDegreeBachelor;
                registryPattern.RegistryNumber = $"{(await _registryPatternService.CurrentCountByGradeType(ConstantHelpers.GRADE_INFORM.DegreeType.BACHELOR) + 1).ToString():000}";


                if (universityAuthorities.Count == 0)
                {
                    registryPattern.GeneralSecretaryFullName = "";
                    registryPattern.ManagingDirectorFullName = "";
                }
                else
                {
                    var generalSecretary = universityAuthorities.Where(x => x.Type == ConstantHelpers.UNIVERSITY_AUTHORITY.TYPE.GENERAL_SECRETARY).FirstOrDefault();
                    var rector = universityAuthorities.Where(x => x.Type == ConstantHelpers.UNIVERSITY_AUTHORITY.TYPE.RECTOR).FirstOrDefault();
                    if (generalSecretary != null)
                    {
                        registryPattern.GeneralSecretaryFullName = generalSecretary.User.FullName;
                    }
                    if (rector != null)
                    {
                        registryPattern.ManagingDirectorFullName = rector.User.FullName;
                    }

                }
                if (dean != null)
                {
                    registryPattern.AcademicResponsibleFullName = dean;
                }

                await _registryPatternService.Add(registryPattern);
                entityAdded = true;
            }

            if (entityAdded)
            {
                await _gradeReportService.SaveChanges();
            }

            var model = new StudentBachelorViewModel
            {
                StudentId = gradeReport.StudentId,
                GradeReportId = gradeReport.Id,
                CommisionInform = gradeReport.CommisionInform,
                CommisionInformDate = gradeReport.CommisionInformDate == null ? "" : gradeReport.CommisionInformDate.ToLocalDateFormat(),
                DegreeTitleCommision = gradeReport.DegreeTitleCommision,
                //falta informapath?

                RegistryPatternId = registryPattern.Id,
                ResolutionByFacultyCouncilPath = registryPattern.ResolutionByFacultyCouncilPath,
                ResolutionDateByFacultyCouncil = registryPattern.ResolutionDateByFacultyCouncil == null ? "" : registryPattern.ResolutionDateByFacultyCouncil.ToLocalDateFormat(),
                ResolutionNumberByFacultyCouncil = registryPattern.ResolutionNumberByFacultyCouncil,

                ResolutionByUniversityCouncilPath = registryPattern.ResolutionByUniversityCouncilPath,
                ResolutionDateByUniversityCouncil = registryPattern.ResolutionDateByUniversityCouncil == null ? "" : registryPattern.ResolutionDateByUniversityCouncil.ToLocalDateFormat(),
                ResolutionNumber = registryPattern.ResolutionNumber,

                DegreeGradeFilePath = registryPattern.DegreeGradeFilePath
            };

            return View(model);
        }

        [HttpPost("registrar-datos-bachiller/guardar")]
        public async Task<IActionResult> BachelorSave(StudentBachelorViewModel viewModel)
        {
            var gradeReport = await _gradeReportService.Get(viewModel.GradeReportId);
            var registryPattern = await _registryPatternService.Get(viewModel.RegistryPatternId);

            if (gradeReport == null || registryPattern == null)
                return BadRequest("Sucedio un error");

            var student = await _studentService.Get(gradeReport.StudentId);

            if (student == null)
            {
                return BadRequest("Sucedio un error");
            }

            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            if (userRoles.Contains(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
            {
                var coordinatorCareer = await _coordinatorCareerService.GetCoordinatorCareer(user.Id);
                if (!coordinatorCareer.Any(x => x.CareerId == student.CareerId))
                {
                    return BadRequest("El coordinador no esta asociado a la escuela profesional del alumno");
                }
            }

            gradeReport.CommisionInform = viewModel.CommisionInform;
            gradeReport.DegreeTitleCommision = viewModel.DegreeTitleCommision;

            if (!string.IsNullOrEmpty(viewModel.CommisionInformDate))
            {
                gradeReport.CommisionInformDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.CommisionInformDate);
            }
            //InformeDigital falta

            //Seccion de registryPattern
            registryPattern.ResolutionNumberByFacultyCouncil = viewModel.ResolutionNumberByFacultyCouncil;
            if (!string.IsNullOrEmpty(viewModel.ResolutionDateByFacultyCouncil))
            {
                registryPattern.ResolutionDateByFacultyCouncil = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ResolutionDateByFacultyCouncil);
            }

            if (viewModel.ResolutionByFacultyCouncilFile != null)
            {
                registryPattern.ResolutionByFacultyCouncilPath = await _cloudStorageService.UploadFile(viewModel.ResolutionByFacultyCouncilFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.REGISTRY_PATTERN,
                    Path.GetExtension(viewModel.ResolutionByFacultyCouncilFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            registryPattern.ResolutionNumber = viewModel.ResolutionNumber;
            if (!string.IsNullOrEmpty(viewModel.ResolutionDateByUniversityCouncil))
            {
                registryPattern.ResolutionDateByUniversityCouncil = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ResolutionDateByUniversityCouncil);
            }

            await _gradeReportService.SaveChanges();

            return Ok();
        }

        [HttpGet("bachiller/datatable/get")]
        public async Task<IActionResult> GetStudentBachelorDatatable(Guid? facultyId = null, Guid? careerId = null, string searchValue = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var careers = await GetUserRoleCareers(user);
            var sentParameters = _dataTablesService.GetSentParameters();
            var status = new List<int>
            {
                ConstantHelpers.Student.States.BACHELOR,
                ConstantHelpers.Student.States.QUALIFIED
            };
            var result = await _studentService.GetStudentByStatusDatatable(sentParameters, status, searchValue, facultyId, careerId, careers);
            return Ok(result);
        }

        #endregion

        #region Titulado
        [HttpGet("{studentId}/registrar-datos-titulado")]
        public async Task<IActionResult> RegisterTitled(Guid studentId)
        {
            var student = await _studentService.GetWithIncludes(studentId);

            if (student == null)
            {
                return RedirectToAction("Index", "Student");
            }

            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            if (userRoles.Contains(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
            {
                var coordinatorCareer = await _coordinatorCareerService.GetCoordinatorCareer(user.Id);
                if (!coordinatorCareer.Any(x => x.CareerId == student.CareerId))
                {
                    ErrorToastMessage("El coordinador no esta asociado a la escuela profesional del alumno", ConstantHelpers.MESSAGES.ERROR.TITLE);
                    return RedirectToAction("Index", "Student");
                }
            }

            bool entityAdded = false;
            var gradeReport = await _gradeReportService.GetByStudentIdAndGradeType(studentId, ConstantHelpers.GRADE_INFORM.DegreeType.PROFESIONAL_TITLE);

            if (gradeReport == null)
            {
                gradeReport = new ENTITIES.Models.Intranet.GradeReport
                {
                    StudentId = student.Id,
                    Year = DateTime.UtcNow.Year,
                    GradeType = ConstantHelpers.GRADE_INFORM.DegreeType.PROFESIONAL_TITLE,
                    Date = DateTime.UtcNow.Date
                };

                await _gradeReportService.Add(gradeReport);
                entityAdded = true;
            }

            var registryPattern = await _registryPatternService.GetByStudentIdAndGradeType(studentId, ConstantHelpers.GRADE_INFORM.DegreeType.PROFESIONAL_TITLE);
            if (registryPattern == null)
            {
                registryPattern = new RegistryPattern();
                var universityAuthorities = await _universityAuthorityService.GetUniversityAuthoritiesList();
                var universityCode = await _configurationService.GetByKey(ConstantHelpers.Configuration.General.INSTITUTION_GRADE_CODE);
                var dean = await _facultyService.GetDeanById(student.Career.FacultyId);
                registryPattern.UniversityCode = universityCode != null ? universityCode.Value : "0000";
                registryPattern.StudentId = student.Id;
                registryPattern.GradeType = ConstantHelpers.GRADE_INFORM.DegreeType.PROFESIONAL_TITLE;
                registryPattern.DocumentType = student.User.DocumentType;
                registryPattern.BussinesSocialReason = GeneralHelpers.GetInstitutionName();
                registryPattern.AcademicProgram = student.Career.Name;
                registryPattern.GradeAbbreviation = "T";
                registryPattern.ObtainingDegreeModality = ConstantHelpers.DEGREE_OBTENTION_MOD.VALUES[ConstantHelpers.DEGREE_OBTENTION_MOD.NO_SPECIFY];
                registryPattern.AcademicResponsible = "DECANO";
                registryPattern.GeneralSecretary = "SECRETARIO GENERAL";
                registryPattern.ManagingDirector = "RECTOR";
                //if (string.IsNullOrEmpty(student.Curriculum.AcademicDegreeBachelor))
                //    return RedirectToAction("Index", "Student");
                //registryPattern.AcademicDegreeDenomination = student.Curriculum.AcademicDegreeBachelor;
                registryPattern.RegistryNumber = $"{(await _registryPatternService.CurrentCountByGradeType(ConstantHelpers.GRADE_INFORM.DegreeType.PROFESIONAL_TITLE) + 1).ToString():000}";


                if (universityAuthorities.Count == 0)
                {
                    registryPattern.GeneralSecretaryFullName = "";
                    registryPattern.ManagingDirectorFullName = "";
                }
                else
                {
                    var generalSecretary = universityAuthorities.Where(x => x.Type == ConstantHelpers.UNIVERSITY_AUTHORITY.TYPE.GENERAL_SECRETARY).FirstOrDefault();
                    var rector = universityAuthorities.Where(x => x.Type == ConstantHelpers.UNIVERSITY_AUTHORITY.TYPE.RECTOR).FirstOrDefault();
                    if (generalSecretary != null)
                    {
                        registryPattern.GeneralSecretaryFullName = generalSecretary.User.FullName;
                    }
                    if (rector != null)
                    {
                        registryPattern.ManagingDirectorFullName = rector.User.FullName;
                    }

                }
                if (dean != null)
                {
                    registryPattern.AcademicResponsibleFullName = dean;
                }

                await _registryPatternService.Add(registryPattern);
                entityAdded = true;
            }

            if (entityAdded)
            {
                await _gradeReportService.SaveChanges();
            }

            var model = new StudentQualifiedViewModel
            {
                StudentId = gradeReport.StudentId,
                GradeReportId = gradeReport.Id,
                CommisionInform = gradeReport.CommisionInform,
                CommisionInformDate = gradeReport.CommisionInformDate == null ? "" : gradeReport.CommisionInformDate.ToLocalDateFormat(),
                DegreeTitleCommision = gradeReport.DegreeTitleCommision,
                //falta informapath?

                RegistryPatternId = registryPattern.Id,
                ResolutionByFacultyCouncilPath = registryPattern.ResolutionByFacultyCouncilPath,
                ResolutionDateByFacultyCouncil = registryPattern.ResolutionDateByFacultyCouncil == null ? "" : registryPattern.ResolutionDateByFacultyCouncil.ToLocalDateFormat(),
                ResolutionNumberByFacultyCouncil = registryPattern.ResolutionNumberByFacultyCouncil,

                ResolutionByUniversityCouncilPath = registryPattern.ResolutionByUniversityCouncilPath,
                ResolutionDateByUniversityCouncil = registryPattern.ResolutionDateByUniversityCouncil == null ? "" : registryPattern.ResolutionDateByUniversityCouncil.ToLocalDateFormat(),
                ResolutionNumber = registryPattern.ResolutionNumber,

                DegreeGradeFilePath = registryPattern.DegreeGradeFilePath,

                SustainabilityMode = ConstantHelpers.THESIS_SUPPORT_MODALITY.VALUES.ContainsKey(registryPattern.SustainabilityMode) ?
                    ConstantHelpers.THESIS_SUPPORT_MODALITY.VALUES[registryPattern.SustainabilityMode] : "",
                DegreeSustentationDate = registryPattern.DegreeSustentationDate == null ? "" : registryPattern.DegreeSustentationDate.ToLocalDateFormat(),
                InvestigationLine = registryPattern.InvestigationLine,
                ApplicationSector = registryPattern.ApplicationSector,
                RecordSustentationFilePath = registryPattern.RecordSustentationFilePath
            };

            return View(model);
        }

        [HttpPost("registrar-datos-titulado/guardar")]
        public async Task<IActionResult> TitledSave(StudentQualifiedViewModel viewModel)
        {
            var gradeReport = await _gradeReportService.Get(viewModel.GradeReportId);
            var registryPattern = await _registryPatternService.Get(viewModel.RegistryPatternId);

            if (gradeReport == null || registryPattern == null)
                return BadRequest("Sucedio un error");

            var student = await _studentService.Get(gradeReport.StudentId);

            if (student == null)
            {
                return BadRequest("Sucedio un error");
            }

            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            if (userRoles.Contains(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
            {
                var coordinatorCareer = await _coordinatorCareerService.GetCoordinatorCareer(user.Id);
                if (!coordinatorCareer.Any(x => x.CareerId == student.CareerId))
                {
                    return BadRequest("El coordinador no esta asociado a la escuela profesional del alumno");
                }
            }

            gradeReport.CommisionInform = viewModel.CommisionInform;
            gradeReport.DegreeTitleCommision = viewModel.DegreeTitleCommision;

            if (!string.IsNullOrEmpty(viewModel.CommisionInformDate))
            {
                gradeReport.CommisionInformDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.CommisionInformDate);
            }
            //InformeDigital falta

            //Seccion de registryPattern
            registryPattern.ResolutionNumberByFacultyCouncil = viewModel.ResolutionNumberByFacultyCouncil;
            if (!string.IsNullOrEmpty(viewModel.ResolutionDateByFacultyCouncil))
            {
                registryPattern.ResolutionDateByFacultyCouncil = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ResolutionDateByFacultyCouncil);
            }

            if (viewModel.ResolutionByFacultyCouncilFile != null)
            {
                registryPattern.ResolutionByFacultyCouncilPath = await _cloudStorageService.UploadFile(viewModel.ResolutionByFacultyCouncilFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.REGISTRY_PATTERN,
                    Path.GetExtension(viewModel.ResolutionByFacultyCouncilFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            registryPattern.ResolutionNumber = viewModel.ResolutionNumber;
            if (!string.IsNullOrEmpty(viewModel.ResolutionDateByUniversityCouncil))
            {
                registryPattern.ResolutionDateByUniversityCouncil = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ResolutionDateByUniversityCouncil);
            }

            if (viewModel.ResolutionByUniversityCouncilFile != null)
            {
                registryPattern.ResolutionByUniversityCouncilPath = await _cloudStorageService.UploadFile(viewModel.ResolutionByUniversityCouncilFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.REGISTRY_PATTERN,
                    Path.GetExtension(viewModel.ResolutionByUniversityCouncilFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            if (viewModel.DegreeGradeFile != null)
            {
                registryPattern.DegreeGradeFilePath = await _cloudStorageService.UploadFile(viewModel.DegreeGradeFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.REGISTRY_PATTERN,
                    Path.GetExtension(viewModel.DegreeGradeFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            registryPattern.InvestigationLine = viewModel.InvestigationLine;
            registryPattern.ApplicationSector = viewModel.ApplicationSector;

            if (viewModel.RecordSustentationFile != null)
            {
                registryPattern.RecordSustentationFilePath = await _cloudStorageService.UploadFile(viewModel.RecordSustentationFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.REGISTRY_PATTERN,
                    Path.GetExtension(viewModel.RecordSustentationFile.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            await _gradeReportService.SaveChanges();

            return Ok();
        }

        [HttpGet("titulado/datatable/get")]
        public async Task<IActionResult> GetStudentQualifiedDatatable(Guid? facultyId = null, Guid? careerId = null, string searchValue = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var careers = await GetUserRoleCareers(user);
            var sentParameters = _dataTablesService.GetSentParameters();
            var status = new List<int>
            {
                ConstantHelpers.Student.States.QUALIFIED
            };
            var result = await _studentService.GetStudentByStatusDatatable(sentParameters, status, searchValue, facultyId, careerId, careers);
            return Ok(result);
        }
        #endregion
    }
}
