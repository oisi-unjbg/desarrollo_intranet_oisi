// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.JobViewModels;
using AKDEMIC.ESCALAFON.ViewModels.JobViewModels;
using AKDEMIC.REPOSITORY.Data;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ESCALAFON.Controllers
{
    [Route("jobs")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN)]
    public class JobController : BaseController
    {

        public JobController(
            AkdemicContext context
        ) : base(context)
        {

        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("actualizar-nivel-estudio")]
        public async Task<IActionResult> UpdateStudyLevel()
        {
            var teachers = await _context.Teachers.ToListAsync();

            var doctorStudies = await _context.WorkerDoctoralDegrees.ToListAsync();
            var masterStudies = await _context.WorkerMasterDegrees.ToListAsync();
            var professionalTitleStudies = await _context.WorkerProfessionalTitles.ToListAsync();

            for (int i = 0; i < teachers.Count; i++)
            {
                var currentTeacher = teachers[i];

                var isDoctor = doctorStudies.Any(x => x.UserId == currentTeacher.UserId);

                if (isDoctor)
                {
                    currentTeacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.DOCTORAL;
                    continue;
                }

                var isMaster = masterStudies.Any(x => x.UserId == currentTeacher.UserId);

                if (isMaster)
                {
                    currentTeacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.MASTER;
                    continue;
                }

                var isProfesionalTitle = professionalTitleStudies.Any(x => x.UserId == currentTeacher.UserId);

                if (isProfesionalTitle)
                {
                    currentTeacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.MASTER;
                    continue;
                }

                currentTeacher.MaxStudyLevel = null;
            }

            if (teachers.Count > 0)
            {
                await _context.SaveChangesAsync();
            }

            return Ok($"Se han actualizado el máximo estudio de {teachers.Count} docentes");
        }

        [HttpPost("excel/cargar-instituciones")]
        public async Task<IActionResult> UploadInstitutionExcel(IFormFile format)
        {
            //Cargar Instituciones de Escalafon mediante excel, valida por nombre
            var errors = new List<string>();
            var institutionExcel = new List<InstitutionViewModel>();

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

                        if (cells.Count() != 2)
                        {
                            errors.Add($"Se ha saltado la fila {currentRow}");
                            continue;
                        }

                        string institutionName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        string institutionTypeString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                        byte institutionType = 0;
                        bool isValid = false;

                        isValid = byte.TryParse(institutionTypeString, out institutionType);

                        if (!isValid)
                        {
                            errors.Add($"No se pudo parsear el valor del tipo de institucion valor : {institutionTypeString} - fila {currentRow}");
                            continue;
                        }


                        if (!ConstantHelpers.INSTITUTION_TYPES.VALUES.ContainsKey(institutionType))
                        {
                            errors.Add($"El valor parseado no se encuentra en el diccionario valor : {institutionType} - fila {currentRow}");
                            continue;
                        }


                        //Agregamos el usuario a la lista
                        institutionExcel.Add(new InstitutionViewModel
                        {
                            Name = institutionName,
                            Type = institutionType
                        });
                    }
                }
            }

            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            var institionExcelDistinct = institutionExcel.Select(x => x.Name).Distinct().ToList();

            if (institionExcelDistinct.Count != institutionExcel.Count)
            {
                return BadRequest($"Existe algún nombre duplicado cantidad original {institutionExcel.Count} - filtrado {institionExcelDistinct.Count}");
            }

            var institutionsDb = await _context.Institutions
                .ToListAsync();

            int addedCount = 0;
            for (int i = 0; i < institutionExcel.Count; i++)
            {
                //Si no existe se inserta, si existe se ignora
                var currentInstitution = institutionsDb.Where(x => x.Name.ToUpper() == institutionExcel[i].Name.ToUpper()).FirstOrDefault();

                if (currentInstitution == null)
                {
                    await _context.Institutions.AddAsync(new Institution
                    {
                        Name = institutionExcel[i].Name,
                        InstitutionType = institutionExcel[i].Type
                    });

                    addedCount++;
                }

            }

            if (addedCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            return Ok($"Se agregaron {addedCount} instituciones nuevas");
        }

        [HttpPost("excel/actualizar-datos")]
        public async Task<IActionResult> UpdateUserWorkerData(IFormFile format)
        {
            var regimens = await _context.WorkerLaborRegimes
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .ToListAsync();

            var categories = await _context.WorkerLaborCategories
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    Regimen = x.WorkerLaborRegime.Name,
                    RegimenId = x.WorkerLaborRegimeId,
                })
                .ToListAsync();

            var conditions = await _context.WorkerLaborConditions
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    Regimen = x.WorkerLaborRegime.Name,
                    RegimenId = x.WorkerLaborRegimeId,
                })
                .ToListAsync();

            var errors = new List<string>();
            var usersScaleExcel = new List<UserScaleJobViewModel>();

            var usersDb = await _context.Users
                .IgnoreQueryFilters()
                .ToListAsync();

            var workersLaborInformationDb = await _context.WorkerLaborInformation.IgnoreQueryFilters().ToListAsync();

            //Its safer if you use d/M/yyyy for the format, since that will handle both single digit and double
            //digits day/month. But that really depends if you are expecting single/double digit values
            //Valid Examples:
            // 24/01/2013
            // 24/1/2013
            // 4/12/2013
            // 04/12/2013
            string dateFormat = "d/M/yyyy";

            var defaultDate = DateTime.ParseExact("01/01/0001", dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None);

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

                        if (cells.Count() != 6)
                        {
                            errors.Add($"Se ha saltado la fila {currentRow}");
                            continue;
                        }


                        string userName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        string workerCategoryName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        string joinDateString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        string workerConditionName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                        string workerRegimenName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                        string birthDateString = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));

                        var regimen = regimens.Where(x => x.Name.ToUpper() == workerRegimenName.ToUpper()).FirstOrDefault();

                        Guid? regimenId = null;
                        Guid? conditionId = null;
                        Guid? categoryId = null;

                        if (regimen != null)
                        {
                            regimenId = regimen.Id;

                            var condition = conditions
                                .Where(x => x.Name.ToUpper() == workerConditionName.ToUpper() && x.RegimenId == regimenId)
                                .FirstOrDefault();

                            if (condition != null)
                            {
                                conditionId = condition.Id;
                            }

                            var category = categories
                                .Where(x => x.Name.ToUpper() == workerCategoryName.ToUpper() && x.RegimenId == regimenId)
                                .FirstOrDefault();

                            if (category != null)
                            {
                                categoryId = category.Id;
                            }
                        }

                        var userScale = new UserScaleJobViewModel
                        {
                            UserName = userName,
                            LaborRegimeId = regimenId,
                            LaborCategoryId = categoryId,
                            LaborConditionId = conditionId,
                        };

                        bool isValid = false;

                        DateTime joinDate = defaultDate;

                        isValid = DateTime.TryParseExact(joinDateString, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out joinDate);
                        if (!isValid)
                        {
                            userScale.JoinDate = null;
                        }
                        else
                        {
                            userScale.JoinDate = joinDate;
                        }

                        DateTime birthDate = defaultDate;

                        isValid = DateTime.TryParseExact(birthDateString, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate);
                        if (!isValid)
                        {
                            userScale.BirthDate = defaultDate;
                        }
                        else
                        {
                            userScale.BirthDate = birthDate;
                        }

                        //Agregamos el usuario a la lista
                        //Solo mantendremos el ultimo registro del excel
                        var oldUserScaleExcel = usersScaleExcel.Where(x => x.UserName == userScale.UserName).FirstOrDefault();

                        if (oldUserScaleExcel != null)
                        {
                            usersScaleExcel.Remove(oldUserScaleExcel);
                        }

                        usersScaleExcel.Add(userScale);

                    }
                }
            }

            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            int addedOrEditedCount = 0;
            for (int i = 0; i < usersScaleExcel.Count; i++)
            {
                var currentUser = usersDb.Where(x => x.UserName == usersScaleExcel[i].UserName).FirstOrDefault();

                if (currentUser == null)
                {
                    errors.Add($"El usuario {usersScaleExcel[i].UserName} no se encuentra en la BD");
                    continue;
                }

                currentUser.BirthDate = usersScaleExcel[i].BirthDate.AddHours(10);

                var currentWorkerLaborInformation = workersLaborInformationDb.Where(x => x.UserId == currentUser.Id).FirstOrDefault();

                if (currentWorkerLaborInformation == null)
                {
                    var workerLaborInformation = new WorkerLaborInformation
                    {
                        UserId = currentUser.Id,
                        WorkerLaborCategoryId = usersScaleExcel[i].LaborCategoryId,
                        WorkerLaborConditionId = usersScaleExcel[i].LaborConditionId,
                        WorkerLaborRegimeId = usersScaleExcel[i].LaborRegimeId,
                        EntryDate = usersScaleExcel[i].JoinDate
                    };

                    if (usersScaleExcel[i].JoinDate != null)
                    {
                        workerLaborInformation.EntryDate = usersScaleExcel[i].JoinDate.Value.AddHours(10);
                    }

                    await _context.WorkerLaborInformation.AddAsync(workerLaborInformation);
                }
                else
                {
                    currentWorkerLaborInformation.UserId = currentUser.Id;
                    currentWorkerLaborInformation.WorkerLaborCategoryId = usersScaleExcel[i].LaborCategoryId;
                    currentWorkerLaborInformation.WorkerLaborConditionId = usersScaleExcel[i].LaborConditionId;
                    currentWorkerLaborInformation.WorkerLaborRegimeId = usersScaleExcel[i].LaborRegimeId;
                    currentWorkerLaborInformation.EntryDate = usersScaleExcel[i].JoinDate;

                    if (usersScaleExcel[i].JoinDate != null)
                    {
                        currentWorkerLaborInformation.EntryDate = usersScaleExcel[i].JoinDate.Value.AddHours(10);
                    }

                }
                addedOrEditedCount++;
            }

            if (addedOrEditedCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            return Ok(errors);
        }

        [HttpPost("excel/agregar-estudios")]
        public async Task<IActionResult> InsertWorkerDegree(IFormFile format)
        {
            var workersProfessionalTitle = await _context.WorkerProfessionalTitles
                .Select(x => new
                {
                    x.User.UserName,
                    x.UserId,
                    x.Name,
                })
                .ToListAsync();

            var workersBachelorDegree = await _context.WorkerBachelorDegrees
                .Select(x => new
                {
                    x.User.UserName,
                    x.UserId,
                    x.Name
                })
                .ToListAsync();

            var workersMasterDegree = await _context.WorkerMasterDegrees
                .Select(x => new
                {
                    x.User.UserName,
                    x.UserId,
                    x.Name
                })
                .ToListAsync();

            var workersDoctoralDegree = await _context.WorkerDoctoralDegrees
                .Select(x => new
                {
                    x.User.UserName,
                    x.UserId,
                    x.Specialty,
                })
                .ToListAsync();

            var users = await _context.Users
                .IgnoreQueryFilters()
                .Select(x => new
                {
                    x.Id,
                    x.UserName
                })
                .ToListAsync();

            var institutions = await _context.Institutions
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.InstitutionType
                })
                .ToListAsync();

            var errors = new List<string>();
            var workerDegreeExcel = new List<WorkerGenericDegreeViewModel>();

            var peruCountry = await _context.Countries
                .Where(x => x.Code == "PE")
                .FirstOrDefaultAsync();

            if (peruCountry == null)
                return BadRequest("No se encontró Peru en la Base de datos");


            //Its safer if you use d/M/yyyy for the format, since that will handle both single digit and double
            //digits day/month. But that really depends if you are expecting single/double digit values
            //Valid Examples:
            // 24/01/2013
            // 24/1/2013
            // 4/12/2013
            // 04/12/2013
            string dateFormat = "d/M/yyyy";

            var defaultDate = DateTime.ParseExact("01/01/0001", dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None).AddHours(10);

            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(format.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                int currentRow = 2;

                foreach (Sheet s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                    foreach (Row row in wsPart.Worksheet.Descendants<Row>().Skip(2))
                    {
                        currentRow++;
                        var cells = row.Elements<Cell>();

                        if (cells.Count() != 31)
                        {
                            errors.Add($"Se ha saltado la fila {currentRow}");
                            continue;
                        }

                        string userName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        //Titulo 1
                        string titleName1 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        string titleSpeciality1 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        string titleInstitution1 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                        string titleExpeditionDate1String = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                        //Bachiller
                        string bachelorName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                        string bachelorSpeciality = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));
                        string bachelorInstitution = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7));
                        string bachelorExpeditionDate1String = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8));
                        //Titulo 2
                        string titleName2 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9));
                        string titleSpeciality2 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(10));
                        string titleInstitution2 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(11));
                        string titleExpeditionDate2String = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(12));
                        //MAGISTER 1
                        string masterName1 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(13));
                        string masterSpeciality1 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(14));
                        string masterInstitution1 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(15));
                        string masterExpeditionDate1String = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(16));
                        //MAGISTER 2
                        string masterName2 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(17));
                        string masterSpeciality2 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(18));
                        string masterInstitution2 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(19));
                        string masterExpeditionDate2String = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(20));
                        //MAGISTER 3
                        string masterName3 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(21));
                        string masterSpeciality3 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(22));
                        string masterInstitution3 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(23));
                        string masterExpeditionDate3String = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(24));
                        //DOCTOR 1
                        string doctoralSpeciality1 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(25));
                        string doctoralInstitution1 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(26));
                        string doctoralExpeditionDate1String = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(27));
                        //DOCTOR 2
                        string doctoralSpeciality2 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(28));
                        string doctoralInstitution2 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(29));
                        string doctoralExpeditionDate2String = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(30));

                        bool isValid = false; //For validating conversion purposes
                        #region Bachelor

                        if (bachelorName != "-")
                        {
                            var institution = institutions.Where(x => x.Name.ToUpper() == bachelorInstitution.ToUpper()).FirstOrDefault();

                            if (institution == null)
                            {
                                errors.Add($"Usuario: {userName} - Bachiller: {bachelorName} , No se encontro la institucion: {bachelorInstitution}");
                                continue;
                            }

                            var workerGenericDegree = new WorkerGenericDegreeViewModel
                            {
                                UserName = userName,
                                DegreeType = 0,
                                Name = bachelorName,
                                Speciality = "",
                                InstitutionId = institution.Id,
                                InstitutionType = institution.InstitutionType,
                                ExpeditionDate = defaultDate,
                            };

                            DateTime bachelorExpeditionDate1 = defaultDate;
                            isValid = DateTime.TryParseExact(bachelorExpeditionDate1String, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out bachelorExpeditionDate1);

                            if (isValid)
                            {
                                workerGenericDegree.ExpeditionDate = bachelorExpeditionDate1;
                            }

                            if (bachelorSpeciality != "-")
                            {
                                workerGenericDegree.Speciality = bachelorSpeciality;
                            }

                            if (!workerDegreeExcel.Any(x => x.UserName == userName && x.Name == bachelorName && x.DegreeType == 0))
                            {
                                workerDegreeExcel.Add(workerGenericDegree);
                            }
                        }

                        #endregion

                        #region ProfessionalTitle

                        if (titleName1 != "-")
                        {
                            var institution = institutions.Where(x => x.Name.ToUpper() == titleInstitution1.ToUpper()).FirstOrDefault();

                            if (institution == null)
                            {
                                errors.Add($"Usuario: {userName} - Titulo: {titleName1} , No se encontro la institucion: {titleInstitution1}");
                                continue;
                            }

                            var workerGenericDegree = new WorkerGenericDegreeViewModel
                            {
                                UserName = userName,
                                DegreeType = 1,
                                Name = titleName1,
                                Speciality = "",
                                InstitutionId = institution.Id,
                                InstitutionType = institution.InstitutionType,
                                ExpeditionDate = defaultDate,
                            };

                            DateTime titleExpeditionDate1 = defaultDate;
                            isValid = DateTime.TryParseExact(titleExpeditionDate1String, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out titleExpeditionDate1);

                            if (isValid)
                            {
                                workerGenericDegree.ExpeditionDate = titleExpeditionDate1;
                            }

                            if (titleSpeciality1 != "-")
                            {
                                workerGenericDegree.Speciality = titleSpeciality1;
                            }

                            if (!workerDegreeExcel.Any(x => x.UserName == userName && x.Name == titleName1 && x.DegreeType == 1))
                            {
                                workerDegreeExcel.Add(workerGenericDegree);
                            }
                        }

                        if (titleName2 != "-")
                        {
                            var institution = institutions.Where(x => x.Name.ToUpper() == titleInstitution2.ToUpper()).FirstOrDefault();

                            if (institution == null)
                            {
                                errors.Add($"Usuario: {userName} - Titulo: {titleName2} , No se encontro la institucion: {titleInstitution2}");
                                continue;
                            }

                            var workerGenericDegree = new WorkerGenericDegreeViewModel
                            {
                                UserName = userName,
                                DegreeType = 1,
                                Name = titleName2,
                                Speciality = "",
                                InstitutionId = institution.Id,
                                InstitutionType = institution.InstitutionType,
                                ExpeditionDate = defaultDate,
                            };

                            DateTime titleExpeditionDate2 = defaultDate;
                            isValid = DateTime.TryParseExact(titleExpeditionDate2String, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out titleExpeditionDate2);

                            if (isValid)
                            {
                                workerGenericDegree.ExpeditionDate = titleExpeditionDate2;
                            }

                            if (titleSpeciality2 != "-")
                            {
                                workerGenericDegree.Speciality = titleSpeciality2;
                            }

                            if (!workerDegreeExcel.Any(x => x.UserName == userName && x.Name == titleName2 && x.DegreeType == 1))
                            {
                                workerDegreeExcel.Add(workerGenericDegree);
                            }
                        }

                        #endregion

                        #region Master

                        if (masterName1 != "-")
                        {
                            var institution = institutions.Where(x => x.Name.ToUpper() == masterInstitution1.ToUpper()).FirstOrDefault();

                            if (institution == null)
                            {
                                errors.Add($"Usuario: {userName} - Maestria: {masterName1} , No se encontro la institucion: {masterInstitution1}");
                                continue;
                            }

                            var workerGenericDegree = new WorkerGenericDegreeViewModel
                            {
                                UserName = userName,
                                DegreeType = 2,
                                Name = masterName1,
                                Speciality = "",
                                InstitutionId = institution.Id,
                                InstitutionType = institution.InstitutionType,
                                ExpeditionDate = defaultDate,
                            };

                            DateTime masterExpeditionDate1 = defaultDate;
                            isValid = DateTime.TryParseExact(masterExpeditionDate1String, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out masterExpeditionDate1);

                            if (isValid)
                            {
                                workerGenericDegree.ExpeditionDate = masterExpeditionDate1;
                            }

                            if (masterSpeciality1 != "-")
                            {
                                workerGenericDegree.Speciality = masterSpeciality1;
                            }

                            if (!workerDegreeExcel.Any(x => x.UserName == userName && x.Name == masterName1 && x.DegreeType == 2))
                            {
                                workerDegreeExcel.Add(workerGenericDegree);
                            }
                        }

                        if (masterName2 != "-")
                        {
                            var institution = institutions.Where(x => x.Name.ToUpper() == masterInstitution2.ToUpper()).FirstOrDefault();

                            if (institution == null)
                            {
                                errors.Add($"Usuario: {userName} - Maestria: {masterName2} , No se encontro la institucion: {masterInstitution2}");
                                continue;
                            }

                            var workerGenericDegree = new WorkerGenericDegreeViewModel
                            {
                                UserName = userName,
                                DegreeType = 2,
                                Name = masterName2,
                                Speciality = "",
                                InstitutionId = institution.Id,
                                InstitutionType = institution.InstitutionType,
                                ExpeditionDate = defaultDate,
                            };

                            DateTime masterExpeditionDate2 = defaultDate;
                            isValid = DateTime.TryParseExact(masterExpeditionDate2String, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out masterExpeditionDate2);

                            if (isValid)
                            {
                                workerGenericDegree.ExpeditionDate = masterExpeditionDate2;
                            }

                            if (masterSpeciality2 != "-")
                            {
                                workerGenericDegree.Speciality = masterSpeciality2;
                            }

                            if (!workerDegreeExcel.Any(x => x.UserName == userName && x.Name == masterName2 && x.DegreeType == 2))
                            {
                                workerDegreeExcel.Add(workerGenericDegree);
                            }
                        }


                        if (masterName3 != "-")
                        {
                            var institution = institutions.Where(x => x.Name.ToUpper() == masterInstitution3.ToUpper()).FirstOrDefault();

                            if (institution == null)
                            {
                                errors.Add($"Usuario: {userName} - Maestria: {masterName3} , No se encontro la institucion: {masterInstitution3}");
                                continue;
                            }

                            var workerGenericDegree = new WorkerGenericDegreeViewModel
                            {
                                UserName = userName,
                                DegreeType = 2,
                                Name = masterName3,
                                Speciality = "",
                                InstitutionId = institution.Id,
                                InstitutionType = institution.InstitutionType,
                                ExpeditionDate = defaultDate,
                            };

                            DateTime masterExpeditionDate3 = defaultDate;
                            isValid = DateTime.TryParseExact(masterExpeditionDate3String, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out masterExpeditionDate3);

                            if (isValid)
                            {
                                workerGenericDegree.ExpeditionDate = masterExpeditionDate3;
                            }

                            if (masterSpeciality3 != "-")
                            {
                                workerGenericDegree.Speciality = masterSpeciality3;
                            }

                            if (!workerDegreeExcel.Any(x => x.UserName == userName && x.Name == masterName3 && x.DegreeType == 2))
                            {
                                workerDegreeExcel.Add(workerGenericDegree);
                            }
                        }

                        #endregion

                        #region Doctor

                        if (doctoralSpeciality1 != "-")
                        {
                            var institution = institutions.Where(x => x.Name.ToUpper() == doctoralInstitution1.ToUpper()).FirstOrDefault();

                            if (institution == null)
                            {
                                errors.Add($"Usuario: {userName} - Doctorado: {doctoralSpeciality1} , No se encontro la institucion: {doctoralInstitution1}");
                                continue;
                            }

                            var workerGenericDegree = new WorkerGenericDegreeViewModel
                            {
                                UserName = userName,
                                DegreeType = 3,
                                Name = "",
                                Speciality = doctoralSpeciality1,
                                InstitutionId = institution.Id,
                                InstitutionType = institution.InstitutionType,
                                ExpeditionDate = defaultDate,
                            };

                            DateTime doctoralExpeditionDate1 = defaultDate;
                            isValid = DateTime.TryParseExact(doctoralExpeditionDate1String, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out doctoralExpeditionDate1);

                            if (isValid)
                            {
                                workerGenericDegree.ExpeditionDate = doctoralExpeditionDate1;
                            }

                            if (!workerDegreeExcel.Any(x => x.UserName == userName && x.Speciality == doctoralSpeciality1 && x.DegreeType == 3))
                            {
                                workerDegreeExcel.Add(workerGenericDegree);
                            }
                        }

                        if (doctoralSpeciality2 != "-")
                        {
                            var institution = institutions.Where(x => x.Name.ToUpper() == doctoralInstitution2.ToUpper()).FirstOrDefault();

                            if (institution == null)
                            {
                                errors.Add($"Usuario: {userName} - Doctorado: {doctoralSpeciality2} , No se encontro la institucion: {doctoralInstitution2}");
                                continue;
                            }

                            var workerGenericDegree = new WorkerGenericDegreeViewModel
                            {
                                UserName = userName,
                                DegreeType = 3,
                                Name = "",
                                Speciality = doctoralSpeciality2,
                                InstitutionId = institution.Id,
                                InstitutionType = institution.InstitutionType,
                                ExpeditionDate = defaultDate,
                            };

                            DateTime doctoralExpeditionDate2 = defaultDate;
                            isValid = DateTime.TryParseExact(doctoralExpeditionDate2String, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out doctoralExpeditionDate2);

                            if (isValid)
                            {
                                workerGenericDegree.ExpeditionDate = doctoralExpeditionDate2;
                            }

                            if (!workerDegreeExcel.Any(x => x.UserName == userName && x.Speciality == doctoralSpeciality2 && x.DegreeType == 3))
                            {
                                workerDegreeExcel.Add(workerGenericDegree);
                            }
                        }

                        #endregion


                    }
                }
            }

            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            int addedOrEditedCount = 0;
            for (int i = 0; i < workerDegreeExcel.Count; i++)
            {
                var currentUser = users.Where(x => x.UserName == workerDegreeExcel[i].UserName).FirstOrDefault();

                if (currentUser == null)
                {
                    errors.Add($"No se encontro el usuario : {workerDegreeExcel[i].UserName} en la BD");
                    continue;
                }

                var degreeType = workerDegreeExcel[i].DegreeType;

                switch (degreeType)
                {
                    case 0: //Bachiller

                        var exist = workersBachelorDegree.Any(x => x.UserId == currentUser.Id && x.Name == workerDegreeExcel[i].Name);

                        if (!workersBachelorDegree.Any(x => x.UserId == currentUser.Id && x.Name == workerDegreeExcel[i].Name))
                        {
                            var workerBachelorDegree = new WorkerBachelorDegree
                            {
                                UserId = currentUser.Id,
                                Name = workerDegreeExcel[i].Name,
                                Specialty = workerDegreeExcel[i].Speciality,
                                InstitutionId = workerDegreeExcel[i].InstitutionId,
                                InstitutionType = workerDegreeExcel[i].InstitutionType,
                                StudyCountryId = peruCountry.Id,
                                ExpeditionDate = workerDegreeExcel[i].ExpeditionDate,
                                StudyDocument = ""
                            };

                            await _context.WorkerBachelorDegrees.AddAsync(workerBachelorDegree);
                            addedOrEditedCount++;
                        }

                        break;
                    case 1: //Titulo

                        if (!workersProfessionalTitle.Any(x => x.UserId == currentUser.Id && x.Name == workerDegreeExcel[i].Name))
                        {
                            var workerProfessionalTitle = new WorkerProfessionalTitle
                            {
                                UserId = currentUser.Id,
                                Name = workerDegreeExcel[i].Name,
                                Specialty = workerDegreeExcel[i].Speciality,
                                InstitutionId = workerDegreeExcel[i].InstitutionId,
                                InstitutionType = workerDegreeExcel[i].InstitutionType,
                                StudyCountryId = peruCountry.Id,
                                ExpeditionDate = workerDegreeExcel[i].ExpeditionDate,
                                StudyDocument = ""
                            };

                            await _context.WorkerProfessionalTitles.AddAsync(workerProfessionalTitle);
                            addedOrEditedCount++;
                        }
                        break;
                    case 2: //Maestria
                        if (!workersMasterDegree.Any(x => x.UserId == currentUser.Id && x.Name == workerDegreeExcel[i].Name))
                        {
                            var workerMasterDegree = new WorkerMasterDegree
                            {
                                UserId = currentUser.Id,
                                Name = workerDegreeExcel[i].Name,
                                Specialty = workerDegreeExcel[i].Speciality,
                                InstitutionId = workerDegreeExcel[i].InstitutionId,
                                InstitutionType = workerDegreeExcel[i].InstitutionType,
                                StudyCountryId = peruCountry.Id,
                                ExpeditionDate = workerDegreeExcel[i].ExpeditionDate,
                                StudyDocument = ""
                            };

                            await _context.WorkerMasterDegrees.AddAsync(workerMasterDegree);
                            addedOrEditedCount++;
                        }
                        break;
                    case 3: //Doctorado
                        if (!workersDoctoralDegree.Any(x => x.UserId == currentUser.Id && x.Specialty == workerDegreeExcel[i].Speciality))
                        {
                            var workerDoctoralDegree = new WorkerDoctoralDegree
                            {
                                UserId = currentUser.Id,
                                Specialty = workerDegreeExcel[i].Speciality,
                                InstitutionId = workerDegreeExcel[i].InstitutionId,
                                InstitutionType = workerDegreeExcel[i].InstitutionType,
                                StudyCountryId = peruCountry.Id,
                                ExpeditionDate = workerDegreeExcel[i].ExpeditionDate,
                                StudyDocument = ""
                            };

                            await _context.WorkerDoctoralDegrees.AddAsync(workerDoctoralDegree);
                            addedOrEditedCount++;
                        }
                        break;
                    default:
                        break;
                }

            }

            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            if (addedOrEditedCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            return Ok(errors);
        }

    }
}
