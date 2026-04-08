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
using AKDEMIC.INTRANET.Areas.Report.ViewModels.EntryRegistrationReportViewModels;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.REPOSITORY.Data;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenXmlPowerTools;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.INTRANET.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INTRANET_ADMIN)]
    [Area("Report")]
    [Route("reporte/ficha-ingresantes")]
    public class EntryRegistrationReportController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public EntryRegistrationReportController(AkdemicContext context,
            IWebHostEnvironment environment,
            IConverter dinkConverter,
            IViewRenderService viewRenderService) : base(context)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("lote/{termRelationId}")]
        [HttpGet("lote/{termRelationId}/{careerCode}")]
        public async Task<IActionResult> DownloadEntrantsRegisterPdf(string termRelationId, string careerCode = null)
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.RelationId == termRelationId);

            var studentsQry = _context.Students
                .Where(x => x.AdmissionTermId == term.Id)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(careerCode))
                studentsQry = studentsQry.Where(x => x.Career.Code == careerCode);

            var students = await studentsQry
                .Select(x => new
                {
                    x.UserId,
                    x.User.Address,
                    AdmissionType = x.AdmissionType.Name,
                    Faculty = x.Career.Faculty.Name,
                    Career = x.Career.Name,
                    CareerCode = x.Career.Code,
                    x.User.BirthDate,
                    x.User.CivilStatus,
                    x.User.UserName,
                    x.User.Email,
                    x.User.Document,
                    Department = x.User.DepartmentId.HasValue ? x.User.Department.Name : "",
                    Province = x.User.ProvinceId.HasValue ? x.User.Province.Name : "",
                    District = x.User.DistrictId.HasValue ? x.User.District.Name : "",
                    x.User.PaternalSurname,
                    x.User.MaternalSurname,
                    x.User.Name,
                    x.User.FullName,
                    x.User.Sex,
                    SchoolName = x.Postulants.Any() ? x.Postulants.Select(y => y.SecondaryEducationName).FirstOrDefault() : "",
                    SchoolEndYear = x.Postulants.Any() ? x.Postulants.Select(y => y.SecondaryEducationEnds).FirstOrDefault() : null,
                    SchoolProvince = x.Postulants.Any() ? x.Postulants.Select(y => y.SecondaryEducationSchoolId.HasValue ? y.SecondaryEducationProvince.Name : "").FirstOrDefault() : "",
                    SchoolType = x.Postulants.Any() ? x.Postulants.Select(y => y.SecondaryEducationType).FirstOrDefault() : 0,
                    x.AdmissionDate,
                    x.User.PhoneNumber,
                    //OperationCode = x.User.Payments.Any(y => y.Concept.Code == "001") ? x.User.Payments.Where(y => y.Concept.Code == "001").Select(y => y.OperationCodeB).FirstOrDefault() : ""
                })
                .ToListAsync();

            var payments = await _context.Payments
                .Where(x => x.PaymentDate.HasValue && x.Concept.Code == "001" && x.OperationCodeB != null)
                .Select(x => new
                {
                    x.UserId,
                    x.OperationCodeB,
                    x.PaymentDate
                })
                .ToListAsync();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var header = "DIRECCIÓN DE REGISTRO, MATRÍCULA Y ESTADÍSTICA";
            var subheader = "";

            var settings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DPI = 290
            };

            var pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = settings
            };

            var careers = students
                .GroupBy(x => x.CareerCode)
                .Select(x => new
                {
                    Code = x.Key,
                    Students = x.OrderBy(y => y.FullName).ToList()
                })
                .OrderBy(x => x.Code)
                .ToList();

            foreach (var career in careers)
            {
                var book = $"{term.Year}-{GetCareerBook(career.Code).PadLeft(6, '0')}";
                var sheet = 1;

                foreach (var student in career.Students)
                {
                    var model = new ReportPdfViewModel
                    {
                        Logo = img,
                        Header = header,
                        SubHeader = subheader,
                        Book = book,
                        Sheet = sheet.ToString().PadLeft(4, '0'),

                        Address = student.Address,
                        AdmissionType = student.AdmissionType,
                        Faculty = student.Faculty,
                        Career = student.Career,
                        BirthDate = student.BirthDate.ToLocalDateFormat(),
                        CivilStatus = student.CivilStatus,
                        Code = student.UserName,
                        Email = student.Email,
                        Department = student.Department,
                        District = student.District,
                        Province = student.Province,
                        Document = student.Document,
                        Name = student.Name,
                        PaternalSurname = student.PaternalSurname,
                        MaternalSurname = student.MaternalSurname,
                        Sex = student.Sex,
                        SchoolName = student.SchoolName == "Sin colegio" ? " " : student.SchoolName,
                        SchoolEndYear = student.SchoolEndYear.HasValue ? student.SchoolEndYear.Value.Year : 0,
                        SchoolProvince = student.SchoolName == "Sin colegio" ? " " : student.SchoolProvince,
                        SchoolType = student.SchoolName == "Sin colegio" ? 0 : student.SchoolType,
                        InscriptionDate = student.AdmissionDate.ToLocalDateFormat(),
                        Phone = student.PhoneNumber,
                        OperationCode = payments.Any(y => y.UserId == student.UserId) ? payments.Where(y => y.UserId == student.UserId).Select(y => y.OperationCodeB).FirstOrDefault() : "",
                        PaymentDate = payments.Any(y => y.UserId == student.UserId) ? payments.Where(y => y.UserId == student.UserId).Select(y => y.PaymentDate.ToLocalDateFormat()).FirstOrDefault() : "",
                    };

                    //return View("ReportPdf", model);
                    var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EntryRegistrationReport/ReportPdf.cshtml", model);

                    var objectSettings = new ObjectSettings()
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        WebSettings =
                    {
                        DefaultEncoding = "utf-8",
                    }
                    };

                    pdf.Objects.Add(objectSettings);
                    sheet++;
                }
            }

            var fileByte = _dinkConverter.Convert(pdf);

            var careerName = string.IsNullOrEmpty(careerCode) ? "" : $" - {careerCode}";
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", $"INSCRIPCION DE INGRESANTES {termRelationId}{careerName}.pdf");
        }

        private string GetCareerBook(string careerCode)
        {
            var book = string.Empty;

            switch (careerCode)
            {
                case "P01": book = "491"; break;
                case "P02": book = "492"; break;
                case "P03": book = "493"; break;
                case "P04": book = "494"; break;
                case "P05": book = "495"; break;
                case "P06": book = "496"; break;
                case "P07": book = "497"; break;
                case "P08": book = "498"; break;
                case "P09": book = "499"; break;
                case "P10": book = "500"; break;
                case "P11": book = "501"; break;
                case "P12": book = "502"; break;
                case "P13": book = "503"; break;
                case "P14": book = "504"; break;
                case "P15": book = "505"; break;
                case "P16": book = "506"; break;
                case "P17": book = "507"; break;
                case "P18": book = "508"; break;
                case "P19": book = "509"; break;
                case "P20": book = "510"; break;
                case "P21": book = "511"; break;
                case "P22": book = "512"; break;
                case "P23": book = "513"; break;
                case "P24": book = "514"; break;
                case "P25": book = "515"; break;
                case "P26": book = "516"; break;
                case "P27": book = "517"; break;
                case "P28": book = "518"; break;
                case "P29": book = "519"; break;
                case "P30": book = "520"; break;
            }

            return book;
        }

        [HttpGet("lote/comprobante/{termRelationId}")]
        [HttpGet("lote/comprobante/{termRelationId}/{careerCode}")]
        public async Task<IActionResult> DownloadProofOfRegistrationPdf(string termRelationId, string careerCode = null)
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.RelationId == termRelationId);

            var studentsQry = _context.Students
                .Where(x => x.AdmissionTermId == term.Id)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(careerCode))
                studentsQry = studentsQry.Where(x => x.Career.Code == careerCode);

            var students = await studentsQry
                .Select(x => new
                {
                    x.UserId,
                    x.User.FullName,
                    x.User.UserName,
                    Faculty = x.Career.Faculty.Name,
                    CareerCode = x.Career.Code,
                    Career = x.Career.Name,
                    AdmissionType = x.AdmissionType.Name,
                    x.AdmissionDate,
                })
                .ToListAsync();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var header = "DIRECCIÓN DE REGISTRO, MATRÍCULA Y ESTADÍSTICA";
            var subheader = "";

            var settings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 15, Right = 15 },
                DPI = 290
            };

            var pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = settings
            };

            var careers = students
                .GroupBy(x => x.CareerCode)
                .Select(x => new
                {
                    Code = x.Key,
                    Students = x.OrderBy(y => y.FullName).ToList()
                })
                .OrderBy(x => x.Code)
                .ToList();

            foreach (var career in careers)
            {
                var book = $"{term.Year}-{GetCareerBook(career.Code).PadLeft(6, '0')}";
                var sheet = 1;

                foreach (var student in career.Students)
                {
                    var model = new ReportPdfViewModel
                    {
                        Logo = img,
                        Header = header,
                        SubHeader = subheader,
                        Book = book,
                        Sheet = sheet.ToString().PadLeft(4, '0'),

                        AdmissionType = student.AdmissionType,
                        Faculty = student.Faculty,
                        Career = student.Career,
                        Code = student.UserName,
                        InscriptionDate = student.AdmissionDate.ToLocalDateFormat(),
                        FullName = student.FullName
                    };

                    //return View("ProofOfRegistrationPdf", model);
                    var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EntryRegistrationReport/ProofOfRegistrationPdf.cshtml", model);

                    var objectSettings = new ObjectSettings()
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        WebSettings =
                    {
                        DefaultEncoding = "utf-8",
                    }
                    };

                    pdf.Objects.Add(objectSettings);
                    sheet++;
                }
            }

            var fileByte = _dinkConverter.Convert(pdf);

            var careerName = string.IsNullOrEmpty(careerCode) ? "" : $" - {careerCode}";
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", $"COMPROBANTE DE INSCRIPCION {termRelationId}{careerName}.pdf");
        }

    }
}
