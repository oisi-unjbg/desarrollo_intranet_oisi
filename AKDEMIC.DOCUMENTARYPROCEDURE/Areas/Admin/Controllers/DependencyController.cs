using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.DependencyViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;
using System.IO;
using System.Linq;
using AKDEMIC.CORE.Structs;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using ClosedXML.Excel;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DocumentFormat.OpenXml.Spreadsheet;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Hosting;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.REPOSITORY.Extensions;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Packaging;
using System.Diagnostics.Metrics;
using System.Text.RegularExpressions;
using System.Text;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.OFFICE + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/dependencias")]
    public class DependencyController : Controller
    {
        private readonly IOptions<CloudStorageCredentials> _cloudStorageCredentials;
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;
        private readonly IDependencyService _dependencyService;
        private readonly IConfigurationService _configurationService;
        private readonly IUserDependencyService _userDependencyService;
        private readonly IStudentService _studentService;
        private readonly IUserService _userService;
        private readonly IUserRoleService _userRoleService;
        private readonly AkdemicContext _context;
        private readonly IRoleService _roleService;
        private IHostingEnvironment _hostingEnvironment;

        public DependencyController(
            IOptions<CloudStorageCredentials> cloudStorageCredentials,
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IDependencyService dependencyService,
            IConfigurationService configurationService,
            IStudentService studentService,
            IUserService userService,
            IUserRoleService userRoleService,
            AkdemicContext context,
            IRoleService roleService,
            IUserDependencyService userDependencyService,
            IHostingEnvironment hostingEnvironment)
        {
            _cloudStorageCredentials = cloudStorageCredentials;
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _dependencyService = dependencyService;
            _configurationService = configurationService;
            _userDependencyService = userDependencyService;
            _studentService = studentService;
            _userService = userService;
            _userRoleService = userRoleService;
            _context = context;
            _roleService = roleService;
            _hostingEnvironment = hostingEnvironment;
        }

        /// <summary>
        /// Vista principal para la gestión de dependencias
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el listado de dependencias
        /// </summary>
        /// <returns>Retorna un Ok con la información de las dependencias</returns>
        [Route("get")]
        public async Task<IActionResult> GetDependencies()
        {
            var result = await _dependencyService.GetDependencies();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de las dependencias para ser usado en tablas en base a los siguientes parámetros
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="userId">Identificador del director </param>
        /// <returns>Retorna un Ok con la información para ser usado en tablas</returns>
        [Route("datatable/get")]
        public async Task<IActionResult> GetDependenciesDatatable(string searchValue, string userId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            DataTablesStructs.ReturnedData<ENTITIES.Models.DocumentaryProcedure.Dependency> result;

            if (userId != null)
            {
                result = await _dependencyService.GetDependenciesDatatableByUser(sentParameters, userId, searchValue);
            }
            else
            {
                result = await _dependencyService.GetDependenciesDatatable(sentParameters, searchValue);
            }

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de usuarios que pertenezcan a una dependencia en base a los siguientes parámetros
        /// </summary>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok con la información de los usuarios para ser usado en tablas</returns>
        [Route("datatable/get-usuarios")]
        public async Task<IActionResult> GetUserDependenciesDatatable(Guid dependencyId, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var result = await _userDependencyService.GetUserDependenciesByDependencyDatatable(sentParameters, dependencyId, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de dependencias para ser usado en select2
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok con la información de las dependencias</returns>
        [Route("select2/get")]
        public async Task<IActionResult> GetDependenciesConfigurationSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _dependencyService.GetDependenciesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);
            return Ok(result);
        }


        /// <summary>
        /// Obtiene el listado de dependencias para ser usado en select2
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok con la información de las dependencias</returns>
        [Route("directores/select2/get")]
        public async Task<IActionResult> GetDependencyDirectorsSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _dependencyService.GetDependencyDirectorsSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);
            return Ok(result);
        }


        /// <summary>
        /// Obtiene el listado de usuarios para ser usado en select2
        /// </summary>
        /// <param name="term">Texto de búsqueda</param>
        /// <returns>Retorna un OK con la información de los usuarios</returns>
        [HttpGet("buscar")]
        public async Task<IActionResult> Search(string term)
        {
            var parameters = _select2Service.GetRequestParameters();

            var query = _context.Users.Where(x => x.Type == ConstantHelpers.USER_TYPES.TEACHER || x.Type == ConstantHelpers.USER_TYPES.ADMINISTRATIVE).AsNoTracking();

            if (!string.IsNullOrEmpty(term))
            {
                query = query.WhereUserFullText(term);
            }

            var users = await query.ToSelect2(parameters, (x) => new Select2Structs.Result
            {
                Id = x.Id,
                Text = $"{(x.Type == ConstantHelpers.USER_TYPES.TEACHER ? "D" : "A")} - {x.FullName}"
            }, ConstantHelpers.SELECT2.DEFAULT.PAGE_SIZE);

            return Ok(new { items = users.Results });
        }

        /// <summary>
        /// Obtiene el listado de trámites externos para ser usado en select2
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok con la información de los trámites externos</returns>
        [Route("tramites/externos/select2/get")]
        public async Task<IActionResult> GetExternalProcedureDependenciesSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _dependencyService.GetExternalProcedureDependenciesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }

        /// <summary>
        ///Obtiene el listado de trámites internos para ser usado en select2
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un OK con la información de los trámites</returns>
        [Route("tramites/select2/get")]
        public async Task<IActionResult> GetProcedureDependenciesSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _dependencyService.GetProcedureDependenciesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la información de la dependencia
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna un Ok con la información de la dependencia</returns>
        [Route("{did}/get")]
        public async Task<IActionResult> GetDependency(Guid did)
        {
            var result = await _dependencyService.Get(did);

            return Ok(result);
        }

        /// <summary>
        /// Método para crear una dependencia
        /// </summary>
        /// <param name="model">Objeto que contiene la información de la nueva dependencia</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateDependency(DependencyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var dependencyAny = await _dependencyService.AnyDependencyByName(model.Name);

            if (dependencyAny)
            {
                return BadRequest("El nombre de la dependencia ya existe");
            }

            var dependency = new ENTITIES.Models.DocumentaryProcedure.Dependency
            {
                UserId = model.UserId,
                Acronym = model.Acronym,
                Name = model.Name,
                Signature = model.Signature
            };

            if (model.DependencyType == ConstantHelpers.DEPENDENCY.TYPE.DEPENDENCY)
            {
                dependency.SuperiorDependencyId = model.SuperiorDependencyId;
            }
            else if (model.DependencyType == ConstantHelpers.DEPENDENCY.TYPE.CAREER)
            {
                dependency.CareerId = model.CareerId;
            }
            else if (model.DependencyType == ConstantHelpers.DEPENDENCY.TYPE.FACULTY)
            {
                dependency.FacultyId = model.FacultyId;
            }

            if (model.SignatureFile != null)
            {
                var fileName = model.SignatureFile.FileName;

                if (model.SignatureFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC)
                {
                    return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC / 1024 / 1024}MB");
                }

                if (!model.SignatureFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.IMAGE.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                }

                var cloudStorageService = new CloudStorageService(_cloudStorageCredentials);
                dependency.Signature = await cloudStorageService.UploadFile(model.SignatureFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.DEPENDENCY_SIGNATURE,
                    Path.GetExtension(fileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);
            }

            await _dependencyService.Insert(dependency);

            return Ok();
        }

        /// <summary>
        /// Método para editar una dependencia
        /// </summary>
        /// <param name="model">Objeto que contiene la información actualizada de la dependencia</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> UpdateDependency(DependencyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var dependency = await _dependencyService.Get(model.Id);
            var anyDependency = await _dependencyService.AnyDependencyByName(model.Name, model.Id);

            if (anyDependency)
            {
                return BadRequest("El nombre de la dependencia ya existe");
            }

            if (model.SignatureFile != null)
            {
                var fileName = model.SignatureFile.FileName;

                if (model.SignatureFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC)
                {
                    return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC / 1024 / 1024}MB");
                }

                if (!model.SignatureFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.IMAGE.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{fileName}' es inválido");
                }

                var cloudStorageService = new CloudStorageService(_cloudStorageCredentials);

                if (!string.IsNullOrEmpty(dependency.Signature))
                {
                    await cloudStorageService.TryDelete(dependency.Signature, ConstantHelpers.CONTAINER_NAMES.DEPENDENCY_SIGNATURE);
                }

                dependency.Signature = await cloudStorageService.UploadFile(model.SignatureFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.DEPENDENCY_SIGNATURE,
                    Path.GetExtension(model.SignatureFile.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.DOCUMENTARY_PROCEDURE);
            }

            dependency.UserId = model.UserId;
            dependency.Acronym = model.Acronym;
            dependency.Name = model.Name;
            dependency.SuperiorDependencyId = null;
            dependency.CareerId = null;
            dependency.FacultyId = null;

            if (model.DependencyType == ConstantHelpers.DEPENDENCY.TYPE.DEPENDENCY)
            {
                dependency.SuperiorDependencyId = model.SuperiorDependencyId;
            }
            else if (model.DependencyType == ConstantHelpers.DEPENDENCY.TYPE.CAREER)
            {
                dependency.CareerId = model.CareerId;
            }
            else if (model.DependencyType == ConstantHelpers.DEPENDENCY.TYPE.FACULTY)
            {
                dependency.FacultyId = model.FacultyId;
            }

            await _dependencyService.Update(dependency);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar la dependencia
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la dependencia a eliminar</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("eliminar/post")]
        [HttpPost]
        public async Task<IActionResult> DeleteDependency(DependencyViewModel model)
        {
            var dependency = await _dependencyService.Get(model.Id);

            var anyConcept = await _context.Concepts.Where(x => x.DependencyId == dependency.Id).AnyAsync();

            if (anyConcept)
                return BadRequest("Existen conceptos asociados.");

            var anyUserDependency = await _context.UserDependencies.Where(x=>x.DependencyId == dependency.Id).AnyAsync();

            if (anyUserDependency)
                return BadRequest("Existen usuarios asociados a la dependencia.");

            if (!string.IsNullOrEmpty(dependency.Signature))
            {
                var cloudStorageService = new CloudStorageService(_cloudStorageCredentials);
                var fileName = Path.GetFileName(dependency.Signature);

                await cloudStorageService.TryDelete(fileName, ConstantHelpers.CONTAINER_NAMES.DEPENDENCY_SIGNATURE);
            }

            await _dependencyService.Delete(dependency);

            return Ok();
        }

        /// <summary>
        /// Método para cargar dependencias mediante un archivo excel
        /// </summary>
        /// <param name="file">Archivo adjuntado</param>
        /// <returns>Retorna un </returns>
        [HttpPost("subir-excel")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            var excelExtensions = new string[] { ".xls", ".xlsx" };
            var excelFile = file.FileName;
            var extension = Path.GetExtension(excelFile);

            if (!excelExtensions.Any(x => x == extension))
                return BadRequest("Solo se admiten archivos con extension '.xls', '.xlsx'.");


            #region -- CONSTANTS --

            var NAME_COLUMN = "nombre_depend";
            var ABRE_COLUM = "sigla";
            var LEVEL_COLUM = "nivel";
            #endregion

            var wb = new XLWorkbook(file.OpenReadStream());
            var ws = wb.Worksheet(1);

            if (ws.FirstRowUsed() == null)
                return BadRequest("El excel no tienen datos ingresados.");

            #region -- GET COLUMN NUMBERS --

            var NAME_COLUMN_NUMBER = 0;
            var ABRE_COLUM_NUMBER = 0;
            var LEVEL_COLUM_NUMBER = 0;

            var firtRowUsed = ws.FirstRowUsed().RowNumber();
            var lastColumn = ws.LastColumnUsed().ColumnNumber();
            var lastRowUsed = ws.LastRowUsed().RowNumber();
            var newDependencies = new List<ENTITIES.Models.DocumentaryProcedure.Dependency>();

            var i = 1;

            while (NAME_COLUMN_NUMBER == 0 || ABRE_COLUM_NUMBER == 0 || LEVEL_COLUM_NUMBER == 0)
            {
                if (i <= lastColumn)
                {
                    var currentColumn = ws.Cell(firtRowUsed, i).Value.ToString();


                    if (currentColumn.Equals(NAME_COLUMN))
                        NAME_COLUMN_NUMBER = i;

                    if (currentColumn.Equals(ABRE_COLUM))
                        ABRE_COLUM_NUMBER = i;

                    if (currentColumn.Equals(LEVEL_COLUM))
                        LEVEL_COLUM_NUMBER = i;

                    i++;
                }
                else
                {
                    break;
                }
            }

            if (NAME_COLUMN_NUMBER == 0 || ABRE_COLUM_NUMBER == 0 || LEVEL_COLUM_NUMBER == 0)
                return BadRequest("No se encontró las cabeceras necesarias para leer el excel ('centro_costo','nombre_depend','abreviado_depend').");

            #endregion

            #region -- READ DATA --

            i = firtRowUsed + 1;

            while (i <= lastRowUsed)
            {
                var currentRowLevel = ws.Cell(i, LEVEL_COLUM_NUMBER).Value.ToString();
                var previousRowLevel = ws.Cell(i - 1, LEVEL_COLUM_NUMBER).Value.ToString();

                var currentLevelSplit = currentRowLevel.Split(".");

                var currentPattern = string.IsNullOrEmpty(string.Join(".", currentLevelSplit.Where(x => x != "00").ToArray())) ? null : string.Join(".", currentLevelSplit.Where(x => x != "00").ToArray());

                var currentRowAbre = ws.Cell(i, ABRE_COLUM_NUMBER).Value.ToString();
                var currentRowName = ws.Cell(i, NAME_COLUMN_NUMBER).Value.ToString();

                var acronym = !string.IsNullOrEmpty(currentRowAbre) ? currentRowAbre : currentRowLevel;

                if (!await _dependencyService.AnyDependencyByName(currentRowName.Trim()) && !string.IsNullOrEmpty(currentRowName) && !newDependencies.Any(y => y.Acronym.Trim().ToLower().Equals(acronym.Trim().ToLower())) && !await _dependencyService.AnyDependencyByAcronym(acronym.Trim()))
                {
                    var entity = new ENTITIES.Models.DocumentaryProcedure.Dependency
                    {
                        Name = currentRowName.Length > 250 ? currentRowName.Substring(0, 249) : currentRowName,
                        Acronym = acronym,
                        DependencyPattern = currentPattern
                    };

                    newDependencies.Add(entity);
                }
                i++;
            }

            var pos = 0;
            while (newDependencies.Skip(pos).Any())
            {
                await _dependencyService.InsertRange(newDependencies.Skip(pos).Take(50));
                pos += 50;
            }

            foreach (var dependency in newDependencies)
            {
                var dependecyParent = newDependencies.Where(y => dependency.DependencyPattern.StartsWith(y.DependencyPattern) && y.Id != dependency.Id).LastOrDefault();
                if (dependecyParent != null)
                    dependency.SuperiorDependencyId = dependecyParent.Id;
            }

            pos = 0;
            while (newDependencies.Skip(pos).Any())
            {
                await _dependencyService.UpdateRange(newDependencies.Skip(pos).Take(50));
                pos += 50;
            }

            #endregion
            //}
            //else
            //{
            //    return BadRequest("No se ha encontrado el formato seleccionado");
            //}

            return Ok();
        }

        [HttpPost("subir-usuarios-excel")]
        public async Task<IActionResult> UploadUserDependenciesFile(IFormFile file)
        {
            var dependencies = await _context.Dependencies.ToListAsync();
            var userDependencies = await _context.UserDependencies.ToListAsync();
            var newUsersToAddRole = new List<ApplicationUser>();

            using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;

                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                        continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();

                        if (cells.Count() < 3)
                            continue;

                        var code = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var userNameDependency = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        var isDirector = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));

                        var dependency = dependencies.Where(x => x.Acronym.ToLower().Trim() == code.ToLower().Trim()).FirstOrDefault();

                        if (dependency == null)
                            continue;

                        var user = await _context.Users.Where(x => x.UserName.ToLower().Trim() == userNameDependency.ToLower().Trim()).FirstOrDefaultAsync();

                        if (user == null)
                            continue;

                        var userDependenciesByDependency = userDependencies.Where(x => x.DependencyId == dependency.Id).ToList();

                        if (!userDependenciesByDependency.Any(y => y.UserId == user.Id))
                        {
                            var newUserDependency = new UserDependency
                            {
                                UserId = user.Id,
                                DependencyId = dependency.Id
                            };

                            await _context.UserDependencies.AddAsync(newUserDependency);
                            userDependencies.Add(newUserDependency);
                            newUsersToAddRole.Add(user);
                        }

                        isDirector = isDirector.Trim().ToUpper();

                        if (isDirector == "SI" || isDirector == "SÍ")
                        {
                            dependency.UserId = user.Id;
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();

            foreach (var item in newUsersToAddRole)
            {
                await _userService.AddToRole(item, ConstantHelpers.ROLES.DEPENDENCY);
            }

            return Ok();
        }

        /// <summary>
        /// Método para cambiar al director de la dependencia
        /// </summary>
        /// <param name="UserId">Identificador del usuario a asignar</param>
        /// <param name="DependencyId">Identificador de la dependencia</param>
        /// <param name="Check">¿Asignar?</param>
        /// <returns>Retorna un Ok</returns>
        [Route("change-director/post")]
        [HttpPost]
        public async Task<IActionResult> UpdateDirectorDependency(string UserId, Guid DependencyId, bool Check)
        {
            var dependecy = await _dependencyService.Get(DependencyId);
            if (dependecy.UserId != null && Check)
                return BadRequest("No se puede asignar más de un Director a la dependencia.");
            var result = await _userDependencyService.ToggleDirectorDependency(UserId, DependencyId);

            return Ok(new
            {
                isDirector = result
            });
        }

        /// <summary>
        /// Método para agregar asignar un usuario a una dependencia
        /// </summary>
        /// <param name="userId">Identificador del usuario a asignar</param>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("agregar-usuario-dependencia")]
        public async Task<IActionResult> AddUserDependency(string userId, Guid dependencyId)
        {
            var user = await _userService.GetUserWithDependecies(userId);
            var dependency = await _dependencyService.Get(dependencyId);
            if (user.UserDependencies.Any(x => x.DependencyId == dependencyId))
            {
                return BadRequest($"El usuario ya tiene la dependencia de : '{dependency.Name}' asignada");
            }
            else
            {
                if (!user.UserRoles.Any(x => x.Role.Name == ConstantHelpers.ROLES.DEPENDENCY))
                {
                    var rol = await _roleService.GetByName(ConstantHelpers.ROLES.DEPENDENCY);
                    await _userRoleService.Insert(new ApplicationUserRole
                    {
                        RoleId = rol.Id,
                        UserId = userId
                    });
                }

                var userDependencyModel = new UserDependency
                {
                    DependencyId = dependencyId,
                    UserId = userId
                };
                await _userDependencyService.Insert(userDependencyModel);
            }

            return Ok();
        }

        /// <summary>
        /// Método para remover una dependencia
        /// </summary>
        /// <param name="userId">Identificador del usuario a remover</param>
        /// <param name="dependencyId">Identificador de la dependencia</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("remover-usuario-dependencia")]
        public async Task<IActionResult> DeleteUserDependency(string userId, Guid dependencyId)
        {
            var user = await _userService.GetUserWithDependecies(userId);
            var dependency = await _dependencyService.Get(dependencyId);

            if (user.UserDependencies.Count() > 1)
            {
                var userDependencies = await _userDependencyService.GetAllByFilters(userId);

                var userDepdencySearched = userDependencies.Where(x => x.DependencyId == dependencyId).FirstOrDefault();

                if (userDepdencySearched != null)
                {
                    await _userDependencyService.Delete(userDepdencySearched);
                }
            }
            else
            {

                var userRoleServiceSearched = await _userRoleService.GetByUserIdAndRoleName(userId, ConstantHelpers.ROLES.DEPENDENCY);
                await _userRoleService.Delete(userRoleServiceSearched);

                var userDependencies = await _userDependencyService.GetAllByFilters(userId);

                var userDepdencySearched = userDependencies.Where(x => x.DependencyId == dependencyId).FirstOrDefault();

                if (userDepdencySearched != null)
                {
                    await _userDependencyService.Delete(userDepdencySearched);
                }

            }

            return Ok();
        }

        /// <summary>
        /// Método para obtener el consolidado de dependencias en un archivo EXCEL 
        /// </summary>
        /// <param name="userId">Identificador del usuario dependencia</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("get-excel")]
        public async Task<IActionResult> GetDependenciesDatatableExcel(string userId = null, string searchValue = null)
        {

            var result = await _dependencyService.GetDependenciesDatatableExcel(userId, searchValue);

            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var model = new DependencyExcelViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                Result = result.Select(x => new DependencyEntityViewModel
                {
                    DependencyName = x.DependencyName,
                    Acronym = x.Acronym,
                    Director = x.Director,
                    SuperiorityDependency = x.SuperiorityDependency
                }).OrderBy(x => x.DependencyName).ToList()
            };

            var dt = new System.Data.DataTable
            {
                TableName = "Alumnos Irregulares"
            };

            dt.Columns.Add("Dependencia");
            dt.Columns.Add("Acrónimo");
            dt.Columns.Add("Director");
            dt.Columns.Add("Dependencia Sup.");

            foreach (var item in model.Result)
            {
                dt.Rows.Add(item.DependencyName, item.Acronym, item.Director, item.SuperiorityDependency);
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var fileName = $"Reporte de Dependencias.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de Dependencias", img);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene la información del arbol jerárquico de la dependencia
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna un Ok con la información de la dependencia</returns>
        [Route("{did}/get-jerarquia")]
        public async Task<IActionResult> GetDependencyHierarchicalTree(Guid did)
        {
            var result = await _dependencyService.GetHierarchicalTree(did);
            return Ok(result);
        }
    }
}
