using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.AcademicAgreement;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ConstantHelpers = AKDEMIC.ACADEMICEXCHANGE.Helpers.ConstantHelpers;
using ConvertHelpers = AKDEMIC.CORE.Helpers.ConvertHelpers;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/convenios")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN)]
    public class AcademicAgreementController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService _dataTablesService;
        private readonly IAcademicAgreementService _academicAgreementService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IAcademicAgreementTypeService _academicAgreementTypeService;
        private readonly AkdemicContext _context;
        private readonly IConfigurationService _configurationService;

        public AcademicAgreementController(
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IDataTablesService dataTablesService,
             IAdmissionTypeService admissionTypeService,
            IAcademicAgreementService academicAgreementService,
            IAcademicAgreementTypeService academicAgreementTypeService,
            IOptions<CloudStorageCredentials> storageCredentials,
            UserManager<ApplicationUser> userManager,
            AkdemicContext context,
            IConfigurationService configurationService)
        : base(userManager)
        {
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _academicAgreementService = academicAgreementService;
            _academicAgreementTypeService = academicAgreementTypeService;
            _admissionTypeService = admissionTypeService;
            _context = context;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _configurationService = configurationService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("registrar")]
        public IActionResult Add()
        {
            ViewData["Action"] = ConstantHelpers.Actions.Add;
            ViewData["FormAction"] = nameof(ConstantHelpers.Actions.Add);

            var model = new AgreementViewModel()
            {
                ResolutionDate = DateTime.UtcNow.ToLocalDateFormat(),
                StartDate = DateTime.UtcNow.ToLocalDateFormat(),
            };
            return View("AddEdit", model);
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Add(AgreementViewModel model)
        {
            ViewData["Action"] = ConstantHelpers.Actions.Add;
            ViewData["FormAction"] = nameof(ConstantHelpers.Actions.Add);

            if (!ModelState.IsValid)
            {
                return View("AddEdit", model);
            }

            bool isAnotherWithResolutionNumber = await _academicAgreementService.IsAnotherWithResolutionNumber(model.ResolutionNumber);
            if (isAnotherWithResolutionNumber)
            {
                ModelState.AddModelError("", "Ya existe un convenio con este número de resolución");
                return View("AddEdit", model);
            }

            var academicAgreementTypes = model.Type
                .Select(x => new AcademicAgreementType
                {
                    AgreementTypeId = x
                })
                .ToArray();

            var admissionTypeId = await GetAdmissionType();

            var newAgreement = new AcademicAgreement
            {
                AcademicAgreementTypes = academicAgreementTypes,
                Description = model.Description,
                StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate),
                EndDate = !string.IsNullOrEmpty(model.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(model.EndDate) : (DateTime?)null,
                ResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate),
                ResolutionNumber = model.ResolutionNumber,
                Code = model.Code,
                Name = model.Name,
                PersonInCharge = model.PersonInCharge,
                AdmissionTypeId = admissionTypeId,
                UrlFile = "",
            };

            if (model.FacultyIds != null)
            {
                newAgreement.AcademicAgreementFaculties = model.FacultyIds.Select(x => new AcademicAgreementFaculty
                {
                    FacultyId = x
                }).ToList();
            }

            //PDF
            if (model.File != null)
            {
                int MaxContentLength = 1024 * 1024 * 10; //Max 50 MB file
                if (model.File.Length > MaxContentLength)
                {
                    ModelState.AddModelError("AgreementViewModel.UrlFile", "El archivo excede los 10 MB");
                    return View("AddEdit", model);
                }
                var extension = Path.GetExtension(model.File.FileName).ToLower();
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.ACADEMIC_EXCHANGE_FILES,
                    extension, ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);
                newAgreement.UrlFile = fileUrl;
                newAgreement.FileType = ConstantHelpers.AgreementFileType.FILE;
            }
            else
            {
                if (string.IsNullOrEmpty(model.UrlFile))
                {
                    ModelState.AddModelError("", "Agrega un archivo o un URL");
                    return View("AddEdit", model);
                }
                newAgreement.UrlFile = model.UrlFile;
                newAgreement.FileType = ConstantHelpers.AgreementFileType.URL;
            }

            await _academicAgreementService.Insert(newAgreement);

            SuccessToastMessage();
            return RedirectToAction("Index");
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            ViewData["Action"] = ConstantHelpers.Actions.Edit;
            ViewData["FormAction"] = nameof(ConstantHelpers.Actions.Edit);

            var qry = await _academicAgreementService.Get(id);
            var types = await _academicAgreementTypeService.GetAllByAcademicAgreement(id);
            if (types != null)
                qry.AcademicAgreementTypes = types.ToList();
            var model = await GetFromQuery(qry);
            var admType = await _admissionTypeService.GetAdmissionTypeById(qry.AdmissionTypeId);

            return View("AddEdit", model);
        }

        [HttpPost("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id, AgreementViewModel model)
        {
            ViewData["Action"] = ConstantHelpers.Actions.Edit;
            ViewData["FormAction"] = nameof(ConstantHelpers.Actions.Edit);

            var ids = ModelState.Where(x => x.Key.SplitContains("Id".Split(' ', StringSplitOptions.RemoveEmptyEntries)) ||
                                            x.Key.SplitContains("Type".Split(' ', StringSplitOptions.RemoveEmptyEntries)) ||
                                            x.Key.SplitContains("StartDate".Split(' ', StringSplitOptions.RemoveEmptyEntries)));
            foreach (var item in ids)
            {
                ModelState[item.Key].Errors.Clear();
                ModelState[item.Key].ValidationState = ModelValidationState.Valid;
            }

            if (!ModelState.IsValid)
            {
                return View("AddEdit", model);
            }

            bool isAnotherWithResolutionNumber = await _academicAgreementService.IsAnotherWithResolutionNumber(model.ResolutionNumber, model.Id);
            if (isAnotherWithResolutionNumber)
            {
                ModelState.AddModelError("", "Ya existe un convenio con este número de resolución");
                return View("AddEdit", model);
            }

            var editing = await _academicAgreementService.Get(id);
            editing.Code = model.Code;
            editing.Name = model.Name;
            editing.Description = model.Description;
            editing.EndDate = !string.IsNullOrEmpty(model.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(model.EndDate) : (DateTime?)null;
            editing.ResolutionDate = ConvertHelpers.DatepickerToDatetime(model.ResolutionDate);
            editing.PersonInCharge = model.PersonInCharge;
            editing.ResolutionNumber = model.ResolutionNumber;


            var academicAgreementFaculties = await _context.AcademicAgreementFaculties.Where(x => x.AcademicAgreementId == editing.Id).ToListAsync();

            _context.AcademicAgreementFaculties.RemoveRange(academicAgreementFaculties);

            if (model.FacultyIds != null)
            {
                var newAcademicAgreementFaculties = model.FacultyIds
                    .Select(x => new AcademicAgreementFaculty
                    {
                        FacultyId = x,
                        AcademicAgreementId = editing.Id
                    })
                    .ToList();

                await _context.AcademicAgreementFaculties.AddRangeAsync(newAcademicAgreementFaculties);
            }

            if (model.File != null)
            {
                int MaxContentLength = 1024 * 1024 * 10; //Max 10 MB file
                if (model.File.Length > MaxContentLength)
                {
                    ModelState.AddModelError("AgreementViewModel.UrlFile", "El archivo excede los 50 MB");
                    return View("AddEdit", model);
                }
                var extension = Path.GetExtension(model.File.FileName).ToLower();
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.ACADEMIC_EXCHANGE_FILES,
                    extension, ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);
                editing.UrlFile = fileUrl;
                editing.FileType = ConstantHelpers.AgreementFileType.FILE;
            }

            if (!string.IsNullOrEmpty(model.UrlFile))
            {
                //if (string.IsNullOrEmpty(model.UrlFile))
                //{
                //    ModelState.AddModelError("", "Agrega un archivo o un URL");
                //    return View("AddEdit", model);
                //}
                editing.UrlFile = model.UrlFile;
                editing.FileType = ConstantHelpers.AgreementFileType.URL;
            }

            await _academicAgreementService.Update(editing);

            SuccessToastMessage();
            return RedirectToAction("Index");
        }

        [HttpGet("renovar/{id}")]
        public async Task<IActionResult> Renovate(Guid id)
        {
            ViewData["Action"] = ConstantHelpers.Actions.Renovate;
            ViewData["FormAction"] = nameof(ConstantHelpers.Actions.Renovate);

            var qry = await _academicAgreementService.Get(id);
            var model = await GetFromQuery(qry);
            var admType = await _admissionTypeService.GetAdmissionTypeById(qry.AdmissionTypeId);
            return View("AddEdit", model);
        }

        [HttpPost("renovar/{id}")]
        public async Task<IActionResult> Renovate(Guid id, AgreementViewModel model)
        {
            ViewData["Action"] = ConstantHelpers.Actions.Renovate;
            ViewData["FormAction"] = nameof(ConstantHelpers.Actions.Renovate);

            var editing = await _academicAgreementService.Get(id);
            var typesEditing = await _academicAgreementTypeService.GetAllByAcademicAgreement(id);
            //var editing = _context.AcademicAgreements.SingleOrDefault(x => x.Id == id);
            var ids = ModelState.Where(x => x.Key.SplitContains("Id".Split(' ', StringSplitOptions.RemoveEmptyEntries)));
            foreach (var item in ids)
            {
                ModelState[item.Key].Errors.Clear();
                ModelState[item.Key].ValidationState = ModelValidationState.Valid;
            }
            if (!ModelState.IsValid)
            {
                return View("AddEdit", model);
            }

            var newAgreement = new AcademicAgreement
            {
                Description = editing.Description,
                StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate),
                EndDate = !string.IsNullOrEmpty(model.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(model.EndDate) : (DateTime?)null,
                ResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.ResolutionDate),
                ResolutionNumber = editing.ResolutionNumber,
                Name = editing.Name,
                PersonInCharge = model.PersonInCharge,
                OldAcademicAgreementId = editing.Id,
                UrlFile = editing.UrlFile,
                AdmissionTypeId = editing.AdmissionTypeId,
                FileType = editing.FileType,
                AcademicAgreementTypes = typesEditing.Select(x => new AcademicAgreementType
                {
                    AgreementTypeId = x.AgreementTypeId
                }).ToList()
            };
            //PDF

            editing.HasBeenRenovated = true;
            await _academicAgreementService.Insert(newAgreement);

            SuccessToastMessage();
            return RedirectToAction("Index");
        }

        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> Details(Guid id)
        {
            ViewData["Action"] = ConstantHelpers.Actions.Details;

            var qry = await _academicAgreementService.Get(id);
            var types = await _academicAgreementTypeService.GetAllByAcademicAgreement(id);
            if (types != null)
                qry.AcademicAgreementTypes = types.ToList();
            var model = await GetFromQuery(qry);
            var admType = await _admissionTypeService.GetAdmissionTypeById(qry.AdmissionTypeId);
            return View("AddEdit", model);
        }

        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var types = await _academicAgreementTypeService.GetAllByAcademicAgreement(id);
            var academicAgreementFaculties = await _context.AcademicAgreementFaculties.Where(x => x.AcademicAgreementId == id).ToListAsync();
            _context.AcademicAgreementFaculties.RemoveRange(academicAgreementFaculties);
            await _academicAgreementTypeService.DeleteRange(types);
            await _academicAgreementService.DeleteById(id);
            return Ok();
        }

        [HttpGet("descargar/{id}")]
        public async Task DownloadResource(Guid id)
        {
            var academicAgreement = await _academicAgreementService.Get(id);
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.ACADEMIC_EXCHANGE_FILES, academicAgreement.UrlFile.Split('/').Last());

                // Download file             
                var fileName = $"{academicAgreement.Name}.pdf";
                var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }

        private async Task<AgreementViewModel> GetFromQuery(AcademicAgreement Agreement)
        {
            var academicAgreementTypes = Agreement.AcademicAgreementTypes != null
                ? Agreement.AcademicAgreementTypes.Select(x => x.AgreementTypeId).ToList() : null;

            var academicAgreementFaculties = await _context.AcademicAgreementFaculties.Where(x => x.AcademicAgreementId == Agreement.Id).ToListAsync();

            return new AgreementViewModel
            {
                Id = Agreement.Id,
                Name = Agreement.Name,
                Description = Agreement.Description,
                UrlFile = Agreement.UrlFile,
                EndDate = Agreement.FormattedEndDate,
                RegistrationDate = Agreement.FormattedRegistrationDate,
                ResolutionDate = Agreement.FormattedResolutionDate,
                ResolutionNumber = Agreement.ResolutionNumber.ToString(),
                StartDate = Agreement.FormattedStartDate,
                Type = academicAgreementTypes,
                Status = Agreement.Status,
                PersonInCharge = Agreement.PersonInCharge,
                FileType = Agreement.FileType,
                FacultyIds = academicAgreementFaculties.Select(x => x.FacultyId).ToList(),
            };
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetExchangeAgreement(string startDate, Guid? type, int statusId, Guid? careerId, Guid? facultyId, string search = null)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _academicAgreementService.GetAcademicAgreementDataTable(parameters, type, statusId, startDate, null, search, careerId, facultyId);
            return Ok(result);
        }

        private async Task<Guid> GetAdmissionType()
        {
            var admissionType = await _admissionTypeService.GetAgreementAdmissionType();
            if (admissionType is null)
            {
                admissionType = new AdmissionType
                {
                    Name = ConstantHelpers.AGREEMENT_ADMISSION_TYPE.NAME,
                    Abbreviation = ConstantHelpers.AGREEMENT_ADMISSION_TYPE.ABR,
                    ResolutionDate = DateTime.UtcNow,
                    Type = ConstantHelpers.ADMISSION_MODE.AGREEMENT,
                    Resolution = "Sin Resolución asignada"
                };

                await _admissionTypeService.InsertAdmissionType(admissionType);
            }

            return admissionType.Id;
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(string startDate, Guid? type, int statusId, string search = null)
        {
            var query = _context.AcademicAgreements
               .Include(x => x.AcademicAgreementTypes)
               .Where(x => !x.HasBeenRenovated)
               .AsNoTracking();

            if (statusId > 0)
            {
                switch (statusId)
                {
                    case 1:
                        query = query.Where(x => !x.EndDate.HasValue || x.EndDate > DateTime.UtcNow);
                        break;
                    case 2:
                        query = query.Where(x => x.StartDate > DateTime.UtcNow);
                        break;
                    case 3:
                        query = query.Where(x => x.EndDate.HasValue && x.EndDate.Value.Date > DateTime.UtcNow.Date);
                        break;
                    case 4:
                        query = query.Where(x => x.EndDate.HasValue && x.EndDate.Value.Date <= DateTime.UtcNow.Date);
                        break;
                }

            }

            if (type.HasValue && type != Guid.Empty)
                query = query.Where(x => x.AcademicAgreementTypes.Any(y => y.AgreementTypeId == type));

            if (!string.IsNullOrEmpty(startDate))
            {
                var formatedDate = ConvertHelpers.DatepickerToUtcDateTime(startDate);
                query = query.Where(x => x.StartDate.Date == formatedDate.Date || x.EndDate == formatedDate);
            }

            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(x => x.Name.Trim().ToLower().Contains(search) ||
                                x.Description.Trim().ToLower().Contains(search) ||
                                x.ResolutionNumber.Trim().ToLower().Contains(search)
                                );
            }

            var data = await query
                  .Select(x => new
                  {
                      x.Id,
                      x.Code,
                      x.Name,
                      x.Description,
                      x.AcademicAgreementTypes,
                      x.PersonInCharge,
                      x.HasBeenRenovated,
                      x.ResolutionNumber,
                      x.StartDate,
                      x.EndDate,
                      x.Status,
                      Types = x.AcademicAgreementTypes.Select(y => y.AgreementType.Name).ToList()
                  })
                  .ToListAsync();

            if (statusId == 3)
                data = data.Where(x => ((x.EndDate - DateTime.UtcNow).Value.TotalDays < 15)).ToList();

            var excelData = data
                .Select(x => new
                {
                    x.ResolutionNumber,
                    Type = string.Join(", ", x.Types),
                    x.Code,
                    x.Name,
                    StartDate = x.StartDate.ToLocalDateFormat(),
                    x.Status
                }).ToList();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Resolución / Oficio");
            dt.Columns.Add("Tipo");
            dt.Columns.Add("Código de convenio");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Fecha inicio");
            dt.Columns.Add("Estado");

            foreach (var item in excelData)
                dt.Rows.Add(item.ResolutionNumber, item.Type, item.Code, item.Name, item.StartDate, item.Status);

            dt.AcceptChanges();

            var fileName = $"Convenios.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Convenios", null, dt.Columns.Count);
                //ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", img, 14);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadPdfReport(string startDate, Guid? type, int statusId, string search = null)
        {
            var query = _context.AcademicAgreements
                .Where(x => !x.HasBeenRenovated)
                .AsNoTracking();

            if (statusId > 0)
            {
                switch (statusId)
                {
                    case 1:
                        query = query.Where(x => !x.EndDate.HasValue || x.EndDate > DateTime.UtcNow);
                        break;
                    case 2:
                        query = query.Where(x => x.StartDate > DateTime.UtcNow);
                        break;
                    case 3:
                        query = query.Where(x => x.EndDate.HasValue && x.EndDate.Value.Date > DateTime.UtcNow.Date);
                        break;
                    case 4:
                        query = query.Where(x => x.EndDate.HasValue && x.EndDate.Value.Date <= DateTime.UtcNow.Date);
                        break;
                }

            }

            if (type.HasValue && type != Guid.Empty)
                query = query.Where(x => x.AcademicAgreementTypes.Any(y => y.AgreementTypeId == type));

            if (!string.IsNullOrEmpty(startDate))
            {
                var formatedDate = ConvertHelpers.DatepickerToUtcDateTime(startDate);
                query = query.Where(x => x.StartDate.Date == formatedDate.Date || x.EndDate == formatedDate);
            }

            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(x => x.Name.Trim().ToLower().Contains(search) ||
                                x.Description.Trim().ToLower().Contains(search) ||
                                x.ResolutionNumber.Trim().ToLower().Contains(search)
                                );
            }

            var data = await query
                  .Select(x => new
                  {
                      x.Id,
                      x.Code,
                      x.Name,
                      x.Description,
                      x.AcademicAgreementTypes,
                      x.PersonInCharge,
                      x.HasBeenRenovated,
                      x.ResolutionNumber,
                      x.StartDate,
                      x.EndDate,
                      x.Status,
                      Types = x.AcademicAgreementTypes.Select(y => y.AgreementType.Name).ToList()
                  })
                  .ToListAsync();

            if (statusId == 3)
                data = data.Where(x => ((x.EndDate - DateTime.UtcNow).Value.TotalDays < 15)).ToList();

            var pdfData = data
                .Select(x => new PdfAgreementViewModel
                {
                    ResolutionNumber = x.ResolutionNumber,
                    Type = string.Join(", ", x.Types),
                    Code = x.Code,
                    Name = x.Name,
                    StartDate = x.StartDate.ToLocalDateFormat(),
                    Status = ConstantHelpers.Status.VALUES.ContainsKey(x.Status) ? ConstantHelpers.Status.VALUES[x.Status] : "-",
                }).ToList();

            var model = new PdfViewModel
            {
                SubheaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT),
                HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT),
                SuperiorText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUPERIOR_TEXT)
            };

            var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            model.Agreements = pdfData;

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"CONVENIOS"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicAgreement/PdfReport.cshtml", model);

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

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Report Convenios.pdf");
        }
    }
}
