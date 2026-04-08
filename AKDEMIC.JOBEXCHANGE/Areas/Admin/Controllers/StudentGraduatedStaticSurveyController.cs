// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;


namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/encuesta-laboral-egresados")]
    public class StudentGraduatedStaticSurveyController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentGraduatedSurveyService _studentGraduatedSurveyService;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;

        public StudentGraduatedStaticSurveyController(
            IDataTablesService dataTablesService,
            IStudentGraduatedSurveyService studentGraduatedSurveyService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IStudentService studentService
        ) : base()
        {
            _dataTablesService = dataTablesService;
            _studentService = studentService;
            _studentGraduatedSurveyService = studentGraduatedSurveyService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<ActionResult> GetDatatable(Guid? termId = null, Guid? careerId = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentGraduatedSurveyService.GetAdminStudentGraduatedSurveyDatatable(sentParameters, termId, careerId, searchValue);
            return Ok(result);
        }

        [HttpGet("{id}/imprimir-pdf")]
        public async Task<IActionResult> PrintConstancyPDF(Guid id)
        {
            var studentGraduatedSurvey = await _studentGraduatedSurveyService.GetInformation(id);

            if (studentGraduatedSurvey == null)
                return BadRequest("Sucedio un error");

            var dateTimeNow = DateTime.UtcNow.AddHours(-5);

            if (studentGraduatedSurvey.BirthDate.Year > 1000)
            {
                var difference = dateTimeNow - studentGraduatedSurvey.BirthDate;
                double doubleAge = Math.Floor((double)difference.TotalDays / 365.25);
                int numberAge = (int)Math.Ceiling(doubleAge);
                studentGraduatedSurvey.Age = numberAge.ToString();
            }

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/StudentGraduatedStaticSurvey/PDF/_ConstancyPDF.cshtml", studentGraduatedSurvey);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", $"encuesta_egresado_{studentGraduatedSurvey.UserName}.pdf");
        }
    }
}
