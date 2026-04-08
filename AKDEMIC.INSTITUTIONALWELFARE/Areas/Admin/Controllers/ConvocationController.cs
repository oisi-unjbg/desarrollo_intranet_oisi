// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.ConvocationViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.INSTITUTIONALWELFARE.Helpers;
using AKDEMIC.REPOSITORY.Data;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles =
    ConstantHelpers.ROLES.SUPERADMIN + "," +
    ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE
    )]
    [Area("Admin")]
    [Route("admin/convocatorias")]
    public class ConvocationController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IConverter _converter;

        public ConvocationController(
            AkdemicContext context,
            ICloudStorageService cloudStorageService,
            IDataTablesService dataTablesService,
            IViewRenderService viewRenderService,
            IWebHostEnvironment webHostEnvironment,
            IConverter converter
            )
        {
            _context = context;
            _cloudStorageService = cloudStorageService;
            _dataTablesService = dataTablesService;
            _viewRenderService = viewRenderService;
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
        }

        #region COMEDOR ESTUDIANTIL

        [HttpGet("comedor-estudiantil")]
        public IActionResult Cafeteria()
          => View();

        [HttpGet("comedor-estudiantil/agregar")]
        public IActionResult AddCafeteria()
        {
            var model = new ConvocationViewModel
            {
                Type = ConstantHelpers.CONVOCATION_TYPE.CAFETERIA
            };

            return View(model);
        }

        [HttpGet("comedor-estudiantil/editar/{id}")]
        public async Task<IActionResult> EditCafeteria(Guid id)
        {
            var model = await _context.WelfareConvocations.Where(x => x.Id == id)
                .Select(x => new ConvocationViewModel
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    EndDate = x.EndDate.ToDateFormat(),
                    StartDate = x.StartDate.ToDateFormat(),
                    PostulationStartDate = x.PostulationStartDate.ToDateFormat(),
                    PostulationEndDate = x.PostulationEndDate.ToDateFormat(),
                    Type = x.Type,
                    AnyPostulant = x.Postulants.Any(),
                })
                .FirstOrDefaultAsync();

            if (model.Type != ConstantHelpers.CONVOCATION_TYPE.CAFETERIA)
                return RedirectToAction("Cafeteria", "Convocation");

            return View(model);
        }

        [HttpGet("comedor-estudiantil/{id}/gestion-postulantes")]
        public IActionResult CafeteriaPostulantManagement(Guid id)
        {
            ViewBag.Id = id;
            return View();
        }


        #endregion

        #region RESIDENCIA ESTUDIANTIL

        [HttpGet("residencia-estudiantil")]
        public IActionResult Residence()
            => View();

        [HttpGet("residencia-estudiantil/agregar")]
        public IActionResult AddResidence()
        {
            var model = new ConvocationViewModel
            {
                Type = ConstantHelpers.CONVOCATION_TYPE.STUDENT_RESIDENCE
            };

            return View(model);
        }

        [HttpGet("residencia-estudiantil/editar/{id}")]
        public async Task<IActionResult> EditResidence(Guid id)
        {
            var model = await _context.WelfareConvocations.Where(x => x.Id == id)
               .Select(x => new ConvocationViewModel
               {
                   Id = x.Id,
                   Code = x.Code,
                   Name = x.Name,
                   EndDate = x.EndDate.ToDateFormat(),
                   StartDate = x.StartDate.ToDateFormat(),
                   PostulationStartDate = x.PostulationStartDate.ToDateFormat(),
                   PostulationEndDate = x.PostulationEndDate.ToDateFormat(),
                   AnyPostulant = x.Postulants.Any(),
                   Type = x.Type
               })
               .FirstOrDefaultAsync();

            if (model.Type != ConstantHelpers.CONVOCATION_TYPE.STUDENT_RESIDENCE)
                return RedirectToAction("Cafeteria", "Residence");

            return View(model);
        }

        [HttpGet("residencia-estudiantil/{id}/gestion-postulantes")]
        public IActionResult ResidencePostulantManagement(Guid id)
        {
            ViewBag.Id = id;
            return View();
        }


        #endregion

        [HttpGet("formatos/get")]
        public async Task<IActionResult> GetFormats(Guid convocationId)
        {
            var formats = await _context.WelfareConvocationFormats.Where(x => x.WelfareConvocationId == convocationId)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Code,
                    x.FileUrl
                })
                .ToListAsync();

            return Ok(formats);
        }

        [HttpGet("requerimientos/get")]
        public async Task<IActionResult> GetRequirements(Guid convocationId)
        {
            var formats = await _context.WelfareConvocationRequirements.Where(x => x.WelfareConvocationId == convocationId)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Code,
                    x.Description
                })
                .ToListAsync();

            return Ok(formats);
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> Get(string search, byte type)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.WelfareConvocations
                .Where(x => x.Type == type)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Name.ToLower().Trim().Contains(search.Trim().ToLower()));

            var recordsFiltered = await query.CountAsync();

            var data = await query
              .Skip(parameters.PagingFirstRecord)
              .Take(parameters.RecordsPerDraw)
              .Select(x => new
              {
                  x.Id,
                  x.Code,
                  x.Name,
                  postulationStartDate = x.PostulationStartDate.ToDateFormat(),
                  postulationEndDate = x.PostulationEndDate.ToDateFormat(),
                  startDate = x.StartDate.ToDateFormat(),
                  endDate = x.EndDate.ToDateFormat(),
              })
              .ToListAsync();

            var recordsTotal = data.Count;

            return Ok(new
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpGet("{id}/gestion-postulantes/datatable/get")]
        public async Task<IActionResult> PostulantManagementDatatable(Guid id, Guid? facultyId, Guid? careerId, string postulationDate, byte? status, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.WelfareConvocationPostulants.Where(x => x.WelfareConvocationId == id).AsNoTracking();

            if (facultyId.HasValue && facultyId != Guid.Empty)
                query = query.Where(x => x.Student.Career.FacultyId == facultyId);

            if (careerId.HasValue && careerId != Guid.Empty)
                query = query.Where(x => x.Student.CareerId == careerId);

            if (status.HasValue && status != 0)
                query = query.Where(x => x.Status == status);

            if (!string.IsNullOrEmpty(postulationDate))
            {
                var date = ConvertHelpers.DatepickerToDatetime(postulationDate);
                query = query.Where(x => x.CreatedAt.Value.Date == date.Date);
            }

            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(x => x.Student.User.FullName.ToLower().Trim().Contains(search) || x.Student.User.UserName.ToLower().Trim().Contains(search));
            }

            var recordsFiltered = await query.CountAsync();

            var data = await query
              .Skip(parameters.PagingFirstRecord)
              .Take(parameters.RecordsPerDraw)
              .Select(x => new
              {
                  x.Id,
                  x.WelfareConvocation.Name,
                  x.WelfareConvocation.Code,
                  x.Student.User.UserName,
                  x.Student.User.FullName,
                  faculty = x.Student.Career.Faculty.Name,
                  career = x.Student.Career.Name,
                  createdAt = x.CreatedAt.ToLocalDateTimeFormat(),
                  status = x.Status,
                  statusStr = AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.CONVOCATION_POSTULATION_STATUS.VALUES[x.Status]
              })
              .ToListAsync();

            var recordsTotal = data.Count;

            return Ok(new
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpGet("datatable/requerimientos-postulante/get")]
        public async Task<IActionResult> PostulantRequirementsDatatable(Guid postulantId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.WelfareConvocationPostulantFiles.Where(x => x.WelfareConvocationPostulantId == postulantId).AsNoTracking();

            var recordsFiltered = await query.CountAsync();

            var data = await query
              .Skip(parameters.PagingFirstRecord)
              .Take(parameters.RecordsPerDraw)
              .Select(x => new
              {
                  x.Id,
                  x.WelfareConvocationRequirement.Code,
                  x.WelfareConvocationRequirement.Name,
                  x.FileUrl
              })
              .ToListAsync();

            var recordsTotal = data.Count;

            return Ok(new
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpPost("cambiar-estado-postulante")]
        public async Task<IActionResult> AcceptPostulant(Guid postulantId, bool accepted)
        {
            var postulant = await _context.WelfareConvocationPostulants.Where(x => x.Id == postulantId).FirstOrDefaultAsync();

            if (postulant.Status != AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.CONVOCATION_POSTULATION_STATUS.PENDING)
                return BadRequest("La postulación ya fue calificada");

            postulant.AdmissionDate = DateTime.UtcNow;
            postulant.Status = accepted ? AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.CONVOCATION_POSTULATION_STATUS.ADMITTED : AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.CONVOCATION_POSTULATION_STATUS.REJECTED;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(ConvocationViewModel model)
        {
            if (await _context.WelfareConvocations.AnyAsync(x => x.Type == model.Type && x.Name.ToLower().Trim() == model.Name.ToLower().Trim()))
                return BadRequest($"Se encontró una convocatoria con el nombre '{model.Name}'");

            if (await _context.WelfareConvocations.AnyAsync(x => x.Type == model.Type && x.Code.ToLower().Trim() == model.Code.ToLower().Trim()))
                return BadRequest($"Se encontró una convocatoria con el código '{model.Name}'");

            var startDate = ConvertHelpers.DatepickerToDatetime(model.StartDate);
            var endDate = ConvertHelpers.DatepickerToDatetime(model.EndDate);

            if (startDate > endDate)
                return BadRequest("Validar rango de fechas de convocatoria.");

            var postulationStartDate = ConvertHelpers.DatepickerToDatetime(model.PostulationStartDate);
            var postulationEndDate = ConvertHelpers.DatepickerToDatetime(model.PostulationEndDate);

            if (postulationStartDate > postulationEndDate)
                return BadRequest("Validar rango de fechas de postulación.");

            var entity = new WelfareConvocation
            {
                Code = model.Code,
                Name = model.Name,
                StartDate = startDate,
                EndDate = endDate,
                PostulationStartDate = postulationStartDate,
                PostulationEndDate = postulationEndDate,
                Type = model.Type
            };

            if (model.Requirements != null && model.Requirements.Any())
            {
                entity.Requirements = model.Requirements.Select(x => new WelfareConvocationRequirement
                {
                    Code = x.Code,
                    Description = x.Description,
                    Name = x.Name
                }).ToList();
            }

            if (model.Formats != null && model.Formats.Any())
            {
                var formats = new List<WelfareConvocationFormat>();

                foreach (var format in model.Formats)
                {
                    formats.Add(new WelfareConvocationFormat
                    {
                        Code = format.Code,
                        Name = format.Name,
                        FileUrl = await _cloudStorageService.UploadFile(format.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_WELFARE_CONVOCATION_FORMATS, Path.GetExtension(format.File.FileName))
                    });
                }

                entity.Formats = formats;
            }

            await _context.WelfareConvocations.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ConvocationViewModel model)
        {
            if (await _context.WelfareConvocations.AnyAsync(x => x.Type == model.Type && x.Name.ToLower().Trim() == model.Name.ToLower().Trim() && x.Id != model.Id))
                return BadRequest($"Se encontró una convocatoria con el nombre '{model.Name}'");

            if (await _context.WelfareConvocations.AnyAsync(x => x.Type == model.Type && x.Code.ToLower().Trim() == model.Code.ToLower().Trim() && x.Id != model.Id))
                return BadRequest($"Se encontró una convocatoria con el código '{model.Name}'");

            var startDate = ConvertHelpers.DatepickerToDatetime(model.StartDate);
            var endDate = ConvertHelpers.DatepickerToDatetime(model.EndDate);

            if (startDate > endDate)
                return BadRequest("Validar rango de fechas de convocatoria.");

            var postulationStartDate = ConvertHelpers.DatepickerToDatetime(model.PostulationStartDate);
            var postulationEndDate = ConvertHelpers.DatepickerToDatetime(model.PostulationEndDate);

            if (postulationStartDate > postulationEndDate)
                return BadRequest("Validar rango de fechas de postulación.");

            var entity = await _context.WelfareConvocations.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
            entity.Code = model.Code;
            entity.Name = model.Name;
            entity.StartDate = startDate;
            entity.EndDate = endDate;
            entity.PostulationStartDate = postulationStartDate;
            entity.PostulationEndDate = postulationEndDate;
            entity.Type = model.Type;

            var anyPostulant = await _context.WelfareConvocationPostulants.AnyAsync(x => x.WelfareConvocationId == model.Id);

            var requirements = await _context.WelfareConvocationRequirements.Where(x => x.WelfareConvocationId == entity.Id).ToListAsync();

            if(model.Requirements != null)
            {
                if (anyPostulant && model.Requirements.Any(y => y.ToDo == 3))
                    return BadRequest("No se puede eliminar requerimientos ya que se encontraron postulantes.");

                foreach (var requirement in model.Requirements)
                {
                    switch (requirement.ToDo)
                    {
                        case 1:
                            var requirementToAdd = new WelfareConvocationRequirement
                            {
                                Code = requirement.Code,
                                Description = requirement.Description,
                                Name = requirement.Name,
                                WelfareConvocationId = entity.Id,
                            };
                            await _context.WelfareConvocationRequirements.AddAsync(requirementToAdd);
                            break;
                        case 2:
                            var requirementToEdit = requirements.Where(x => x.Id == requirement.Id).FirstOrDefault();
                            requirementToEdit.Code = requirement.Code;
                            requirementToEdit.Description = requirement.Description;
                            requirementToEdit.Name = requirement.Name;
                            break;
                        case 3:
                            var requirementTodelete = requirements.Where(x => x.Id == requirement.Id).FirstOrDefault();
                            _context.WelfareConvocationRequirements.Remove(requirementTodelete);
                            break;
                        default:
                            break;
                    }
                }

            }


            var formats = await _context.WelfareConvocationFormats.Where(x => x.WelfareConvocationId == entity.Id).ToListAsync();

            if(model.Formats != null)
            {
                if (anyPostulant && model.Formats.Any(y => y.ToDo == 3))
                    return BadRequest("No se puede eliminar formatos ya que se encontraron postulantes.");
                
                foreach (var format in model.Formats)
                {
                    switch (format.ToDo)
                    {
                        case 1:
                            var formatToAdd = new WelfareConvocationFormat
                            {
                                Code = format.Code,
                                Name = format.Name,
                                WelfareConvocationId = entity.Id,
                                FileUrl = await _cloudStorageService.UploadFile(format.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_WELFARE_CONVOCATION_FORMATS, Path.GetExtension(format.File.FileName))
                            };
                            await _context.WelfareConvocationFormats.AddAsync(formatToAdd);
                            break;
                        case 2:
                            var formatToEdit = formats.Where(x => x.Id == format.Id).FirstOrDefault();
                            formatToEdit.Code = format.Code;
                            formatToEdit.Name = format.Name;
                            if (format.File != null)
                            {
                                formatToEdit.FileUrl = await _cloudStorageService.UploadFile(format.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_WELFARE_CONVOCATION_FORMATS, Path.GetExtension(format.File.FileName));
                            }

                            break;
                        case 3:
                            var formatToDelete = formats.Where(x => x.Id == format.Id).FirstOrDefault();
                            _context.WelfareConvocationFormats.Remove(formatToDelete);
                            break;
                        default:
                            break;
                    }

                }

            }


            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var anyPostulant = await _context.WelfareConvocationPostulants.AnyAsync(x => x.WelfareConvocationId == id);

            if (anyPostulant)
                return BadRequest("La convocatoria tiene postulantes.");

            var formats = await _context.WelfareConvocationFormats.Where(x => x.WelfareConvocationId == id).ToListAsync();
            var requirements = await _context.WelfareConvocationRequirements.Where(x => x.WelfareConvocationId == id).ToListAsync();
            var entity = await _context.WelfareConvocations.Where(x => x.Id == id).FirstOrDefaultAsync();

            _context.WelfareConvocationFormats.RemoveRange(formats);
            _context.WelfareConvocationRequirements.RemoveRange(requirements);
            _context.WelfareConvocations.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("{id}/relacion-admitidos-excel")]
        public async Task<IActionResult> GetPostulantAdmittedExcel(Guid id)
        {
            var convocation = await _context.WelfareConvocations.Where(x => x.Id == id).FirstOrDefaultAsync();

            var postulants = await _context.WelfareConvocationPostulants.Where(x => x.WelfareConvocationId == id && x.Status == AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.CONVOCATION_POSTULATION_STATUS.ADMITTED)
                .Select(x => new
                {
                    x.Id,
                    x.Student.User.FullName,
                    x.Student.User.UserName,
                    career = x.Student.Career.Name,
                    faculty = x.Student.Career.Faculty.Name,
                    createdAt = x.CreatedAt.ToLocalDateTimeFormat(),
                    admittedDate = x.AdmissionDate.ToLocalDateTimeFormat()
                })
                .ToListAsync();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre Completo");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Fecha Postulación");
            dt.Columns.Add("Fecha Admisión");

            foreach (var item in postulants)
                dt.Rows.Add(
                    item.UserName,
                    item.FullName,
                    item.faculty,
                    item.career,
                    item.createdAt,
                    item.admittedDate);

            dt.AcceptChanges();

            //var img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Postulantes Admitidos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Postulantes Admitidos - {convocation.Name}", null);
                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("{id}/relacion-admitidos-pdf")]
        public async Task<IActionResult> GetPostulantAdmittedPDF(Guid id)
        {
            var convocation = await _context.WelfareConvocations.Where(x => x.Id == id).FirstOrDefaultAsync();

            var postulants = await _context.WelfareConvocationPostulants.Where(x => x.WelfareConvocationId == id && x.Status == AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.CONVOCATION_POSTULATION_STATUS.ADMITTED)
                .Select(x => new PostulantViewModel
                {
                    FullName = x.Student.User.FullName,
                    UserName = x.Student.User.UserName,
                    Career = x.Student.Career.Name,
                    Faculty = x.Student.Career.Faculty.Name,
                    CreatedAt = x.CreatedAt.ToLocalDateTimeFormat(),
                    AdmittedDate = x.AdmissionDate.ToLocalDateTimeFormat()
                })
                .ToListAsync();

            var model = new AdmittedReportPdfViewModel
            {
                Convocation = $"{convocation.Code} {convocation.Name}",
                Postulants = postulants
            };

            model.Logo = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"POSTULANTES ADMITIDOS"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Convocation/Pdf/AdmittedReportPdf.cshtml", model);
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
                        Right = "Pag: [page]/[toPage]"
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _converter.Convert(pdf);
            return File(fileByte, "application/pdf", $"POSTULANTES ADMITIDOS.pdf");
        }

    }
}
