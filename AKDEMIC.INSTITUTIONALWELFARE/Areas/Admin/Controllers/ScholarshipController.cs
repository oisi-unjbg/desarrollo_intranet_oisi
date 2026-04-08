using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.ScholarshipViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles =
    ConstantHelpers.ROLES.SUPERADMIN + "," +
    ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE
    )]
    [Area("Admin")]
    [Route("admin/becas")]
    public class ScholarshipController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IInstitutionalWelfareScholarshipService _institutionalWelfareScholarshipService;
        private readonly IInstitutionalWelfareScholarshipRequirementService _institutionalWelfareScholarshipRequirementService;
        private readonly IInstitutionalWelfareScholarshipFormatService _institutionalWelfareScholarshipFormatService;
        private readonly IScholarshipStudentService _scholarshipStudentService;
        private readonly IStudentService _studentService;
        private readonly IUserService _userService;

        public ScholarshipController(
            IDataTablesService dataTablesService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IInstitutionalWelfareScholarshipService institutionalWelfareScholarshipService,
            IInstitutionalWelfareScholarshipRequirementService institutionalWelfareScholarshipRequirementService,
            IInstitutionalWelfareScholarshipFormatService institutionalWelfareScholarshipFormatService,
            IScholarshipStudentService scholarshipStudentService,
            IStudentService studentService,
            IUserService userService
            )
        {
            _dataTablesService = dataTablesService;
            _storageCredentials = storageCredentials;
            _institutionalWelfareScholarshipService = institutionalWelfareScholarshipService;
            _institutionalWelfareScholarshipRequirementService = institutionalWelfareScholarshipRequirementService;
            _institutionalWelfareScholarshipFormatService = institutionalWelfareScholarshipFormatService;
            _scholarshipStudentService = scholarshipStudentService;
            _studentService = studentService;
            _userService = userService;
        }

        /// <summary>
        /// Vista donde se gestionan las becas
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        public IActionResult Index()
            => View();

        /// <summary>
        /// Obtiene el listado de becas creadas para ser usado en tablas
        /// </summary>
        /// <param name="scholarshipTypeId">Identificador del tipo de beca</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns></returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable(Guid? scholarshipTypeId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _institutionalWelfareScholarshipService.GetScholarshipDatatable(parameters, scholarshipTypeId, search);
            return Ok(result);
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var entity = await _institutionalWelfareScholarshipService.Get(id);
            return Ok(entity);
        }

        [HttpGet("agregar-beca")]
        public IActionResult AddScholarship()
            => View();

        [HttpPost("agregar-beca")]
        public async Task<IActionResult> AddScholarship(ScholarshipViewModel model)
        {
            var storage = new CloudStorageService(_storageCredentials);

            var start = ConvertHelpers.DatepickerToUtcDateTime(model.ApplicationStartDate);
            var end = ConvertHelpers.DatepickerToUtcDateTime(model.ApplicationEndDate);

            if (start >= end)
                return BadRequest("Ingresar rango de fechas de solicitud válidas.");

            if (model.Requirements is null || !model.Requirements.Any())
                return BadRequest("Es necesario ingresar por lo menos un requisito");

            var entity = new InstitutionalWelfareScholarship
            {
                Name = model.Name,
                Description = model.Description,
                ApplicationStartDate = start,
                ApplicationEndDate = end,
                InstitutionalWelfareScholarshipTypeId = model.ScholarshipTypeId
            };

            if (model.Requirements != null && model.Requirements.Any())
            {
                entity.Requirements = model.Requirements
                    .Select(x => new InstitutionalWelfareScholarshipRequirement
                    {
                        Name = x.Name,
                        Description = x.Description
                    })
                    .ToList();
            }

            if (model.Formats != null && model.Formats.Any())
            {

                entity.Formats = new List<InstitutionalWelfareScholarshipFormat>();

                foreach (var item in model.Formats)
                {
                    if (item.File is null)
                        return BadRequest($"El formato '{item.Name}' no tiene un archivo adjunto.");

                    var format = new InstitutionalWelfareScholarshipFormat
                    {
                        Name = item.Name,
                        Description = item.Description,
                        FilePath = await storage.UploadFile(
                            item.File.OpenReadStream(),
                            ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_WELFARE_SCHOLARSHIP_FORMAT,
                            Path.GetExtension(item.File.FileName),
                            ConstantHelpers.FileStorage.SystemFolder.INSTITUTIONALWELFARE
                            )
                    };

                    entity.Formats.Add(format);
                }
            }

            await _institutionalWelfareScholarshipService.Insert(entity);
            return Ok();
        }

        [HttpPost("eliminar-beca")]
        public async Task<IActionResult> DeleteScholarship(Guid scholarshipId)
        {
            if (await _institutionalWelfareScholarshipService.AnyStudent(scholarshipId))
                return BadRequest("Se encontraron solicitudos creadas.");

            var scholarship = await _institutionalWelfareScholarshipService.Get(scholarshipId);
            var requirements = await _institutionalWelfareScholarshipRequirementService.GetAllByScholarship(scholarshipId);
            var formats = await _institutionalWelfareScholarshipFormatService.GetAllByScholarship(scholarshipId);

            await _institutionalWelfareScholarshipFormatService.DeleteRange(formats);
            await _institutionalWelfareScholarshipRequirementService.DeleteRange(requirements);
            await _institutionalWelfareScholarshipService.Delete(scholarship);

            return Ok();
        }

        [HttpGet("editar-beca/{id}")]
        public async Task<IActionResult> EditScholarship(Guid id)
        {
            var scholarship = await _institutionalWelfareScholarshipService.Get(id);

            var model = new ScholarshipViewModel
            {
                Id = scholarship.Id,
                Name = scholarship.Name,
                Description = scholarship.Description,
                ApplicationStartDate = scholarship.ApplicationStartDate.ToDateFormat(),
                ApplicationEndDate = scholarship.ApplicationEndDate.ToDateFormat(),
                ScholarshipTypeId = scholarship.InstitutionalWelfareScholarshipTypeId
            };

            return View(model);
        }

        [HttpPost("editar-beca")]
        public async Task<IActionResult> EditScholarship(ScholarshipViewModel model)
        {
            var storage = new CloudStorageService(_storageCredentials);

            var start = ConvertHelpers.DatepickerToUtcDateTime(model.ApplicationStartDate);
            var end = ConvertHelpers.DatepickerToUtcDateTime(model.ApplicationEndDate);

            if (start >= end)
                return BadRequest("Ingresar rango de fechas de solicitud válidas.");

            if (model.Requirements is null || !model.Requirements.Any() || model.Requirements.All(y => y.ToDo == 3))
                return BadRequest("Es necesario ingresar por lo menos un requisito.");

            if (await _institutionalWelfareScholarshipService.AnyStudent(model.Id.Value))
                return BadRequest("No se puede editar una beca con solicitudes creadas.");

            var entity = await _institutionalWelfareScholarshipService.Get(model.Id.Value);
            entity.Name = model.Name;
            entity.Description = model.Description;
            entity.ApplicationStartDate = start;
            entity.ApplicationEndDate = end;
            entity.InstitutionalWelfareScholarshipTypeId = model.ScholarshipTypeId;

            if (model.Requirements != null)
            {
                foreach (var requirement in model.Requirements)
                {
                    switch (requirement.ToDo)
                    {
                        case 1:
                            var newRequirement = new InstitutionalWelfareScholarshipRequirement
                            {
                                Name = requirement.Name,
                                Description = requirement.Description,
                                InstitutionalWelfareScholarshipId = entity.Id
                            };
                            await _institutionalWelfareScholarshipRequirementService.Insert(newRequirement);
                            break;

                        case 3:
                            var requirementToDelete = await _institutionalWelfareScholarshipRequirementService.Get(requirement.Id.Value);
                            await _institutionalWelfareScholarshipRequirementService.Delete(requirementToDelete);
                            break;
                    }
                }
            }

            if (model.Formats != null)
            {
                foreach (var format in model.Formats)
                {
                    switch (format.ToDo)
                    {
                        case 1:
                            var newFormat = new InstitutionalWelfareScholarshipFormat
                            {
                                InstitutionalWelfareScholarshipId = entity.Id,
                                Name = format.Name,
                                Description = format.Description,
                                FilePath = await storage.UploadFile(
                                    format.File.OpenReadStream(),
                                    ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_WELFARE_SCHOLARSHIP_FORMAT,
                                    Path.GetExtension(format.File.FileName),
                                    ConstantHelpers.FileStorage.SystemFolder.INSTITUTIONALWELFARE
                                    )
                            };
                            await _institutionalWelfareScholarshipFormatService.Insert(newFormat);
                            break;

                        case 3:
                            var formatToDelete = await _institutionalWelfareScholarshipFormatService.Get(format.Id.Value);
                            await storage.TryDelete(formatToDelete.FilePath, ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_WELFARE_SCHOLARSHIP_FORMAT);
                            await _institutionalWelfareScholarshipFormatService.Delete(formatToDelete);
                            break;
                    }
                }
            }

            await _institutionalWelfareScholarshipService.Update(entity);
            return Ok();
        }

        [HttpGet("get-requisitos")]
        public async Task<IActionResult> GetRequirements(Guid scholarshipId)
        {
            var requirements = await _institutionalWelfareScholarshipRequirementService.GetAllByScholarship(scholarshipId);
            return Ok(requirements);
        }

        [HttpGet("get-formatos")]
        public async Task<IActionResult> GetFormats(Guid scholarshipId)
        {
            var formats = await _institutionalWelfareScholarshipFormatService.GetAllByScholarship(scholarshipId);
            return Ok(formats);
        }

        //SOLICITUDES
        [HttpGet("solicitudes/{scholarshipId}")]
        public IActionResult Postulants(Guid scholarshipId)
        {
            ViewBag.ScholarshipId = scholarshipId;
            return View();
        }

        [HttpGet("solicitudes/{scholarshipId}/get")]
        public async Task<IActionResult> GetPostulantsDatatable(Guid scholarshipId, string search, byte? status)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _scholarshipStudentService.GetScholarshipStudentDatatable(parameters, scholarshipId, search, status);
            return Ok(result);
        }

        [HttpGet("solicitudes/{scholarshipId}/estudiante/{scholarshipStudentId}")]
        public async Task<IActionResult> ScholarshipStudentDetail(Guid scholarshipId, Guid scholarshipStudentId)
        {
            var scholarship = await _institutionalWelfareScholarshipService.Get(scholarshipId);
            var scholarshipStudent = await _scholarshipStudentService.Get(scholarshipStudentId);
            var student = await _studentService.Get(scholarshipStudent.StudentId);
            var studentUser = await _userService.Get(student.UserId);
            var requirements = await _institutionalWelfareScholarshipRequirementService.GetAllByScholarship(scholarshipId);
            var studentRequirements = await _scholarshipStudentService.GetScholarshipStudentRequirements(scholarshipStudentId);

            var model = new ScholarshipStudentViewModel
            {
                Id = scholarshipStudent.Id,
                Email = studentUser.Email,
                FullName = studentUser.FullName,
                PhoneNumber = studentUser.PhoneNumber,
                UserName = studentUser.UserName,
                ApplicationDateFormat = scholarshipStudent.CreatedAt.ToLocalDateTimeFormat(),
                Status = scholarshipStudent.Status,
                Scholarship = new ScholarshipViewModel
                {
                    Id = scholarship.Id,
                    Description = scholarship.Description,
                    Name = scholarship.Name
                },
                Requirements = requirements.Select(y => new RequirementViewModel
                {
                    Description = y.Description,
                    Name = y.Name,
                    Id = y.Id,
                    StudentRequirementFilePath = studentRequirements.Where(z => z.InstitutionalWelfareScholarshipRequirementId == y.Id).Select(z => z.FilePath).FirstOrDefault()
                }).ToList()
            };

            return PartialView(model);
        }

        [HttpPost("solicitudes/{scholarshipStudentId}/aprobar")]
        public async Task<IActionResult> AcceptScholarshipStudent(Guid scholarshipStudentId)
        {
            var scholarshipStudent = await _scholarshipStudentService.Get(scholarshipStudentId);
            scholarshipStudent.Status = ConstantHelpers.INSTITUTIONAL_WELFARE_SCHOLARSHIP.STUDENT_STATUS.ACCEPTED;
            await _scholarshipStudentService.Update(scholarshipStudent);
            return Ok();
        }

        [HttpPost("solicitudes/{scholarshipStudentId}/denegar")]
        public async Task<IActionResult> DenyScholarshipStudent(Guid scholarshipStudentId)
        {
            var scholarshipStudent = await _scholarshipStudentService.Get(scholarshipStudentId);
            scholarshipStudent.Status = ConstantHelpers.INSTITUTIONAL_WELFARE_SCHOLARSHIP.STUDENT_STATUS.DENIED;
            await _scholarshipStudentService.Update(scholarshipStudent);
            return Ok();
        }

        [HttpGet("exportar-excel-aceptados")]
        public async Task<IActionResult> GetScholarshipStudentAcceptedEXCEL(Guid scholarshipId)
        {
            var scholarship = await _institutionalWelfareScholarshipService.Get(scholarshipId);
            var students = await _institutionalWelfareScholarshipService.GetScholarshipStudents(scholarshipId, ConstantHelpers.INSTITUTIONAL_WELFARE_SCHOLARSHIP.STUDENT_STATUS.ACCEPTED);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código de alumno");
            dt.Columns.Add("Nombre de alumno");
            dt.Columns.Add("DNI del alumno");
            dt.Columns.Add("Escuela del alumno");

            foreach (var item in students)
                dt.Rows.Add(item.Student.User.UserName, item.Student.User.FullName, item.Student.User.Document, item.Student.Career.Name);

            dt.AcceptChanges();

            //var img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte final de aceptados.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de alumnos aceptados - {scholarship.Name}", null);
                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }
    }
}
