// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Degree;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ImportGraduatesViewModels;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.UploadGraduatesViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/importar-egresados")]
    public class ImportGraduatesController : BaseController
    {
        protected readonly AkdemicContext _context;
        private readonly IConfigurationService _configurationService;
        private readonly IDataTablesService _dataTablesService;

        public ImportGraduatesController(
            AkdemicContext context,
            IConfigurationService configurationService,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager
        ) : base(userManager)
        {
            _context = context;
            _configurationService = configurationService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("formato-excel")]
        public IActionResult GetExcelFormat()
        {
            var dt = new DataTable();
            //Datos de alumno
            dt.Columns.Add("Cod. Matricula");
            dt.Columns.Add("Cod. Facultad");
            dt.Columns.Add("Cod. Escuela");
            dt.Columns.Add("Cod. Sede de Escuela");
            dt.Columns.Add("Ponderado General");
            dt.Columns.Add("Cod. Semestre Ingreso");
            dt.Columns.Add("Cod. Semestre Egreso");
            dt.Columns.Add("Num. Documento");
            dt.Columns.Add("Apellido Paterno");
            dt.Columns.Add("Apellido Materno");
            dt.Columns.Add("Nombres");
            dt.Columns.Add("Cod. AlumnoSira");
            dt.Columns.Add("Sexo (1 = Masculino, 2 = Femenino)");
            dt.Columns.Add("Estado Civil(0 = Soltero, 1 = Casado, 2 = Viudo, 3 = Conviviente, 4 = Divorciado, 5 = Separado)");
            dt.Columns.Add("Fecha Nacimiento(dd/mm/aaaa)");
            //dt.Columns.Add("Ubigeo");
            dt.Columns.Add("Dirección");
            dt.Columns.Add("Departamento");
            dt.Columns.Add("Provincia");
            dt.Columns.Add("Distrito");
            dt.Columns.Add("Telefono");
            dt.Columns.Add("Email");
            dt.Columns.Add("Fecha Egreso(dd/mm/aaaa)");
            dt.Columns.Add("Estado (14 = Bachiller, 15 = Titulado, 6 = Egresado)");
            dt.Columns.Add("Creditos Aprobados");
            dt.Columns.Add("Semestres Matriculados");
            dt.Columns.Add("Años Estudiados");
            dt.Columns.Add("Modalidad de admision");

            dt.AcceptChanges();

            dt.TableName = "Egresados";

            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                var worksheet = wb.Worksheets.Add(dt);

                worksheet.Columns().AdjustToContents();
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"FormatoCargarEgresados.xlsx");
                }
            }
        }

        [HttpGet("estudiantes/datatable/get")]
        public async Task<IActionResult> GetStudentDatatable(string searchValue = null) 
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            Expression<Func<AKDEMIC.ENTITIES.Models.Generals.Student, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.User.Dni; break;
                case "1":
                    orderByPredicate = (x) => x.User.PaternalSurname; break;
                case "2":
                    orderByPredicate = (x) => x.User.MaternalSurname; break;
                case "3":
                    orderByPredicate = (x) => x.User.Name; break;
                case "4":
                    orderByPredicate = (x) => x.User.UserName; break;
            }

            var query = _context.Students.AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.User.Dni.ToUpper().Contains(searchValue.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.User.Dni,
                    x.User.UserName,
                    x.User.Name,
                    x.User.PaternalSurname,
                    x.User.MaternalSurname,
                    AdmissionTerm = x.AdmissionTermId == null ? "" : x.AdmissionTerm.Name,
                    GraduationTerm = x.GraduationTermId == null ? "" : x.GraduationTerm.Name,
                    x.User.PhoneNumber
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpPost("subir")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            if (file == null)
            {
                return BadRequest("Sucedio un error");
            }

            //Its safer if you use d/M/yyyy for the format, since that will handle both single digit and double
            //digits day/month. But that really depends if you are expecting single/double digit values
            //Valid Examples:
            // 24/01/2013
            // 24/1/2013
            // 4/12/2013
            // 04/12/2013
            string dateFormat = "d/M/yyyy";

            //Para comparar las tildes en los departamentos provincias distritos
            CompareInfo comp = CultureInfo.InvariantCulture.CompareInfo;
            comp = CompareInfo.GetCompareInfo("es-ES");
            CompareOptions copt = CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreCase | CompareOptions.IgnoreSymbols;

            var universityCode = await _configurationService.GetByKey(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_GRADE_CODE);

            var roleStudent = await _context.Roles
                .Where(x => x.Name == ConstantHelpers.ROLES.STUDENTS)
                .FirstOrDefaultAsync();

            if (roleStudent == null)
                return BadRequest("Sucedio un error");

            //Data para comparar
            var faculties = await _context.Faculties
                .Select(x => new
                {
                    x.Id,
                    x.RelationId,
                    x.Code,
                    x.Name
                })
                .ToListAsync();

            var careers = await _context.Careers
                .Select(x => new
                {
                    x.Id,
                    x.RelationId,
                    x.Code,
                    x.Name,
                    x.FacultyId,
                    FacultyCode = x.Faculty.Code
                })
                .ToListAsync();

            var terms = await _context.Terms
                .Select(x => new
                {
                    x.Id,
                    x.RelationId,
                    x.Year,
                    x.Number,
                    x.Name
                })
                .ToListAsync();

            var campuses = await _context.Campuses
                .Select(x => new
                {
                    x.Id,
                    x.RelationId,
                    x.Code,
                    x.Name
                })
                .ToListAsync();

            var departments = await _context.Departments
                .Select(x => new
                {
                    x.Id,
                    x.RelationId,
                    x.Code,
                    x.Name
                })
                .ToListAsync();

            var provinces = await _context.Provinces
                .Select(x => new
                {
                    x.Id,
                    x.RelationId,
                    x.Code,
                    x.Name,
                    x.DepartmentId,
                    DepartmentCode = x.Department.Code
                })
                .ToListAsync();

            var districts = await _context.Districts
                .Select(x => new
                {
                    x.Id,
                    x.RelationId,
                    x.Code,
                    x.Name,
                    x.ProvinceId,
                    ProvinceCode = x.Province.Code
                })
                .ToListAsync();

            var admissionTypes = await _context.AdmissionTypes
                .Select(x => new
                {
                    x.Id,
                    x.RelationId,
                    x.Name
                })
                .ToListAsync();

            //var curriculums = await _context.Curriculums
            //    .Select(x => new
            //    {
            //        x.Id,
            //        x.RelationId,
            //        x.Code,
            //        x.Name,
            //        x.CareerId,
            //        x.Year
            //    })
            //    .ToListAsync();

            #region Dummy Datos
            //var admissionType = await _context.AdmissionTypes
            //    .Where(x => x.RelationId == "DUMYAT-NA")
            //    .FirstOrDefaultAsync();

            //if (admissionType == null)
            //{
            //    admissionType = new AdmissionType
            //    {
            //        Abbreviation = "NA",
            //        RelationId = "DUMYAT-NA",
            //        Name = "N/A",
            //        Type = ConstantHelpers.ADMISSION_MODE.NONE,
            //        Resolution = "Res. Dummy"
            //    };

            //    await _context.AdmissionTypes.AddAsync(admissionType);
            //    await _context.SaveChangesAsync();
            //}

            var dummyCareer = careers.FirstOrDefault();

            if (dummyCareer == null)
            {
                return BadRequest("No existen escuelas");
            }

            var curriculum = await _context.Curriculums
                .Where(x => x.RelationId == "DUMYCU-NA")
                .FirstOrDefaultAsync();

            if (curriculum == null)
            {
                curriculum = new ENTITIES.Models.Enrollment.Curriculum
                {
                    RelationId = "DUMYCU-NA",
                    Code = "NA",
                    CareerId = dummyCareer.Id,
                    ValidityStart = DateTime.UtcNow,
                    Year = (DateTime.UtcNow).Year
                };

                await _context.Curriculums.AddAsync(curriculum);
                await _context.SaveChangesAsync();
            }
            #endregion

            var users = await _context.Users
                .IgnoreQueryFilters()
                .Select(x => new 
                {
                    x.Id,
                    x.UserName,
                    x.NormalizedUserName
                })
                .ToListAsync();

            var excelData = new List<StudentGraduatedExcelViewModel>();
            var errors = new List<UploadGraduateErrors>();
            var countRows = 0;

            using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;

                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                        continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var rowIndex = row.RowIndex;

                        var cells = row.Elements<Cell>();
                        if (cells.Count() != 27)
                        {
                            continue;
                        }
                        else
                        {
                            var username = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            var facultyCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                            var careerCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            var campusCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                            var averageWeightedString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                            var admissionTermName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                            var graduationTermName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));
                            var dni = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7));
                            var paternal = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8));
                            var maternal = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9));
                            var name = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10));
                            var userweb = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11));
                            var sexString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(12));
                            var civilStatusString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(13));
                            var birthDateString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(14));
                            var address = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(15));
                            var departmentName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(16));
                            var provinceName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(17));
                            var districtName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(18));
                            var phoneNumber = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(19));
                            var email = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(20));
                            var graduationDateString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(21));
                            var studentStateString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(22));
                            var approvedCreditsString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(23));
                            var enrolledSemesterString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(24));
                            var yearStudiedString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(25));
                            var admissionTypeName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(26));

                            excelData.Add(new StudentGraduatedExcelViewModel
                            {
                                UserName = username,
                                FacultyCode = facultyCode,
                                CareerCode = careerCode,
                                CampusCode = campusCode,
                                AverageWeighted = averageWeightedString,
                                AdmissionTermName = admissionTermName,
                                GraduationTermName = graduationTermName,
                                Dni = dni,
                                PaternalSurName = paternal,
                                MaternalSurName = maternal,
                                Name = name,
                                UserWeb = userweb,
                                Sex = sexString,
                                CivilStatus = civilStatusString,
                                BirthDate = birthDateString,
                                Address = address,
                                DepartmentName = departmentName,
                                ProvinceName = provinceName,
                                DistrictName = districtName,
                                PhoneNumber = phoneNumber,
                                Email = email,
                                GraduationDate = graduationDateString,
                                StudentState = studentStateString,
                                ApprovedCredits = approvedCreditsString,
                                EnrolledSemester = enrolledSemesterString,
                                YearStudied = yearStudiedString,
                                AdmissionTypeName = admissionTypeName,
                                RowIndex = rowIndex.ToString()
                            });
                        }
                    }
                }           
            }

            var excelDistictUserName = excelData.Select(x => x.UserName).Distinct().ToList();

            if (excelDistictUserName.Count != excelData.Count)
            {
                return BadRequest("Revise su excel por CodMatriculas duplicados, no pueden existir usuarios duplicados");
            }

            for (int i = 0; i < excelData.Count; i++)
            {
                #region Validacion de vacios
                if (string.IsNullOrEmpty(excelData[i].UserName))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Cod.Matricula no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].UserName = excelData[i].UserName.Trim();

                if (string.IsNullOrEmpty(excelData[i].FacultyCode))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Cod.Facultad no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].FacultyCode = excelData[i].FacultyCode.Trim();

                if (string.IsNullOrEmpty(excelData[i].CareerCode))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Cod.Escuela no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].CareerCode = excelData[i].CareerCode.Trim();

                if (string.IsNullOrEmpty(excelData[i].CampusCode))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Cod.Sede de Escuela no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].CampusCode = excelData[i].CampusCode.Trim();


                if (string.IsNullOrEmpty(excelData[i].AverageWeighted))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Ponderado General no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].AverageWeighted = excelData[i].AverageWeighted.Trim();

                if (string.IsNullOrEmpty(excelData[i].AdmissionTermName))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Cod. Semestre Ingreso no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].AdmissionTermName = excelData[i].AdmissionTermName.Trim();

                if (string.IsNullOrEmpty(excelData[i].GraduationTermName))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Cod.Semestre Egreso no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].GraduationTermName = excelData[i].GraduationTermName.Trim();

                if (string.IsNullOrEmpty(excelData[i].Dni))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Num. Documento no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].Dni = excelData[i].Dni.Trim();

                if (string.IsNullOrEmpty(excelData[i].PaternalSurName))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Apellido Paterno no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].PaternalSurName = excelData[i].PaternalSurName.Trim();

                if (string.IsNullOrEmpty(excelData[i].MaternalSurName))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Apellido Materno no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].MaternalSurName = excelData[i].MaternalSurName.Trim();

                if (string.IsNullOrEmpty(excelData[i].Name))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Nombres no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].Name = excelData[i].Name.Trim();

                if (string.IsNullOrEmpty(excelData[i].UserWeb))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Cod. AlumnoSira no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].UserWeb = excelData[i].UserWeb.Trim();

                if (string.IsNullOrEmpty(excelData[i].Sex))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Sexo no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].Sex = excelData[i].Sex.Trim();


                if (string.IsNullOrEmpty(excelData[i].CivilStatus))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Estado Civil no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].CivilStatus = excelData[i].CivilStatus.Trim();

                if (string.IsNullOrEmpty(excelData[i].BirthDate))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Fecha Nacimiento no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].BirthDate = excelData[i].BirthDate.Trim();

                if (string.IsNullOrEmpty(excelData[i].Address))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Dirección no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].Address = excelData[i].Address.Trim();

                if (string.IsNullOrEmpty(excelData[i].DepartmentName))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Departamento no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].DepartmentName = excelData[i].DepartmentName.Trim();

                if (string.IsNullOrEmpty(excelData[i].ProvinceName))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Provincia no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].ProvinceName = excelData[i].ProvinceName.Trim();

                if (string.IsNullOrEmpty(excelData[i].DistrictName))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Distrito no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].DistrictName = excelData[i].DistrictName.Trim();


                if (string.IsNullOrEmpty(excelData[i].PhoneNumber))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Teléfono no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].PhoneNumber = excelData[i].PhoneNumber.Trim();

                if (string.IsNullOrEmpty(excelData[i].Email))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Email no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].Email = excelData[i].Email.Trim();

                if (string.IsNullOrEmpty(excelData[i].GraduationDate))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Fecha Egreso no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].GraduationDate = excelData[i].GraduationDate.Trim();

                if (string.IsNullOrEmpty(excelData[i].StudentState))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Estado no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].StudentState = excelData[i].StudentState.Trim();

                if (string.IsNullOrEmpty(excelData[i].ApprovedCredits))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Creditos Aprobados no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].ApprovedCredits = excelData[i].ApprovedCredits.Trim();

                if (string.IsNullOrEmpty(excelData[i].EnrolledSemester))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Semestres Matriculados no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].EnrolledSemester = excelData[i].EnrolledSemester.Trim();

                if (string.IsNullOrEmpty(excelData[i].YearStudied))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Años Estudiados no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].YearStudied = excelData[i].YearStudied.Trim();

                if (string.IsNullOrEmpty(excelData[i].AdmissionTypeName))
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El campo Modalidad de admision no puede estar vacio",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }
                excelData[i].AdmissionTypeName = excelData[i].AdmissionTypeName.Trim();

                #endregion

                bool isValid = false;

                int sex = 0;
                isValid = int.TryParse(excelData[i].Sex, out sex);
                if (!isValid)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El sexo indicado no ha podido ser parseado - valor {excelData[i].Sex}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                byte civilStatus = 0;
                isValid = byte.TryParse(excelData[i].CivilStatus, out civilStatus);
                if (!isValid)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El estado civil indicado no ha podido ser parseado - valor {excelData[i].CivilStatus}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                DateTime birthDate = DateTime.UtcNow;
                isValid = DateTime.TryParseExact(excelData[i].BirthDate, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate);
                if (!isValid)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El cumpleaños indicado no ha podido ser parseado - valor {excelData[i].BirthDate}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                DateTime graduationDate = DateTime.UtcNow;
                isValid = DateTime.TryParseExact(excelData[i].GraduationDate, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out graduationDate);
                if (!isValid)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"La fecha de Graduación indicado no ha podido ser parseado - valor {excelData[i].GraduationDate}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                int studentState = 0;
                isValid = int.TryParse(excelData[i].StudentState, out studentState);
                if (!isValid)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El estado del estudiante no ha podido ser parseado - valor {excelData[i].StudentState}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                int enrolledSemester = 0;
                isValid = int.TryParse(excelData[i].EnrolledSemester, out enrolledSemester);
                if (!isValid)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"La cantidad de semestres matriculados no ha podido ser parseado - valor {excelData[i].EnrolledSemester}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                int yearStudied = 0;
                isValid = int.TryParse(excelData[i].YearStudied, out yearStudied);
                if (!isValid)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"La cantidad de años estudiados no ha podido ser parseado - valor {excelData[i].YearStudied}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                decimal approvedCredits = 0.0M;
                isValid = decimal.TryParse(excelData[i].ApprovedCredits, out approvedCredits);
                if (!isValid)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El credito aprobado no ha podido ser parseado - valor {excelData[i].ApprovedCredits}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                decimal averageWeighted = 0.0M;
                isValid = decimal.TryParse(excelData[i].AverageWeighted, out averageWeighted);
                if (!isValid)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El ponderado general no ha podido ser parseado - valor {excelData[i].AverageWeighted}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                if (studentState != ConstantHelpers.Student.States.BACHELOR &&
                    studentState != ConstantHelpers.Student.States.QUALIFIED &&
                    studentState != ConstantHelpers.Student.States.GRADUATED)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"El estado del estudiante no se encuentra dentro de las opciones - valor {studentState}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                //Todo validaciones para el estudiante y sus campos
                var faculty = faculties.Where(x => x.Code == excelData[i].FacultyCode).FirstOrDefault();
                if (faculty == null)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"No se ha encontrado la facultad indicada - valor {excelData[i].FacultyCode}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                var career = careers.Where(x => x.Code == excelData[i].CareerCode).FirstOrDefault();
                if (career == null)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"No se ha encontrado la escuela profesional indicada - valor {excelData[i].CareerCode}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                var campus = campuses.Where(x => x.Code == excelData[i].CampusCode).FirstOrDefault();
                if (career == null)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"No se ha encontrado el campus indicado - valor {excelData[i].CampusCode}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                var admissionTerm = terms.Where(x => x.Name == excelData[i].AdmissionTermName).FirstOrDefault();
                if (admissionTerm == null)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"No se ha encontrado el periodo de admision - valor {excelData[i].AdmissionTermName}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                var graduationTerm = terms.Where(x => x.Name == excelData[i].GraduationTermName).FirstOrDefault();
                if (graduationTerm == null)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"No se ha encontrado el periodo de graduacion - valor {excelData[i].GraduationTermName}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                var department = departments.Where(x => comp.Compare(x.Name, excelData[i].DepartmentName, copt) == 0).FirstOrDefault();
                if (department == null)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"No se ha encontrado el departamento - valor {excelData[i].DepartmentName}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                var province = provinces.Where(x => comp.Compare(x.Name, excelData[i].ProvinceName, copt) == 0 && x.DepartmentId == department.Id).FirstOrDefault();
                if (province == null)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"No se ha encontrado la provincia - valor {excelData[i].ProvinceName}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                var district = districts.Where(x => comp.Compare(x.Name, excelData[i].DistrictName, copt) == 0 && x.ProvinceId == province.Id).FirstOrDefault();
                if (district == null)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"No se ha encontrado el distrito - valor {excelData[i].DistrictName}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                var admissionType = admissionTypes.Where(x => x.Name == excelData[i].AdmissionTypeName).FirstOrDefault();
                if (admissionType == null)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"No se ha encontrado el tipo de admission - valor {excelData[i].AdmissionTypeName}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }


                var user = users
                    .Where(x => x.UserName == excelData[i].UserName)
                    .FirstOrDefault();

                if (user != null)
                {
                    errors.Add(new UploadGraduateErrors
                    {
                        CareerName = excelData[i].CareerCode,
                        FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                        UserName = excelData[i].UserName,
                        Error = $"Se ha encontrado un usuario con el mismo código de matricula - valor {excelData[i].UserName}",
                        IndexRow = excelData[i].RowIndex
                    });
                    continue;
                }

                var applicationUser = new ApplicationUser
                {
                    RelationId = "uploadgjob",
                    UserName = excelData[i].UserName,
                    UserWeb = excelData[i].UserWeb,
                    NormalizedUserName = excelData[i].UserName.ToUpper(),
                    Name = excelData[i].Name,
                    PaternalSurname = excelData[i].PaternalSurName,
                    MaternalSurname = excelData[i].MaternalSurName,
                    FullName = $"{excelData[i].PaternalSurName} {excelData[i].MaternalSurName} {excelData[i].Name}",
                    Email = excelData[i].Email,
                    NormalizedEmail = excelData[i].Email.ToUpper(),
                    EmailConfirmed = true,
                    State = ConstantHelpers.USER_STATES.ACTIVE,
                    Type = ConstantHelpers.USER_TYPES.STUDENT,
                    IsActive = true,
                    CivilStatus = civilStatus,
                    Sex = sex,
                    Dni = excelData[i].Dni,
                    DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                    Document = excelData[i].Dni,
                    Address = excelData[i].Address,
                    PhoneNumber = excelData[i].PhoneNumber,
                    BirthDate = birthDate,
                    DepartmentId = department.Id,
                    ProvinceId = province.Id,
                    DistrictId = district.Id
                };

                var password = _userManager.PasswordHasher.HashPassword(applicationUser, applicationUser.Dni);

                applicationUser.PasswordHash = password;

                var userRole = new ApplicationUserRole
                {
                    UserId = applicationUser.Id,
                    RoleId = roleStudent.Id
                };


                var student = new AKDEMIC.ENTITIES.Models.Generals.Student
                {
                    RelationId = "uploadgjob",
                    UserId = applicationUser.Id,
                    CareerId = career.Id,
                    CurriculumId = curriculum.Id,
                    CampusId = campus.Id,
                    AdmissionTermId = admissionTerm.Id,
                    AdmissionTypeId = admissionType.Id,
                    GraduationTermId = graduationTerm.Id,
                    Status = studentState
                };

                await _context.Users.AddAsync(applicationUser);
                await _context.UserRoles.AddAsync(userRole);
                await _context.Students.AddAsync(student);

                if (student.Status == ConstantHelpers.Student.States.GRADUATED)
                {
                    var intranetGradeReport = new GradeReport
                    {
                        RelationId = "uploadgjob",
                        StudentId = student.Id,
                        Date = DateTime.UtcNow.Date,
                        Year = DateTime.UtcNow.Year,
                        SemesterStudied = enrolledSemester,
                        YearsStudied = yearStudied,
                        GraduationDate = graduationDate,
                        Credits = approvedCredits,
                        PromotionGrade = averageWeighted,
                        GradeType = ConstantHelpers.GRADE_INFORM.DegreeType.BACHELOR
                    };
                    await _context.GradeReports.AddAsync(intranetGradeReport);
                }
                else if (student.Status == ConstantHelpers.Student.States.BACHELOR || student.Status == ConstantHelpers.Student.States.QUALIFIED)
                {
                    var registryPattern = new RegistryPattern
                    {
                        RelationId = "uploadgjob",
                        GradeType = student.Status == ConstantHelpers.Student.States.BACHELOR ?
                            ConstantHelpers.GRADE_INFORM.DegreeType.BACHELOR : ConstantHelpers.GRADE_INFORM.DegreeType.PROFESIONAL_TITLE,
                        GradeAbbreviation = student.Status == ConstantHelpers.Student.States.BACHELOR ?
                            "B" : "T",
                        GraduationDate = graduationDate,
                        UniversityCode = universityCode != null ? universityCode.Value : "0000",
                        Credits = approvedCredits,
                        DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                        AcademicProgram = career.Name,
                        BussinesSocialReason = GeneralHelpers.GetInstitutionName(),
                        StudentId = student.Id
                    };

                    await _context.RegistryPatterns.AddAsync(registryPattern);
                }

                countRows++;
            }

            try
            {
                if (countRows > 0)
                {
                    await _context.SaveChangesAsync();
                }
                var result = new UploadGraduateErrorTemplate();
                result.ErrorList = errors;
                result.UploadRows = countRows;
                return Ok(result);

            }
            catch (Exception e)
            {
                return BadRequest("Por favor valide el formato.");
            }
        }
    }
}
