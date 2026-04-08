using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.JobViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.REPOSITORY.Data;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/jobs")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class JobController : BaseController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;

        public JobController(
            AkdemicContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment hostingEnvironment
        ) :base(context, userManager)
        {
            _hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        #region ExcelHelpers
        /// <summary>
        /// Obtiene la tabla de usuarios, esta tabla ira vacia , solo con la cabecera para el template
        /// </summary>
        /// <returns></returns>
        private DataTable GetUserDatatable()
        {
            var dt = new DataTable();

            dt.TableName = "DataUsuarios";

            dt.Columns.Add("Accion(CREAR/ACTUALIZAR)");
            dt.Columns.Add("Estado");
            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("ApellidoPaterno");
            dt.Columns.Add("ApellidoMaterno");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Sexo");
            dt.Columns.Add("Correo");
            dt.Columns.Add("RégimenLaboral");
            dt.Columns.Add("CondiciónLaboral");
            dt.Columns.Add("CategoríaLaboral");
            dt.Columns.Add("Docente(SI/NO)");
            dt.Columns.Add("Dedicación(Solo si es docente)");
            dt.Columns.Add("DepartamentoAcadémico(Solo si es docente");
            dt.AcceptChanges();
            return dt;
        }

        /// <summary>
        /// Obtiene la tabla de los regimenes laborales para el template
        /// </summary>
        /// <returns></returns>
        private async Task<DataTable> GetRegimenDatatable()
        {
            var dt = new DataTable();

            var laborRegimes = await _context.WorkerLaborRegimes
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new 
                {
                    x.Name
                })
                .ToListAsync();

            dt.TableName = "RegimenesLaborales";

            dt.Columns.Add("RegimenLaboral");

            foreach (var item in laborRegimes)
            {
                dt.Rows.Add(item.Name);
            }
            dt.AcceptChanges();
            return dt;
        }

        /// <summary>
        /// Obtiene la tabla de las categoria laborales para el template
        /// </summary>
        /// <returns></returns>
        private async Task<DataTable> GetCategoryDatatable()
        {
            var dt = new DataTable();

            var laborCategories = await _context.WorkerLaborCategories
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    Regimen = x.WorkerLaborRegime.Name,
                    x.Name
                })
                .ToListAsync();

            dt.TableName = "CategoriasLaborales";

            dt.Columns.Add("CategoriaLaboral");
            dt.Columns.Add("RegimenLaboral");

            foreach (var item in laborCategories)
            {
                dt.Rows.Add(item.Name ,item.Regimen);
            }
            dt.AcceptChanges();
            return dt;
        }

        /// <summary>
        /// Obtiene la tabla con las condiciones laborales para el template
        /// </summary>
        /// <returns></returns>
        private async Task<DataTable> GetConditionDatatable()
        {
            var dt = new DataTable();

            var laborConditions = await _context.WorkerLaborConditions
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    Regimen = x.WorkerLaborRegime.Name,
                    x.Name,
                })
                .ToListAsync();

            dt.TableName = "CondicionesLaborales";

            dt.Columns.Add("CondicionLaboral");
            dt.Columns.Add("RegimenLaboral");


            foreach (var item in laborConditions)
            {
                dt.Rows.Add(item.Name , item.Regimen);
            }
            dt.AcceptChanges();
            return dt;
        }

        /// <summary>
        /// Obtiene los departamentos academicso para el template
        /// </summary>
        /// <returns></returns>
        private async Task<DataTable> GetAcademicDepartmentsDatatable()
        {
            var dt = new DataTable();

            var academicDepartments = await _context.AcademicDepartments
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    Faculty = x.Faculty.Name,
                    x.Name,
                })
                .ToListAsync();

            dt.TableName = "DepartamentosAcademicos";

            dt.Columns.Add("DepartamentoAcademico");
            dt.Columns.Add("Facultad");

            foreach (var item in academicDepartments)
            {
                dt.Rows.Add(item.Name , item.Faculty);
            }
            dt.AcceptChanges();
            return dt;
        }

        /// <summary>
        /// Obtiene las dedicaciones laborales del docente para el template
        /// </summary>
        /// <returns></returns>
        private async Task<DataTable> GetTeacherDedicationDatatable()
        {
            var dt = new DataTable();

            var teacherDedications = await _context.TeacherDedication
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    Regimen = x.WorkerLaborRegime.Name,
                    x.Name,
                })
                .ToListAsync();

            dt.TableName = "Dedicacion";

            dt.Columns.Add("Dedicacion");
            dt.Columns.Add("RegimenLaboral");

            foreach (var item in teacherDedications)
            {
                dt.Rows.Add(item.Name ,item.Regimen );
            }
            dt.AcceptChanges();
            return dt;
        }

        /// <summary>
        /// Obtieen los estados del usuario para el template
        /// </summary>
        /// <returns></returns>
        private DataTable GetUserStatesDatatable()
        {
            var dt = new DataTable();

            var userStates = ConstantHelpers.USER_STATES.VALUES
                .Select(x => new
                {
                    x.Value
                })
                .ToList();

            dt.TableName = "Estados";

            dt.Columns.Add("Estado");

            foreach (var item in userStates)
            {
                dt.Rows.Add(item.Value);
            }
            dt.AcceptChanges();
            return dt;
        }

        /// <summary>
        /// Obtiene los sexos de los usuarios
        /// </summary>
        /// <returns></returns>
        private DataTable GetSexDatatable()
        {
            var dt = new DataTable();

            var sexAbrevs = ConstantHelpers.SEX.ABREV
                .Select(x => new
                {
                    x.Value
                })
                .ToList();

            dt.TableName = "Sexo";

            dt.Columns.Add("Sexo");

            foreach (var item in sexAbrevs)
            {
                dt.Rows.Add(item.Value);
            }
            dt.AcceptChanges();
            return dt;
        }

        #endregion

        /// <summary>
        /// Obtiene la lista de usuarioso en un enxcel
        /// </summary>
        /// <param name="state">Estado del usuario</param>
        /// <param name="searchValue">Texto de Busqueda</param>
        /// <returns></returns>
        [HttpGet("usuarios-lista/reporte-excel")]
        public async Task<IActionResult> GetAllUsersIgnoreQueryFiltersExcel(int state, string searchValue = null, int userType = -1)
        {
            var dt = new DataTable();

            int? userState = null;
            int? userTypeValue = null;
            if (state != -1) userState = state;
            if (userType != -1) userTypeValue = userType;

            var query = _context.Users.IgnoreQueryFilters().AsNoTracking();

            query = query.Where(x => !x.Students.Any(y => y.UserId == x.Id));

            if (userState != null)
                query = query.Where(x => x.State == userState);

            if (userTypeValue != null)
                query = query.Where(x => x.Type == userTypeValue);

            var users = await query
                .Select(x => new
                {
                    id = x.Id,
                    userName = x.UserName,
                    name = x.Name,
                    paternalSurname = x.PaternalSurname,
                    maternalSurname = x.MaternalSurname,
                    fullName = x.FullName,
                    dni = x.Dni,
                    email = x.Email,
                    regimen = x.WorkerLaborInformation.WorkerLaborRegime.Name ?? "-",
                    condition = x.WorkerLaborInformation.WorkerLaborCondition.Name ?? "-",
                    //categoria laboral -> situacion laboral ?
                    category = x.WorkerLaborInformation.WorkerLaborCategory.Name ?? "-",
                    physicalFilerCode = x.WorkerLaborInformation.PhysicalFilerCode ?? "-",
                    status = ConstantHelpers.USER_STATES.VALUES.ContainsKey(x.State) ? ConstantHelpers.USER_STATES.VALUES[x.State] : ""
                }, searchValue)
                .ToListAsync();

            dt.TableName = "Reporte-Usuarios";

            dt.Columns.Add("Usuario");
            dt.Columns.Add("ApellidoPaterno");
            dt.Columns.Add("ApellidoMaterno");
            dt.Columns.Add("Nombres");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Régimen");
            dt.Columns.Add("Condición");
            dt.Columns.Add("Situación");
            dt.Columns.Add("Cod. Archivador");
            dt.Columns.Add("Estado");

            foreach (var item in users)
            {
                dt.Rows.Add(item.userName, item.paternalSurname, item.maternalSurname, item.name, item.dni , item.regimen , item.condition , item.category , item.physicalFilerCode , item.status);
            }
            dt.AcceptChanges();
            string fileName = "reporte-trabajadores.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }


        /// <summary>
        /// Obtiene un excel con el template de subida de usuarios en excel
        /// </summary>
        /// <returns></returns>
        [HttpGet("usuarios/excel-template")]
        public async Task<IActionResult> GetUserExcelTemplate()
        {
            var userDt = GetUserDatatable();
            var regimenDt = await GetRegimenDatatable();
            var categoryDt = await GetCategoryDatatable();
            var conditionDt = await GetConditionDatatable();
            var academicDepartmentDt = await GetAcademicDepartmentsDatatable();
            var teacherDedicationDt = await GetTeacherDedicationDatatable();
            var userStateDt = GetUserStatesDatatable();
            var sexDt = GetSexDatatable();


            string fileName = "template.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(userDt);
                wb.Worksheets.Add(userStateDt);
                wb.Worksheets.Add(sexDt);
                wb.Worksheets.Add(regimenDt);
                wb.Worksheets.Add(categoryDt);
                wb.Worksheets.Add(conditionDt);
                wb.Worksheets.Add(academicDepartmentDt);
                wb.Worksheets.Add(teacherDedicationDt);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Sube usuarios al sistema leyendo un formato excel
        /// </summary>
        /// <param name="format">Archivo excel</param>
        /// <returns></returns>
        [HttpPost("usuarios/carga-excel")]
        public async Task<IActionResult> UploadUserExcel(IFormFile format)
        {
            var roleTeacher = await _context.Roles
                .Where(x => x.Name == ConstantHelpers.ROLES.TEACHERS)
                .FirstOrDefaultAsync();

            if (roleTeacher == null)
                return BadRequest("No existe el rol de docente");

            var regimens = await _context.WorkerLaborRegimes
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .ToListAsync();

            var conditions = await _context.WorkerLaborConditions
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    x.Id,
                    Regimen = x.WorkerLaborRegime.Name,
                    RegimenId = x.WorkerLaborRegimeId,
                    x.Name
                })
                .ToListAsync();

            var categories = await _context.WorkerLaborCategories
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new 
                {
                    x.Id,
                    Regimen = x.WorkerLaborRegime.Name,
                    RegimenId = x.WorkerLaborRegimeId,
                    x.Name
                })
                .ToListAsync();

            var dedications = await _context.TeacherDedication
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    x.Id,
                    Regimen = x.WorkerLaborRegime.Name,
                    RegimenId = x.WorkerLaborRegimeId,
                    x.Name
                })
                .ToListAsync();

            var academicDepartments = await _context.AcademicDepartments
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    x.Id,
                    Faculty = x.Faculty.Name,
                    x.Name
                })
                .ToListAsync();

            var usersScale = new List<UserScaleViewModel>();
            var errors = new List<string>();
            try
            {
                using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;
                    int currentRow = 1;

                    foreach (Sheet s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                        foreach (Row row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            currentRow++;
                            var cells = row.Elements<Cell>();

                            if (cells.Count() < 13)
                            {
                                errors.Add($"La fila {currentRow} tiene menos de 13 columnas de dato");
                                continue;
                            }

                            var userscale = new UserScaleViewModel();

                            string actionString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            string stateValue = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                            if (ConstantHelpers.USER_STATES.VALUES.ContainsValue(stateValue))
                            {
                                var stateKey = ConstantHelpers.USER_STATES.VALUES.FirstOrDefault(x => x.Value.ToUpper() == stateValue.ToUpper()).Key;                                
                                userscale.State = stateKey;
                                if (stateKey == ConstantHelpers.USER_STATES.INACTIVE)
                                {
                                    userscale.IsActive = false;
                                }
                                else
                                {
                                    userscale.IsActive = true;
                                }
                            }
                            else
                            {
                                return BadRequest($"Debe especificar los estados de los usuarios en base al template en el excel, en la fila {currentRow}");
                            }
                            userscale.Action = actionString;

                            //En crear, el usuario deberia estar en blanco ,por lo tanto el 2 seria el nombre y no el usuario
                            string userName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            string name = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                            string paternalSurName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                            string maternalSurName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                            string dni = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));

                            if (dni.Length != 8)
                            {
                                return BadRequest($"el formato para el DNI no es valido, en la fila {currentRow}");
                            }

                            userscale.UserName = userName;
                            userscale.Name = name;
                            userscale.PaternalSurName = paternalSurName;
                            userscale.MaternalSurName = maternalSurName;
                            userscale.Dni = dni;

                            string sexValue = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7));

                            if (ConstantHelpers.SEX.ABREV.ContainsValue(sexValue))
                            {
                                var sexKey = ConstantHelpers.SEX.ABREV.FirstOrDefault(x => x.Value.ToUpper() == sexValue.ToUpper()).Key;
                                userscale.Sex = sexKey;
                            }
                            else
                            {
                                return BadRequest($"Debe especificar el sexo de los usuarios en base al template en el excel, en la fila {currentRow}");
                            }

                            string email = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8));
                            string regimen = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9));
                            string condition = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10));
                            string category = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11));
                            string isTeacher = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(12));

                            userscale.Email = email;

                            var workerRegimen = regimens.Where(x => x.Name.ToUpper() == regimen.ToUpper()).FirstOrDefault();
                            if (workerRegimen != null)
                            {
                                userscale.LaborRegimeId = workerRegimen.Id;

                                var workerCodition = conditions.Where(x => x.Name.ToUpper() == condition.ToUpper() && x.RegimenId == workerRegimen.Id).FirstOrDefault();
                                if (workerCodition != null)
                                {
                                    userscale.LaborConditionId = workerCodition.Id;
                                }
                                else
                                {
                                    return BadRequest($"No se encontro ninguna Condición con ese Nombre que este asociada al Régimen seleccionado, en la fila {currentRow}");
                                }

                                var workerCategory = categories.Where(x => x.Name.ToUpper() == category.ToUpper() && x.RegimenId == workerRegimen.Id).FirstOrDefault();
                                if (workerCategory != null)
                                {
                                    userscale.LaborCategoryId = workerCategory.Id;
                                }
                                else
                                {
                                    return BadRequest($"No se encontro ninguna Categoria con ese Nombre que este asociada al Régimen seleccionado, en la fila {currentRow}");
                                }

                                if (isTeacher.ToUpper() == "SI")
                                {
                                    string dedication = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(13));
                                    string academicDepartment = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(14));

                                    userscale.IsTeacher = true;
                                    var teacherDedication = dedications.Where(x => x.Name.ToUpper() == dedication.ToUpper() && x.RegimenId == workerRegimen.Id).FirstOrDefault();
                                    if (teacherDedication != null)
                                    {
                                        userscale.DedicationId = teacherDedication.Id;
                                    }
                                    else
                                    {
                                        return BadRequest($"No se encontro ninguna Dedicación con ese Nombre que este asociada al Régimen seleccionado, en la fila {currentRow}");
                                    }

                                    var teacherAcademicDepartment = academicDepartments.Where(x => x.Name.ToUpper() == academicDepartment.ToUpper()).FirstOrDefault();
                                    if (teacherAcademicDepartment != null)
                                    {
                                        userscale.AcademicDepartmentId = teacherAcademicDepartment.Id;
                                    }
                                    else
                                    {
                                        return BadRequest($"No se encontro ningun Departamento Academico con ese Nombre , en la fila {currentRow}");
                                    }

                                }
                                else if (isTeacher.ToUpper() == "NO")
                                {
                                    //ignoramos los otros campos de docente
                                    userscale.IsTeacher = false;
                                }
                                else
                                {
                                    return BadRequest($"Debe especificar SI es Profesor o NO, en la fila {currentRow}");
                                }

                            }
                            else
                            {
                                return BadRequest($"No se encontro ningún Régimen con ese Nombre, en la fila {currentRow}");
                            }

                            userscale.ExcelRow = currentRow;

                            //Agregamos el usuario a la lista
                            usersScale.Add(userscale);

                        }
                    }
                }
            }
            catch (Exception e)
            {
                return BadRequest("Documento inválido. Por favor valide el formato.");
            }

            if (errors.Count > 0) 
            {
                return BadRequest("");
            }

            var createdCount = 0;
            var updatedCount = 0;

            try
            {


                foreach (var item in usersScale)
                {
                    if (item.Action.ToUpper() == "CREAR")
                    {
                        var userExist = await _context.Users.IgnoreQueryFilters().AnyAsync(x => x.UserName.ToUpper() == item.UserName.ToUpper());

                        if (!userExist)
                        {
                            var user = new ApplicationUser
                            {
                                RelationId = "job-escal",
                                UserName = item.UserName,
                                NormalizedUserName = item.UserName.ToUpper(),
                                Name = item.Name,
                                PaternalSurname = item.PaternalSurName,
                                MaternalSurname = item.MaternalSurName,
                                EmailConfirmed = true,
                                FullName = $"{item.PaternalSurName} {item.MaternalSurName} {item.Name}",
                                Email = item.Email,
                                NormalizedEmail = item.Email.ToUpper(),
                                State = item.State,
                                IsActive = item.IsActive,
                                Sex = item.Sex,
                                Dni = item.Dni,
                                DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                                Document = item.Dni
                            };

                            var password = _userManager.PasswordHasher.HashPassword(user, user.Dni);

                            user.PasswordHash = password;

                            await _context.Users.AddAsync(user);


                            if (item.IsTeacher)
                            {
                                await _context.UserRoles.AddAsync(new ApplicationUserRole
                                {
                                    UserId = user.Id,
                                    RoleId = roleTeacher.Id
                                });

                                var teacher = new Teacher
                                {
                                    UserId = user.Id,
                                    AcademicDepartmentId = item.AcademicDepartmentId,
                                    TeacherDedicationId = item.DedicationId,
                                    Status = ConstantHelpers.STATES.ACTIVE
                                };

                                await _context.Teachers.AddAsync(teacher);
                            }

                            var workerlaborInformation = new WorkerLaborInformation
                            {
                                UserId = user.Id,
                                WorkerLaborRegimeId = item.LaborRegimeId,
                                WorkerLaborConditionId = item.LaborConditionId,
                                WorkerLaborCategoryId = item.LaborCategoryId,
                            };

                            await _context.WorkerLaborInformation.AddAsync(workerlaborInformation);
                            createdCount++;
                        }
                        else
                        {
                            errors.Add($"No se ha podido crear el usuario de la Fila {item.ExcelRow}, debido que ya existe uno con ese Usuario en la BD");
                        }
                    }
                    else if (item.Action.ToUpper() == "ACTUALIZAR")
                    {
                        var user = await _context.Users.IgnoreQueryFilters().Where(x => x.UserName.ToUpper() == item.UserName.ToUpper()).FirstOrDefaultAsync();

                        if (user != null)
                        {
                            user.Name = item.Name;
                            user.PaternalSurname = item.PaternalSurName;
                            user.MaternalSurname = item.MaternalSurName;
                            user.FullName = $"{item.PaternalSurName} {item.MaternalSurName}, {item.Name}";
                            user.Email = item.Email;
                            user.NormalizedEmail = item.Email.ToUpper();
                            user.State = item.State;
                            user.IsActive = item.IsActive;
                            user.Sex = item.Sex;
                            user.Dni = item.Dni;

                            var workerlaborInformationDb = await _context.WorkerLaborInformation.Where(x => x.UserId == user.Id).FirstOrDefaultAsync();

                            if (workerlaborInformationDb == null)
                            {
                                var workerlaborInformation = new WorkerLaborInformation
                                {
                                    UserId = user.Id,
                                    WorkerLaborRegimeId = item.LaborRegimeId,
                                    WorkerLaborConditionId = item.LaborConditionId,
                                    WorkerLaborCategoryId = item.LaborCategoryId,
                                };

                                await _context.WorkerLaborInformation.AddAsync(workerlaborInformation);
                            }
                            else
                            {
                                workerlaborInformationDb.WorkerLaborRegimeId = item.LaborRegimeId;
                                workerlaborInformationDb.WorkerLaborConditionId = item.LaborConditionId;
                                workerlaborInformationDb.WorkerLaborCategoryId = item.LaborCategoryId;
                            }

                            var hasTeacherRole = await _context.UserRoles
                                .AnyAsync(x => x.UserId == user.Id && x.Role.Name == ConstantHelpers.ROLES.TEACHERS);

                            if (item.IsTeacher)
                            {
                                if (!hasTeacherRole) //Segun Excel es profesor, pero no tiene el rol, agregarlo
                                {
                                    await _context.UserRoles.AddAsync(new ApplicationUserRole
                                    {
                                        UserId = user.Id,
                                        RoleId = roleTeacher.Id
                                    });
                                }

                                var teacherDb = await _context.Teachers.IgnoreQueryFilters().Where(x => x.UserId == user.Id).FirstOrDefaultAsync();

                                if (teacherDb == null) //Segun Excel es profesor, pero no tiene Teacher
                                {
                                    var teacher = new Teacher
                                    {
                                        UserId = user.Id,
                                        AcademicDepartmentId = item.AcademicDepartmentId,
                                        TeacherDedicationId = item.DedicationId,
                                        Status = ConstantHelpers.STATES.ACTIVE
                                    };

                                    await _context.Teachers.AddAsync(teacher);
                                }
                                else
                                {
                                    teacherDb.AcademicDepartmentId = item.AcademicDepartmentId;
                                    teacherDb.TeacherDedicationId = item.DedicationId;
                                    teacherDb.Status = ConstantHelpers.STATES.ACTIVE;
                                }
                            }

                            updatedCount++;

                        }
                        else
                        {
                            errors.Add($"No se ha podido actualizar el usuario de la Fila {item.ExcelRow}, debido que no existe ningun usuario con el UserName especificado");
                        }
                    }
                    else
                    {
                        errors.Add($"No se ha especificado la Accion en la Fila {item.ExcelRow}, Debe escribir CREAR o ACTUALIZAR");
                    }
                }

                if (createdCount + updatedCount > 0)
                {
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception e)
            {
                return BadRequest($"Error: {e}");
            }

            return Ok(new { 
                mensaje = $"Se crearon {createdCount} nuevos registros , se editaron {updatedCount} registros",
                errores = errors
            });
        }
    }
}
