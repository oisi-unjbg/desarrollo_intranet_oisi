// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Report.ViewModels.StudentGraduatedSurveyViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR)]
    [Area("Report")]
    [Route("reporte/encuesta-egresado")]
    public class StudentGraduatedSurveyController : BaseController
    {
        protected readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public StudentGraduatedSurveyController(
            AkdemicContext context,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager
        ) : base(userManager)
        {
            _dataTablesService = dataTablesService;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        #region Reporte de Cantidad por Escuela

        [HttpGet("cantidad-por-escuela/chart")]
        public async Task<IActionResult> StudentCountByCareerChart(Guid termId, Guid? graduationTermId = null, Guid? facultyId = null, Guid? careerId = null)
        {
            var queryGraduatedSurvey = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId)
                .AsNoTracking();

            if (graduationTermId != null)
                queryGraduatedSurvey = queryGraduatedSurvey.Where(x => x.Student.GraduationTermId == graduationTermId);

            var queryCareers = _context.Careers.AsNoTracking();

            if (facultyId != null)
            {
                queryGraduatedSurvey = queryGraduatedSurvey.Where(x => x.Student.Career.FacultyId == facultyId);
                queryCareers = queryCareers.Where(x => x.FacultyId == facultyId);
            }

            if (careerId != null)
            {
                queryGraduatedSurvey = queryGraduatedSurvey.Where(x => x.Student.CareerId == careerId);
                queryCareers = queryCareers.Where(x => x.Id == careerId);
            }


            var data = await queryCareers
                .Select(x => new
                {
                    Career = x.Name,
                    Accepted = queryGraduatedSurvey.Where(y => y.Student.CareerId == x.Id).Count()
                })
                .OrderByDescending(x => x.Accepted)
                .ThenBy(x => x.Career)
                .ToListAsync();

            var result = new
            {
                categories = data.Select(x => x.Career).ToList(),
                data = data.Select(x => x.Accepted).ToList()
            };

            return Ok(result);
        }

        #endregion

        #region Reporte de Porcentaje por Escuela

        [HttpGet("porcentaje-por-escuela/chart")]
        public async Task<IActionResult> StudentPercentageByCareerChart(Guid termId, Guid? graduationTermId = null, Guid? facultyId = null, Guid? careerId = null)
        {
            var query = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId)
                .AsNoTracking();

            if (graduationTermId != null)
                query = query.Where(x => x.Student.GraduationTermId == graduationTermId);

            if (facultyId != null)
                query = query.Where(x => x.Student.Career.FacultyId == facultyId);

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);

            var surveyData = await query
                .Select(x => new
                {
                    x.Student.CareerId,
                    Career = x.Student.Career.Name,
                    x.StudentId
                })
                .ToListAsync();

            var surveyTotal = surveyData.Count;

            var groupedData = surveyData
                .GroupBy(x => new { x.CareerId, x.Career })
                .Select(x => new
                {
                    Career = x.Key.Career,
                    CountCareer = x.Count()
                })
                .OrderBy(x => x.Career)
                .ToList();

            var result = new
            {
                total = surveyTotal,
                data = groupedData.Select(x => new { name = $"({x.CountCareer}) {x.Career}", y = x.CountCareer * 100.0m / surveyTotal * 1.0m, z = x.CountCareer }).ToList()
            };

            return Ok(result);
        }
        #endregion

        #region Reporte de Porcentaje de egresados trabajando

        [HttpGet("porcentaje-trabajando/chart")]
        public async Task<IActionResult> StudentCurrentWorkingChart(Guid termId, Guid? graduationTermId = null, Guid? facultyId = null, Guid? careerId = null)
        {
            var query = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId)
                .AsNoTracking();

            if (graduationTermId != null)
                query = query.Where(x => x.Student.GraduationTermId == graduationTermId);

            if (facultyId != null)
                query = query.Where(x => x.Student.Career.FacultyId == facultyId);

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);

            var surveyData = await query
                .Select(x => new
                {
                    x.Student.CareerId,
                    Career = x.Student.Career.Name,
                    x.StudentId,
                    x.CurrentWork
                })
                .ToListAsync();

            var surveyTotal = surveyData.Count;

            decimal workingPercentage = 0.0m;
            decimal notWorkingPercentage = 0.0m;

            int workingCount = 0;
            int notWorkingCount = 0;

            if (surveyTotal > 0)
            {
                workingCount = surveyData.Where(x => x.CurrentWork).Count();
                notWorkingCount = surveyData.Where(x => !x.CurrentWork).Count();

                workingPercentage = surveyData.Where(x => x.CurrentWork).Count() * 100.0m / surveyTotal * 1.0m;
                notWorkingPercentage = surveyData.Where(x => !x.CurrentWork).Count() * 100.0m / surveyTotal * 1.0m;
            }

            var currentData = new List<dynamic>
            {
                new { name = $"({workingCount}) Laborando" , y = workingPercentage , z = workingCount },
                new { name = $"({notWorkingCount}) Desempleado" , y = notWorkingPercentage , z = notWorkingCount},
            };

            var result = new
            {
                total = surveyTotal,
                data = currentData
            };

            return Ok(result);
        }
        #endregion

        #region Reporte de Porcentaje de egresados por situación laboral


        [HttpGet("situacion-laboral/chart")]
        public async Task<IActionResult> EmploymentSituationChart(Guid termId, Guid? graduationTermId = null, Guid? facultyId = null, Guid? careerId = null)
        {
            var query = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId && x.HasWorkingExperience)
                .AsNoTracking();

            if (graduationTermId != null)
                query = query.Where(x => x.Student.GraduationTermId == graduationTermId);

            if (facultyId != null)
                query = query.Where(x => x.Student.Career.FacultyId == facultyId);

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);

            var surveyData = await query
                .Select(x => new
                {
                    x.Student.CareerId,
                    Career = x.Student.Career.Name,
                    x.StudentId,
                    x.EmploymentSituation
                })
                .ToListAsync();

            var surveyTotal = surveyData.Count;

            var currentData = new List<dynamic>();

            foreach (var item in ConstantHelpers.STUDENTEXPERIENCE.EMPLOYMENTSITUATION.VALUES)
            {
                var currentCount = surveyTotal > 0 ? surveyData.Where(x => x.EmploymentSituation == item.Key).Count() : 0;

                currentData.Add(new
                {
                    name = $"({currentCount}) {item.Value}",
                    y = surveyTotal > 0 ? surveyData.Where(x => x.EmploymentSituation == item.Key).Count() * 100.0m / surveyTotal * 1.0m : 0.0m,
                    z = currentCount,
                });
            }

            var result = new
            {
                total = surveyTotal,
                data = currentData
            };

            return Ok(result);
        }
        #endregion


        #region Reporte de Porcentaje de egresados por rango de sueldo


        [HttpGet("rango-sueldo/chart")]
        public async Task<IActionResult> StudentAverageSalaryChart(Guid termId, Guid? graduationTermId = null, Guid? facultyId = null, Guid? careerId = null)
        {
            var query = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId && x.HasWorkingExperience)
                .AsNoTracking();

            if (graduationTermId != null)
                query = query.Where(x => x.Student.GraduationTermId == graduationTermId);

            if (facultyId != null)
                query = query.Where(x => x.Student.Career.FacultyId == facultyId);

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);

            var surveyData = await query
                .Select(x => new
                {
                    x.Student.CareerId,
                    Career = x.Student.Career.Name,
                    x.StudentId,
                    x.AverageSalary
                })
                .ToListAsync();

            var surveyTotal = surveyData.Count;

            decimal from0To950 = 0.0m;
            decimal from950To1200 = 0.0m;
            decimal from1200To1500 = 0.0m;
            decimal from1500To2000 = 0.0m;
            decimal from2000To3000 = 0.0m;
            decimal from3000To5000 = 0.0m;
            decimal from5000ToMore = 0.0m;

            int from0To950Count = 0;
            int from950To1200Count = 0;
            int from1200To1500Count = 0;
            int from1500To2000Count = 0;
            int from2000To3000Count = 0;
            int from3000To5000Count = 0;
            int from5000ToMoreCount = 0;


            if (surveyTotal > 0)
            {
                from0To950Count = surveyData.Where(x => x.AverageSalary <= 950).Count();
                from950To1200Count = surveyData.Where(x => x.AverageSalary > 950 && x.AverageSalary <= 1200).Count();
                from1200To1500Count = surveyData.Where(x => x.AverageSalary > 1200 && x.AverageSalary <= 1500).Count();
                from1500To2000Count = surveyData.Where(x => x.AverageSalary > 1500 && x.AverageSalary <= 2000).Count();
                from2000To3000Count = surveyData.Where(x => x.AverageSalary > 2000 && x.AverageSalary <= 3000).Count();
                from3000To5000Count = surveyData.Where(x => x.AverageSalary > 3000 && x.AverageSalary <= 5000).Count();
                from5000ToMoreCount = surveyData.Where(x => x.AverageSalary > 5000).Count();

                from0To950 = surveyData.Where(x => x.AverageSalary <= 950).Count() * 100.0m / surveyTotal * 1.0m;
                from950To1200 = surveyData.Where(x => x.AverageSalary > 950 && x.AverageSalary <= 1200).Count() * 100.0m / surveyTotal * 1.0m;
                from1200To1500 = surveyData.Where(x => x.AverageSalary > 1200 && x.AverageSalary <= 1500).Count() * 100.0m / surveyTotal * 1.0m;
                from1500To2000 = surveyData.Where(x => x.AverageSalary > 1500 && x.AverageSalary <= 2000).Count() * 100.0m / surveyTotal * 1.0m;
                from2000To3000 = surveyData.Where(x => x.AverageSalary > 2000 && x.AverageSalary <= 3000).Count() * 100.0m / surveyTotal * 1.0m;
                from3000To5000 = surveyData.Where(x => x.AverageSalary > 3000 && x.AverageSalary <= 5000).Count() * 100.0m / surveyTotal * 1.0m;
                from5000ToMore = surveyData.Where(x => x.AverageSalary > 5000).Count() * 100.0m / surveyTotal * 1.0m;
            }

            var currentData = new List<dynamic>
            {
                new { name = $"({from0To950Count}) Menor a 950" , y = from0To950 , z = from0To950Count },
                new { name = $"({from950To1200Count}) Mayor 950 a 1200" , y = from950To1200, z = from950To1200Count },
                new { name = $"({from1200To1500Count}) Menor 1200 a 1500" , y = from1200To1500, z = from1200To1500Count },
                new { name = $"({from1500To2000Count}) Mayor 1500 a 2000" , y = from1500To2000, z = from1500To2000Count },
                new { name = $"({from2000To3000Count}) Menor 2000 a 3000" , y = from2000To3000, z = from2000To3000Count },
                new { name = $"({from3000To5000Count}) Mayor 3000 a 5000" , y = from3000To5000, z = from3000To5000Count },
                new { name = $"({from5000ToMoreCount}) Mayor 5000 a más" , y = from5000ToMore, z = from5000ToMoreCount },
            };

            var result = new
            {
                total = surveyTotal,
                data = currentData
            };

            return Ok(result);
        }
        #endregion


        #region Reporte de Porcentaje de egresados por tipo de empresa


        [HttpGet("tipo-de-empresa/chart")]
        public async Task<IActionResult> StudentCompanyTypeChart(Guid termId, Guid? graduationTermId = null, Guid? facultyId = null, Guid? careerId = null)
        {
            var query = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId && x.HasWorkingExperience && x.CompanyId != null)
                .AsNoTracking();

            if (graduationTermId != null)
                query = query.Where(x => x.Student.GraduationTermId == graduationTermId);

            if (facultyId != null)
                query = query.Where(x => x.Student.Career.FacultyId == facultyId);

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);

            int surveyTotal = await query.CountAsync();

            var data = await _context.CompanyTypes
                .Select(x => new
                {
                    CompanyType = x.Name,
                    CompanyTypeCount = query.Where(y => y.Company.CompanyTypeId == x.Id).Count()
                })
                .OrderByDescending(x => x.CompanyType)
                .ToListAsync();

            var result = new
            {
                total = surveyTotal,
                data = data.Select(x => new { name = $"({x.CompanyTypeCount}) {x.CompanyType}", y = surveyTotal > 0 ? x.CompanyTypeCount * 100.0m / surveyTotal * 1.0m : 0.0m , z = x.CompanyTypeCount }).ToList()
            };

            return Ok(result);
        }
        #endregion


        #region Reporte de Porcentaje de egresados por grado de estudiante


        [HttpGet("grado-estudiante/chart")]
        public async Task<IActionResult> StudentDegreeChart(Guid termId, Guid? graduationTermId = null, Guid? facultyId = null, Guid? careerId = null)
        {
            var query = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId)
                .AsNoTracking();

            if (graduationTermId != null)
                query = query.Where(x => x.Student.GraduationTermId == graduationTermId);

            if (facultyId != null)
                query = query.Where(x => x.Student.Career.FacultyId == facultyId);

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);

            var surveyData = await query
                .Select(x => new
                {
                    x.Student.CareerId,
                    Career = x.Student.Career.Name,
                    x.StudentId,
                    x.Student.Status,
                })
                .ToListAsync();

            var surveyTotal = surveyData.Count;

            decimal graduatedPercentage = 0.0m;
            decimal bachellorPercentage = 0.0m;
            decimal qualifiedPercentage = 0.0m;

            int graduatedCount = 0;
            int bachellorCount = 0;
            int qualifiedCount = 0;

            if (surveyTotal > 0)
            {
                graduatedCount = surveyData.Where(x => x.Status == ConstantHelpers.Student.States.GRADUATED).Count();
                bachellorCount = surveyData.Where(x => x.Status == ConstantHelpers.Student.States.BACHELOR).Count();
                qualifiedCount = surveyData.Where(x => x.Status == ConstantHelpers.Student.States.QUALIFIED).Count();

                graduatedPercentage = surveyData.Where(x => x.Status == ConstantHelpers.Student.States.GRADUATED).Count() * 100.0m / surveyTotal * 1.0m;
                bachellorPercentage = surveyData.Where(x => x.Status == ConstantHelpers.Student.States.BACHELOR).Count() * 100.0m / surveyTotal * 1.0m;
                qualifiedPercentage = surveyData.Where(x => x.Status == ConstantHelpers.Student.States.QUALIFIED).Count() * 100.0m / surveyTotal * 1.0m;
            }

            var currentData = new List<dynamic>
            {
                new { name = $"({graduatedCount}) Egresado" , y = graduatedPercentage , z = graduatedCount },
                new { name = $"({bachellorCount}) Bachiller" , y = bachellorPercentage , z = bachellorCount},
                new { name = $"({qualifiedCount}) Titulado" , y = qualifiedPercentage , z = qualifiedCount},
            };

            var result = new
            {
                total = surveyTotal,
                data = currentData
            };

            return Ok(result);
        }
        #endregion


        #region Reporte de Porcentaje de egresados actividad económica por seccion

        [HttpGet("actividad-economica-por-seccion/chart")]
        public async Task<IActionResult> EconomicActivitySectionChart(Guid termId, Guid? graduationTermId = null, Guid? facultyId = null, Guid? careerId = null)
        {
            var query = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId && x.HasWorkingExperience && x.CompanyId != null)
                .AsNoTracking();

            if (graduationTermId != null)
                query = query.Where(x => x.Student.GraduationTermId == graduationTermId);

            if (facultyId != null)
                query = query.Where(x => x.Student.Career.FacultyId == facultyId);

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);

            int surveyTotal = await query.CountAsync();

            var data = await _context.EconomicActivitySections
                .Select(x => new
                {
                    EconomicActivitySection = x.Name,
                    EconomicActivitySectionCount = query.Where(y => y.Company.EconomicActivity.EconomicActivityDivision.EconomicActivitySectionId == x.Id).Count()
                })
                .OrderByDescending(x => x.EconomicActivitySection)
                .ToListAsync();

            var result = new
            {
                total = surveyTotal,
                data = data.Select(x => new { name = $"({x.EconomicActivitySectionCount}) {x.EconomicActivitySection}", y = surveyTotal > 0 ? x.EconomicActivitySectionCount * 100.0m / surveyTotal * 1.0m : 0.0m, z = x.EconomicActivitySectionCount }).ToList()
            };

            return Ok(result);
        }
        #endregion


        #region Reporte de Porcentaje de egresados actividad económica por division


        [HttpGet("actividad-economica-por-division/chart")]
        public async Task<IActionResult> EconomicActivityDivisionChart(Guid termId, Guid? graduationTermId = null, Guid? facultyId = null, Guid? careerId = null)
        {
            var query = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId && x.HasWorkingExperience && x.CompanyId != null)
                .AsNoTracking();

            if (graduationTermId != null)
                query = query.Where(x => x.Student.GraduationTermId == graduationTermId);

            if (facultyId != null)
                query = query.Where(x => x.Student.Career.FacultyId == facultyId);

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);

            int surveyTotal = await query.CountAsync();

            var data = await _context.EconomicActivityDivisions
                .Select(x => new
                {
                    EconomicActivityDivision = x.Name,
                    EconomicActivityDivisionCount = query.Where(y => y.Company.EconomicActivity.EconomicActivityDivisionId == x.Id).Count()
                })
                .OrderByDescending(x => x.EconomicActivityDivision)
                .ToListAsync();

            var result = new
            {
                total = surveyTotal,
                data = data.Select(x => new { name = $"({x.EconomicActivityDivisionCount}) {x.EconomicActivityDivision}", y = surveyTotal > 0 ? x.EconomicActivityDivisionCount * 100.0m / surveyTotal * 1.0m : 0.0m, z = x.EconomicActivityDivisionCount }).ToList()
            };

            return Ok(result);
        }
        #endregion

        #region Reporte de Porcentaje de egresados actividad económica por clase


        [HttpGet("actividad-economica/chart")]
        public async Task<IActionResult> EconomicActivityChart(Guid termId, Guid? graduationTermId = null, Guid? facultyId = null, Guid? careerId = null)
        {
            var query = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId && x.HasWorkingExperience && x.CompanyId != null)
                .AsNoTracking();

            if (graduationTermId != null)
                query = query.Where(x => x.Student.GraduationTermId == graduationTermId);

            if (facultyId != null)
                query = query.Where(x => x.Student.Career.FacultyId == facultyId);

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);

            int surveyTotal = await query.CountAsync();

            var data = await _context.EconomicActivities
                .Select(x => new
                {
                    EconomicActivity = x.Name,
                    EconomicActivityCount = query.Where(y => y.Company.EconomicActivityId == x.Id).Count()
                })
                .OrderByDescending(x => x.EconomicActivity)
                .ToListAsync();

            var result = new
            {
                total = surveyTotal,
                data = data.Select(x => new { name = $"({x.EconomicActivityCount}) {x.EconomicActivity}", y = surveyTotal > 0 ? x.EconomicActivityCount * 100.0m / surveyTotal * 1.0m : 0.0m, z = x.EconomicActivityCount }).ToList()
            };

            return Ok(result);
        }
        #endregion


        [HttpGet("escuelas")]
        public async Task<IActionResult> CareerReport()
        {
            var model = new List<FacultyViewModel>();
            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            var query = _context.Faculties.AsNoTracking();

            if (userRoles.Contains(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
            {
                var coordinatorCareer = await _context.CoordinatorCareers
                    .Where(x => x.UserId == user.Id)
                    .Select(x => x.CareerId)
                    .Distinct()
                    .ToListAsync();

                query = query.Where(x => x.Careers.Any(y => coordinatorCareer.Contains(y.Id)));

                model = await query
                    .Where(x => x.Careers.Any(y => coordinatorCareer.Contains(y.Id)))
                    .Select(x => new FacultyViewModel
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Careers = x.Careers
                            .Where(y => coordinatorCareer.Contains(y.Id))
                            .Select(y => new CareerViewModel
                            {
                                Id = y.Id,
                                Name = y.Name,
                                FacultyId = y.FacultyId
                            })
                            .ToList()
                    })
                    .ToListAsync();
            }
            else
            {
                model = await query
                    .Select(x => new FacultyViewModel
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Careers = x.Careers
                            .Select(y => new CareerViewModel
                            {
                                Id = y.Id,
                                Name = y.Name,
                                FacultyId = y.FacultyId
                            })
                            .ToList()
                    })
                    .ToListAsync();
            }

            return View(model);
        }

        [HttpGet("escuelas/{careerId}/reportes")]
        public async Task<IActionResult> CareerReportDetail(Guid careerId)
        {
            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            if (userRoles.Contains(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
            {
                var coordinatorCareer = await _context.CoordinatorCareers
                    .Where(x => x.UserId == user.Id)
                    .Select(x => x.CareerId)
                    .Distinct()
                    .ToListAsync();

                if (!coordinatorCareer.Contains(careerId))
                {
                    ErrorToastMessage("La escuela profesional a la que esta asignado no le permite ver este reporte", ConstantHelpers.MESSAGES.ERROR.TITLE);
                    return RedirectToAction("CareerReport", "StudentGraduatedSurvey");
                }
            }

            var model = await _context.Careers
                .Where(x => x.Id == careerId)
                .Select(x => new CareerViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    FacultyId = x.FacultyId
                })
                .FirstOrDefaultAsync();

            if (model == null)
                return RedirectToAction("CareerReport");


            return View(model);
        }

        [HttpGet("listado")]
        public IActionResult ReportGeneralList()
        {
            return View();
        }

        [HttpGet("listado/general-datatable/get")]
        public async Task<IActionResult> ReportGeneralListDatatable(Guid termId, string searchValue = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            var sentParameters = _dataTablesService.GetSentParameters();
            Expression<Func<StudentGraduatedSurvey, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.Student.User.Dni);
                    break;
                case "1":
                    orderByPredicate = ((x) => x.Student.User.PaternalSurname);
                    break;
                case "2":
                    orderByPredicate = ((x) => x.Student.User.MaternalSurname);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.Student.User.Name);
                    break;
                case "4":
                    orderByPredicate = ((x) => x.Student.User.PhoneNumber);
                    break;
                case "5":
                    orderByPredicate = ((x) => x.Student.User.Address);
                    break;
                case "6":
                    orderByPredicate = ((x) => x.Student.User.Email);
                    break;
                case "7":
                    orderByPredicate = ((x) => x.Student.GraduationTerm.Name);
                    break;
                case "8":
                    orderByPredicate = ((x) => x.Student.Career.Name);
                    break;
            }

            var query = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId)
                .AsNoTracking();

            if (userRoles.Contains(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
            {
                var coordinatorCareer = await _context.CoordinatorCareers
                    .Where(x => x.UserId == user.Id)
                    .Select(x => x.CareerId)
                    .Distinct()
                    .ToListAsync();

                query = query.Where(x => coordinatorCareer.Contains(x.Student.CareerId));
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Student.User.PaternalSurname.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.User.MaternalSurname.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.User.Name.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.User.FullName.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.Career.Name.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.User.Email.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.User.Dni.ToUpper().Contains(searchValue.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.Student.User.Dni,
                    x.Student.User.PaternalSurname,
                    x.Student.User.MaternalSurname,
                    x.Student.User.Name,
                    x.Student.User.PhoneNumber,
                    x.Student.User.Address,
                    x.Student.User.Email,
                    GraduationTerm = x.Student.GraduationTerm.Name,
                    Career = x.Student.Career.Name
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpGet("listado/situacion-laboral-datatable/get")]
        public async Task<IActionResult> ReportGeneralListEmploymentSituationDatatable(Guid termId, string searchValue = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            var sentParameters = _dataTablesService.GetSentParameters();
            Expression<Func<StudentGraduatedSurvey, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.Student.User.Dni);
                    break;
                case "1":
                    orderByPredicate = ((x) => x.Student.User.PaternalSurname);
                    break;
                case "2":
                    orderByPredicate = ((x) => x.Student.User.MaternalSurname);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.Student.User.Name);
                    break;
                case "4":
                    orderByPredicate = ((x) => x.Student.Career.Name);
                    break;
                case "5":
                    orderByPredicate = ((x) => x.EmploymentSituation);
                    break;
                case "6":
                    orderByPredicate = ((x) => x.Company.CompanyType.Name);
                    break;
                case "7":
                    orderByPredicate = ((x) => x.Company.User.FullName);
                    break;
                case "8":
                    orderByPredicate = ((x) => x.Position);
                    break;
                case "9":
                    orderByPredicate = ((x) => x.StartDate);
                    break;
                case "10":
                    orderByPredicate = ((x) => x.EndDate);
                    break;
                case "11":
                    orderByPredicate = ((x) => x.Company.User.Address);
                    break;
                case "12":
                    orderByPredicate = ((x) => x.BossName);
                    break;
            }

            var query = _context.StudentGraduatedSurveys
                .Where(x => x.TermId == termId)
                .AsNoTracking();

            if (userRoles.Contains(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR))
            {
                var coordinatorCareer = await _context.CoordinatorCareers
                    .Where(x => x.UserId == user.Id)
                    .Select(x => x.CareerId)
                    .Distinct()
                    .ToListAsync();

                query = query.Where(x => coordinatorCareer.Contains(x.Student.CareerId));
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Student.User.PaternalSurname.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.User.MaternalSurname.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.User.Name.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.User.FullName.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.Career.Name.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.User.Email.ToUpper().Contains(searchValue.ToUpper()) ||
                                          x.Student.User.Dni.ToUpper().Contains(searchValue.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.Student.User.Dni,
                    x.Student.User.PaternalSurname,
                    x.Student.User.MaternalSurname,
                    x.Student.User.Name,
                    Career = x.Student.Career.Name,
                    EmploymentSituation = CORE.Helpers.ConstantHelpers.STUDENTEXPERIENCE.EMPLOYMENTSITUATION.VALUES.ContainsKey(x.EmploymentSituation) ?
                        CORE.Helpers.ConstantHelpers.STUDENTEXPERIENCE.EMPLOYMENTSITUATION.VALUES[x.EmploymentSituation] : "",
                    CompanyType = x.CompanyId != null ? x.Company.CompanyType.Name : "",
                    CompanyName = x.CompanyId != null ? x.Company.User.FullName : "",
                    x.Position,
                    StartDate = x.StartDate != null ? x.StartDate.ToLocalDateFormat() : "",
                    EndDate = x.EndDate != null ? x.EndDate.ToLocalDateFormat() : "",
                    CompanyAddress = x.CompanyId != null ? x.Company.User.Address : "",
                    x.BossName
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

    }
}
