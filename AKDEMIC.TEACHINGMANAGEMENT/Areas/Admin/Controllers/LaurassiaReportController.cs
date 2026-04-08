// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.LaurassiaReportViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Extensions;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using AKDEMIC.TEACHINGMANAGEMENT.Services;
using AKDEMIC.TEACHINGMANAGEMENT.Services.Teams;
using AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx;
using AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx.Models;
using AKDEMIC.TEACHINGMANAGEMENT.Services.Zoom;
using AKDEMIC.TEACHINGMANAGEMENT.Services.Zoom.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.REPORT_QUERIES + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.OTI_SUPPORT + "," +
        ConstantHelpers.ROLES.DEAN)]
    [Area("Admin")]
    [Route("admin/reportes/aulavirtual")]
    public class LaurassiaReportController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly ITermService _termService;
        private readonly IUserService _userService;
        private readonly ITeamService _teamService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IZoomService _zoomService;
        private readonly IWebExService _webexService;

        public LaurassiaReportController(UserManager<ApplicationUser> userManager,
            AkdemicContext context,
            ITermService termService,
            ITeamService teamService,
            IUserService userService,
            IZoomService zoomService,
            IWebExService webexService,
            IDataTablesService dataTablesService
            ) : base(userManager)
        {
            _context = context;
            _termService = termService;
            _teamService = teamService;
            _userService = userService;
            _webexService = webexService;
            _zoomService = zoomService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Vista de las actividades
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet("actividades")]
        public async Task<IActionResult> Activities()
        {
            var activeTerm = await _termService.GetActiveTerm();
            ViewBag.Term = activeTerm.Name;
            return View();
        }

        /// <summary>
        /// Obtiene las actividades creadas en base a los siguientes parámetros
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="teacher">Texto busqueda docente</param>
        /// <param name="course">Texto busqueda curso</param>
        /// <param name="activity">Tipo Actividad</param>
        /// <param name="academicDepartment">Identificador del departamento académico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-actividades")]
        public async Task<IActionResult> GetActivities(Guid? careerId, string teacher, string course, int activity, Guid? academicDepartment)
        {
            var user = await _userService.GetUserByClaim(User);
            var parameters = _dataTablesService.GetSentParameters();
            var activeTerm = await _termService.GetActiveTerm();
            var careers = new List<Guid>();
            IEnumerable<ActivityDetailViewModel> list = new List<ActivityDetailViewModel>();

            var recordsTotal = 0;
            var recordsFiltered = 0;

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR))
            {
                careers = await _context.Careers.Where(x => x.CareerDirectorId == user.Id || x.AcademicCoordinatorId == user.Id || x.AcademicDepartmentDirectorId == user.Id).Select(x => x.Id).ToListAsync();
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN))
            {
                careers = await _context.Careers.Where(x => x.Faculty.DeanId == user.Id || x.Faculty.SecretaryId == user.Id).Select(x => x.Id).ToListAsync();
            }

            if (activity == 1 || activity == 0)
            {
                var forumsQuery = _context.VForums.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    forumsQuery = forumsQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    forumsQuery = forumsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await forumsQuery.CountAsync();

                if (careerId.HasValue)
                {
                    forumsQuery = forumsQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    forumsQuery = forumsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    forumsQuery = forumsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    forumsQuery = forumsQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await forumsQuery.CountAsync();

                var forumsList = await forumsQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Name,
                    Date = x.DateBegin,
                    Activity = "Foros",
                    Section = x.Content.Section.Code,
                    DateBegin = x.DateBegin.ToString("dd/MM/yyyy HH:mm"),
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(forumsList);
            }
            if (activity == 2 || activity == 0)
            {
                var examsQuery = _context.VExams.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    examsQuery = examsQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    examsQuery = examsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await examsQuery.CountAsync();

                if (careerId.HasValue)
                {
                    examsQuery = examsQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    examsQuery = examsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    examsQuery = examsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    examsQuery = examsQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await examsQuery.CountAsync();

                var examsList = await examsQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Title,
                    Date = x.DateBegin,
                    Activity = "Exámenes",
                    Section = x.Content.Section.Code,
                    DateBegin = x.DateBegin.ToString("dd/MM/yyyy HH:mm"),
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(examsList);
            }
            if (activity == 4 || activity == 0)
            {
                var unitsQuery = _context.Resources.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    unitsQuery = unitsQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    unitsQuery = unitsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await unitsQuery.CountAsync();

                if (careerId.HasValue)
                {
                    unitsQuery = unitsQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    unitsQuery = unitsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    unitsQuery = unitsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    unitsQuery = unitsQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await unitsQuery.CountAsync();

                var unitsList = await unitsQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Name,
                    Activity = "Unidades",
                    Date = x.CreatedAt.Value,
                    Section = x.Content.Section.Code,
                    DateBegin = x.CreatedAt.Value.ToString("dd/MM/yyyy HH:mm"),
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(unitsList);
            }
            if (activity == 5 || activity == 0)
            {
                var readingsQuery = _context.Readings.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    readingsQuery = readingsQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    readingsQuery = readingsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await readingsQuery.CountAsync();

                if (careerId.HasValue)
                {
                    readingsQuery = readingsQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    readingsQuery = readingsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    readingsQuery = readingsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    readingsQuery = readingsQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await readingsQuery.CountAsync();

                var readingsList = await readingsQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Title,
                    Date = x.CreatedAt.HasValue ? x.CreatedAt.Value : DateTime.UtcNow,
                    Activity = "Lecturas",
                    Section = x.Content.Section.Code,
                    DateBegin = x.CreatedAt.HasValue ? x.CreatedAt.Value.ToString("dd/MM/yyyy HH:mm") : "-",
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(readingsList);
            }
            if (activity == 6 || activity == 0)
            {
                var homeworksQuery = _context.Homeworks.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    homeworksQuery = homeworksQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    homeworksQuery = homeworksQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await homeworksQuery.CountAsync();

                if (careerId.HasValue)
                {
                    homeworksQuery = homeworksQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    homeworksQuery = homeworksQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    homeworksQuery = homeworksQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    homeworksQuery = homeworksQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await homeworksQuery.CountAsync();

                var readingsList = await homeworksQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Title,
                    Date = x.DateBegin,
                    Activity = "Tareas",
                    Section = x.Content.Section.Code,
                    DateBegin = x.DateBegin.ToString("dd/MM/yyyy HH:mm"),
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(readingsList);
            }
            if (activity == 7 || activity == 0)
            {
                var videoconferencesQuery = _context.VirtualClass.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await videoconferencesQuery.CountAsync();

                if (careerId.HasValue)
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await videoconferencesQuery.CountAsync();

                var videoconferencesList = await videoconferencesQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Name,
                    Date = x.Start,
                    Activity = "Videoconferencias",
                    Section = x.Content.Section.Code,
                    DateBegin = x.Start.ToString("dd/MM/yyyy HH:mm"),
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(videoconferencesList);
            }

            list = list.OrderBy(x => x.Date).Skip(parameters.PagingFirstRecord).Take(parameters.RecordsPerDraw);

            var result = new
            {
                Data = list,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        /// <summary>
        /// Reporte que contiene el listado de las actividades (foros, exámenes, unidades, tareas, lecturas, conferencias) de los cursos habilitados para el periodo actual.
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="teacher">Texto búsqueda docente</param>
        /// <param name="course">Texto búsqueda curso</param>
        /// <param name="academicDepartment">Identificador del departamento académico</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("get-actividades/descarga")]
        public async Task<IActionResult> ReportConsolidated(Guid? careerId, string teacher, string course, int activity, Guid? academicDepartment)
        {
            var user = await _userService.GetUserByClaim(User);
            var parameters = _dataTablesService.GetSentParameters();
            var activeTerm = await _termService.GetActiveTerm();
            var careers = new List<Guid>();
            IEnumerable<ActivityDetailViewModel> list = new List<ActivityDetailViewModel>();

            var recordsTotal = 0;
            var recordsFiltered = 0;

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR))
            {
                careers = await _context.Careers.Where(x => x.CareerDirectorId == user.Id || x.AcademicCoordinatorId == user.Id || x.AcademicDepartmentDirectorId == user.Id).Select(x => x.Id).ToListAsync();
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN))
            {
                careers = await _context.Careers.Where(x => x.Faculty.DeanId == user.Id || x.Faculty.SecretaryId == user.Id).Select(x => x.Id).ToListAsync();
            }

            if (activity == 1 || activity == 0)
            {
                var forumsQuery = _context.VForums.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    forumsQuery = forumsQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    forumsQuery = forumsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await forumsQuery.CountAsync();

                if (careerId.HasValue)
                {
                    forumsQuery = forumsQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    forumsQuery = forumsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    forumsQuery = forumsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    forumsQuery = forumsQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await forumsQuery.CountAsync();

                var forumsList = await forumsQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Name,
                    Date = x.DateBegin,
                    Activity = "Foros",
                    Section = x.Content.Section.Code,
                    DateBegin = x.DateBegin.ToString("dd/MM/yyyy HH:mm"),
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(forumsList);
            }
            if (activity == 2 || activity == 0)
            {
                var examsQuery = _context.VExams.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    examsQuery = examsQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    examsQuery = examsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await examsQuery.CountAsync();

                if (careerId.HasValue)
                {
                    examsQuery = examsQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    examsQuery = examsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    examsQuery = examsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    examsQuery = examsQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await examsQuery.CountAsync();

                var examsList = await examsQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Title,
                    Date = x.DateBegin,
                    Activity = "Exámenes",
                    Section = x.Content.Section.Code,
                    DateBegin = x.DateBegin.ToString("dd/MM/yyyy HH:mm"),
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(examsList);
            }
            if (activity == 4 || activity == 0)
            {
                var unitsQuery = _context.Resources.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    unitsQuery = unitsQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    unitsQuery = unitsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await unitsQuery.CountAsync();

                if (careerId.HasValue)
                {
                    unitsQuery = unitsQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    unitsQuery = unitsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    unitsQuery = unitsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    unitsQuery = unitsQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await unitsQuery.CountAsync();

                var unitsList = await unitsQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Name,
                    Activity = "Unidades",
                    Date = x.CreatedAt.Value,
                    Section = x.Content.Section.Code,
                    DateBegin = x.CreatedAt.Value.ToString("dd/MM/yyyy HH:mm"),
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(unitsList);
            }
            if (activity == 5 || activity == 0)
            {
                var readingsQuery = _context.Readings.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    readingsQuery = readingsQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    readingsQuery = readingsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await readingsQuery.CountAsync();

                if (careerId.HasValue)
                {
                    readingsQuery = readingsQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    readingsQuery = readingsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    readingsQuery = readingsQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    readingsQuery = readingsQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await readingsQuery.CountAsync();

                var readingsList = await readingsQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Title,
                    Date = x.CreatedAt.HasValue ? x.CreatedAt.Value : DateTime.UtcNow,
                    Activity = "Lecturas",
                    Section = x.Content.Section.Code,
                    DateBegin = x.CreatedAt.HasValue ? x.CreatedAt.Value.ToString("dd/MM/yyyy HH:mm") : "-",
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(readingsList);
            }
            if (activity == 6 || activity == 0)
            {
                var homeworksQuery = _context.Homeworks.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    homeworksQuery = homeworksQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    homeworksQuery = homeworksQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await homeworksQuery.CountAsync();

                if (careerId.HasValue)
                {
                    homeworksQuery = homeworksQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    homeworksQuery = homeworksQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    homeworksQuery = homeworksQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    homeworksQuery = homeworksQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await homeworksQuery.CountAsync();

                var readingsList = await homeworksQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Title,
                    Date = x.DateBegin,
                    Activity = "Tareas",
                    Section = x.Content.Section.Code,
                    DateBegin = x.DateBegin.ToString("dd/MM/yyyy HH:mm"),
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(readingsList);
            }
            if (activity == 7 || activity == 0)
            {
                var videoconferencesQuery = _context.VirtualClass.AsNoTracking().Where(x => x.Content.Section.CourseTerm.TermId == activeTerm.Id);

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                }
                else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
                }

                var total = await videoconferencesQuery.CountAsync();

                if (careerId.HasValue)
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId);
                }
                if (academicDepartment.HasValue)
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
                }
                if (!string.IsNullOrEmpty(teacher))
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    videoconferencesQuery = videoconferencesQuery.Where(x => x.Content.Section.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                }

                var filtered = await videoconferencesQuery.CountAsync();

                var videoconferencesList = await videoconferencesQuery.Select(x => new ActivityDetailViewModel
                {
                    Name = x.Name,
                    Date = x.Start,
                    Activity = "Videoconferencias",
                    Section = x.Content.Section.Code,
                    DateBegin = x.Start.ToString("dd/MM/yyyy HH:mm"),
                    Course = $"{x.Content.Section.CourseTerm.Course.Code} - {x.Content.Section.CourseTerm.Course.Name}",
                    Teacher = string.Join(" | ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name
                }).ToListAsync();

                recordsTotal += total;
                recordsFiltered += filtered;
                list = list.Union(videoconferencesList);
            }

            var result = list.OrderBy(x => x.Date).ToList();

            //REPORT

            const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var package = new ExcelPackage();

            var ws = package.Workbook.Worksheets.Add($"Actividades");

            int nextRow = 3;
            int columns = 8;

            // TITLE
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 18;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "REPORTE DE ACTIVIDADES";
            nextRow += 4;

            {
                ws.Cells[$"B{nextRow}"].Value = "Escuela";
                ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}"].Value = "Curso";
                ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"D{nextRow}"].Value = "Grupo";
                ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"E{nextRow}"].Value = "Profesor";
                ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"F{nextRow}"].Value = "Actividad";
                ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"G{nextRow}"].Value = "Nombre";
                ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"H{nextRow}"].Value = "Fecha de inicio";
                ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                nextRow++;

                for (int i = 0; i < result.Count(); i++)
                {
                    var row = result[i];
                    if (row != null)
                    {
                        ws.Cells[$"B{nextRow}"].Value = $"{row.Deparment.Trim()}";
                        ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}"].Value = $"{row.Course.Trim()}";
                        ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"D{nextRow}"].Value = $"{row.Section.Trim()}";
                        ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"E{nextRow}"].Value = $"{row.Teacher}";
                        ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"F{nextRow}"].Value = $"{row.Activity}";
                        ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"G{nextRow}"].Value = $"{row.Name.Trim()}";
                        ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}"].Value = row.DateBegin;
                        ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        nextRow++;
                    }
                }

                if (result.Count == 0)
                {
                    ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                    ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "No se encontraron registros coincidentes";
                }

                nextRow++;
            }

            //Assign borders
            var modelCells = ws.Cells["B7"];
            var modelRows = result.Count + 7;
            var modelRange = "B7:" + EpPlusExtension.GetWord(columns) + modelRows.ToString();
            var modelTable = ws.Cells[modelRange];

            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

            ws.Column(1).Width = 5;
            ws.Column(2).Width = 50;
            ws.Column(3).Width = 50;
            ws.Column(4).Width = 5;
            ws.Column(5).Width = 50;
            ws.Column(6).Width = 20;
            ws.Column(7).Width = 50;
            ws.Column(8).Width = 20;

            using (var range = ws.Cells[7, 2, 7, columns])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
            }
            return File(package.GetAsByteArray(), XlsxContentType, "Reporte de actividades.xlsx");
        }

        /// <summary>
        /// Vista donde se encuentra la cantidad de foros, exámenes, unidades, tareas, lecturas, conferencias de los cursos habilitados para el periodo actual.
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet("consolidado-actividades")]
        public async Task<IActionResult> ActivitiesConsolidated()
        {
            var activeTerm = await _termService.GetActiveTerm();
            ViewBag.Term = activeTerm.Name;
            return View();
        }

        /// <summary>
        /// Reporte que contiene el listado de las actividades (foros, exámenes, unidades, tareas, lecturas, conferencias) de los cursos habilitados para el periodo actual.
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="teacher">Texto búsqueda docente</param>
        /// <param name="course">Texto búsqueda curso</param>
        /// <param name="section">Texto búsqueda sección</param>
        /// <param name="academicDepartment">Identificador del departamento académico</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("get-consolidado-actividades/descarga")]
        public async Task<IActionResult> ReportConsolidated(Guid? careerId, string teacher, string course, string section, Guid? academicDepartment)
        {
            var user = await _userService.GetUserByClaim(User);
            var activeTerm = await _termService.GetActiveTerm();
            var careers = new List<Guid>();

            var query = _context.Sections.Where(x => x.CourseTerm.TermId == activeTerm.Id).AsNoTracking();

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR))
            {
                careers = await _context.Careers.Where(x => x.CareerDirectorId == user.Id || x.AcademicCoordinatorId == user.Id || x.AcademicDepartmentDirectorId == user.Id).Select(x => x.Id).ToListAsync();
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
            {
                careers = await _context.Careers.Where(x => x.Faculty.DeanId == user.Id || x.Faculty.SecretaryId == user.Id).Select(x => x.Id).ToListAsync();
            }

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
            {
                query = query.Where(x => careers.Contains(x.CourseTerm.Course.CareerId.Value));
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
            {
                query = query.Where(x => x.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
            }

            if (careerId.HasValue)
            {
                query = query.Where(x => x.CourseTerm.Course.CareerId == careerId.Value);
            }
            if (!string.IsNullOrEmpty(teacher))
            {
                query = query.Where(x => x.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
            }
            if (!string.IsNullOrEmpty(course))
            {
                query = query.Where(x => x.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()));
            }
            if (!string.IsNullOrEmpty(section))
            {
                query = query.Where(x => x.Code.ToUpper().Contains(section.ToUpper()));
            }
            if (academicDepartment.HasValue)
            {
                query = query.Where(x => x.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
            }

            var recordsFiltered = await query.CountAsync();

            var _result = await query
                .Select(x => new
                {
                    Id = x.Id,
                    Teacher = string.Join(" | ", x.TeacherSections.Select(y => y.Teacher.User.FullName).ToList()),
                    Section = x.Code,
                    Cycle = x.CourseTerm.Course.AcademicYearCourses.Select(y => y.AcademicYear).FirstOrDefault(),
                    Students = x.StudentSections.Count(),
                    Deparment = x.CourseTerm.Course.Career == null ? "" : x.CourseTerm.Course.Career.Name,
                    CourseCode = x.CourseTerm.Course.Code,
                    CourseName = x.CourseTerm.Course.Name,
                }).ToListAsync();

            var hashSet = _result.Select(x => x.Id).ToHashSet();

            var forums = await _context.VForums.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
            var readings = await _context.Readings.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
            var homeworks = await _context.Homeworks.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
            var units = await _context.Resources.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
            var exams = await _context.VExams.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
            var classes = await _context.VirtualClass.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();

            var result = _result.Select(x => new
            {
                Id = x.Id,
                Teacher = x.Teacher,
                Section = x.Section,
                Cycle = x.Cycle,
                Students = x.Students,
                Deparment = x.Deparment,
                CourseCode = x.CourseCode,
                CourseName = x.CourseName,
                Units = units.Count(y => y == x.Id),
                Exams = exams.Count(y => y == x.Id),
                Forums = forums.Count(y => y == x.Id),
                Readings = readings.Count(y => y == x.Id),
                Homeworks = homeworks.Count(y => y == x.Id),
                Classes = classes.Count(y => y == x.Id)
            }).ToList();

            //REPORT

            const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var package = new ExcelPackage();

            var ws = package.Workbook.Worksheets.Add($"Actividades");

            int nextRow = 3;
            int columns = 15;

            // TITLE
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 18;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "REPORTE CONSOLIDADO DE ACTIVIDADES";
            nextRow += 4;

            {
                ws.Cells[$"B{nextRow}"].Value = "#";
                ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}"].Value = "Escuela";
                ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"D{nextRow}"].Value = "Código";
                ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"E{nextRow}"].Value = "Curso";
                ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"F{nextRow}"].Value = "Ciclo";
                ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"G{nextRow}"].Value = "Grupo";
                ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"H{nextRow}"].Value = "Profesor";
                ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"I{nextRow}"].Value = "Estudiantes";
                ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"J{nextRow}"].Value = "Foros";
                ws.Cells[$"J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"K{nextRow}"].Value = "Evaluaciones";
                ws.Cells[$"K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"L{nextRow}"].Value = "Unidades";
                ws.Cells[$"L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"M{nextRow}"].Value = "Lecturas";
                ws.Cells[$"M{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"N{nextRow}"].Value = "Tareas";
                ws.Cells[$"N{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"O{nextRow}"].Value = "Videoconferencias";
                ws.Cells[$"O{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                nextRow++;

                for (int i = 0; i < result.Count(); i++)
                {
                    var row = result[i];
                    if (row != null)
                    {
                        ws.Cells[$"B{nextRow}"].Value = i + 1;
                        ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}"].Value = $"{row.Deparment.Trim()}";
                        ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"D{nextRow}"].Value = $"{row.CourseCode}";
                        ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"E{nextRow}"].Value = $"{row.CourseName.Trim()}";
                        ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"F{nextRow}"].Value = $"{row.Cycle}";
                        ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"G{nextRow}"].Value = $"{row.Section}";
                        ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}"].Value = $"{row.Teacher}";
                        ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"I{nextRow}"].Value = row.Students;
                        ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"J{nextRow}"].Value = row.Forums;
                        ws.Cells[$"J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"K{nextRow}"].Value = row.Exams;
                        ws.Cells[$"K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"L{nextRow}"].Value = row.Units;
                        ws.Cells[$"L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"M{nextRow}"].Value = row.Readings;
                        ws.Cells[$"M{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"N{nextRow}"].Value = row.Homeworks;
                        ws.Cells[$"N{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"O{nextRow}"].Value = row.Classes;
                        ws.Cells[$"O{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        nextRow++;
                    }
                }

                if (result.Count == 0)
                {
                    ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                    ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "No se encontraron registros coincidentes";
                }

                nextRow++;
            }

            //Assign borders
            var modelCells = ws.Cells["B7"];
            var modelRows = result.Count + 7;
            var modelRange = "B7:" + EpPlusExtension.GetWord(columns) + modelRows.ToString();
            var modelTable = ws.Cells[modelRange];

            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

            ws.Column(1).Width = 5;
            ws.Column(2).Width = 5;
            ws.Column(3).Width = 25;
            ws.Column(4).Width = 10;
            ws.Column(5).Width = 40;
            ws.Column(6).Width = 5;
            ws.Column(7).Width = 5;
            ws.Column(8).Width = 40;
            ws.Column(9).Width = 12;
            ws.Column(10).Width = 12;
            ws.Column(11).Width = 12;
            ws.Column(12).Width = 12;
            ws.Column(13).Width = 12;
            ws.Column(14).Width = 12;
            ws.Column(15).Width = 12;

            using (var range = ws.Cells[7, 2, 7, columns])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
            }
            return File(package.GetAsByteArray(), XlsxContentType, "Consolidado de actividades.xlsx");
        }

        /// <summary>
        /// Obtiene el listado de las actividades (foros, exámenes, unidades, tareas, lecturas, conferencias) de los cursos habilitados para el periodo actual.
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="teacher">Texto búsqueda docente</param>
        /// <param name="course">Texto búsqueda curso</param>
        /// <param name="section">Texto búsqueda sección</param>
        /// <param name="academicDepartment">Identificador del departamento académico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-consolidado-actividades")]
        public async Task<IActionResult> GetActivitiesConsolidated(Guid? careerId, string teacher, string course, string section, Guid? academicDepartment)
        {
            var activeTerm = await _termService.GetActiveTerm();
            var sentParameters = _dataTablesService.GetSentParameters();
            var user = await _userService.GetUserByClaim(User);
            var careers = new List<Guid>();

            var query = _context.Sections.Where(x => x.CourseTerm.TermId == activeTerm.Id).AsNoTracking();

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR))
            {
                careers = await _context.Careers.Where(x => x.CareerDirectorId == user.Id || x.AcademicCoordinatorId == user.Id || x.AcademicDepartmentDirectorId == user.Id).Select(x => x.Id).ToListAsync();
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
            {
                careers = await _context.Careers.Where(x => x.Faculty.DeanId == user.Id || x.Faculty.SecretaryId == user.Id).Select(x => x.Id).ToListAsync();
            }

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
            {
                query = query.Where(x => careers.Contains(x.CourseTerm.Course.CareerId.Value));
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
            {
                query = query.Where(x => x.TeacherSections.Any(y => y.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id));
            }

            Expression<Func<Section, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.CourseTerm.Course.Career.Name);
                    break;
                case "1":
                    orderByPredicate = ((x) => x.CourseTerm.Course.Code);
                    break;
                case "2":
                    orderByPredicate = ((x) => x.CourseTerm.Course.Name);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.Code);
                    break;
                case "5":
                    orderByPredicate = ((x) => x.VForums.Count);
                    break;
                case "6":
                    orderByPredicate = ((x) => x.VExams.Count);
                    break;
                case "7":
                    orderByPredicate = ((x) => x.Contents.Count);
                    break;
                case "8":
                    orderByPredicate = ((x) => x.Homeworks.Count);
                    break;
                case "9":
                    orderByPredicate = ((x) => x.Readings.Count);
                    break;
                case "10":
                    orderByPredicate = ((x) => x.VirtualClasses.Count);
                    break;
            }

            if (careerId.HasValue)
            {
                query = query.Where(x => x.CourseTerm.Course.CareerId == careerId.Value);
            }
            if (!string.IsNullOrEmpty(teacher))
            {
                query = query.Where(x => x.TeacherSections.Any(y => y.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper())));
            }
            if (!string.IsNullOrEmpty(course))
            {
                query = query.Where(x => x.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.CourseTerm.Course.Name.ToUpper().Contains(course.ToUpper()));
            }
            if (!string.IsNullOrEmpty(section))
            {
                query = query.Where(x => x.Code.ToUpper().Contains(section.ToUpper()));
            }
            if (academicDepartment.HasValue)
            {
                query = query.Where(x => x.TeacherSections.Any(y => y.Teacher.AcademicDepartmentId == academicDepartment));
            }

            var recordsFiltered = await query.CountAsync();

            var _result = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    Id = x.Id,
                    Teacher = string.Join(" | ", x.TeacherSections.Select(y => y.Teacher.User.FullName).ToList()),
                    Section = x.Code,
                    Cycle = x.CourseTerm.Course.AcademicYearCourses.Select(y => y.AcademicYear).FirstOrDefault(),
                    Students = x.StudentSections.Count(),
                    Deparment = x.CourseTerm.Course.Career == null ? "" : x.CourseTerm.Course.Career.Name,
                    CourseCode = x.CourseTerm.Course.Code,
                    CourseName = x.CourseTerm.Course.Name,
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw).ToListAsync();

            var hashSet = _result.Select(x => x.Id).ToHashSet();

            var forums = await _context.VForums.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
            var readings = await _context.Readings.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
            var homeworks = await _context.Homeworks.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
            var units = await _context.Resources.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
            var exams = await _context.VExams.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
            var classes = await _context.VirtualClass.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();

            var data = _result.Select(x => new
            {
                Id = x.Id,
                Teacher = x.Teacher,
                Section = x.Section,
                Cycle = x.Cycle,
                Students = x.Students,
                Deparment = x.Deparment,
                CourseCode = x.CourseCode,
                CourseName = x.CourseName,
                Units = units.Count(y => y == x.Id),
                Exams = exams.Count(y => y == x.Id),
                Forums = forums.Count(y => y == x.Id),
                Readings = readings.Count(y => y == x.Id),
                Homeworks = homeworks.Count(y => y == x.Id),
                Classes = classes.Count(y => y == x.Id)
            }).ToList();

            int recordsTotal = data.Count;

            var result = new
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de las actividades
        /// </summary>
        /// <param name="sectionId">Identificador de la sección</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("detalle-actividades/{sectionId}")]
        public async Task<IActionResult> GetActivityDetail(Guid sectionId)
        {
            #region activities

            var exams = await _context.VExams.AsNoTracking().Where(x => x.Content.SectionId == sectionId).Select(x => new
            {
                name = x.Title,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            var forums = await _context.VForums.AsNoTracking().Where(x => x.Content.SectionId == sectionId).Select(x => new
            {
                name = x.Name,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            var readings = await _context.Readings.AsNoTracking().Where(x => x.Content.SectionId == sectionId).Select(x => new
            {
                name = x.Title,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            var homeworks = await _context.Homeworks.AsNoTracking().Where(x => x.Content.SectionId == sectionId).Select(x => new
            {
                name = x.Title,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            var resources = await _context.Resources.AsNoTracking().Where(x => x.Content.SectionId == sectionId).Select(x => new
            {
                name = x.Name,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            var classes = await _context.VirtualClass.AsNoTracking().Where(x => x.Content.SectionId == sectionId).Select(x => new
            {
                name = x.Name,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            #endregion activities

            var section = await _context.Sections.AsNoTracking().Where(x => x.Id == sectionId).Select(x => new
            {
                termId = x.CourseTerm.TermId,
                courseId = x.CourseTerm.CourseId,
                term = x.CourseTerm.Term.Name,
                code = x.Code,
                course = x.CourseTerm.Course.Name,
                faculty = x.CourseTerm.Course.Career.Faculty.Name,
                career = x.CourseTerm.Course.Career.Name,
                teacher = x.TeacherSections.Select(y => y.Teacher.User.FullName).FirstOrDefault()
            }).FirstOrDefaultAsync();

            var units = await _context.CourseSyllabus
                .AsNoTracking()
                .Where(x => x.CourseId == section.courseId && x.TermId == section.termId)
                .Select(x => x.ListCourseUnit.Select(y => new
                {
                    order = y.WeekNumberStart,
                    id = y.Id,
                    name = y.Name,
                    text = $"Semana {y.WeekNumberStart} al {y.WeekNumberEnd}",
                    contents = y.Contents.Where(x => x.SectionId == sectionId).Select(z => new
                    {
                        name = z.Name,
                        id = z.Id
                    }).ToList()
                }).OrderBy(y => y.order).ToList()).FirstOrDefaultAsync();


            byte[] reportBytes;
            var XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var package = new ExcelPackage();

            var ws = package.Workbook.Worksheets.Add("Detalle de actividades");

            var nextRow = 3;

            ws.Cells[$"A{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:I{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:I{nextRow}"].Value = "REPORTE DETALLADO DE ACTIVIDADES";
            ws.Cells[$"A{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            nextRow += 2;

            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PERIODO ACADÉMICO";
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Value = section.term;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PROFESOR";
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Value = section.teacher;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "GRUPO";
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Value = section.code;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CURSO";
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Value = section.course;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FACULTAD / CARRERA";
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Value = $"{section.faculty} / {section.career}";
            ws.Cells[$"C{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow += 2;

            #region labels

            ws.Cells[$"A{nextRow + 2}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 2}"].Value = "FOROS";
            ws.Cells[$"A{nextRow + 2}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 2}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"A{nextRow + 3}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 3}"].Value = "EXÁMENES";
            ws.Cells[$"A{nextRow + 3}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 3}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"A{nextRow + 4}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 4}"].Value = "UNIDADES";
            ws.Cells[$"A{nextRow + 4}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 4}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"A{nextRow + 5}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 5}"].Value = "TAREAS";
            ws.Cells[$"A{nextRow + 5}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 5}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"A{nextRow + 6}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 6}"].Value = "LECTURAS";
            ws.Cells[$"A{nextRow + 6}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 6}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"A{nextRow + 7}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 7}"].Value = "CONFERENCIAS";
            ws.Cells[$"A{nextRow + 7}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 7}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            #endregion labels

            var colNumber = 2;
            var unitsCount = units.Count();
            var contentCount = 1;

            for (var i = 0; i < units.Count; i++)
            {
                var unit = units[i];
                var contents = unit.contents.Count;

                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Merge = true;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Value = $"U{i + 1}";
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"A{nextRow + 9 + i}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"A{nextRow + 9 + i}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"A{nextRow + 9 + i}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow + 9 + i}"].Value = $"U{i + 1}";
                ws.Cells[$"A{nextRow + 9 + i}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"A{nextRow + 9 + i}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"B{nextRow + 9 + i}:G{nextRow + 9 + i}"].Merge = true;
                ws.Cells[$"B{nextRow + 9 + i}:G{nextRow + 9 + i}"].Value = unit.name;
                ws.Cells[$"B{nextRow + 9 + i}:G{nextRow + 9 + i}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"B{nextRow + 9 + i}:G{nextRow + 9 + i}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"H{nextRow + 9 + i}:I{nextRow + 9 + i}"].Merge = true;
                ws.Cells[$"H{nextRow + 9 + i}:I{nextRow + 9 + i}"].Value = unit.text;
                ws.Cells[$"H{nextRow + 9 + i}:I{nextRow + 9 + i}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"H{nextRow + 9 + i}:I{nextRow + 9 + i}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                for (var j = 0; j < unit.contents.Count; j++)
                {
                    var content = unit.contents[j];
                    var examsCount = exams.Where(x => x.contentId == content.id).Count();
                    var forumsCount = forums.Where(x => x.contentId == content.id).Count();
                    var readingsCount = readings.Where(x => x.contentId == content.id).Count();
                    var resourcesCount = resources.Where(x => x.contentId == content.id).Count();
                    var homeworksCount = homeworks.Where(x => x.contentId == content.id).Count();
                    var classesCount = classes.Where(x => x.contentId == content.id).Count();

                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 1}"].Style.Font.Bold = true;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 1}"].Value = $"S{contentCount}";
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 1}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 1}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Value = $"S{contentCount}";
                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"B{nextRow + 9 + unitsCount + contentCount}:I{nextRow + 9 + unitsCount + contentCount}"].Merge = true;
                    ws.Cells[$"B{nextRow + 9 + unitsCount + contentCount}:I{nextRow + 9 + unitsCount + contentCount}"].Value = content.name;
                    ws.Cells[$"B{nextRow + 9 + unitsCount + contentCount}:I{nextRow + 9 + unitsCount + contentCount}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"B{nextRow + 9 + unitsCount + contentCount}:I{nextRow + 9 + unitsCount + contentCount}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    contentCount++;

                    #region activities

                    //forums
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 2}"].Value = forumsCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 2}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 2}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    //exams
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 3}"].Value = examsCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 3}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 3}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    //resources
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 4}"].Value = resourcesCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 4}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 4}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    //homeworks
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 5}"].Value = homeworksCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 5}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 5}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    //readings
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 6}"].Value = readingsCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 6}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 6}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    //readings
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 7}"].Value = classesCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 7}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 7}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    #endregion activities
                }

                var examsUnitCount = exams.Where(x => x.unitId == unit.id).Count();
                var forumsUnitCount = forums.Where(x => x.unitId == unit.id).Count();
                var classesUnitCount = classes.Where(x => x.unitId == unit.id).Count();
                var readingsUnitCount = readings.Where(x => x.unitId == unit.id).Count();
                var resourcesUnitCount = resources.Where(x => x.unitId == unit.id).Count();
                var homeworksUnitCount = homeworks.Where(x => x.unitId == unit.id).Count();

                #region total

                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 1}"].Style.Font.Bold = true;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 1}"].Value = "Total";
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 1}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 1}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                #region activities

                //forums
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 2}"].Value = forumsUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 2}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 2}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                //exams                                         
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 3}"].Value = examsUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 3}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 3}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                //resources                                   
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 4}"].Value = resourcesUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 4}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 4}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                //homeworks                                
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 5}"].Value = homeworksUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 5}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 5}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                //readings                                     
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 6}"].Value = readingsUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 6}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 6}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                //classes                                     
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 7}"].Value = classesUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 7}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 7}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                #endregion activities

                #endregion total

                colNumber += (contents + 1);
            }

            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Value = $"TOTAL";
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Style.Font.Bold = true;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Value = $"GENERAL";
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            //forums
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 2}"].Value = forums.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 2}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 2}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            //exams
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 3}"].Value = exams.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 3}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 3}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            //resources
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 4}"].Value = resources.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 4}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 4}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            //homeworks
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 5}"].Value = homeworks.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 5}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 5}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            //readings
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 6}"].Value = readings.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 6}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 6}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            //readings
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 7}"].Value = classes.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 7}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 7}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);


            ws.Column(1).Width = 15;

            using (ExcelPackage pack = package)
            {
                reportBytes = pack.GetAsByteArray();
            }

            return File(reportBytes, XlsxContentType, "Reporte detallado de actividades.xlsx");
        }

        #region Select

        /// <summary>
        /// Obtiene el listado de periodos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("periodos")]
        public async Task<IActionResult> GetTerms()
        {
            var result = await _context.Terms.AsNoTracking().OrderByDescending(x => x.StartDate).Select(x => new
            {
                id = x.Id,
                text = x.Name,
                selected = x.IsActive ? true : false
            }).ToListAsync();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de departamentos académicos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("departamentos-academicos")]
        public async Task<IActionResult> GetAcademicDepartments()
        {
            var user = await _userService.GetUserByClaim(User);

            var query = _context.AcademicDepartments.AsNoTracking();

            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
            {
                query = query.Where(x => x.AcademicDepartmentDirectorId == user.Id);
            }

            var result = await query.OrderBy(x => x.Name).Select(x => new
            {
                id = x.Id.ToString(),
                text = x.Name,
                selected = false
            }).ToListAsync();

            result.Insert(0, new { id = "", text = "Todos", selected = true });

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de escuelas profesionales
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("escuelas")]
        public async Task<IActionResult> GetCareers()
        {
            var query = _context.Careers.AsNoTracking();

            var user = await _userService.GetUserByClaim(User);

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR))
            {
                query = query.Where(x => x.CareerDirectorId == user.Id);
            }

            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
            {
                query = query.Where(x => x.AcademicDepartmentDirectorId == user.Id);
            }

            if (User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
            {
                query = query.Where(x => x.Faculty.DeanId == user.Id || x.Faculty.SecretaryId == user.Id);
            }

            var result = await query.OrderBy(x => x.Name).Select(x => new
            {
                id = x.Id.ToString(),
                text = x.Name,
                selected = false
            }).ToListAsync();

            result.Insert(0, new { id = "", text = "Todos", selected = true });

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de planes de estudio
        /// </summary>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("plan-de-estudios/{careerId?}")]
        public async Task<IActionResult> GetCurriculums(Guid? careerId)
        {
            try
            {
                var query = _context.Curriculums.AsNoTracking();

                if (careerId.HasValue)
                {
                    query = query.Where(x => x.CareerId == careerId);
                }

                if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR))
                {
                    var user = await _userService.GetUserByClaim(User);
                    query = query.Where(x => x.Career.CareerDirectorId == user.Id);
                }

                var result = await query.Select(x => new
                {
                    id = x.Id.ToString(),
                    text = $"{x.Career.Name} - {x.Name}",
                    selected = false
                }).ToListAsync();

                result = result.OrderBy(x => x.text).ToList();

                result.Insert(0, new { id = "", text = "Todos", selected = true });

                return Ok(new { items = result });
            }
            catch (Exception e)
            {
                throw;
            }
        }

        #endregion

        #region Videoconference

        /// <summary>
        /// Vista de videoconferencias integradas 
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet("videoconferencias")]
        public async Task<IActionResult> Videconferences()
        {
            var activeTerm = await _termService.GetActiveTerm();
            ViewBag.Term = activeTerm.Name;
            return View();
        }

        /// <summary>
        /// Reporte que contiene la cantidad de videoconferencias agrupadas por escuelas profesionales
        /// </summary>
        /// <param name="termId">Identificador del periodo academico</param>
        /// <param name="start">Fec. Inicio</param>
        /// <param name="end">Fec. Fin</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("videconferencias-integradas-por-escuela/{termId?}")]
        public async Task<IActionResult> IntegratedVideoconferencesPerCareer(Guid? termId, string start, string end)
        {
            var query = _context.VirtualClass.AsNoTracking().Where(x => x.Integration != Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE).AsQueryable();

            var now = DateTime.UtcNow.ToDefaultTimeZone();

            query = query.Where(x => x.End <= now);

            if (termId.HasValue)
            {
                query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }
            else
            {
                query = query.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            DateTime? dateStart;
            DateTime? dateEnd;

            if (!string.IsNullOrEmpty(start))
            {
                dateStart = DateTime.ParseExact(start, "dd/MM/yyyy", null);
                query = query.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(end))
            {
                dateEnd = DateTime.ParseExact(end, "dd/MM/yyyy", null);
                query = query.Where(x => x.End <= dateEnd);
            }

            var result = await query.Select(x => x.Content.Section.CourseTerm.Course.Career.Name).ToListAsync();

            var total = result.GroupBy(x => x).Where(x => x.Count() != 0);

            var categories = total.Select(x => x.Key).ToList();

            var data = total.Select(x => x.Count()).ToList();

            return Ok(new { categories, data });
        }

        /// <summary>
        /// Listado de docentes detallando la cantidad de clases virtuales y su la duración total
        /// </summary>
        /// <param name="termId">Identificador del periodo</param>
        /// <param name="startQ">Fec. Inicio</param>
        /// <param name="endQ">Fec. Fin</param>
        /// <param name="teacher">Texto búsqueda docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("videconferencias-integradas-por-docente")]
        public async Task<IActionResult> IntegratedVideoconferencesPerTeacher(Guid? termId, string startQ, string endQ, string teacher, Guid? academicDepartmentId)
        {
            var parameters = _dataTablesService.GetSentParameters();

            var teacherQuery = _context.Teachers.AsNoTracking();

            var user = await _userService.GetUserByClaim(User);

            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
            {
                teacherQuery = teacherQuery.Where(x => x.AcademicDepartment.AcademicDepartmentDirectorId == user.Id);
            }

            var recordsTotal = await teacherQuery.CountAsync();

            if (!string.IsNullOrEmpty(teacher))
            {
                teacherQuery = teacherQuery.Where(x => x.User.FullName.ToUpper().Contains(teacher.ToUpper()) || x.User.Dni.Contains(teacher.ToUpper()) || x.User.UserName.ToUpper().Contains(teacher.ToUpper()));
            }

            if (academicDepartmentId.HasValue)
            {
                teacherQuery = teacherQuery.Where(x => x.AcademicDepartmentId == academicDepartmentId);
            }

            var filteredcount = await teacherQuery.CountAsync();

            var _vcsQuery = _context.VirtualClass.AsNoTracking().Where(x => x.Integration != Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE && x.VirtualClassCredentialId != null && x.VirtualClassCredential.Teacher != null).AsQueryable();

            var now = DateTime.UtcNow.ToDefaultTimeZone();

            _vcsQuery = _vcsQuery.Where(x => x.End <= now);

            if (termId.HasValue)
            {
                _vcsQuery = _vcsQuery.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }
            else
            {
                _vcsQuery = _vcsQuery.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            if (academicDepartmentId.HasValue)
            {
                _vcsQuery = _vcsQuery.Where(x => x.VirtualClassCredential.Teacher.AcademicDepartmentId == academicDepartmentId);
            }

            DateTime? dateStart;
            DateTime? dateEnd;

            if (!string.IsNullOrEmpty(startQ))
            {
                dateStart = DateTime.ParseExact(startQ, "dd/MM/yyyy", null);
                _vcsQuery = _vcsQuery.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(endQ))
            {
                dateEnd = DateTime.ParseExact(endQ, "dd/MM/yyyy", null);
                _vcsQuery = _vcsQuery.Where(x => x.End <= dateEnd);
            }

            var vcsQuery = _vcsQuery.Select(x => new
            {
                teacherId = x.VirtualClassCredential.TeacherId,
                duration = (int)x.End.Subtract(x.Start).TotalMinutes
            });

            var query = teacherQuery.Select(x => new
            {
                dni = x.User.Dni,
                username = x.User.UserName,
                teacher = x.User.FullName,
                teacherId = x.UserId,
                careerId = x.CareerId,
                login = x.User.UserLogins.OrderByDescending(x => x.LastLogin).Select(y => y.LastLogin.ToString("dd/MM/yyyy HH:mm")).FirstOrDefault()
            }).AsQueryable();

            var __result = await query.Skip(parameters.PagingFirstRecord).Take(parameters.RecordsPerDraw).ToListAsync();

            var _result = __result.Select(x => new
            {
                login = x.login == null ? "No ingresó" : x.login,
                username = x.username,
                teacher = x.teacher,
                teacherId = x.teacherId,
                classes = vcsQuery.Where(y => y.teacherId == x.teacherId).Select(x => x.duration).ToList()
            }).ToList();

            var list = _result.Select(x => new
            {
                login = x.login,
                username = x.username,
                teacher = x.teacher,
                teacherId = x.teacherId,
                count = x.classes == null ? 0 : x.classes.Count(),
                duration = x.classes == null ? "0 min" : x.classes.Sum() + " min",
                durationNumber = x.classes == null ? 0 : x.classes.Sum()
            }).ToList();

            var result = new
            {
                Data = list,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = filteredcount,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        /// <summary>
        /// Reporte detallado de las videoconferencia del docente
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="startQ">Fec. Inicio</param>
        /// <param name="endQ">Fec. Fin</param>
        /// <param name="teacher">Texto búsqueda docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("videconferencias-integradas-por-docente/detallado")]
        public async Task<IActionResult> IntegratedVideoconferencesPerTeacherDetail(Guid? termId, string startQ, string endQ, string teacher, Guid? academicDepartmentId)
        {
            var user = await _userService.GetUserByClaim(User);

            var vcsQuery = _context.VirtualClass.AsNoTracking().Where(x => x.Integration != Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE && x.VirtualClassCredentialId != null && x.VirtualClassCredential.Teacher != null).AsQueryable();

            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
            {
                vcsQuery = vcsQuery.Where(x => x.VirtualClassCredential.Teacher.AcademicDepartment.AcademicDepartmentDirectorId == user.Id);
            }

            if (!string.IsNullOrEmpty(teacher))
            {
                vcsQuery = vcsQuery.Where(x => x.VirtualClassCredential.Teacher.User.FullName.ToUpper().Contains(teacher.ToUpper()) || x.VirtualClassCredential.Teacher.User.Dni.Contains(teacher.ToUpper()) || x.VirtualClassCredential.Teacher.User.UserName.ToUpper().Contains(teacher.ToUpper()));
            }

            var academicDepartment = "-";

            if (academicDepartmentId.HasValue)
            {
                vcsQuery = vcsQuery.Where(x => x.VirtualClassCredential.Teacher.AcademicDepartmentId == academicDepartmentId);
                academicDepartment = await _context.AcademicDepartments.Where(x => x.Id == academicDepartmentId).Select(x => x.Name).FirstOrDefaultAsync();
            }

            var term = "-";

            if (termId.HasValue)
            {
                vcsQuery = vcsQuery.Where(x => x.Content.Section.CourseTerm.TermId == termId);
                term = await _context.Terms.Where(x => x.Id == termId).Select(x => x.Name).FirstOrDefaultAsync();
            }
            else
            {
                vcsQuery = vcsQuery.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
                term = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Name).FirstOrDefaultAsync();
            }

            var now = DateTime.UtcNow.ToDefaultTimeZone();

            vcsQuery = vcsQuery.Where(x => x.End <= now);

            DateTime? dateStart = null;
            DateTime? dateEnd = null;

            if (!string.IsNullOrEmpty(startQ))
            {
                dateStart = DateTime.ParseExact(startQ, "dd/MM/yyyy", null);
                vcsQuery = vcsQuery.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(endQ))
            {
                dateEnd = DateTime.ParseExact(endQ, "dd/MM/yyyy", null);
                vcsQuery = vcsQuery.Where(x => x.End <= dateEnd);
            }

            var result = await vcsQuery.OrderBy(x => x.Content.Section.CourseTerm.Course.Code).ThenBy(x => x.Content.Section.Code).Select(x => new
            {
                term = x.Content.Section.CourseTerm.Term.Name,
                course = $"{x.Content.Section.CourseTerm.Course.Code.Trim()} - {x.Content.Section.CourseTerm.Course.Name.Trim()}",
                section = x.Content.Section.Code,
                teacher = x.VirtualClassCredential.Teacher.User.FullName,
                teacherId = x.VirtualClassCredential.TeacherId,
                sectionId = x.Content.SectionId,
                duration = (int)x.End.Subtract(x.Start).TotalMinutes
            }).ToListAsync();

            var data = result.GroupBy(x => $"{x.teacherId}-{x.sectionId}").Where(x => x.Count() > 0).ToList();

            const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var package = new ExcelPackage();

            var ws = package.Workbook.Worksheets.Add($"Reporte detallado");

            var nextRow = 2;
            var columns = 8;

            // TITLE
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 18;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "REPORTE DETALLADO DE VIDEOCONFERENCIAS INTEGRADAS POR DOCENTE";
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            nextRow += 3;

            // TEACHER AND COURSE
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "PERIODO ACADÉMICO";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Value = term;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "DEPARTAMENTO ACADÉMICO";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Value = academicDepartment;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "FECHA INICIO";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Value = dateStart.HasValue ? dateStart.Value.ToString("dddd, dd MMMM yyyy - HH:mm:ss") : "-";
            ws.Cells[$"D{nextRow}:H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "FECHA FIN";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Value = dateEnd.HasValue ? dateEnd.Value.ToString("dddd, dd MMMM yyyy - HH:mm:ss") : "-"; ;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "FILTRO DOCENTE";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Value = teacher;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow += 2;

            ws.Cells[$"B{nextRow}"].Value = "#";
            ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"C{nextRow}"].Value = "Periodo";
            ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"D{nextRow}"].Value = "Curso";
            ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"E{nextRow}"].Value = "Sección";
            ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"F{nextRow}"].Value = "Docente";
            ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"G{nextRow}"].Value = "Clases";
            ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"H{nextRow}"].Value = "Minutos";
            ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            nextRow++;

            for (var i = 0; i < data.Count(); i++)
            {
                var row = data[i];
                if (row != null)
                {
                    ws.Cells[$"B{nextRow}"].Value = i + 1;
                    ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"C{nextRow}"].Value = row.First().term;
                    ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"D{nextRow}"].Value = row.First().course;
                    ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"E{nextRow}"].Value = row.First().section;
                    ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"F{nextRow}"].Value = row.First().teacher;
                    ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"G{nextRow}"].Value = row.Count();
                    ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"H{nextRow}"].Value = row.Sum(x => x.duration);
                    ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    nextRow++;
                }
            }

            if (result.Count == 0)
            {
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "No se encontraron registros";
            }

            nextRow++;

            //Assign borders
            var modelCells = ws.Cells["B11"];
            var modelRows = data.Count + 11;
            var modelRange = "B11:" + EpPlusExtension.GetWord(columns) + modelRows.ToString();
            var modelTable = ws.Cells[modelRange];

            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

            ws.Column(1).Width = 5;
            ws.Column(2).Width = 5;
            ws.Column(3).Width = 35;
            ws.Column(4).Width = 55;
            ws.Column(5).Width = 10;
            ws.Column(6).Width = 50;
            ws.Column(7).Width = 8;
            ws.Column(8).Width = 18;

            using (var range = ws.Cells[11, 2, 11, columns])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
            }
            return File(package.GetAsByteArray(), XlsxContentType, "Reporte detallado de videoconferencias integradas por docente.xlsx");
        }

        /// <summary>
        /// Listado de videoconferencias por docentes
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="startQ">Fec. Inicio</param>
        /// <param name="endQ">Fec. Fin</param>
        /// <param name="teacherId">Identificador del docente</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("videoconferencias-por-docente/{teacherId}/get")]
        public async Task<IActionResult> GetVirtualClasses(Guid? termId, string startQ, string endQ, string teacherId)
        {
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.VirtualClass.AsNoTracking().Where(x => x.VirtualClassCredential.TeacherId == teacherId).AsQueryable();

            var user = await _userService.GetUserByClaim(User);

            if (termId.HasValue)
            {
                query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }
            else
            {
                query = query.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            DateTime? dateStart;
            DateTime? dateEnd;

            if (!string.IsNullOrEmpty(startQ))
            {
                dateStart = DateTime.ParseExact(startQ, "dd/MM/yyyy", null).ToUtcDateTime();
                query = query.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(endQ))
            {
                dateEnd = DateTime.ParseExact(endQ, "dd/MM/yyyy", null).ToUtcDateTime();
                query = query.Where(x => x.End <= dateEnd);
            }

            var now = DateTime.UtcNow;

            query = query.Where(x => x.End <= now).OrderByDescending(x => x.Start);

            var list = query.Select(x => new
            {
                name = x.Name,
                start = x.Start.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                end = x.End.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                duration = x.End.Subtract(x.Start) + " min",
                section = x.Content.Section.Code,
                course = x.Content.Section.CourseTerm.Course.Name,
                integration = x.Integration,
                id = x.Id
            });

            var filteredcount = await list.CountAsync();

            var data = await list.Skip(parameters.PagingFirstRecord).Take(parameters.RecordsPerDraw).ToListAsync();

            var recordsTotal = data.Count();

            var result = new
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = filteredcount,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        /// <summary>
        /// Listado de videoconferencias por sección
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="startQ">Fec. Inicio</param>
        /// <param name="endQ">Fec. Fin</param>
        /// <param name="teacher">Texto búsqueda docente</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("videconferencias-integradas-por-seccion")]
        public async Task<IActionResult> IntegratedVideoconferencesPerSection(Guid? termId, string startQ, string endQ, string teacher, Guid? careerId, Guid? curriculumId)
        {
            var parameters = _dataTablesService.GetSentParameters();

            var sectionsQuery = _context.Sections.AsNoTracking();

            var user = await _userService.GetUserByClaim(User);

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR))
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseTerm.Course.AcademicYearCourses.Any(y => y.Curriculum.Career.CareerDirectorId == user.Id));
            }

            var recordsTotal = await sectionsQuery.CountAsync();

            if (!string.IsNullOrEmpty(teacher))
            {
                sectionsQuery = sectionsQuery.Where(x => x.TeacherSections.Any(y => y.Teacher.User.FullName.Contains(teacher.ToUpper()) || y.Teacher.User.UserName.Contains(teacher.ToUpper()) || y.Teacher.User.Dni.Contains(teacher.ToUpper())));
            }

            if (careerId.HasValue)
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseTerm.Course.AcademicYearCourses.Any(y => y.Curriculum.CareerId == careerId));
            }

            if (curriculumId.HasValue)
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseTerm.Course.AcademicYearCourses.Any(y => y.CurriculumId == curriculumId));
            }

            if (termId.HasValue)
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseTerm.TermId == termId);
            }
            else
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            #region vcs

            var _vcsQuery = _context.VirtualClass.AsNoTracking().Where(x => x.Integration != Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE && x.VirtualClassCredentialId != null && x.VirtualClassCredential.Teacher != null).AsQueryable();

            var now = DateTime.UtcNow.ToDefaultTimeZone();

            _vcsQuery = _vcsQuery.Where(x => x.End <= now);

            if (termId.HasValue)
            {
                _vcsQuery = _vcsQuery.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }
            else
            {
                _vcsQuery = _vcsQuery.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            DateTime? dateStart;
            DateTime? dateEnd;

            if (!string.IsNullOrEmpty(startQ))
            {
                dateStart = DateTime.ParseExact(startQ, "dd/MM/yyyy", null);
                _vcsQuery = _vcsQuery.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(endQ))
            {
                dateEnd = DateTime.ParseExact(endQ, "dd/MM/yyyy", null);
                _vcsQuery = _vcsQuery.Where(x => x.End <= dateEnd);
            }

            var vcsQuery = _vcsQuery.Select(x => new
            {
                sectionId = x.Content.SectionId,
                duration = (int)x.End.Subtract(x.Start).TotalMinutes
            });

            #endregion vcs

            var query = sectionsQuery.Select(x => new
            {
                course = x.CourseTerm.Course.Name.Trim(),
                section = x.Code,
                teachers = x.TeacherSections.Select(y => y.Teacher.User.FullName),
                sectionId = x.Id
            }).AsQueryable();

            var filteredcount = await query.CountAsync();

            var __result = await query.OrderBy(x => x.course).ThenBy(x => x.section).Skip(parameters.PagingFirstRecord).Take(parameters.RecordsPerDraw).ToListAsync();

            var _result = __result.Select(x => new
            {
                course = x.course,
                section = x.section,
                sectionId = x.sectionId,
                teachers = x.teachers,
                classes = vcsQuery.Where(y => y.sectionId == x.sectionId).Select(x => x.duration).ToList()
            }).ToList();

            var list = _result.Select(x => new
            {
                course = x.course,
                section = x.section,
                sectionId = x.sectionId,
                teachers = string.Join(" | ", x.teachers),
                count = x.classes == null ? 0 : x.classes.Count(),
                duration = x.classes == null ? "0 min" : x.classes.Sum() + " min",
                durationNumber = x.classes == null ? 0 : x.classes.Sum()
            }).ToList();

            list = list.ToList();

            var result = new
            {
                Data = list,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = filteredcount,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        /// <summary>
        /// Reporte que contiene el listado de videoconferencias por sección
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="startQ">Fec. Inicio</param>
        /// <param name="endQ">Fec. Fin</param>
        /// <param name="teacher">Texto de búsqueda docente</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("videconferencias-integradas-por-seccion/descarga")]
        public async Task<IActionResult> IntegratedVideoconferencesPerSectionExcel(Guid? termId, string startQ, string endQ, string teacher, Guid? careerId, Guid? curriculumId)
        {
            var sectionsQuery = _context.Sections.AsNoTracking();

            var user = await _userService.GetUserByClaim(User);

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR))
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseTerm.Course.AcademicYearCourses.Any(y => y.Curriculum.Career.CareerDirectorId == user.Id));
            }

            var recordsTotal = await sectionsQuery.CountAsync();

            if (!string.IsNullOrEmpty(teacher))
            {
                sectionsQuery = sectionsQuery.Where(x => x.TeacherSections.Any(y => y.Teacher.User.FullName.Contains(teacher.ToUpper()) || y.Teacher.User.UserName.Contains(teacher.ToUpper()) || y.Teacher.User.Dni.Contains(teacher.ToUpper())));
            }

            var career = "-";

            if (careerId.HasValue)
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseTerm.Course.AcademicYearCourses.Any(y => y.Curriculum.CareerId == careerId));
                career = await _context.Careers.Where(x => x.Id == careerId).Select(x => x.Name).FirstOrDefaultAsync();
            }

            var curriculum = "-";

            if (curriculumId.HasValue)
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseTerm.Course.AcademicYearCourses.Any(y => y.CurriculumId == curriculumId));
                curriculum = await _context.Curriculums.Where(x => x.Id == curriculumId).Select(x => x.Name).FirstOrDefaultAsync();
            }

            var term = "-";

            if (termId.HasValue)
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseTerm.TermId == termId);
                term = await _context.Terms.Where(x => x.Id == termId).Select(x => x.Name).FirstOrDefaultAsync();
            }

            #region vcs

            var _vcsQuery = _context.VirtualClass.AsNoTracking().Where(x => x.Integration != Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE && x.VirtualClassCredentialId != null && x.VirtualClassCredential.Teacher != null).AsQueryable();

            var now = DateTime.UtcNow.ToDefaultTimeZone();

            _vcsQuery = _vcsQuery.Where(x => x.End <= now);

            if (termId.HasValue)
            {
                _vcsQuery = _vcsQuery.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }
            else
            {
                _vcsQuery = _vcsQuery.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            DateTime? dateStart = null;
            DateTime? dateEnd = null;

            if (!string.IsNullOrEmpty(startQ))
            {
                dateStart = DateTime.ParseExact(startQ, "dd/MM/yyyy", null);
                _vcsQuery = _vcsQuery.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(endQ))
            {
                dateEnd = DateTime.ParseExact(endQ, "dd/MM/yyyy", null);
                _vcsQuery = _vcsQuery.Where(x => x.End <= dateEnd);
            }

            var vcsQuery = _vcsQuery.Select(x => new
            {
                sectionId = x.Content.SectionId,
                duration = (int)x.End.Subtract(x.Start).TotalMinutes
            });

            #endregion vcs

            var query = sectionsQuery.Select(x => new
            {
                course = x.CourseTerm.Course.Name.Trim(),
                section = x.Code,
                teachers = x.TeacherSections.Select(y => y.Teacher.User.FullName),
                sectionId = x.Id
            }).AsQueryable();

            var __result = await query.OrderBy(x => x.course).ThenBy(x => x.section).ToListAsync();

            var _result = __result.Select(x => new
            {
                course = x.course,
                section = x.section,
                teachers = x.teachers,
                classes = vcsQuery.Where(y => y.sectionId == x.sectionId).Select(x => x.duration).ToList()
            }).ToList();

            var list = _result.Select(x => new
            {
                course = x.course,
                section = x.section,
                teachers = string.Join(" | ", x.teachers),
                count = x.classes == null ? 0 : x.classes.Count(),
                duration = x.classes == null ? "0 min" : x.classes.Sum() + " min"
            }).ToList();

            list = list.ToList();

            const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var package = new ExcelPackage();

            var ws = package.Workbook.Worksheets.Add($"Reporte");

            var nextRow = 2;
            var columns = 7;

            // TITLE
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 18;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "REPORTE DE VIDEOCONFERENCIAS INTEGRADAS POR SECCIÓN";
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            nextRow += 3;

            // TEACHER AND COURSE
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "PERIODO ACADÉMICO";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Value = term;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "PLAN DE ESTUDIOS";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Value = curriculum;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "ESCUELA PROFESIONAL";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Value = career;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "FECHA INICIO";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Value = dateStart.HasValue ? dateStart.Value.ToString("dddd, dd MMMM yyyy - HH:mm:ss") : "-";
            ws.Cells[$"D{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "FECHA FIN";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Value = dateEnd.HasValue ? dateEnd.Value.ToString("dddd, dd MMMM yyyy - HH:mm:ss") : "-"; ;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "FILTRO DOCENTE";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Value = teacher;
            ws.Cells[$"D{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow += 2;

            ws.Cells[$"B{nextRow}"].Value = "#";
            ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"C{nextRow}"].Value = "Curso";
            ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"D{nextRow}"].Value = "Sección";
            ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"E{nextRow}"].Value = "Docentes";
            ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"F{nextRow}"].Value = "Clases";
            ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"G{nextRow}"].Value = "Duración";
            ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            nextRow++;

            for (var i = 0; i < list.Count(); i++)
            {
                var row = list[i];
                if (row != null)
                {
                    ws.Cells[$"B{nextRow}"].Value = i + 1;
                    ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"C{nextRow}"].Value = row.course;
                    ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"D{nextRow}"].Value = row.section;
                    ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"E{nextRow}"].Value = row.teachers;
                    ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"F{nextRow}"].Value = row.count;
                    ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"G{nextRow}"].Value = row.duration;
                    ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    nextRow++;
                }
            }

            if (list.Count == 0)
            {
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "No se encontraron registros";
            }

            nextRow++;

            //Assign borders
            var modelCells = ws.Cells["B12"];
            var modelRows = list.Count + 12;
            var modelRange = "B12:" + EpPlusExtension.GetWord(columns) + modelRows.ToString();
            var modelTable = ws.Cells[modelRange];

            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

            ws.Column(1).Width = 5;
            ws.Column(2).Width = 5;
            ws.Column(3).Width = 55;
            ws.Column(4).Width = 10;
            ws.Column(5).Width = 50;
            ws.Column(6).Width = 8;
            ws.Column(7).Width = 18;

            using (var range = ws.Cells[12, 2, 12, columns])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
            }
            return File(package.GetAsByteArray(), XlsxContentType, "Reporte de videoconferencias integradas por seccion.xlsx");
        }

        /// <summary>
        /// Listado de videoconferencias de sección
        /// </summary>
        /// <param name="termId">Identificador de periodo académico</param>
        /// <param name="startQ">Fec. Inicio</param>
        /// <param name="endQ">Fec. Fin</param>
        /// <param name="sectionId">Identificador de la sección</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("videoconferencias-por-seccion/{sectionId}/get")]
        public async Task<IActionResult> GetVirtualClasses2(Guid? termId, string startQ, string endQ, Guid sectionId)
        {
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.VirtualClass.AsNoTracking().Where(x => x.Content.SectionId == sectionId && x.Integration != Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE).AsQueryable();

            var user = await _userService.GetUserByClaim(User);

            if (termId.HasValue)
            {
                query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }
            else
            {
                query = query.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            DateTime? dateStart;
            DateTime? dateEnd;

            if (!string.IsNullOrEmpty(startQ))
            {
                dateStart = DateTime.ParseExact(startQ, "dd/MM/yyyy", null).ToUtcDateTime();
                query = query.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(endQ))
            {
                dateEnd = DateTime.ParseExact(endQ, "dd/MM/yyyy", null).ToUtcDateTime();
                query = query.Where(x => x.End <= dateEnd);
            }

            var now = DateTime.UtcNow;

            query = query.Where(x => x.End <= now).OrderByDescending(x => x.Start);

            var list = query.Select(x => new
            {
                name = x.Name,
                start = x.Start.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                end = x.End.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                duration = x.End.Subtract(x.Start) + " min",
                section = x.Content.Section.Code,
                course = x.Content.Section.CourseTerm.Course.Name,
                integration = x.Integration,
                id = x.Id
            });

            var filteredcount = await list.CountAsync();

            var data = await list.Skip(parameters.PagingFirstRecord).Take(parameters.RecordsPerDraw).ToListAsync();

            var recordsTotal = data.Count();

            var result = new
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = filteredcount,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        /// <summary>
        /// Reporte de videoconferencias agrupadas por facultad
        /// </summary>
        /// <param name="termId">Identificador del periodo academico</param>
        /// <param name="start">Fec. Inicio</param>
        /// <param name="end">Fec Fin</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("videoceonferencias-realizadas-por-facultad")]
        public async Task<IActionResult> VideconferencesPerFaculty(Guid? termId, string start, string end)
        {
            var query = _context.VirtualClass.AsNoTracking().AsQueryable();

            var user = await _userService.GetUserByClaim(User);

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
            {
                query = query.Where(x => x.Content.Section.CourseTerm.Course.Career.CareerDirectorId == user.Id || x.Content.Section.CourseTerm.Course.Career.AcademicCoordinatorId == user.Id || x.Content.Section.CourseTerm.Course.Career.AcademicDepartmentDirectorId == user.Id);
            }

            var now = DateTime.UtcNow.ToDefaultTimeZone();

            query = query.Where(x => x.End <= now);

            if (termId.HasValue)
            {
                query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }
            else
            {
                query = query.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            DateTime? dateStart;
            DateTime? dateEnd;

            if (!string.IsNullOrEmpty(start))
            {
                dateStart = DateTime.ParseExact(start, "dd/MM/yyyy", null);
                query = query.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(end))
            {
                dateEnd = DateTime.ParseExact(end, "dd/MM/yyyy", null);
                query = query.Where(x => x.End <= dateEnd);
            }

            var result = await query.Select(x => new
            {
                faculty = x.Content.Section.CourseTerm.Course.Career.Faculty.Name,
                done = x.End < now ? true : false
            }).OrderBy(x => x.faculty).ToListAsync();

            var total = result.GroupBy(x => x.faculty);

            var categories = total.Select(x => x.Key).ToList();
            var data = total.Select(x => x.Count()).ToList();
            return Ok(new { categories, data });
        }

        /// <summary>
        /// Reporte de videoconferencias no integradas agrupadas por carrera
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="start">Fec. Inicio</param>
        /// <param name="end">Fec. Fin</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("videconferencias-no-integradas-por-escuela/{termId?}")]
        public async Task<IActionResult> NoIntegratedVideoconferencesPerCareer(Guid? termId, string start, string end)
        {
            var query = _context.VirtualClass.AsNoTracking().Where(x => x.Integration == Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE).AsQueryable();

            var user = await _userService.GetUserByClaim(User);

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
            {
                query = query.Where(x => x.Content.Section.CourseTerm.Course.Career.CareerDirectorId == user.Id || x.Content.Section.CourseTerm.Course.Career.AcademicCoordinatorId == user.Id || x.Content.Section.CourseTerm.Course.Career.AcademicDepartmentDirectorId == user.Id);
            }

            var now = DateTime.UtcNow.ToDefaultTimeZone();

            query = query.Where(x => x.End <= now);

            if (termId.HasValue)
            {
                query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }
            else
            {
                query = query.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            DateTime? dateStart;
            DateTime? dateEnd;

            if (!string.IsNullOrEmpty(start))
            {
                dateStart = DateTime.ParseExact(start, "dd/MM/yyyy", null);
                query = query.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(end))
            {
                dateEnd = DateTime.ParseExact(end, "dd/MM/yyyy", null);
                query = query.Where(x => x.End <= dateEnd);
            }

            var result = await query.Select(x => x.Content.Section.CourseTerm.Course.Career.Name).ToListAsync();

            var total = result.GroupBy(x => x).Where(x => x.Count() != 0);

            var categories = total.Select(x => x.Key).ToList();

            var data = total.Select(x => x.Count()).ToList();

            return Ok(new { categories, data });
        }

        /// <summary>
        /// Reporte de videoconferencias no integradas agrupadas por carrera
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="start">Fec. Inicio</param>
        /// <param name="end">Fec. Fin</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("videconferencias-no-integradas-por-escuela/excel/{termId?}")]
        public async Task<IActionResult> NoIntegratedVideoconferencesPerCareerExcel(Guid? termId, string start, string end)
        {
            var sectionsQuery = _context.Sections.AsNoTracking();

            var term = "-";

            if (termId.HasValue)
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseTerm.TermId == termId);
                term = await _context.Terms.Where(x => x.Id == termId).Select(x => x.Name).FirstOrDefaultAsync();
            }
            else
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
                term = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Name).FirstOrDefaultAsync();
            }

            #region vcs

            var _vcsQuery = _context.VirtualClass.AsNoTracking().Where(x => x.Integration == Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE).AsQueryable();

            var now = DateTime.UtcNow.ToDefaultTimeZone();

            _vcsQuery = _vcsQuery.Where(x => x.End <= now);

            if (termId.HasValue)
            {
                _vcsQuery = _vcsQuery.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }
            else
            {
                _vcsQuery = _vcsQuery.Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            }

            DateTime? dateStart = null;
            DateTime? dateEnd = null;

            if (!string.IsNullOrEmpty(start))
            {
                dateStart = DateTime.ParseExact(start, "dd/MM/yyyy", null);
                _vcsQuery = _vcsQuery.Where(x => x.Start >= dateStart);
            }

            if (!string.IsNullOrEmpty(end))
            {
                dateEnd = DateTime.ParseExact(end, "dd/MM/yyyy", null);
                _vcsQuery = _vcsQuery.Where(x => x.End <= dateEnd);
            }

            var vcsQuery = _vcsQuery.Select(x => new
            {
                sectionId = x.Content.SectionId,
                duration = (int)x.End.Subtract(x.Start).TotalMinutes
            });

            #endregion vcs

            var query = sectionsQuery.Select(x => new
            {
                career = x.CourseTerm.Course.Career.Name.Trim(),
                course = x.CourseTerm.Course.Name.Trim(),
                section = x.Code,
                teachers = x.TeacherSections.Select(y => y.Teacher.User.FullName),
                sectionId = x.Id
            }).AsQueryable();

            var __result = await query.OrderBy(x => x.career).ThenBy(x => x.course).ThenBy(x => x.section).ToListAsync();

            var _result = __result.Select(x => new
            {
                career = x.career,
                course = x.course,
                section = x.section,
                teachers = x.teachers,
                classes = vcsQuery.Where(y => y.sectionId == x.sectionId).Select(x => x.duration).ToList()
            }).ToList();

            var list = _result.Select(x => new
            {
                career = x.career,
                course = x.course,
                section = x.section,
                teachers = string.Join(" | ", x.teachers),
                count = x.classes == null ? 0 : x.classes.Count(),
                duration = x.classes == null ? "0 min" : x.classes.Sum() + " min"
            }).ToList();

            list = list.ToList();

            const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var package = new ExcelPackage();

            var ws = package.Workbook.Worksheets.Add($"Reporte");

            var nextRow = 2;
            var columns = 8;

            // TITLE
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 18;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "REPORTE DE VIDEOCONFERENCIAS NO INTEGRADAS POR ESCUELA PROFESIONAL";
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            nextRow += 3;

            // TEACHER AND COURSE
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "PERIODO ACADÉMICO";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Value = term;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "FECHA INICIO";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Value = dateStart.HasValue ? dateStart.Value.ToString("dddd, dd MMMM yyyy - HH:mm:ss") : "-";
            ws.Cells[$"D{nextRow}:H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "FECHA FIN";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Value = dateEnd.HasValue ? dateEnd.Value.ToString("dddd, dd MMMM yyyy - HH:mm:ss") : "-"; ;
            ws.Cells[$"D{nextRow}:H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow += 2;

            ws.Cells[$"B{nextRow}"].Value = "#";
            ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"C{nextRow}"].Value = "Escuela Profesional";
            ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"D{nextRow}"].Value = "Curso";
            ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"E{nextRow}"].Value = "Sección";
            ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"F{nextRow}"].Value = "Docentes";
            ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"G{nextRow}"].Value = "Clases";
            ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"H{nextRow}"].Value = "Duración";
            ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            nextRow++;

            for (var i = 0; i < list.Count(); i++)
            {
                var row = list[i];
                if (row != null)
                {
                    ws.Cells[$"B{nextRow}"].Value = i + 1;
                    ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"C{nextRow}"].Value = row.career;
                    ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"D{nextRow}"].Value = row.course;
                    ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"E{nextRow}"].Value = row.section;
                    ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"F{nextRow}"].Value = row.teachers;
                    ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"G{nextRow}"].Value = row.count;
                    ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"H{nextRow}"].Value = row.duration;
                    ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    nextRow++;
                }
            }

            if (list.Count == 0)
            {
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "No se encontraron registros";
            }

            nextRow++;

            //Assign borders
            var modelCells = ws.Cells["B9"];
            var modelRows = list.Count + 9;
            var modelRange = "B9:" + EpPlusExtension.GetWord(columns) + modelRows.ToString();
            var modelTable = ws.Cells[modelRange];

            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

            ws.Column(1).Width = 5;
            ws.Column(2).Width = 5;
            ws.Column(3).Width = 30;
            ws.Column(4).Width = 55;
            ws.Column(5).Width = 10;
            ws.Column(6).Width = 50;
            ws.Column(7).Width = 8;
            ws.Column(8).Width = 18;

            using (var range = ws.Cells[9, 2, 9, columns])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
            }
            return File(package.GetAsByteArray(), XlsxContentType, "Reporte de videoconferencias no integradas por escuela profesional.xlsx");
        }

        /// <summary>
        /// Reporte de asistencia por videoconferencia
        /// </summary>
        /// <param name="id">Identificador de la conferencia</param>
        /// <returns></returns>
        [HttpGet("videoconferencias/asistencia/{id}")]
        public async Task<IActionResult> VideoconferenceReport(Guid id)
        {
            VirtualClassDetail virtualClassDetail;

            var report = new VirtualClassReport();

            var virtualClass = await _context.VirtualClass.Include(x => x.VirtualClassCredential.Teacher.User).FirstOrDefaultAsync(x => x.Id == id);
            var credential = virtualClass.VirtualClassCredential;

            if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX)
            {
                var config = new WebExCredential()
                {
                    Password = credential?.Password,
                    WebExId = credential?.Email
                };

                report = await _webexService.GetAttendeeHistory(config, virtualClass.Identifier);

                if (report == null)
                {
                    virtualClassDetail = new VirtualClassDetail()
                    {
                        End = new DateTime(),
                        Start = new DateTime()
                    };
                }
                else
                {
                    virtualClassDetail = new VirtualClassDetail()
                    {
                        End = report.End,
                        Start = report.Start
                    };
                }

                virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            }
            else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM)
            {
                report = await _zoomService.GetReport(virtualClass.Identifier, virtualClass.UserId, virtualClass.Start);

                if (report == null)
                {
                    virtualClassDetail = new VirtualClassDetail()
                    {
                        End = new DateTime(),
                        Start = new DateTime()
                    };
                }
                else
                {
                    virtualClassDetail = new VirtualClassDetail()
                    {
                        End = report.End,
                        Start = report.Start
                    };
                }

                virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            }
            else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
            {
                var start = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == id).OrderBy(x => x.Start).Select(x => x.Start).FirstOrDefaultAsync();
                var end = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == id).OrderByDescending(x => x.End).Select(x => x.End).FirstOrDefaultAsync();

                virtualClassDetail = new VirtualClassDetail()
                {
                    End = end,
                    Start = start
                };

                virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            }
            else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
            {
                report = await _teamService.GetReport(credential.Email, credential.Password, virtualClass.Identifier);

                if (report == null)
                {
                    virtualClassDetail = new VirtualClassDetail()
                    {
                        End = new DateTime(),
                        Start = new DateTime()
                    };
                }
                else
                {
                    virtualClassDetail = new VirtualClassDetail()
                    {
                        End = report.End,
                        Start = report.Start
                    };
                }

                virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            }
            else
            {
                virtualClassDetail = new VirtualClassDetail()
                {
                    End = new DateTime(),
                    Start = new DateTime()
                };
            }

            var result = _context.VirtualClass.AsNoTracking().Select(x => new
            {
                id = x.Id,
                title = x.Name,
                startTime = virtualClassDetail.Start == new DateTime() ? "Clase no iniciada" : virtualClassDetail.Start.ToString("dddd, dd MMMM yyyy - HH:mm:ss", CultureInfo.CurrentCulture),
                endTime = virtualClassDetail.Start == new DateTime() ? "Clase no iniciada" : virtualClassDetail.End.ToString("dddd, dd MMMM yyyy - HH:mm:ss", CultureInfo.CurrentCulture),
                classid = x.Identifier,
                sectionId = x.Content.SectionId,
                section = x.Content.Section.Code,
                course = $"{x.Content.Section.CourseTerm.Course.Code} {x.Content.Section.CourseTerm.Course.Name}",
                faculty = $"{x.Content.Section.CourseTerm.Course.Career.Faculty.Name.Trim()} / {x.Content.Section.CourseTerm.Course.Career.Name.Trim()}",
                term = x.Content.Section.CourseTerm.Term.Name,
                name = x.Name
            }).FirstOrDefault(x => x.id == id);

            var teacherName = await _context.TeacherSections.Where(x => x.SectionId == result.sectionId).Select(x => x.Teacher.User.FullName).FirstOrDefaultAsync();

            byte[] reportBytes;
            var XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var package = new ExcelPackage();

            #region detailed
            {
                var ws = package.Workbook.Worksheets.Add("Detalle de Asistencia");

                var nextRow = 3;

                // TITLE
                ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "REPORTE DETALLADO DE ASISTENCIA A VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                nextRow += 3;

                // TEACHER AND COURSE
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PERIODO ACADÉMICO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = result.term;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PROFESOR";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = credential.Teacher.User.FullName;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.name}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "INICIO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.startTime}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FIN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.endTime}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "DURACIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClassDetail.End.Subtract(virtualClassDetail.Start).ToString(@"hh\:mm\:ss");
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "SECCIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.section}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CURSO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.course}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FACULTAD / CARRERA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.faculty}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow += 2;

                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CORREO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Value = "USUARIO";
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Value = "DURACIÓN";
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"J{nextRow}:J{nextRow}"].Value = "INICIO";
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"K{nextRow}:K{nextRow}"].Value = "FIN";
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                nextRow++;

                if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX ||
                    virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM ||
                    virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
                {
                    if (report != null)
                        for (var i = 0; i < report.Participants.Count; i++)
                        {
                            var x = report.Participants[i];
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = x.Email;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.Duration.ToString(@"hh\:mm\:ss");
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Value = x.Start.ToString("dd/MM/yyyy HH:mm:ss");
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Value = x.End.ToString("dd/MM/yyyy HH:mm:ss");
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            nextRow++;
                        }
                }
                else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                {
                    var participants = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderBy(x => x.Name).Select(x => new
                    {
                        Name = x.Name,
                        Duration = x.Duration,
                        Start = x.Start,
                        End = x.End
                    }).ToListAsync();

                    for (var i = 0; i < participants.Count; i++)
                    {
                        var x = participants[i];
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "";
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.Duration.ToString(@"hh\:mm\:ss");
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Value = x.Start.ToString("dd/MM/yyyy HH:mm:ss");
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Value = x.End.ToString("dd/MM/yyyy HH:mm:ss");
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        nextRow++;
                    }
                }
                else
                {
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "No se encontraron registros";
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }

                ws.Column(1).Width = 15;
                ws.Column(2).Width = 15;
                ws.Column(3).Width = 10;
                ws.Column(4).Width = 10;
                ws.Column(5).Width = 10;
                ws.Column(6).Width = 10;
                ws.Column(7).Width = 10;
                ws.Column(8).Width = 10;
                ws.Column(9).Width = 10;
                ws.Column(10).Width = 20;
                ws.Column(11).Width = 20;
            }
            #endregion*

            #region consolidated
            {
                var ws = package.Workbook.Worksheets.Add("Consolidado de Asistencia");
                //string file = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
                //Image img = Bitmap.FromFile(file);
                //OfficeOpenXml.Drawing.ExcelPicture pic = ws.Drawings.AddPicture("logo", img);
                //pic.SetPosition(20, 0);

                int nextRow = 3;

                // TITLE
                ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "REPORTE CONSOLIDADO DE ASISTENCIA A VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                nextRow += 3;

                // TEACHER AND COURSE
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PERIODO ACADÉMICO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = result.term;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PROFESOR";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{teacherName}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.name}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "INICIO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.startTime}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FIN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.endTime}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "DURACIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClassDetail.End.Subtract(virtualClassDetail.Start).ToString(@"hh\:mm\:ss");
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "SECCIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.section}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CURSO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.course}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FACULTAD / CARRERA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.faculty}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow += 2;

                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CORREO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Value = "USUARIO";
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Value = "TIEMPO";
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"J{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"J{nextRow}:K{nextRow}"].Value = "PORCENTAJE";
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                nextRow++;

                if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX ||
                    virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM ||
                    virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
                {
                    if (report != null && report.Participants.Count != 0)
                    {
                        var participants = report.Participants;

                        var consolidated = participants.GroupBy(x => x.Email).ToList();

                        for (var i = 0; i < consolidated.Count; i++)
                        {
                            var x = consolidated[i].OrderBy(x => x.Start).ToList();
                            var times = x.Select(y => new
                            {
                                end = y.End,
                                start = y.Start
                            }).OrderBy(y => y.start).ToList();

                            var datesStart = new List<DateTime>();
                            var datesEnd = new List<DateTime>();

                            for (var j = 0; j < x.Count(); j++)
                            {
                                var date = x.ElementAt(j);
                                if (date.Start < report.Start)
                                    date.Start = report.Start;
                                if (date.End > report.End)
                                    date.End = report.End;

                                var collission = false;

                                for (var k = 0; k < datesStart.Count(); k++)
                                {
                                    if (date.Start >= datesStart[k] && date.End <= datesEnd[k])
                                    {
                                        collission = true;
                                    }
                                    if (date.Start >= datesStart[k] && date.End >= datesEnd[k])
                                    {
                                        collission = true;
                                        datesEnd[k] = date.End;
                                    }
                                }

                                if (!collission)
                                {
                                    datesStart.Add(date.Start);
                                    datesEnd.Add(date.End);
                                }
                            }

                            var times2 = new List<TimeSpan>();

                            for (var j = 0; j < datesStart.Count(); j++)
                            {
                                times2.Add(datesEnd[j].Subtract(datesStart[j]));
                            }

                            var time = new TimeSpan();

                            for (var j = 0; j < times2.Count; j++)
                            {
                                time = time.Add(times2[j]);
                            }

                            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = x.First().Email;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.First().Name;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Value = time.ToString(@"hh\:mm\:ss");
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"J{nextRow}:K{nextRow}"].Merge = true;
                            ws.Cells[$"J{nextRow}:K{nextRow}"].Value = (time.TotalSeconds / virtualClassDetail.Duration).ToString("00.00%");
                            ws.Cells[$"J{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            nextRow++;
                        }
                    }
                    else
                    {
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "No se encontraron registros";
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    }
                }
                else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                {
                    var participants = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderBy(x => x.Name).Select(x => new
                    {
                        Name = x.Name,
                        time = x.Duration,
                        start = x.Start,
                        end = x.End
                    }).ToListAsync();

                    for (var i = 0; i < participants.Count; i++)
                    {
                        var x = participants[i];

                        ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "";
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.time.ToString(@"hh\:mm\:ss");
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Merge = true;
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Value = (x.time.TotalSeconds / virtualClassDetail.Duration).ToString("00.00%");
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        nextRow++;
                    }
                }
                else
                {
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "No se encontraron registros";
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }

                ws.Column(1).Width = 15;
                ws.Column(2).Width = 15;
                ws.Column(3).Width = 10;
                ws.Column(4).Width = 10;
                ws.Column(5).Width = 10;
                ws.Column(6).Width = 10;
                ws.Column(7).Width = 10;
                ws.Column(8).Width = 10;
                ws.Column(9).Width = 10;
                ws.Column(10).Width = 20;
                ws.Column(11).Width = 20;
            }

            #endregion

            using (var pack = package)
            {
                reportBytes = pack.GetAsByteArray();
            }

            return File(reportBytes, XlsxContentType, "Relación de Asistencia.xlsx");
        }

        #endregion Videoconference

        #region Recursos 

        /// <summary>
        /// Vista principal del reporte de recursos
        /// </summary>
        /// <returns></returns>
        [HttpGet("recursos")]
        public async Task<IActionResult> Resources()
        {
            var activeTerm = await _termService.GetActiveTerm();
            ViewBag.Term = activeTerm.Name;
            return View();
        }

        /// <summary>
        /// Obtiene el listado de cursos
        /// </summary>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="course">Texto de búsqueda del curso</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-cursos")]
        public async Task<IActionResult> GetCourses(Guid? careerId, string course)
        {
            var user = await _userService.GetUserByClaim(User);

            var activeTerm = await _termService.GetActiveTerm();

            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.Courses.AsNoTracking().Where(x => x.CourseTerms.Any(y => y.TermId == activeTerm.Id));

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
            {
                query = query.Where(x => x.Career.CareerDirectorId == user.Id);
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
            {
                var careers = await _context.Careers.Where(x => x.Faculty.DeanId == user.Id || x.Faculty.SecretaryId == user.Id).Select(x => x.Id).ToListAsync();
                query = query.Where(x => careers.Contains(x.CareerId.Value));
            }

            int total = await query.CountAsync();

            if (careerId.HasValue)
            {
                query = query.Where(x => x.CareerId == careerId);
            }

            if (!string.IsNullOrEmpty(course))
            {
                query = query.Where(x => x.Code.ToUpper().Contains(course.ToUpper()) || x.Name.ToUpper().Contains(course));
            }

            var filteredcount = await query.CountAsync();

            var result = await query.Skip(parameters.PagingFirstRecord).Take(parameters.RecordsPerDraw).Select(x => new
            {
                id = x.Id,
                code = x.Code,
                name = x.Name,
                area = x.Area == null ? "-" : x.Area.Name,
                career = x.Career == null ? "-" : x.Career.Name,
                faculty = x.Career.Faculty == null ? "-" : x.Career.Faculty.Name,
                cycle = x.AcademicYearCourses.Select(y => y.AcademicYear).FirstOrDefault(),
                sections = _context.Sections.Where(y => y.CourseTerm.CourseId == x.Id && y.CourseTerm.TermId == activeTerm.Id).Count()
            }).ToListAsync();

            return Ok(new
            {
                data = result,
                recordsTotal = total,
                draw = parameters.DrawCounter,
                recordsFiltered = filteredcount
            });
        }

        /// <summary>
        /// Reporte de los recursos asignados a un curso del periodo activo
        /// </summary>
        /// <param name="courseId">Identificador del curso</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("recursos/{courseId}")]
        public async Task<IActionResult> DownloadList(Guid courseId)
        {
            var term = await _context.Terms.AsNoTracking().Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).Select(x => new
            {
                id = x.Id,
                name = x.Name
            }).FirstOrDefaultAsync();

            var exams = await _context.VExams.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => x.Content.SectionId).ToListAsync();
            var forums = await _context.VForums.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => x.Content.SectionId).ToListAsync();
            var readings = await _context.Readings.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => x.Content.SectionId).ToListAsync();
            var homeworks = await _context.Homeworks.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => x.Content.SectionId).ToListAsync();
            var virtualClasses = await _context.VirtualClass.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => x.Content.SectionId).ToListAsync();
            var resources = await _context.Resources.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => new
            {
                x.Content.SectionId,
                link = x.Type == 1,
                file = x.Type == 0 && x.Url != null
            }).ToListAsync();

            var _sections = await _context.Sections.AsNoTracking().Where(x => x.CourseTerm.TermId == term.id && x.CourseTerm.CourseId == courseId).Select(x => new
            {
                Id = x.Id,
                section = x.Code,
                folder = x.Contents.Count,
                course = x.CourseTerm.Course.Name,
                students = x.StudentSections.Count,
                career = x.CourseTerm.Course.Career.Name,
                teachers = x.TeacherSections.Select(y => y.Teacher.User.FullName).ToList()
            }).ToListAsync();

            var sections = _sections.Select(x => new
            {
                id = x.Id,
                section = x.section,
                folder = x.folder,
                course = x.course,
                students = x.students,
                career = x.career,
                teachers = x.teachers,
                exams = exams.Where(y => y == x.Id).Count(),
                forums = forums.Where(y => y == x.Id).Count(),
                readings = readings.Where(y => y == x.Id).Count(),
                homeworks = homeworks.Where(y => y == x.Id).Count(),
                virtualClasses = virtualClasses.Where(y => y == x.Id).Count(),
                links = resources.Where(y => y.link && y.SectionId == x.Id).Count(),
                files = resources.Where(y => y.file && y.SectionId == x.Id).Count()
            }).ToList();

            var course = await _context.Courses.AsNoTracking().Where(x => x.Id == courseId).Select(x => new
            {
                name = x.Name.Trim(),
                career = x.Career.Name,
                faculty = x.Career.Faculty.Name,
                term = term.name
            }).FirstOrDefaultAsync();

            const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var package = new ExcelPackage();

            var ws = package.Workbook.Worksheets.Add($"{course.name}");

            int nextRow = 3;
            int columns = 13;

            // TITLE
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 13;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "REPORTE DE RECURSOS Y ACTIVIDADES POR CURSO";
            nextRow += 4;

            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Size = 12;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "CURSO";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 12;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = course.name;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;

            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Size = 12;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "ESCUELA PROFESIONAL";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 12;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = course.career;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;

            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Size = 12;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "FACULTAD";
            ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 12;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = course.faculty;
            ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow += 2;

            ws.Cells[$"B{nextRow}"].Value = "ESCUELA PROFESIONAL";
            ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"C{nextRow}"].Value = "CURSO";
            ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"D{nextRow}"].Value = "SECCIÓN";
            ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"E{nextRow}"].Value = "ESTUDIANTES";
            ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"F{nextRow}"].Value = "DOCENTES";
            ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"G{nextRow}"].Value = "TAREA";
            ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"H{nextRow}"].Value = "FORO";
            ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"I{nextRow}"].Value = "EXÁMENES";
            ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"J{nextRow}"].Value = "ARCHIVO";
            ws.Cells[$"J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"K{nextRow}"].Value = "URL";
            ws.Cells[$"K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"L{nextRow}"].Value = "VIDEOCONFERENCIAS";
            ws.Cells[$"L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"M{nextRow}"].Value = "LECTURAS";
            ws.Cells[$"M{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            nextRow++;

            if (sections.Count > 0)
            {
                for (int i = 0; i < sections.Count(); i++)
                {
                    var section = sections[i];
                    if (section != null)
                    {
                        ws.Cells[$"B{nextRow}"].Value = section.career;
                        ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        ws.Cells[$"C{nextRow}"].Value = section.course;
                        ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        ws.Cells[$"D{nextRow}"].Value = section.section;
                        ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"E{nextRow}"].Value = section.students;
                        ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"F{nextRow}"].Value = section.teachers != null ? string.Join(" | ", section.teachers) : "";
                        ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        ws.Cells[$"G{nextRow}"].Value = section.homeworks;
                        ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}"].Value = section.forums;
                        ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"I{nextRow}"].Value = section.exams;
                        ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"J{nextRow}"].Value = section.files;
                        ws.Cells[$"J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"K{nextRow}"].Value = section.links;
                        ws.Cells[$"K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"L{nextRow}"].Value = section.virtualClasses;
                        ws.Cells[$"L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"M{nextRow}"].Value = section.readings;
                        ws.Cells[$"M{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        nextRow++;
                    }
                }
            }

            else
            {

                ws.Cells[$"B{nextRow}:L{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:L{nextRow}"].Value = "No se encontraron registros";
                ws.Cells[$"B{nextRow}:L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            nextRow++;

            //Assign borders
            ExcelRange modelCells = ws.Cells["B11"];
            int modelRows = sections.Count + 11 + (sections.Count == 0 ? 1 : 0);
            string modelRange = "B11:" + EpPlusExtension.GetWord(columns) + modelRows.ToString();
            ExcelRange modelTable = ws.Cells[modelRange];

            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

            //Autofit
            for (int i = 1; i <= columns; i++)
            {
                ws.Column(i).AutoFit();
            }

            ws.Column(1).Width = 5;

            using (ExcelRange range = ws.Cells[11, 2, 11, columns])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
            }
            return File(package.GetAsByteArray(), XlsxContentType, "Reporte de recursos y actividades.xlsx");
        }

        #endregion
    }
}
