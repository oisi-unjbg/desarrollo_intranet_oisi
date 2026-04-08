// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Degree;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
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
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/subida-de-egresados")]
    public class UploadGraduatesController : BaseController
    {
        protected readonly AkdemicContext _context;
        private readonly IConfigurationService _configurationService;

        public UploadGraduatesController(
            AkdemicContext context,
            IConfigurationService configurationService,
            UserManager<ApplicationUser> userManager
        ) :base(userManager)
        {
            _context = context;
            _configurationService = configurationService;
        }
        /// <summary>
        /// Vista inicial para subir egresados
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Método para cargar un excel con los datos de las asistencias de los docentes
        /// </summary>
        /// <param name="file">Archivo EXCEL</param>
        /// <param name="formatType">Número del formato</param>
        /// <returns></returns>
        [HttpPost("subir")]
        public async Task<IActionResult> UploadExcel(IFormFile file, byte formatType)
        {
            if (file == null)
            {
                return BadRequest("Sucedio un error");
            }

            switch (formatType)
            {
                case ConstantHelpers.GRADUATED_UPLOAD.FORMAT.GENERAL:
                    return await ImportDataFromExcelGeneralFormat2(file);

                default:
                    return BadRequest("No se encontro el formato del archivo subido.");
            }
        }

        private async Task<IActionResult> ImportDataFromExcelGeneralFormat2(IFormFile file)
        {
            var universityCode = await _configurationService.GetByKey(CORE.Helpers.ConstantHelpers.Configuration.General.INSTITUTION_GRADE_CODE);

            var roleStudent = await _context.Roles
                .Where(x => x.Name == ConstantHelpers.ROLES.STUDENTS)
                .FirstOrDefaultAsync();

            if (roleStudent == null)
                return BadRequest("Sucedio un error");

            //Its safer if you use d/M/yyyy for the format, since that will handle both single digit and double
            //digits day/month. But that really depends if you are expecting single/double digit values
            //Valid Examples:
            // 24/01/2013
            // 24/1/2013
            // 4/12/2013
            // 04/12/2013
            string dateFormat = "d/M/yyyy";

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
            var admissionType = await _context.AdmissionTypes
                .Where(x => x.RelationId == "DUMYAT-NA")
                .FirstOrDefaultAsync();

            if (admissionType == null)
            {
                admissionType = new AdmissionType
                {
                    Abbreviation = "NA",
                    RelationId = "DUMYAT-NA",
                    Name = "N/A",
                    Type = ConstantHelpers.ADMISSION_MODE.NONE,
                    Resolution = "Res. Dummy"
                };

                await _context.AdmissionTypes.AddAsync(admissionType);
                await _context.SaveChangesAsync();
            }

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


            var errors = new List<UploadGraduateErrors>();
            var countRows = 0;
            try
            {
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
                            if (cells.Count() != 26)
                            {
                                continue;
                            }
                            else
                            {
                                var username = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0)).Trim();
                                var facultyCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1)).Trim();
                                var careerCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2)).Trim();
                                var campusCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3)).Trim();
                                var averageWeightedString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4)).Trim();
                                var admissionTermRelationId = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5)).Trim();
                                var graduationTermRelationId = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6)).Trim();
                                var dni = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7)).Trim();
                                var paternal = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8)).Trim();
                                var maternal = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9)).Trim();
                                var name = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10)).Trim();
                                var userweb = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11)).Trim();
                                var sexString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(12)).Trim();
                                var civilStatusString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(13)).Trim();
                                var birthDateString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(14)).Trim();
                                var address = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(15)).Trim();
                                var departmentName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(16)).Trim();
                                var provinceName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(17)).Trim();
                                var districtName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(18)).Trim();
                                var phoneNumber = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(19)).Trim();
                                var email = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(20)).Trim();
                                var graduationDateString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(21)).Trim();
                                var studentStateString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(22)).Trim();
                                var approvedCreditsString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(23)).Trim();
                                var enrolledSemesterString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(24)).Trim();
                                var yearStudiedString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(25)).Trim();

                                bool isValid = false;

                                int sex = 0;
                                isValid = int.TryParse(sexString, out sex);
                                if (!isValid)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"El sexo indicado no ha podido ser parseado - valor {sexString}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                byte civilStatus = 0;
                                isValid = byte.TryParse(civilStatusString, out civilStatus);
                                if (!isValid)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"El estado civil indicado no ha podido ser parseado - valor {civilStatusString}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                DateTime birthDate = DateTime.UtcNow;
                                isValid = DateTime.TryParseExact(birthDateString, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate);
                                if (!isValid)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"El cumpleaños indicado no ha podido ser parseado - valor {birthDateString}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                DateTime graduationDate = DateTime.UtcNow;
                                isValid = DateTime.TryParseExact(graduationDateString, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out graduationDate);
                                if (!isValid)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"La fecha de Graduación indicado no ha podido ser parseado - valor {graduationDateString}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                int studentState = 0;
                                isValid = int.TryParse(studentStateString, out studentState);
                                if (!isValid)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"El estado del estudiante no ha podido ser parseado - valor {studentStateString}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                int enrolledSemester = 0;
                                isValid = int.TryParse(enrolledSemesterString, out enrolledSemester);
                                if (!isValid)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"La cantidad de semestres matriculados no ha podido ser parseado - valor {enrolledSemesterString}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                int yearStudied = 0;
                                isValid = int.TryParse(yearStudiedString, out yearStudied);
                                if (!isValid)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"La cantidad de años estudiados no ha podido ser parseado - valor {yearStudiedString}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                decimal approvedCredits = 0.0M;
                                isValid = decimal.TryParse(approvedCreditsString, out approvedCredits);
                                if (!isValid)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"El credito aprobado no ha podido ser parseado - valor {approvedCreditsString}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                decimal averageWeighted = 0.0M;
                                isValid = decimal.TryParse(averageWeightedString, out averageWeighted);
                                if (!isValid)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"El ponderado general no ha podido ser parseado - valor {averageWeightedString}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                if (studentState != ConstantHelpers.Student.States.BACHELOR &&
                                    studentState != ConstantHelpers.Student.States.QUALIFIED &&
                                    studentState != ConstantHelpers.Student.States.GRADUATED)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"El estado del estudiante no se encuentra dentro de las opciones - valor {studentState}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                //Todo validaciones para el estudiante y sus campos
                                var faculty = faculties.Where(x => x.Code == facultyCode).FirstOrDefault();
                                if (faculty == null)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"No se ha encontrado la facultad indicada - valor {facultyCode}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                var career = careers.Where(x => x.Code == careerCode).FirstOrDefault();
                                if (career == null)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"No se ha encontrado la escuela profesional indicada - valor {careerCode}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                var campus = campuses.Where(x => x.Code == campusCode).FirstOrDefault();
                                if (career == null)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"No se ha encontrado el campus indicado - valor {campusCode}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                var admissionTerm = terms.Where(x => x.RelationId == admissionTermRelationId).FirstOrDefault();
                                if (admissionTerm == null)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"No se ha encontrado el periodo de admision - valor {admissionTermRelationId}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                var graduationTerm = terms.Where(x => x.RelationId == graduationTermRelationId).FirstOrDefault();
                                if (graduationTerm == null)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"No se ha encontrado el periodo de graduacion - valor {graduationTermRelationId}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                var department = departments.Where(x => x.Name == departmentName).FirstOrDefault();
                                if (department == null)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"No se ha encontrado el departamento - valor {departmentName}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                var province = provinces.Where(x => x.Name == provinceName).FirstOrDefault();
                                if (province == null)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"No se ha encontrado la provincia - valor {provinceName}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                var district = districts.Where(x => x.Name == districtName).FirstOrDefault();
                                if (district == null)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"No se ha encontrado el distrito - valor {districtName}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }


                                var user = await _context.Users
                                    .IgnoreQueryFilters()
                                    .Where(x => x.UserName == username)
                                    .FirstOrDefaultAsync();

                                if (user != null)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = careerCode,
                                        FullName = $"{paternal} {maternal} {name}",
                                        UserName = username,
                                        Error = $"Se ha encontrado un usuario con el mismo código de matricula - valor {username}",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                var applicationUser = new ApplicationUser
                                {
                                    RelationId = "uploadgjob",
                                    UserName = username,
                                    UserWeb = userweb,
                                    NormalizedUserName = username.ToUpper(),
                                    Name = name,
                                    PaternalSurname = paternal,
                                    MaternalSurname = maternal,
                                    FullName = $"{paternal} {maternal} {name}",
                                    Email = email,
                                    NormalizedEmail = email.ToUpper(),
                                    State = ConstantHelpers.USER_STATES.ACTIVE,
                                    IsActive = true,
                                    CivilStatus = civilStatus,
                                    Sex = sex,
                                    Dni = dni,
                                    DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                                    Document = dni,
                                    Address = address,
                                    PhoneNumber = phoneNumber,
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
                                    Status = studentState,
                                    CurrentAcademicYear = 10,
                                };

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

                                var academicSummary = new AcademicSummary
                                {
                                    CareerId = career.Id,
                                    StudentId = student.Id,
                                    TermId = graduationTerm.Id,
                                    ApprovedCredits = approvedCredits,
                                    Observations = "",
                                    StudentAcademicYear = 10,
                                    StudentStatus = student.Status,
                                    TermHasFinished = true,
                                    TotalCredits = approvedCredits,
                                    WeightedAverageCumulative = averageWeighted,
                                    WeightedAverageGrade = averageWeighted,
                                    CurriculumId = curriculum.Id
                                };
                                await _context.AcademicSummaries.AddAsync(academicSummary);
                                await _context.Users.AddAsync(applicationUser);
                                await _context.UserRoles.AddAsync(userRole);
                                await _context.Students.AddAsync(student);
                                countRows++;
                            }
                        }
                    }

                    if (countRows > 0)
                    {
                        await _context.SaveChangesAsync();
                    }
                    var result = new UploadGraduateErrorTemplate();
                    result.ErrorList = errors;
                    result.UploadRows = countRows;
                    return Ok(result);
                }

            }
            catch (Exception e)
            {
                return BadRequest("Por favor valide el formato.");
            }
        }


        [HttpGet("formato-excel")]
        public IActionResult GetExcelFormat(byte formatType)
        {
            var dt = new DataTable();
            switch (formatType)
            {
                case ConstantHelpers.GRADUATED_UPLOAD.FORMAT.GENERAL:
                    dt.TableName = "Egresados";
                    ExcelGeneralFormat(dt);
                    break;
                default:
                    return BadRequest("No se ha encontrado el formato seleccionado.");
            }

            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                var worksheet = wb.Worksheets.Add(dt);

                worksheet.Columns().AdjustToContents();
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Carga de Egresados - {ConstantHelpers.GRADUATED_UPLOAD.FORMAT.VALUES[formatType]}.xlsx");
                }
            }
        }

        protected static void ExcelGeneralFormat(DataTable dataTable)
        {
            //Datos de alumno
            dataTable.Columns.Add("Cod. Matricula");
            dataTable.Columns.Add("Cod. Facultad");
            dataTable.Columns.Add("Cod. Escuela");
            dataTable.Columns.Add("Cod. Sede de Escuela");
            dataTable.Columns.Add("Ponderado General");
            dataTable.Columns.Add("Cod. Semestre Ingreso");
            dataTable.Columns.Add("Cod. Semestre Egreso");
            dataTable.Columns.Add("Num. Documento");
            dataTable.Columns.Add("Apellido Paterno");
            dataTable.Columns.Add("Apellido Materno");
            dataTable.Columns.Add("Nombres");
            dataTable.Columns.Add("Cod. AlumnoSira");
            dataTable.Columns.Add("Sexo (1 = Masculino, 2 = Femenino)");
            dataTable.Columns.Add("Estado Civil(0 = Soltero, 1 = Casado, 2 = Viudo, 3 = Conviviente, 4 = Divorciado, 5 = Separado)");
            dataTable.Columns.Add("Fecha Nacimiento(dd/mm/aaaa)");
            //dataTable.Columns.Add("Ubigeo");
            dataTable.Columns.Add("Dirección");
            dataTable.Columns.Add("Departamento");
            dataTable.Columns.Add("Provincia");
            dataTable.Columns.Add("Distrito");
            dataTable.Columns.Add("Telefono");
            dataTable.Columns.Add("Email");
            dataTable.Columns.Add("Fecha Egreso(dd/mm/aaaa)");
            dataTable.Columns.Add("Estado (14 = Bachiller, 15 = Titulado, 6 = Egresado)");
            dataTable.Columns.Add("Creditos Aprobados");
            dataTable.Columns.Add("Semestres Matriculados");
            dataTable.Columns.Add("Años Estudiados");

            dataTable.AcceptChanges();
        }

        /// <summary>
        /// Actuaiza el periodo de graduacion de estudiantes mediante un archivo excel
        /// </summary>
        /// <param name="file">Archivo Excel</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("cargar")]
        public async Task<ActionResult> LoadArchive(IFormFile file)
        {
            var studentsUpdate = new List<AKDEMIC.ENTITIES.Models.Generals.Student>();
            //var errors = new List<UInt32>();
            var errors = new List<UploadGraduateErrors>();
            var countRows = 0;
            try
            {
                using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;

                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(4))
                        {
                            var rowIndex = row.RowIndex;

                            var cells = row.Elements<Cell>();
                            if (cells.Count() != 2)
                            {
                                continue;
                            }
                            else
                            {
                                var username = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0)).Trim();
                                var termname = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1)).Trim();
                                var termSubStrings = termname.Split("-");
                                var termYear = int.Parse(termSubStrings[0].Trim());
                                int termNumber;
                                var tryConvertToInteger = int.TryParse(termSubStrings[1], out termNumber);
                                if (!tryConvertToInteger)
                                {
                                    termNumber = ConstantHelpers.Term.RomanNumbers.ROMAN_NUMERALS_INVERT.ContainsKey(termSubStrings[1]) ? ConstantHelpers.Term.RomanNumbers.ROMAN_NUMERALS_INVERT[termSubStrings[1]] : 9999;
                                }

                                var student = await _context.Students.Include(x => x.Career).Include(x => x.User).Where(x => x.User.UserName == username).FirstOrDefaultAsync();

                                var term = await _context.Terms.Where(x => x.Name.Trim().ToLower() == termname.Trim().ToLower() || (x.Year == termYear && x.Number == termNumber.ToString())).FirstOrDefaultAsync();


                                if (student is null)
                                {
                                    continue;
                                }
                                if (term is null)
                                {
                                    continue;
                                }

                                if (student.Status == ConstantHelpers.Student.States.BACHELOR)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = student.Career.Name,
                                        FullName = student.User.FullName,
                                        UserName = student.User.UserName,
                                        Error = $"El estudiante se encuentra con el estado de bachiller",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                if (student.Status == ConstantHelpers.Student.States.QUALIFIED)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = student.Career.Name,
                                        FullName = student.User.FullName,
                                        UserName = student.User.UserName,
                                        Error = $"El estudiante se encuentra con el estado de titulado",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                if (student.Status == ConstantHelpers.Student.States.GRADUATED)
                                {
                                    errors.Add(new UploadGraduateErrors
                                    {
                                        CareerName = student.Career.Name,
                                        FullName = student.User.FullName,
                                        UserName = student.User.UserName,
                                        Error = $"El estudiante se encuentra con el estado de egresado",
                                        IndexRow = rowIndex.ToString()
                                    });
                                    continue;
                                }

                                student.Status = ConstantHelpers.Student.States.GRADUATED;
                                student.GraduationTermId = term.Id;
                                studentsUpdate.Add(student);
                                countRows++;
                            }
                        }
                    }
                    await _context.SaveChangesAsync();
                    var result = new UploadGraduateErrorTemplate();
                    result.ErrorList = errors;
                    result.UploadRows = countRows;
                    return Ok(result);
                }

            }
            catch (Exception e)
            {
                return BadRequest("Por favor valide el formato.");
            }



        }
    }
}
