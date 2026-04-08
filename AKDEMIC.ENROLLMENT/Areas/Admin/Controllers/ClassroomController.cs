using System;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.ClassroomViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Helpers;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Linq;
using System.Text.RegularExpressions;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," +
        ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        ConstantHelpers.ROLES.CLASSROOM_MANAGER + "," +
        CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR)]
    [Area("Admin")]
    [Route("admin/aulas")]
    public class ClassroomController : BaseController
    {
        private readonly ICampusService _campusService;
        private readonly IClassroomService _classroomService;
        private readonly IClassroomTypeService _classroomTypeService;
        private readonly IBuildingService _buildingService;
        private readonly IFacultyService _facultyService;

        public ClassroomController(
            IDataTablesService dataTablesService,
            IClassroomService classroomService,
            IClassroomTypeService classroomTypeService,
            IBuildingService buildingService,
            ICampusService campusService,
            ITermService termService,
            IFacultyService facultyService) : base(dataTablesService, termService)
        {
            _campusService = campusService;
            _classroomService = classroomService;
            _classroomTypeService = classroomTypeService;
            _buildingService = buildingService;
            _facultyService = facultyService;
        }

        #region --- Classrooms ---
        /// <summary>
        /// Vista inicial del controlador de gestión de aulas
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Retorna la lista completa de aulas de la universidad
        /// </summary>
        /// <param name="search">Término a filtrar en las aulas</param>
        /// <returns>Lista de aulas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetClassrooms(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _classroomService.GetDataDatatable(sentParameters, search);
            return Ok(result);
        }
        /// <summary>
        /// Método para crear una nueva aula
        /// </summary>
        /// <param name="model">Parámetros del aula</param>
        /// <returns>Información de la nueva aula</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateClassroom([Bind(Prefix = "Add")] ClassroomViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var building = await _buildingService.Get(model.BuildingId);

            if (await _classroomService.AnyByDescription(model.Description, model.BuildingId, null))
                return BadRequest($"Se encontró un aula con el nombre {model.Description} en el pabellón {building.Name}");

            var status = model.Status ? CORE.Helpers.ConstantHelpers.STATES.ACTIVE : CORE.Helpers.ConstantHelpers.STATES.INACTIVE;

            var classroom = new Classroom
            {
                Description = model.Description.ToString(),
                Capacity = model.Capacity,
                BuildingId = model.BuildingId,
                Status = (byte)status,
                ClassroomTypeId = model.ClassroomTypeId,
                Code = model.Code,
                Floor = model.Floor.ToString(),
                Number = model.Number,
                IPAddress = model.IPAddress
            };

            if (model.FacultyId.HasValue)
            {
                var faculty = await _facultyService.Get(model.FacultyId.Value);

                if (faculty != null)
                    classroom.FacultyId = faculty.Id;
            }

            await _classroomService.Insert(classroom);

            return Ok();
        }
        /// <summary>
        /// Actualiza el estado actual del aula
        /// </summary>
        /// <param name="model">Parámetros del aula y estado a colocar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/estado/post")]
        public async Task<IActionResult> UpdateStatusClassroom(ClassroomViewModel model)
        {
            var classroom = await _classroomService.Get(model.Id.Value);
            var modelStatus = model.Status ? CORE.Helpers.ConstantHelpers.STATES.ACTIVE : CORE.Helpers.ConstantHelpers.STATES.INACTIVE;
            classroom.Status = (byte)modelStatus;
            await _classroomService.Update(classroom);
            return Ok();
        }
        /// <summary>
        /// Método para actualizar la información de un aula
        /// </summary>
        /// <param name="model">Parámetros del aula editada</param>
        /// <returns>Información del aula</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> UpdateClassroom([Bind(Prefix = "Edit")] ClassroomViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var building = await _buildingService.Get(model.BuildingId);

            if (await _classroomService.AnyByDescription(model.Description, model.BuildingId, model.Id))
                return BadRequest($"Se encontró un aula con el nombre {model.Description} en el pabellón {building.Name}");

            var classroom = await _classroomService.Get(model.Id.Value);

            var activeTerm = await _termService.GetActiveTerm();

            if (activeTerm != null)
            {
                if (await _classroomService.AnyClassSchedule(model.Id.Value, activeTerm.Id) && classroom.Capacity > model.Capacity)
                {
                    return BadRequest("El aula tiene horarios asignados.");
                }
            }

            classroom.Description = model.Description;
            classroom.Capacity = model.Capacity;
            classroom.ClassroomTypeId = model.ClassroomTypeId;
            classroom.BuildingId = model.BuildingId;
            classroom.FacultyId = model.FacultyId;
            var status = model.Status ? CORE.Helpers.ConstantHelpers.STATES.ACTIVE : CORE.Helpers.ConstantHelpers.STATES.INACTIVE;
            classroom.Status = (byte)status;
            classroom.IPAddress = model.IPAddress;
            classroom.Code = model.Code;
            classroom.Floor = model.Floor.ToString();
            classroom.Number = model.Number;

            await _classroomService.Update(classroom);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar un aula
        /// </summary>
        /// <param name="id">Id del aula</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteClassroom(Guid id)
        {
            var hasSchedules = await _classroomService.AnyClassSchedule(id);
            if (hasSchedules) return BadRequest("No es posible eliminar un aula con información relacionada.");
            await _classroomService.DeleteById(id);
            return Ok();
        }
        #endregion

        #region --- ClassroomTypes ---
        /// <summary>
        /// Retorna la lista de tipos de aulas
        /// </summary>
        /// <param name="search">Término a filtrar en la lista</param>
        /// <returns>Lista de aulas</returns>
        [HttpGet("categorias/get")]
        public async Task<IActionResult> GetClassroomTypes(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _classroomTypeService.GetDataDatatable(sentParameters, search);
            return Ok(result);
        }
        /// <summary>
        /// Método para crear un nuevo tipo de aula
        /// </summary>
        /// <param name="model">Parámetros del tipo de aula</param>
        /// <returns>Información del aula creada</returns>
        [HttpPost("categorias/crear/post")]
        public async Task<IActionResult> CreateClassroomType(ClassroomTypeViewModel model)
        {
            var classroomType = new ClassroomType
            {
                Name = model.Name
            };
            await _classroomTypeService.Insert(classroomType);

            return Ok(classroomType);
        }
        /// <summary>
        /// Método para actualizar el tipo de clase
        /// </summary>
        /// <param name="model">Parámetros del tipo de aula</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("categorias/editar/post")]
        public async Task<IActionResult> UpdateClassroomType(ClassroomTypeViewModel model)
        {
            var classroomType = await _classroomTypeService.Get(model.Id.Value);
            classroomType.Name = model.Name;
            await _classroomTypeService.Update(classroomType);
            return Ok(classroomType);
        }
        /// <summary>
        /// Método para eliminar el tipo de aula
        /// </summary>
        /// <param name="id">Id del tipo de aula</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("categorias/eliminar/post")]
        public async Task<IActionResult> DeleteClassroomType(Guid id)
        {
            await _classroomTypeService.DeleteById(id);
            return Ok();
        }
        #endregion
        /// <summary>
        /// Método para realizar la carga en lote de nuevas aulas a través de un formato Excel
        /// </summary>
        /// <param name="format">Documento Excel de aulas</param>
        /// <returns>Lista de observaciones encontradas</returns>
        [HttpPost("carga-excel")]
        public async Task<IActionResult> UploadClassrooms(IFormFile format)
        {
            var list = new List<Classroom>();
            var textError = "";

            var campuses = await _campusService.GetAll();
            var buildings = (await _buildingService.GetAll()).ToList();
            var classroomTypes = (await _classroomTypeService.GetAll()).ToList();
            var currentClassrooms = (await _classroomService.GetAll()).ToList();

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;
                    var currentRow = 2;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();

                            if (cells.Count() < 9)
                            {
                                textError = textError + $"Fila: {currentRow} | Información incompleta en el formato de carga" + Environment.NewLine;
                                currentRow++;
                                continue;
                            }

                            var status = ConstantHelpers.STATES.ACTIVE;

                            var campusName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            var campus = campuses.FirstOrDefault(x => x.Name.ToUpper() == campusName.ToUpper());
                            if (campus == null)
                            {
                                textError = textError + $"Fila: {currentRow} | Sede {campusName} no existe" + Environment.NewLine;
                                currentRow++;
                                continue;
                            }

                            var buildingName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            var building = buildings.FirstOrDefault(x => x.Name.ToUpper() == buildingName.ToUpper() && x.CampusId == campus.Id);
                            if (building == null)
                            {
                                textError = textError + $"Fila: {currentRow} | Pabellón {buildingName} no existe en la sede {campusName}" + Environment.NewLine;
                                //currentRow++;
                                //continue;

                                building = new Building
                                {
                                    CampusId = campus.Id,
                                    Name = buildingName.ToUpper()
                                };
                                await _buildingService.Insert(building);
                                buildings.Add(building);
                            }

                            var floor = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                            var tryParse = int.TryParse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5)), out int number);
                            if (!tryParse)
                            {
                                textError = textError + $"Fila: {currentRow} | N° de ambiente {OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5))} no es un número válido" + Environment.NewLine;
                                currentRow++;
                                continue;
                            }

                            var classroomTypeName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));
                            var classroomType = classroomTypes.FirstOrDefault(x => x.Name.ToUpper() == classroomTypeName.ToUpper());
                            if (classroomType == null)
                            {
                                textError = textError + $"Fila: {currentRow} | El tipo de ambiente {classroomTypeName} no existe" + Environment.NewLine;
                                //currentRow++;
                                //continue;

                                classroomType = new ClassroomType
                                {
                                    Name = classroomTypeName.ToUpper()
                                };
                                await _classroomTypeService.Insert(classroomType);
                                classroomTypes.Add(classroomType);
                            }

                            var tryParseCapacity = int.TryParse(OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)), out int capacity);
                            if (!tryParseCapacity)
                            {
                                textError = textError + $"Fila: {currentRow} | N° de personas {OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7))} no es un número válido" + Environment.NewLine;
                                currentRow++;
                                continue;
                            }

                            var iPAddress = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8));
                            if (!(new Regex(@"^(?!0)(?!.*\.$)((1?\d?\d|25[0-5]|2[0-4]\d)(\.|$)){4}$").Match(iPAddress).Success))
                            {
                                textError = textError + $"Fila: {currentRow} | Dirección IP {OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8))} no cumple con el formato establecido" + Environment.NewLine;
                                currentRow++;
                                continue;
                            }

                            var classroom = new Classroom
                            {
                                Code = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2)),
                                Description = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3)),
                                Capacity = capacity,
                                BuildingId = building.Id,
                                Status = (byte)status,
                                ClassroomTypeId = classroomType.Id,
                                Floor = floor,
                                Number = number,
                                IPAddress = iPAddress
                            };

                            if (currentClassrooms.Any(x => x.BuildingId == classroom.BuildingId && x.Floor == classroom.Floor && x.Code == classroom.Code))
                            {
                                currentRow++;
                                continue;
                            }

                            list.Add(classroom);
                            currentRow++;
                            currentClassrooms.Add(classroom);
                        }
                    }
                }

                await _classroomService.InsertRange(list);
            }
            catch (Exception ex)
            {
                return BadRequest("Documento inválido de comprobantes. Por favor valide el formato.");
            }

            return Ok(textError);
        }

        [HttpPost("categorias/carga-excel")]
        public async Task<IActionResult> UploadCategoriesExcel(IFormFile format)
        {
            var list = new List<ClassroomType>();
            var textError = "";

            var classroomTypes = await _classroomTypeService.GetAll();

            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;
                    var currentRow = 2;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();

                            var classroomTypeName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));

                            if (string.IsNullOrEmpty(classroomTypeName))
                            {
                                textError = textError + $"Fila: {currentRow} | Campo vacío." + Environment.NewLine;
                                currentRow++;
                                continue;
                            }

                            if (classroomTypes.Any(x => x.Name.ToLower().Trim() == classroomTypeName.ToLower().Trim()))
                            {
                                textError = textError + $"Fila: {currentRow} | {classroomTypeName} ya se encuentra registrado." + Environment.NewLine;
                                currentRow++;
                                continue;
                            }

                            var classroomType = new ClassroomType
                            {
                                Name = classroomTypeName
                            };

                            list.Add(classroomType);
                            currentRow++;
                        }
                    }
                }

                await _classroomTypeService.InsertRange(list);
            }
            catch (Exception ex)
            {
                return BadRequest("Documento inválido de comprobantes. Por favor valide el formato.");
            }

            return Ok(textError);
        }
    }
}
