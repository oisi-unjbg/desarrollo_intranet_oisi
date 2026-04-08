using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("admin/reportes")]
    public class ReportController : BaseController
    {
        public ReportController(
            AkdemicContext _context,
            UserManager<ApplicationUser> _userManager
        ) : base(_context, _userManager)
        {

        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("ofertas-postulaciones")]
        public IActionResult Report2()
        {
            return View();
        }

        [HttpGet("alumnos-laborando")]
        public IActionResult Report3()
        {
            return View();
        }

        [HttpGet("egresados-titulados")]
        public IActionResult Report4()
        {
            return View();
        }


        [HttpGet("careers/select2/get")]
        public async Task<IActionResult> Careers()
        {
            var result = await _context.Careers.ToListAsync();

            return Ok(new
            {
                items = result.OrderBy(x => x.Name).Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
            });
        }

        [HttpGet("chart1")]
        public async Task<IActionResult> Chart1(Guid? tid, Guid? caid)
        {
            try
            {
                var careers_query = _context.Careers.AsQueryable();

                var query = _context.AcademicSummaries
                    .Include(x => x.Student)
                    .AsQueryable();

                if (tid.HasValue)
                {
                    query = query.Where(x => x.TermId == tid);
                }

                if (caid.HasValue)
                {
                    careers_query = careers_query.Where(x => x.Id == caid);
                    query = query.Where(x => x.CareerId == caid);
                }

                var result = await query.Select(x => new { x.WeightedAverageGrade, x.Student.CareerId}).ToListAsync();
                var result_career = await careers_query.ToListAsync();

                var categories = result_career.Select(x => x.Name);
                var _data = new List<(string, List<int>)>();

                var text1 = "Aprobados";
                var a_data = result_career.Select(x => result.Count(y => y.WeightedAverageGrade >= 12.5m && y.CareerId == x.Id)).ToList();

                var text2 = "Desaprobados";
                var d_data = result_career.Select(x => result.Count(y => y.WeightedAverageGrade < 12.5m && y.CareerId == x.Id)).ToList();


                _data.Add((text1, a_data));
                _data.Add((text2, d_data));

                var data = _data.Select(x => new
                {
                    name = x.Item1,
                    data = x.Item2
                });

                var a = new { categories, data };

                return Ok(new { categories, data });
            }
            catch (Exception)
            {
                return BadRequest("Reporte 1: Error al obtener la información solicitada.");
            }
        }

        [HttpGet("chart2")]
        public async Task<IActionResult> Chart2()
        {

            var jobOffers = await _context.JobOffers.CountAsync();
            var jobApplications = await _context.JobOfferApplications.CountAsync();

            var categories = new List<string>();
            var data = new List<int>();
            categories.Add("Ofertas");
            data.Add(jobOffers);

            categories.Add("Postulaciones");
            data.Add(jobApplications);
            return Ok(new { categories, data });         
        }

        [HttpGet("chart3")]
        public async Task<IActionResult> Chart3()
        {
            var students = _context.Students
                .FilterActiveStudents()
                .AsQueryable();

            var workingStudents = await _context.StudentExperiences.Where(x => x.CurrentWork).Select(x => x.StudentId).Distinct().ToListAsync();

            var totalStudents = await students.CountAsync();
            var totalWorkingStudents = await students.Where(x => workingStudents.Any(y => y == x.Id)).CountAsync();

            List<string> categories = new List<string>();
            List<int> data = new List<int>();

            categories.Add("Total");
            data.Add(totalStudents);

            categories.Add("Trabajando");
            data.Add(totalWorkingStudents);

            return Ok(new { categories, data });       
        }

        [HttpGet("chart4")]
        public async Task<IActionResult> Chart4(Guid? caid)
        {
            var query = _context.Students
                .AsQueryable();

            if (caid.HasValue)
            {
                query = query.Where(x => x.CareerId == caid);
            }

            var graduated = await query.Where(x => x.Status == ConstantHelpers.Student.States.GRADUATED).CountAsync();
            var qualified = await query.Where(x => x.Status == ConstantHelpers.Student.States.QUALIFIED).CountAsync();

            List<string> categories = new List<string>();
            List<int> data = new List<int>();

            categories.Add("Egresados");
            data.Add(graduated);

            categories.Add("Titulados");
            data.Add(qualified);

            return Ok(new { categories, data });
        }

        public static List<T> CreateList<T>(params T[] elements)
        {
            return new List<T>(elements);
        }
    }   
}