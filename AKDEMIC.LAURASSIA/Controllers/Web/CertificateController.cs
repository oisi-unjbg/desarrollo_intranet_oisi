// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.ViewModels.Certificate;
using AKDEMIC.REPOSITORY.Data;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AKDEMIC.LAURASSIA.Controllers.Web
{
    [Route("web/[controller]")]
    public class CertificateController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IDataTablesService _dataTablesService;
        private readonly IViewRenderService _viewRenderService;

        public CertificateController(
            AkdemicContext context,
            IConverter dinkConverter,
            IActionContextAccessor accessor,
            IViewRenderService viewRenderService,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _dinkConverter = dinkConverter;
            _dataTablesService = dataTablesService;
            _viewRenderService = viewRenderService;
        }

        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public IActionResult Index() => View();

        [HttpGet("list")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> GetCertificates()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.Certificates.AsNoTracking();
            var recordsTotal = await query.CountAsync();
            var recordsFiltered = await query.CountAsync();

            var data = await query.Skip(parameters.PagingFirstRecord).Take(parameters.RecordsPerDraw).Select(x => new
            {
                id = x.Id,
                name = x.Name,
                correlative = x.Correlative,
                student = x.Student.User.FullName
            }).ToListAsync();

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpGet("get/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> GetCertificate(Guid id)
        {
            var data = await _context.Certificates.AsNoTracking().Where(x => x.Id == id).Select(x => new
            {
                id = x.Id,
                name = x.Name,
                hours = x.Hours,
                course = x.Course,
                studentId = x.StudentId,
                student = $"{x.Student.User.UserName} - {x.Student.User.FullName}"
            }).FirstAsync();
            return Ok(data);
        }

        [HttpPost("agregar")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> Add(AddEditCertificateViewModel viewModel)
        {
            Certificate certificate;

            if (viewModel.Id.HasValue)
            {
                certificate = await _context.Certificates.Where(x => x.Id == viewModel.Id).FirstAsync();
            }
            else
            {
                certificate = new Certificate();
                await _context.Certificates.AddAsync(certificate);
                certificate.Correlative = (await _context.Certificates.CountAsync() + 1).ToString("00000000");
            }

            certificate.Name = viewModel.Name;
            certificate.Hours = viewModel.Hours;
            certificate.Course = viewModel.Course;
            certificate.StudentId = viewModel.StudentId;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("eliminar/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var certificate = await _context.Certificates.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (certificate != null)
            {
                _context.Certificates.Remove(certificate);
                await _context.SaveChangesAsync();
            }
            return Ok();
        }

        [HttpGet("generar/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> Generate(Guid id)
        {
            var model = await _context.Certificates.Where(x => x.Id == id).Select(x => new GenerateCertificateViewModel
            {
                Name = x.Name,
                Hours = x.Hours,
                Student = x.Student.User.FullName,
                Username = x.Student.User.UserName,
                Code = x.Correlative,
                Course = x.Course
            }).FirstOrDefaultAsync();

            var settings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Landscape,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Certificate/Generate.cshtml", model);

            var objectSettings = new ObjectSettings()
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8"
                }
            };

            var pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = settings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }

        [HttpGet("descargar-todo")]
        public async Task<IActionResult> DownloadAll()
        {
            try
            {
                byte[] archiveFile;
                var certificates = await _context.Certificates.Select(x => new
                {
                    id = x.Id,
                    name = $"{x.Correlative} {x.Name}.pdf",
                    url = $"{Request.Scheme}://{Request.Host}/web/Certificate/generar/{x.Id}",
                }).ToListAsync();

                var listMStream = new HashSet<(string, MemoryStream)>();

                foreach (var item in certificates)
                {
                    var mStream = new MemoryStream();
                    var request = (HttpWebRequest)WebRequest.Create(item.url);
                    var response = (HttpWebResponse)request.GetResponse();
                    var receiveStream = response.GetResponseStream();
                    await receiveStream.CopyToAsync(mStream);
                    listMStream.Add(($"{item.name}", mStream));
                }

                using (var archiveStream = new MemoryStream())
                {
                    using (var archive = new ZipArchive(archiveStream, ZipArchiveMode.Create, true))
                    {
                        foreach (var file in listMStream)
                        {
                            var zipArchiveEntry = archive.CreateEntry(file.Item1, System.IO.Compression.CompressionLevel.Fastest);
                            using (var zipStream = zipArchiveEntry.Open())
                                zipStream.Write(file.Item2.ToArray(), 0, file.Item2.ToArray().Length);
                        }
                    }
                    archiveFile = archiveStream.ToArray();
                }

                return File(archiveFile, "application/zip", $"Certificados.zip");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
