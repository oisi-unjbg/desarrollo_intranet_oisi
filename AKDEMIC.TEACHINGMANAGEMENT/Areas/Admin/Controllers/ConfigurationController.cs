using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ConfigurationViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/configuracion")]
    public class ConfigurationController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly AkdemicContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ICompetenceEvaluationService _competenceEvaluationService;

        public ConfigurationController(
            IConfigurationService configurationService,
            IOptions<CloudStorageCredentials> storageCredentials,
            AkdemicContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            ICompetenceEvaluationService competenceEvaluationService
            )
        {
            _configurationService = configurationService;
            _storageCredentials = storageCredentials;
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _competenceEvaluationService = competenceEvaluationService;
        }

        /// <summary>
        /// Vista principal donde se cargan las variables de configuración del sistema
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var earlyShiftEnd = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.EARLY_SHIFT_END);
            var lateShiftEnd = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.LATE_SHIFT_END);
            var nightShiftEnd = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.NIGHT_SHIFT_END);
            var evaluationsByUnit = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_UNIT);
            var conceptPerformanceEvaluation = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.CONCEPT_PERFORMANCE_EVALUATION);
            var performanceEvaluationRequired = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.PERFORMANCE_EVALUATION_REQUIRED);
            var curriculumCompentencie = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.ENABLED_CURRICULUM_COMPETENCIE);
            var conferenceAttendanceManagement = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.CONFERENCE_ATTENDANCE_MANAGEMENT);
            var careerDirectorAcademicYear = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.CAREER_DIRECTOR_GENERAL_ACADEMIC_YEAR);
            var enabledSyllabusValidation = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.ENABLED_SYLLABUS_VALIDATION);
            var evaluationsByCompetence = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_COMPETENCE);
            var enableBulkSaveGrades = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.ENABLE_BULK_SAVE_GRADES);
            var enableUpdateClass = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.ENABLE_UPDATE_CLASS);

            var enableTeacherUploadNonTeachingLoad = await GetConfiguration(ConstantHelpers.Configuration.TeacherManagement.ENABLE_TEACHER_UPLOAD_NON_TEACHING_LOAD);

            var loginBackgroundImagePath = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.TM_LOGIN_BACKGROUND_IMAGE);

            var evaluations = await _competenceEvaluationService.GetAll();

            if (!await _roleManager.RoleExistsAsync(ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL))
            {
                await _roleManager.CreateAsync(new ApplicationRole
                {
                    Name = ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL
                });
            }

            var careerDirectorGeneral = await _context.Users.Where(x => x.UserRoles.Any(y => y.Role.Name == ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL))
                .Select(x => new CareerDirectorGeneralViewModel
                {
                    FullName = x.FullName,
                    Id = x.Id
                })
                .ToListAsync();

            var model = new ConfigurationViewModel
            {
                EarlyShiftEnd = earlyShiftEnd.Value,
                LateShiftEnd = lateShiftEnd.Value,
                NightShiftEnd = nightShiftEnd.Value,
                EvaluationByUnits = Convert.ToBoolean(evaluationsByUnit.Value),
                ConceptPerformanceEvaluation = Guid.Parse(conceptPerformanceEvaluation.Value),
                PerformanceEvaluationRequired = Convert.ToBoolean(performanceEvaluationRequired.Value),
                EnabledCurriculumCompetencie = Convert.ToBoolean(curriculumCompentencie.Value),
                ConferenceAttendanceManagement = Convert.ToBoolean(conferenceAttendanceManagement.Value),
                CareerDirectorGeneralAcademicYear = Convert.ToInt32(careerDirectorAcademicYear.Value),
                EnabledSyllabusValidation = Convert.ToBoolean(enabledSyllabusValidation.Value),
                EvaluationsByCompetence = Convert.ToBoolean(evaluationsByCompetence.Value),
                EnableBulkSaveGrades = Convert.ToBoolean(enableBulkSaveGrades.Value),
                CareerDirectorGenerals = careerDirectorGeneral,
                LoginBackgroundImagePath = loginBackgroundImagePath,
                EnableUpdateClass = Convert.ToBoolean(enableUpdateClass.Value),
                EnableTeacherUploadNonTeachingLoad = Convert.ToBoolean(enableTeacherUploadNonTeachingLoad.Value),
                Evaluations = evaluations.Select(x => new CompetenceEvaluationViewmodel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Percentage = x.Percentage,
                    EvaluationTypeId = x.EvaluationTypeId,
                    EvaluationType = x.EvaluationType.Name
                }).ToList()
            };

            return View(model);
        }

        /// <summary>
        /// Actualiza las variables de configuracion
        /// </summary>
        /// <param name="model">Objeto que contiene las variables de configuración actualizadas</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar las variables de configuración.</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(ConfigurationViewModel model)
        {

            if (model.EvaluationByUnits && model.Evaluations != null && model.Evaluations.Sum(x => x.Percentage) > 100)
                return BadRequest("La suma de los porcentajes de las evaluaciones por competencia sobrepasa el límite de 100%.");

            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.EARLY_SHIFT_END, model.EarlyShiftEnd);
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.LATE_SHIFT_END, model.LateShiftEnd);
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.NIGHT_SHIFT_END, model.NightShiftEnd);
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_UNIT, $"{model.EvaluationByUnits}");
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.CONCEPT_PERFORMANCE_EVALUATION, $"{model.ConceptPerformanceEvaluation}");
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.PERFORMANCE_EVALUATION_REQUIRED, $"{model.PerformanceEvaluationRequired}");
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.ENABLED_CURRICULUM_COMPETENCIE, $"{model.EnabledCurriculumCompetencie}");
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.CONFERENCE_ATTENDANCE_MANAGEMENT, $"{model.ConferenceAttendanceManagement}");
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.CAREER_DIRECTOR_GENERAL_ACADEMIC_YEAR, $"{model.CareerDirectorGeneralAcademicYear}");
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.ENABLED_SYLLABUS_VALIDATION, $"{model.EnabledSyllabusValidation}");
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_COMPETENCE, $"{model.EvaluationsByCompetence}");
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.ENABLE_BULK_SAVE_GRADES, $"{model.EnableBulkSaveGrades}");
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.ENABLE_TEACHER_UPLOAD_NON_TEACHING_LOAD, $"{model.EnableTeacherUploadNonTeachingLoad}");
            await UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.ENABLE_UPDATE_CLASS, $"{model.EnableUpdateClass}");

            var evaluations = await _competenceEvaluationService.GetAll();
            await _competenceEvaluationService.DeleteRange(evaluations);

            if (model.Evaluations != null && model.Evaluations.Any())
            {
                var newEvaluations = new List<CompetenceEvaluation>();

                foreach (var item in model.Evaluations)
                {
                    var evaluation = new CompetenceEvaluation
                    {
                        Name = item.Name,
                        EvaluationTypeId = item.EvaluationTypeId,
                        Percentage = item.Percentage
                    };

                    newEvaluations.Add(evaluation);
                }

                await _competenceEvaluationService.InsertRange(newEvaluations);
            }

            var careerDirectorGeneral = await _context.Users.Where(x => x.UserRoles.Any(y => y.Role.Name == ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL)).ToListAsync();

            foreach (var item in careerDirectorGeneral)
                await _userManager.RemoveFromRoleAsync(item, ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL);


            if (model.CareerDirectorGeneralsIds != null)
            {
                var newCareerDirectorGeneral = await _context.Users.Where(x => model.CareerDirectorGeneralsIds.Contains(x.Id)).ToListAsync();

                foreach (var item in newCareerDirectorGeneral)
                    await _userManager.AddToRoleAsync(item, ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL);
            }

            if (model.LoginBackgroundImage != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var imagePath = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.TM_LOGIN_BACKGROUND_IMAGE);

                if (!string.IsNullOrEmpty(imagePath))
                    await storage.TryDelete(imagePath, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION);

                var fileUrl = await storage.UploadFile(model.LoginBackgroundImage.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION,
                    Path.GetExtension(model.LoginBackgroundImage.FileName));

                await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.TM_LOGIN_BACKGROUND_IMAGE, fileUrl);
            }

            return Ok();
        }

        /// <summary>
        /// Obtiene la variable de configuracion en base a los siguientes parámetros
        /// </summary>
        /// <param name="key">Identificador de la variable</param>
        /// <returns>Devuelve la entidad</returns>
        private async Task<Configuration> GetConfiguration(string key)
        {
            var entity = await _configurationService.GetByKey(key);
            if (entity == null)
            {
                entity = new Configuration
                {
                    Key = key,
                    Value = ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES[key]
                };

                await _configurationService.Insert(entity);
            }

            return entity;
        }

        /// <summary>
        /// Actualiza la variable de configuracion en base a los siguientes parámetros
        /// </summary>
        /// <param name="key">Identificador de la variable</param>
        /// <param name="value">Valor de la configuracion</param>
        /// <returns></returns>
        private async Task UpdateConfigurationValue(string key, string value)
        {
            var configuration = await _configurationService.GetByKey(key);
            if (configuration != null)
            {
                configuration.Value = value;
                await _configurationService.Update(configuration);
            }
        }

        #region Jobs

        /// <summary>
        /// Asigna los docentes responsables a aquellas secciones habilitadas en el periodo activo que solo tengan un docente asignado.
        /// </summary>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no asignar los docentes responsables.</returns>
        [HttpGet("asignar-docentes-responsables")]
        public async Task<IActionResult> AssignCourseCoordinator()
        {

            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var index = 0;
            var activeTerm = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).FirstOrDefaultAsync();

            if (activeTerm is null)
            {
                return BadRequest("No se encontró un periodo activo.");
            }

            var courseTerms = await _context.CourseTerms.Where(x => x.TermId == activeTerm.Id && x.Sections.Sum(y => y.TeacherSections.Count()) == 1 && !x.Sections.Any(y => y.TeacherSections.Any(z => z.TeacherId == x.CoordinatorId))).ToListAsync();
            var allTeacherSections = await _context.TeacherSections.Where(x => x.Section.CourseTerm.TermId == activeTerm.Id)
                .Select(x => new
                {
                    x.TeacherId,
                    x.Section.CourseTermId
                })
                .ToListAsync();

            foreach (var courseTerm in courseTerms)
            {
                var teacherSections = allTeacherSections.Where(x => x.CourseTermId == courseTerm.Id).ToList();

                if (teacherSections.Count() == 1)
                {
                    courseTerm.CoordinatorId = teacherSections.Select(x => x.TeacherId).FirstOrDefault();

                    index++;
                }
            }
            await _context.SaveChangesAsync();
            stopwatch.Stop();

            return Ok($"Se asignaron {index} docentes en {stopwatch.Elapsed}");
        }

        /// <summary>
        /// Asigna los docentes principales a aquellas secciones habilitadas en el periodo activo que solo tengan un docente asignado.
        /// </summary>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no asignar los docentes principales.</returns>
        [HttpGet("asignar-docente-principal-curso")]
        public async Task<IActionResult> AssignPrincipalTeacher()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var index = 0;
            var activeTerm = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).FirstOrDefaultAsync();

            if (activeTerm is null)
            {
                return BadRequest("No se encontró un periodo activo.");
            }

            var sections = await _context.Sections.Where(x => x.CourseTerm.TermId == activeTerm.Id && x.TeacherSections.Count() == 1 && !x.TeacherSections.Any(y => y.IsPrincipal)).ToListAsync();
            var allTeacherSections = await _context.TeacherSections.Where(x => x.Section.CourseTerm.TermId == activeTerm.Id).ToListAsync();

            foreach (var section in sections)
            {
                var teacherSections = allTeacherSections.Where(x => x.SectionId == section.Id).ToList();
                teacherSections.ForEach(y => y.IsPrincipal = true);
                index++;
            }

            await _context.SaveChangesAsync();
            stopwatch.Stop();
            return Ok($"Se asignaron {index} docentes en {stopwatch.Elapsed}");
        }

        /// <summary>
        /// Asigna los horarios a los docentes que sean unicos en las secciones habilitadas en el periodo actual
        /// </summary>
        /// <returns>Devuelve un Ok o BadRequest.</returns>
        [HttpGet("asignar-docente-unico-horario")]
        public async Task<IActionResult> AssignSchedulesToTeacher()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var sections = await _context.Sections.Where(x =>
            x.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE &&
            x.TeacherSections.Count() == 1 &&
            x.ClassSchedules.Any() &&
            x.ClassSchedules.Any(y => !y.TeacherSchedules.Any())).ToListAsync();

            var teacherSchedulesList = new List<TeacherSchedule>();

            var index = 0;

            foreach (var section in sections)
            {
                var teacherSections = await _context.TeacherSections.Where(x => x.SectionId == section.Id).ToListAsync();
                if (teacherSections.Count() > 1)
                    continue;

                var teacherId = teacherSections.Select(x => x.TeacherId).FirstOrDefault();

                var classSchedules = await _context.ClassSchedules.Where(x => x.SectionId == section.Id).ToListAsync();
                var teacherSchedules = await _context.TeacherSchedules.Where(x => x.ClassSchedule.SectionId == section.Id).ToListAsync();

                foreach (var item in classSchedules)
                {
                    if (!teacherSchedules.Any(y => y.ClassScheduleId == item.Id && y.TeacherId == teacherId))
                    {
                        teacherSchedulesList.Add(new TeacherSchedule
                        {
                            TeacherId = teacherId,
                            ClassScheduleId = item.Id
                        });
                        index++;
                    }
                }

            }

            await _context.TeacherSchedules.AddRangeAsync(teacherSchedulesList);
            await _context.SaveChangesAsync();
            stopwatch.Stop();
            return Ok($"Se han creado {index} docente-horario en {stopwatch.Elapsed}");
        }

        [HttpGet("generar-evaluaciones-competencia")]
        public async Task<IActionResult> GenerateEvaluationsByCompetence()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var evaluationsByUnits = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_UNIT));
            var evaluationsByCompetence = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_COMPETENCE));

            if (evaluationsByUnits)
                return BadRequest("Error : Las evaluaciones por unidades se encuentran habilitadas.");

            if (!evaluationsByCompetence)
                return BadRequest("Error : Las evaluaciones por competencias se encuentran deshabilitadas.");

            var courseTerms = await _context.CourseTerms.Where(x => x.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE && !x.Evaluations.Any()).ToListAsync();
            var evaluations = (await _competenceEvaluationService.GetAll()).ToList();
            var evaluationsToAdd = new List<Evaluation>();

            foreach (var item in courseTerms)
            {
                var evaluationsByCourseTerm = new List<Evaluation>();

                for (int i = 0; i < evaluations.Count(); i++)
                {
                    evaluationsByCourseTerm.Add(new Evaluation
                    {
                        Name = evaluations[i].Name,
                        Week = i + 1,
                        CourseTermId = item.Id,
                        EvaluationTypeId = evaluations[i].EvaluationTypeId,
                        Percentage = evaluations[i].Percentage
                    });
                }

                evaluationsToAdd.AddRange(evaluationsByCourseTerm);
            }

            await _context.Evaluations.AddRangeAsync(evaluationsToAdd);
            await _context.SaveChangesAsync();
            stopwatch.Stop();
            return Ok($"Se han creado {evaluationsToAdd.Count()} evaluaciones en {stopwatch.Elapsed}");
        }

        #endregion


    }
}
