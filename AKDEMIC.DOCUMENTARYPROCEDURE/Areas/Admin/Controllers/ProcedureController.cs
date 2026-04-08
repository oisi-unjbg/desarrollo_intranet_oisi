using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.CORE.Structs;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using System.Linq;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using System.IO;
using System.Text.RegularExpressions;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.OFFICE + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites")]
    public class ProcedureController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;
        private readonly IRoleService _roleService;
        private readonly AkdemicContext _context;
        private readonly IProcedureRoleService _procedureRoleService;
        private readonly IProcedureCategoryService _procedureCategoryService;
        private readonly IProcedureService _procedureService;
        private readonly IProcedureSubcategoryService _procedureSubcategoryService;
        private readonly IUITService _uitService;
        private readonly IProcedureTaskService _procedureTaskService;
        private readonly IConceptService _conceptService;
        private readonly IConfigurationService _configurationService;

        public ProcedureController(
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IRoleService roleService,
            AkdemicContext context,
            IProcedureRoleService procedureRoleService,
            IProcedureCategoryService procedureCategoryService,
            IProcedureService procedureService,
            IProcedureSubcategoryService procedureSubcategoryService,
            IUITService uitService,
            IProcedureTaskService procedureTaskService,
            IConceptService conceptService,
            IConfigurationService configurationService
        )
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _roleService = roleService;
            _context = context;
            _procedureRoleService = procedureRoleService;
            _procedureCategoryService = procedureCategoryService;
            _procedureService = procedureService;
            _procedureSubcategoryService = procedureSubcategoryService;
            _uitService = uitService;
            _procedureTaskService = procedureTaskService;
            _conceptService = conceptService;
            _configurationService = configurationService;
        }

        /// <summary>
        /// Vista principal para la gestión de tramites TUPA
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public async Task<IActionResult> Index()
        {
            var onlyManualTupac = Convert.ToBoolean(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.ONLY_MANUAL_TUPA_PROCEDURE));

            var procedureViewModel = new ProcedureViewModel
            {
                ProcedureScores = onlyManualTupac ? ConstantHelpers.PROCEDURES.SCORE.VALUES_V2.ToStringString() : ConstantHelpers.PROCEDURES.SCORE.VALUES.ToStringString(),
            };

            return View(procedureViewModel);
        }

        /// <summary>
        /// Obtiene el listado de trámites tupa en base a los siguientes parámetros
        /// </summary>
        /// <param name="procedureCategoryId">Identificador de la categoría</param>
        /// <param name="procedureSubcategoryId">Identificador de la sub-categoría</param>
        /// <returns>Retorna un OK</returns>
        [Route("get")]
        public async Task<IActionResult> GetProcedures(Guid? procedureCategoryId = null, Guid? procedureSubcategoryId = null, string roleId = null)
        {
            IEnumerable<Procedure> result = null;
            result = await _procedureService.GetProceduresByProcedureCategory(procedureCategoryId, procedureSubcategoryId, roleId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado trámites tupa para ser usado en tablas en base a los siguientes parámetros
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="procedureCategoryId">Identificador de la categoría</param>
        /// <param name="procedureSubcategoryId">Identificador de la sub-categoría</param>
        /// <returns>Retorna un OK</returns>
        [Route("datatable/get")]
        public async Task<IActionResult> GetProceduresDatatable(string searchValue, Guid? procedureCategoryId = null, Guid? procedureSubcategoryId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            DataTablesStructs.ReturnedData<Procedure> result;

            if (procedureCategoryId != null && procedureSubcategoryId != null)
            {
                result = await _procedureService.GetProceduresDatatableByProcedureCategory(sentParameters, (Guid)procedureCategoryId, (Guid)procedureSubcategoryId, searchValue);
            }
            else if (procedureCategoryId != null)
            {
                result = await _procedureService.GetProceduresDatatableByProcedureCategory(sentParameters, (Guid)procedureCategoryId, searchValue);
            }
            else
            {
                result = await _procedureService.GetProceduresDatatable(sentParameters, searchValue);
            }

            return Ok(result);
        }

        /// <summary>
        /// Método para crear un trámite TUPA
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo trámite tupa</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateProcedure(ProcedureViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var procedure = new Procedure
            {
                //FacultyId = model.FacultyId,
                ProcedureCategoryId = model.ProcedureCategoryId,
                ProcedureSubcategoryId = model.ProcedureSubcategoryId,
                Name = model.Name,
                Duration = model.Duration,
                Score = model.Score,
                Enabled = true
            };

            var procedureSubcategoryAny = true;
            var procedureCategoryId = model.ProcedureCategoryId;
            var procedureSubcategoryId = model.ProcedureSubcategoryId;

            if (procedureCategoryId != null && procedureSubcategoryId != null)
            {
                procedureSubcategoryAny = await _procedureSubcategoryService.AnyProcedureSubcategory((Guid)procedureSubcategoryId, (Guid)procedureCategoryId);
            }

            if (!procedureSubcategoryAny)
            {
                return BadRequest("Subcategoría inválida");
            }

            await _procedureService.Insert(procedure);

            return Ok(new
            {
                id = procedure.Id
            });
        }

        /// <summary>
        /// Método para editar un trámite TUPA
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del trámite</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> UpdateProcedure(ProcedureViewModel model)
        {
            var procedure = await _procedureService.Get(model.Id);

            var procedureSubcategoryAny = true;
            var procedureCategoryId = model.ProcedureCategoryId;
            var procedureSubcategoryId = model.ProcedureSubcategoryId;

            if (procedureCategoryId != null && procedureSubcategoryId != null)
            {
                procedureSubcategoryAny = await _procedureSubcategoryService.AnyProcedureSubcategory((Guid)procedureSubcategoryId, (Guid)procedureCategoryId);
            }

            if (!procedureSubcategoryAny)
            {
                return BadRequest("Subcategoría inválida");
            }

            var studentRole = await _roleService.GetByName(ConstantHelpers.ROLES.STUDENTS);
            var procedureRoles = await _procedureRoleService.GetProcedureRolesByProcedureId(model.Id);

            if (model.Type == ConstantHelpers.PROCEDURES.TYPE.CAREER || model.Type == ConstantHelpers.PROCEDURES.TYPE.FACULTY)
            {
                if (procedureRoles.Any() && (procedureRoles.Count > 1 || procedureRoles.All(x => x.RoleId != studentRole.Id)))
                {
                    return BadRequest("El trámite tiene asignado roles incorrectos.");
                }
            }

            if (model.Type == ConstantHelpers.PROCEDURES.TYPE.DEPENDENCY)
            {
                if (!model.DependencyId.HasValue)
                    return BadRequest("Seleccionar una dependencia válida.");

                if (!model.StartDependencyId.HasValue)
                    return BadRequest("Seleccionar un área de inicio válido.");

                //if (model.Score == ConstantHelpers.PROCEDURES.SCORE.AUTOMATIC)
                //    return BadRequest("El trámite tipo dependencia no puede ser automático.");

                //if (model.Score == ConstantHelpers.PROCEDURES.SCORE.SEMIAUTOMATIC)
                //    return BadRequest("El trámite tipo dependencia no puede ser semiautomático.");
            }

            var task = await _procedureTaskService.GetProcedureTasks(procedure.Id);

            if (model.Score == ConstantHelpers.PROCEDURES.SCORE.AUTOMATIC)
            {
                if (task.Where(x => x.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.DESCRIPTION).Any())
                {
                    return BadRequest("Para trámites automáticos no deben existir tareas manuales.");
                }

                if (procedureRoles.Any() && (procedureRoles.Count > 1 || procedureRoles.All(x => x.RoleId != studentRole.Id)))
                {
                    return BadRequest("Los trámites automáticos solo estan habilitados para el rol alumno.");
                }
            }
            else if (model.Score == ConstantHelpers.PROCEDURES.SCORE.MANUAL)
            {
                if (task.Any(y => y.Type != ConstantHelpers.PROCEDURE_TASK.TYPE.DESCRIPTION))
                {
                    return BadRequest("Para trámites manuales no deben existir tareas automáticas.");
                }
            }
            else if (model.Score == ConstantHelpers.PROCEDURES.SCORE.SEMIAUTOMATIC)
            {
                if (procedureRoles.Any() && (procedureRoles.Count > 1 || procedureRoles.All(x => x.RoleId != studentRole.Id)))
                {
                    return BadRequest("Los trámites semiautomáticos solo estan habilitados para el rol alumno.");
                }
            }

            procedure.ClassifierId = model.ClassifierId;
            procedure.Type = model.Type;
            procedure.DependencyId = model.DependencyId;
            procedure.StartDependencyId = model.StartDependencyId;
            procedure.ProcedureCategoryId = model.ProcedureCategoryId;
            procedure.ProcedureSubcategoryId = model.ProcedureSubcategoryId;
            procedure.Code = model.Code;
            procedure.Duration = model.Duration;
            procedure.LegalBase = model.LegalBase;
            procedure.Name = model.Name;
            procedure.Description = model.Description;
            procedure.Score = model.Score;
            procedure.StartDependencyId = model.StartDependencyId;
            procedure.Enabled = model.Enabled;
            procedure.MaximumRequestByTerm = model.MaximumRequestByTerm;
            procedure.EnabledStartDate = null;
            procedure.EnabledEndDate = null;

            if (!string.IsNullOrEmpty(model.EnabledStartDate))
            {
                var enabledStartDate = ConvertHelpers.DatepickerToUtcDateTime(model.EnabledStartDate);
                procedure.EnabledStartDate = enabledStartDate;
            }

            if (!string.IsNullOrEmpty(model.EnabledEndDate))
            {
                var enabledEndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EnabledEndDate);
                procedure.EnabledEndDate = enabledEndDate;
            }

            await _procedureService.Update(procedure);

            return Ok(new
            {
                name = procedure.Name
            });
        }

        /// <summary>
        /// Método para eliminar un trámite TUPA
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del trámite a eliminar</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [Route("eliminar/post")]
        [HttpPost]
        public async Task<IActionResult> DeleteProcedure(ProcedureViewModel model)
        {
            var procedure = await _procedureService.Get(model.Id);

            /*if (procedure.StaticType != null)
            {
                return BadRequest("No se puede eliminar un registro estático");
            }*/

            await _procedureService.Delete(procedure);

            return Ok(procedure);
        }

        /// <summary>
        /// Vista donde se muestra los detalles del trámite TUPA
        /// </summary>
        /// <param name="id">Identificador del trámite TUPA</param>
        /// <returns>Retorna la vista</returns>
        [Route("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var hasConcept = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.ASSOCIATE_PROCEDURE_CONCEPT));

            var tupa_readonly = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.TUPA_READONLY));
            var enableTupa = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.ENABLE_TUPA));

            var onlyManualTupac = Convert.ToBoolean(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.DocumentaryProcedureManagement.ONLY_MANUAL_TUPA_PROCEDURE));

            var procedure = await _procedureService.GetProcedure(id);
            var uit = await _uitService.GetCurrentUIT();

            var procedureViewModel = new ProcedureViewModel
            {
                Id = procedure.Id,
                TupaReadonly = tupa_readonly,
                EnableTupa = enableTupa,
                ConceptId = procedure.ConceptId,
                ClassifierId = procedure.ClassifierId,
                Type = procedure.Type,
                Dependency = procedure?.Dependency?.Name,
                DependencyId = procedure?.DependencyId,
                Enabled = procedure.Enabled,
                ProcedureCategoryId = procedure.ProcedureCategoryId,
                ProcedureSubcategoryId = procedure.ProcedureSubcategoryId,
                Code = procedure.Code,
                Duration = procedure.Duration,
                LegalBase = procedure.LegalBase,
                Name = procedure.Name,
                Score = procedure.Score,
                MaximumRequestByTerm = procedure.MaximumRequestByTerm,
                Description = procedure.Description,
                ConceptViewModel = (procedure.Concept != null ? new ConceptViewModel
                {
                    Code = procedure.Concept.Code,
                    Description = procedure.Concept.Description
                } : null),
                ClassifierViewModel = (procedure.Classifier != null ? new ClassifierViewModel
                {
                    Name = procedure.Classifier.Name
                } : null),
                //FacultyViewModel = (procedure.Faculty != null ? new FacultyViewModel
                //{
                //    Name = procedure.Faculty.Name
                //} : null),
                ProcedureCategoryViewModel = (procedure.ProcedureCategory != null ? new ProcedureCategoryViewModel
                {
                    Name = procedure.ProcedureCategory.Name
                } : null),
                ProcedureSubcategoryViewModel = (procedure.ProcedureSubcategory != null ? new ProcedureSubcategoryViewModel
                {
                    Name = procedure.ProcedureSubcategory.Name
                } : null),
                UITViewModel = (uit != null ? new UITViewModel
                {
                    Value = uit.Value
                } : null),
                ProcedureResolutionResolutionTypes = ConstantHelpers.PROCEDURES.RESOLUTION.RESOLUTION_TYPE.VALUES.ToStringString(),
                ProcedureScores = onlyManualTupac ? ConstantHelpers.PROCEDURES.SCORE.VALUES_V2.ToStringString() : ConstantHelpers.PROCEDURES.SCORE.VALUES.ToStringString(),
                HasConcept = hasConcept,
                HasPicture = procedure.HasPicture,
                StartDependencyId = procedure.StartDependencyId,
            };

            if (procedure.EnabledStartDate.HasValue)
                procedureViewModel.EnabledStartDate = procedure.EnabledStartDate.ToDateFormat();

            if (procedure.EnabledEndDate.HasValue)
                procedureViewModel.EnabledEndDate = procedure.EnabledEndDate.ToDateFormat();

            return View(procedureViewModel);
        }

        /// <summary>
        /// Método para habilitar la carga de fotos
        /// </summary>
        /// <param name="id">Identificador del tramite</param>
        /// <param name="change">¿Habilitar fotos?</param>
        /// <returns></returns>
        [Route("switch/picture/post")]
        [HttpPost]
        public async Task<IActionResult> SwitchPicture(Guid id, bool change)
        {
            var procedure = await _procedureService.Get(id);
            procedure.HasPicture = change;

            await _procedureService.Update(procedure);


            return Ok(procedure.HasPicture);
        }

        /// <summary>
        /// Obtiene el listado de conceptos para ser usado en select2
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("concept/get")]
        public async Task<IActionResult> GetConcept(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _conceptService.GetConceptSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }

        /// <summary>
        /// Método para cambiar el concepto asociado al trámite
        /// </summary>
        /// <param name="id">Identificador del trámite</param>
        /// <param name="conceptId">Identificador del concepto</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [Route("change/concept/post")]
        [HttpPost]
        public async Task<IActionResult> ChangeConcept(Guid id, Guid? conceptId)
        {
            var procedure = await _procedureService.Get(id);

            if (conceptId == Guid.Empty)
                conceptId = null;

            procedure.ConceptId = conceptId;

            await _procedureService.Update(procedure);


            return Ok(procedure.HasPicture);
        }

        [HttpGet("get-excel")]
        public async Task<IActionResult> GetExcel()
        {
            var procedures = await _context.Procedures
                .OrderByDescending(x => x.Name)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Description,
                    x.Duration,
                    x.Score,
                    requirements = x.ProcedureRequirements.Select(y => new
                    {
                        y.Name,
                        y.Code,
                        y.Type,
                        y.Cost
                    }).ToList(),
                    x.Concept.Amount,
                    dependency = x.Dependency.Name,
                    startDependency = x.StartDependency.Name
                })
                .ToListAsync();

            string fileName = $"Listado de Trámites TUPA.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add("TUPA");
                var worksheet = wb.Worksheet("TUPA");
                var mergeRangeColumn = 'N';

                worksheet.Cell(2, 1).Value = CORE.Helpers.GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"TEXTO ÚNICO DE PROCEDIMIENTOS ADMINISTRATIVOS - TUPA";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                //Table
                worksheet.Cell(4, 1).Value = "DENOMINACIÓN DEL PROCEDIMIENTO";
                worksheet.Cell(4, 1).Style.Font.Bold = true;
                worksheet.Cell(4, 1).Style.Font.FontSize = 12;
                worksheet.Cell(4, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(4, 1).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(4, 1).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(4, 2).Value = "DESCRIPCIÓN";
                worksheet.Cell(4, 2).Style.Font.Bold = true;
                worksheet.Cell(4, 2).Style.Font.FontSize = 12;
                worksheet.Cell(4, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(4, 2).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(4, 2).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(4, 3).Value = "DURACIÓN";
                worksheet.Cell(4, 3).Style.Font.Bold = true;
                worksheet.Cell(4, 3).Style.Font.FontSize = 12;
                worksheet.Cell(4, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(4, 3).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(4, 3).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(4, 4).Value = "CALIFICACIÓN";
                worksheet.Cell(4, 4).Style.Font.Bold = true;
                worksheet.Cell(4, 4).Style.Font.FontSize = 12;
                worksheet.Cell(4, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(4, 4).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(4, 4).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(4, 5).Value = "REQUISITOS";
                worksheet.Cell(4, 5).Style.Font.Bold = true;
                worksheet.Cell(4, 5).Style.Font.FontSize = 12;
                worksheet.Cell(4, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(4, 5).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(4, 5).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(4, 6).Value = "COSTO";
                worksheet.Cell(4, 6).Style.Font.Bold = true;
                worksheet.Cell(4, 6).Style.Font.FontSize = 12;
                worksheet.Cell(4, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(4, 6).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(4, 6).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(4, 7).Value = "DEPENDENCIA";
                worksheet.Cell(4, 7).Style.Font.Bold = true;
                worksheet.Cell(4, 7).Style.Font.FontSize = 12;
                worksheet.Cell(4, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(4, 7).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(4, 7).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(4, 8).Value = "AREA INICIO";
                worksheet.Cell(4, 8).Style.Font.Bold = true;
                worksheet.Cell(4, 8).Style.Font.FontSize = 12;
                worksheet.Cell(4, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(4, 8).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(4, 8).Style.Fill.BackgroundColor = XLColor.LightGray;

                var start = 5;

                foreach (var item in procedures)
                {
                    worksheet.Cell(start, 1).Value = item.Name;
                    worksheet.Cell(start, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 1).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 1).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    var description = item.Description;

                    if (!string.IsNullOrEmpty(item.Description))
                    {
                        description = Regex.Replace(item.Description, @"<(.|\n)*?>", "");
                    }

                    worksheet.Cell(start, 2).Value = description;
                    worksheet.Cell(start, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 2).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 2).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 3).Value = item.Duration;
                    worksheet.Cell(start, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 3).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 3).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 4).Value = ConstantHelpers.PROCEDURES.SCORE.VALUES[item.Score];
                    worksheet.Cell(start, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 4).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 4).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 4).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 5).Value = string.Join(Environment.NewLine, item.requirements.Select(y => $"{y.Code}-{y.Name} ({ConstantHelpers.PROCEDURE_REQUIREMENTS.TYPE.VALUES[y.Type]})").ToList());
                    worksheet.Cell(start, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 5).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 5).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 5).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 6).Value = item.Amount;
                    worksheet.Cell(start, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 6).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 6).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 7).Value = item.dependency;
                    worksheet.Cell(start, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 7).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 7).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 7).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 8).Value = item.startDependency;
                    worksheet.Cell(start, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 8).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 8).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 8).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    start++;
                }

                worksheet.Columns().AdjustToContents();
                worksheet.Rows().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
