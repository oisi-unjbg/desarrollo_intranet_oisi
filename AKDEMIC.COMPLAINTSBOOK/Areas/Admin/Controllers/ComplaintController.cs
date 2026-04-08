// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AKDEMIC.COMPLAINTSBOOK.Areas.Admin.ViewModels.Complaint;
using AKDEMIC.COMPLAINTSBOOK.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.COMPLAINTSBOOK.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEPENDENCY
        )]
    [Area("Admin")]
    [Route("admin/reclamos")]
    public class ComplaintController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IEmailSender _emailSender;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserService _userService;
        private readonly IConverter _converter;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IViewRenderService _viewRenderService;

        public ComplaintController(
            AkdemicContext context,
            IEmailSender emailSender,
            ICloudStorageService cloudStorageService,
            IDataTablesService dataTablesService,
            IUserService userService,
            IConverter converter,
            IWebHostEnvironment webHostEnvironment,
            IViewRenderService viewRenderService
            )
        {
            _context = context;
            _emailSender = emailSender;
            _cloudStorageService = cloudStorageService;
            _dataTablesService = dataTablesService;
            _userService = userService;
            _converter = converter;
            _webHostEnvironment = webHostEnvironment;
            _viewRenderService = viewRenderService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(string search, Guid? dependencyId, string startdate, string enddate)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.Complaints.AsNoTracking();

            if (User.IsInRole(ConstantHelpers.ROLES.DEPENDENCY))
            {
                var user = await _userService.GetUserByClaim(User);
                var dependencies = await _context.UserDependencies.Where(x => x.UserId == user.Id).Select(x => x.DependencyId).ToListAsync();
                query = query.Where(x => x.DependencyId.HasValue && dependencies.Contains(x.DependencyId.Value));
            }

            Expression<Func<Complaint, dynamic>> orderByPredicate = null;

            switch (parameters.OrderColumn)
            {
                default:
                    orderByPredicate = ((x) => x.CreatedAt);
                    break;
            }

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.ExternalUser.FullName.Contains(search) || x.ExternalUser.DocumentNumber.Contains(search));

            if (dependencyId.HasValue)
                query = query.Where(x => x.DependencyId == dependencyId);

            if (!string.IsNullOrEmpty(startdate))
            {
                var startDateTime = ConvertHelpers.DatepickerToUtcDateTime(startdate);
                query = query.Where(x => x.CreatedAt >= startDateTime);
            }

            if (!string.IsNullOrEmpty(enddate))
            {
                var endDateTime = ConvertHelpers.DatepickerToUtcDateTime(enddate);
                query = query.Where(x => x.CreatedAt <= endDateTime);
            }

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByDescendingCondition(parameters.OrderDirection == ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION, orderByPredicate)
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Code,
                    x.Id,
                    createdAt = x.CreatedAt.ToLocalDateTimeFormat(),
                    x.ExternalUser.FullName,
                    x.ExternalUser.DocumentNumber,
                    Dependency = x.Dependency.Name,
                    ComplaintType = x.ComplaintType.Name,
                    status = ConstantHelpers.COMPLAINT_BOOK.STATUS.VALUES[x.Status]
                })
                .ToListAsync();

            var recordsTotal = data.Count();

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var compliant = await _context.Complaints.Where(x => x.Id == id)
                .Select(x => new ComplaintViewModel
                {
                    Id = x.Id,
                    Code = x.Code,
                    DependencyId = x.DependencyId,
                    ExternalUser = new ExternalUserViewModel
                    {
                        Document = x.ExternalUser.DocumentNumber,
                        Email = x.ExternalUser.Email,
                        FullName = x.ExternalUser.FullName ?? $"{x.ExternalUser.Name} {x.ExternalUser.PaternalSurname} {x.ExternalUser.MaternalSurname}"
                    },
                    HiredType = ConstantHelpers.COMPLAINT_BOOK.HIRED_TYPE.INDICES[x.HiredType],
                    ReclaimedAmount = x.ReclaimedAmount,
                    Description = x.Description,
                    UnitName = x.UnitName,
                    Campus = x.Campus.Name,
                    ComplaintTypeName = x.ComplaintType.Name,
                    Detail = x.Detail,
                    Request = x.Request,
                    Status = x.Status,
                    UserResponse = x.UserResponse
                })
                .FirstOrDefaultAsync();

            return View(compliant);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(ComplaintViewModel model)
        {
            var complaint = await _context.Complaints.Where(x => x.Id == model.Id).FirstOrDefaultAsync();

            if (!User.IsInRole(ConstantHelpers.ROLES.DEPENDENCY))
                complaint.DependencyId = model.DependencyId;

            complaint.Status = model.Status;
            complaint.UserResponse = model.UserResponse;

            var externalUser = await _context.ExternalUsers.Where(x => x.Id == complaint.ExternalUserId).FirstOrDefaultAsync();

            var files = await _context.ComplaintFiles.Where(x => x.ComplaintId == complaint.Id).ToListAsync();
            var emailHelper = new AKDEMIC.COMPLAINTSBOOK.Helpers.EmailHelpers();
            var emailFormat = string.Empty;

            if (complaint.Status == CORE.Helpers.ConstantHelpers.COMPLAINT_BOOK.STATUS.ACCEPTED ||
                complaint.Status == CORE.Helpers.ConstantHelpers.COMPLAINT_BOOK.STATUS.DENIED
                )
            {
                try
                {
                    emailFormat = emailHelper.EmailFormat(
                                                    GeneralHelpers.GetApplicationRoute(ConstantHelpers.Solution.ComplaintBook, true),
                                                    complaint.Status,
                                                    complaint.UserResponse,
                                                    complaint.Code,
                                                    files.ToList()
                                                    );

                    _emailSender.SendEmail(externalUser.Email, "Estado de Reclamo", emailFormat, "Libro de reclamaciones");
                }
                catch (Exception) { }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("pdf")]
        public async Task<IActionResult> Pdf(Guid id)
        {
            var compliant = await _context.Complaints.Where(x => x.Id == id)
                .Select(x => new ComplaintViewModel
                {
                    Id = x.Id,
                    Code = x.Code,
                    DependencyId = x.DependencyId,
                    DependencyName = x.Dependency.Name, 
                    ExternalUser = new ExternalUserViewModel
                    {
                        Document = x.ExternalUser.DocumentNumber,
                        Email = x.ExternalUser.Email,
                        FullName = x.ExternalUser.FullName ?? $"{x.ExternalUser.Name} {x.ExternalUser.PaternalSurname} {x.ExternalUser.MaternalSurname}"
                    },
                    HiredType = ConstantHelpers.COMPLAINT_BOOK.HIRED_TYPE.INDICES[x.HiredType],
                    ReclaimedAmount = x.ReclaimedAmount,
                    Description = x.Description,
                    UnitName = x.UnitName,
                    Campus = x.Campus.Name,
                    ComplaintTypeName = x.ComplaintType.Name,
                    Detail = x.Detail,
                    Request = x.Request,
                    Status = x.Status,
                    UserResponse = x.UserResponse
                })
                .FirstOrDefaultAsync();

            compliant.Image = Path.Combine(_webHostEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Complaint/Pdf.cshtml", compliant);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.Letter,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DPI = 290
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pág: [page]/[toPage]"
                    }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _converter.Convert(pdf);
            return File(fileByte, "application/pdf", $"RECLAMO {compliant.Code}.pdf");
        }


        [HttpGet("get-archivos/datatable")]
        public async Task<IActionResult> GetComplaintFiles(Guid id)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.ComplaintFiles.Where(x => x.ComplaintId == id)
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking();

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.FileUrl,
                    ComplaintStatus = x.Complaint.Status,
                })
                .ToListAsync();

            var recordsTotal = data.Count();

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }

        [HttpPost("archivos/agregar")]
        public async Task<IActionResult> AddFile(ComplaintFileViewModel model)
        {
            var entity = new ComplaintFile
            {
                ComplaintId = model.ComplaintId,
                Name = model.Name
            };

            entity.FileUrl = await _cloudStorageService.UploadFile(
                model.File.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.COMPLAINT_FILES,
                Path.GetExtension(model.File.FileName)
                );

            await _context.ComplaintFiles.AddAsync(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("archivos/eliminar")]
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            var entity = await _context.ComplaintFiles.Where(x => x.Id == id).FirstOrDefaultAsync();

            _context.ComplaintFiles.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
