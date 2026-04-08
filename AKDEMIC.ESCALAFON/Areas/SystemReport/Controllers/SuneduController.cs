using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/sunedu")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class SuneduController : BaseController
    {
        private readonly IConfigurationService _configurationService;

        public SuneduController(
            IUserService userService,
            IConfigurationService configurationService
        ) : base(userService)
        {
            _configurationService = configurationService;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte generado para sunedu
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene un excel con la informacion de docentes segun el formato C9
        /// </summary>
        /// <param name="termId">Identificador del periodo</param>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("s3/docentes/reporte-excel")]
        public async Task<IActionResult> S3TeacherReport(Guid termId)
        {
            //Categoria en su excel , es nuestra CondicionLaboral
            var data = await _userService.GetSuneduS3ReportForTeacher(termId);
            var dt = new DataTable
            {
                TableName = "ReporteS3"
            };

            string law30220Config = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.ScaleConfiguration.LAW_30220);
            string licenseInstitutionDateConfig = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_INSTITUTION_DATE);

            dt.Columns.Add("APELLIDO PATERNO");
            dt.Columns.Add("APELLIDO MATERNO");
            dt.Columns.Add("NOMBRES");
            dt.Columns.Add("PAÍS DE PROCEDENCIA");
            dt.Columns.Add("TIPO DE DOCUMENTO DE IDENTIDAD");
            dt.Columns.Add("NÚMERO DE DOCUMENTO");
            dt.Columns.Add("SEXO");
            dt.Columns.Add("FECHA DE NACIMIENTO");
            dt.Columns.Add("FECHA DE INGRESO COMO DOCENTE A LA UNIVERSIDAD");
            dt.Columns.Add("¿ERA DOCENTE UNIVERSITARIO A LA ENTRADA EN VIGENCIA DE LA LEY 30220, LU? SI/NO");
            dt.Columns.Add("EL DOCENTE FUE INCORPORADO DESPUÉS DE LA OBTENCIÓN DE LA LICENCIA DE FUNCIONAMIENTO INSTITUCIONAL? SI/NO");
            dt.Columns.Add("MAYOR GRADO ACADÉMICO DEL DOCENTE");
            dt.Columns.Add("MENCIÓN DEL MAYOR GRADO DOCENTE");
            dt.Columns.Add("UNIVERSIDAD QUE OTORGÓ EL MAYOR GRADO DOCENTE");
            dt.Columns.Add("PAÍS DE LA UNIVERSIDAD QUE OTORGÓ EL MAYOR GRADO DEL DOCENTE");
            dt.Columns.Add("DOCENTE CON SEGUNDA ESPECIALIDAD MEDIANTE RESIDENTADO EN MEDICINA HUAMANA U ODONTOLOGÍA SI/NO");
            dt.Columns.Add("MENCIÓN DE LA SEGUNDA ESPECIALIDAD");
            dt.Columns.Add("DA CLASES EN PREGRADO SI/NO");
            dt.Columns.Add("DA CLASES EN MAESTRIA SI/NO");
            dt.Columns.Add("DA CLASES EN DOCTORADO SI/NO");
            dt.Columns.Add("CODIGO(S) DE SEDE Y FILIAL(ES) EN LA(S) QUE DICTA CLASES");
            dt.Columns.Add("PROGRAMAS ACADÉMICOS EN LOS QUE DICTA CLASES");
            dt.Columns.Add("CATEGORÍA DOCENTE");
            dt.Columns.Add("RÉGIMEN DE DEDICACIÓN");
            dt.Columns.Add("HORAS LECTIVAS");
            dt.Columns.Add("HORAS DE GESTIÓN ACADÉMICA");
            dt.Columns.Add("HORAS DE INVESTIGACIÓN");
            dt.Columns.Add("HORAS DE OTROS");
            dt.Columns.Add("TOTAL");
            dt.Columns.Add("DOCENTE QUE REALIZA INVESTIGACIÓN SI/NO");
            dt.Columns.Add("DOCENTE RENACYT SI/NO");
            dt.Columns.Add("DOCENTE INVESTIGADOR SI/NO");
            dt.Columns.Add("OBSERVACIONES");

            foreach (var item in data)
            {
                string studentGrade = "No Especifica";
                string institutionGrade = "No Especifica";
                string countryGrade = "No Especifica";
                string specialityGrade = "No Especifica";

                if (item.DoctoralDegrees != null)
                {
                    studentGrade = "Doctorado";
                    institutionGrade = item.DoctoralDegrees.InsitutionName;
                    countryGrade = item.DoctoralDegrees.Country;
                    specialityGrade = item.DoctoralDegrees.Speciality;
                }
                else if (item.MasterDegrees != null)
                {
                    studentGrade = "Maestría";
                    institutionGrade = item.MasterDegrees.InsitutionName;
                    countryGrade = item.MasterDegrees.Country;
                    specialityGrade = item.MasterDegrees.Speciality;
                }
                else if (item.ProfessionalTitles != null)
                {
                    studentGrade = "Título Profesional";
                    institutionGrade = item.ProfessionalTitles.InsitutionName;
                    countryGrade = item.ProfessionalTitles.Country;
                    specialityGrade = item.ProfessionalTitles.Speciality;
                }
                else if (item.BachelorDegrees != null)
                {
                    studentGrade = "Bachiller";
                    institutionGrade = item.BachelorDegrees.InsitutionName;
                    countryGrade = item.BachelorDegrees.Country;
                    specialityGrade = item.BachelorDegrees.Speciality;
                }
                else if (item.TechnicalStudies != null)
                {
                    studentGrade = "Estudio Técnico";
                    institutionGrade = item.TechnicalStudies.InsitutionName;
                    countryGrade = item.TechnicalStudies.Country;
                    specialityGrade = item.TechnicalStudies.Speciality;
                }
                else if (item.HighSchoolStudies != null)
                {
                    studentGrade = "Secundaria";
                    institutionGrade = item.HighSchoolStudies.InsitutionName;
                    countryGrade = item.HighSchoolStudies.Country;
                    specialityGrade = item.HighSchoolStudies.Speciality;
                }
                else if (item.ElementarySchoolStudies != null)
                {
                    studentGrade = "Primaria";
                    institutionGrade = item.ElementarySchoolStudies.InsitutionName;
                    countryGrade = item.ElementarySchoolStudies.Country;
                    specialityGrade = item.ElementarySchoolStudies.Speciality;
                }

                var currentWorkerlaw30220 = "";
                var currentWorkerJoinAfterInstitutionalLicense = "";

                if (item.JoinedDate.HasValue)
                {
                    bool converterResult = false;
                    DateTime workerlaw30220Date = DateTime.UtcNow;

                    converterResult = DateTime.TryParse(law30220Config, out workerlaw30220Date);
                    if (converterResult)
                    {
                        currentWorkerlaw30220 = item.JoinedDate.Value > workerlaw30220Date ? "SI" : "NO";
                    }

                    DateTime workerJoinAfterInstitutionalLicenseDate = DateTime.UtcNow;

                    converterResult = DateTime.TryParse(licenseInstitutionDateConfig, out workerJoinAfterInstitutionalLicenseDate);
                    if (converterResult)
                    {
                        currentWorkerJoinAfterInstitutionalLicense = item.JoinedDate.Value > workerJoinAfterInstitutionalLicenseDate ? "SI" : "NO";
                    }
                }

                //TODO
                dt.Rows.Add(item.PaternalSurname, item.MaternalSurname, item.Name, item.UserCountry, item.DocumentType, item.Document, item.Sex, item.BirthDate, item.JoinedDateString, currentWorkerlaw30220, currentWorkerJoinAfterInstitutionalLicense, studentGrade, specialityGrade
                    , institutionGrade, countryGrade, "-", "-", item.TeachPregrado, item.TeachMaster, item.TeachDoctor, string.Join(", ", item.CampusCodes.Select(x => x).Distinct().ToList()), string.Join(", ", item.AcademicPrograms.Select(x => x).Distinct().ToList()), item.LaborCategory, item.LaborRegime
                    , item.LectiveHours, item.NotLectiveAcademicHours, item.NotLectiveResearchHours, item.NotLectiveOtherHours, $"{item.LectiveHours + item.NoLectiveHours}", item.DoesResearchTeacher ? "Sí" : "No", item.RenacytTeacher ? "Sí" : "No", item.ResearcherTeacher ? "Sí" : "No", item.Observations);
            }


            dt.AcceptChanges();

            var fileName = $"ReporteS3Docentes.xlsx";
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene un excel con la informacion de docentes segun el formato C9
        /// </summary>
        /// <param name="termId">Identificador del periodo</param>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("c9/docentes/reporte-excel")]
        public async Task<IActionResult> C9TeacherReport(Guid termId)
        {
            //Categoria en su excel , es nuestra CondicionLaboral
            var data = await _userService.GetSuneduReportForTeacher(termId);
            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            string law30220Config = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.ScaleConfiguration.LAW_30220);
            string licenseInstitutionDateConfig = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_INSTITUTION_DATE);

            dt.Columns.Add("Apellido Paterno");
            dt.Columns.Add("Apellido Materno");
            dt.Columns.Add("Nombres");
            dt.Columns.Add("Nacionalidad/Pais");
            dt.Columns.Add("N° de Dni");
            dt.Columns.Add("Fecha de Ingreso");
            dt.Columns.Add("¿Era docente universitario a la entrada en vigencia de la ley 30220, LU? Sí/No");
            dt.Columns.Add("¿El docente fue incorporado después de la obtención de la licencia de funcionamiento institucional?");
            dt.Columns.Add("Mayor grado académico");
            dt.Columns.Add("Mención del mayor grado académico");
            dt.Columns.Add("Universidad que otorgó mayor grado académico");
            dt.Columns.Add("País de la Universidad que otorgó mayor grado académico");
            dt.Columns.Add("Enseña Pregrado Sí/No");
            dt.Columns.Add("Enseña Maestría Sí/No");
            dt.Columns.Add("Enseña Doctorado Sí/No");
            dt.Columns.Add("Código de sede en las que dicta clases");
            dt.Columns.Add("Categoría docente");
            dt.Columns.Add("Régimen de dedicación");
            dt.Columns.Add("Horas de clases semanales");
            dt.Columns.Add("Horas de otras actividades semanales");
            dt.Columns.Add("Total de horas semanales");
            dt.Columns.Add("Realiza investigación Sí/No");
            dt.Columns.Add("Registrado en DINA Sí/No");
            dt.Columns.Add("Periodo académico");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Observación");

            foreach (var item in data)
            {
                string studentGrade = "No Especifica";
                string institutionGrade = "No Especifica";
                string countryGrade = "No Especifica";
                string specialityGrade = "No Especifica";

                if (item.DoctoralDegrees != null)
                {
                    studentGrade = "Doctorado";
                    institutionGrade = item.DoctoralDegrees.InsitutionName;
                    countryGrade = item.DoctoralDegrees.Country;
                    specialityGrade = item.DoctoralDegrees.Speciality;
                }
                else if (item.MasterDegrees != null)
                {
                    studentGrade = "Maestría";
                    institutionGrade = item.MasterDegrees.InsitutionName;
                    countryGrade = item.MasterDegrees.Country;
                    specialityGrade = item.MasterDegrees.Speciality;
                }
                else if (item.ProfessionalTitles != null)
                {
                    studentGrade = "Título Profesional";
                    institutionGrade = item.ProfessionalTitles.InsitutionName;
                    countryGrade = item.ProfessionalTitles.Country;
                    specialityGrade = item.ProfessionalTitles.Speciality;
                }
                else if (item.BachelorDegrees != null)
                {
                    studentGrade = "Bachiller";
                    institutionGrade = item.BachelorDegrees.InsitutionName;
                    countryGrade = item.BachelorDegrees.Country;
                    specialityGrade = item.BachelorDegrees.Speciality;
                }
                else if (item.TechnicalStudies != null)
                {
                    studentGrade = "Estudio Técnico";
                    institutionGrade = item.TechnicalStudies.InsitutionName;
                    countryGrade = item.TechnicalStudies.Country;
                    specialityGrade = item.TechnicalStudies.Speciality;
                }
                else if (item.HighSchoolStudies != null)
                {
                    studentGrade = "Secundaria";
                    institutionGrade = item.HighSchoolStudies.InsitutionName;
                    countryGrade = item.HighSchoolStudies.Country;
                    specialityGrade = item.HighSchoolStudies.Speciality;
                }
                else if (item.ElementarySchoolStudies != null)
                {
                    studentGrade = "Primaria";
                    institutionGrade = item.ElementarySchoolStudies.InsitutionName;
                    countryGrade = item.ElementarySchoolStudies.Country;
                    specialityGrade = item.ElementarySchoolStudies.Speciality;
                }

                var currentWorkerlaw30220 = "";
                var currentWorkerJoinAfterInstitutionalLicense = "";

                if (item.JoinedDate.HasValue)
                {
                    bool converterResult = false;
                    DateTime workerlaw30220Date = DateTime.UtcNow;

                    converterResult = DateTime.TryParse(law30220Config, out workerlaw30220Date);
                    if (converterResult)
                    {
                        currentWorkerlaw30220 = item.JoinedDate.Value > workerlaw30220Date ? "SI" : "NO";
                    }

                    DateTime workerJoinAfterInstitutionalLicenseDate = DateTime.UtcNow;

                    converterResult = DateTime.TryParse(licenseInstitutionDateConfig, out workerJoinAfterInstitutionalLicenseDate);
                    if (converterResult)
                    {
                        currentWorkerJoinAfterInstitutionalLicense = item.JoinedDate.Value > workerJoinAfterInstitutionalLicenseDate ? "SI" : "NO";
                    }
                }

                //TODO
                dt.Rows.Add(item.PaternalSurname, item.MaternalSurname, item.Name, item.UserCountry, item.Dni, item.JoinedDateString, currentWorkerlaw30220, currentWorkerJoinAfterInstitutionalLicense, studentGrade , specialityGrade
                    , institutionGrade , countryGrade , "Si", "No", "No" , "",item.LaborCondition, item.LaborRegime,
                    item.LectiveHours , item.NoLectiveHours , $"{item.LectiveHours + item.NoLectiveHours}", "" , "" , item.TermName , item.Faculty , item.Career , "");
            }


            dt.AcceptChanges();

            var fileName = $"ReporteDocentes.xlsx";
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene un reporte excel para los administrativos
        /// </summary>
        /// <param name="termId">Identificador del periodo</param>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("administrativos/reporte-excel")]
        public async Task<IActionResult> AdministrativeReport(Guid termId) 
        {
            var data = await _userService.GetSuneduReportForAdministrative(termId);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Apellido Paterno");
            dt.Columns.Add("Apellido Materno");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Sexo");
            dt.Columns.Add("Fecha de Nacimiento");
            dt.Columns.Add("Dependencias");
            dt.Columns.Add("Condición Laboral");
            dt.Columns.Add("Régimen Laboral");
            dt.Columns.Add("Código Posición");
            dt.Columns.Add("Posición");
            dt.Columns.Add("Máx Grado de Estudio");
            dt.Columns.Add("Insitución de Grado");
            dt.Columns.Add("País de Grado");
            dt.Columns.Add("Fecha de Ingreso");
            dt.Columns.Add("Fecha Inicio de Contrato");
            dt.Columns.Add("Fecha Fin de Contrato");

            foreach (var item in data)
            {
                string studentGrade = "No Especifica";
                string institutionGrade = "No Especifica";
                string countryGrade = "No Especifica";

                if (item.DoctoralDegrees != null)
                {
                    studentGrade = "Doctorado";
                    institutionGrade = item.DoctoralDegrees.InsitutionName;
                    countryGrade = item.DoctoralDegrees.Country;
                }
                else if (item.MasterDegrees != null)
                {
                    studentGrade = "Maestría";
                    institutionGrade = item.MasterDegrees.InsitutionName;
                    countryGrade = item.MasterDegrees.Country;
                }
                else if (item.ProfessionalTitles != null)
                {
                    studentGrade = "Título Profesional";
                    institutionGrade = item.ProfessionalTitles.InsitutionName;
                    countryGrade = item.ProfessionalTitles.Country;
                }
                else if (item.BachelorDegrees != null)
                {
                    studentGrade = "Bachiller";
                    institutionGrade = item.BachelorDegrees.InsitutionName;
                    countryGrade = item.BachelorDegrees.Country;
                }
                else if (item.TechnicalStudies != null)
                {
                    studentGrade = "Estudio Técnico";
                    institutionGrade = item.TechnicalStudies.InsitutionName;
                    countryGrade = item.TechnicalStudies.Country;
                }
                else if (item.HighSchoolStudies != null)
                {
                    studentGrade = "Secundaria";
                    institutionGrade = item.HighSchoolStudies.InsitutionName;
                    countryGrade = item.HighSchoolStudies.Country;
                }
                else if (item.ElementarySchoolStudies != null)
                {
                    studentGrade = "Primaria";
                    institutionGrade = item.ElementarySchoolStudies.InsitutionName;
                    countryGrade = item.ElementarySchoolStudies.Country;
                }



                dt.Rows.Add(item.PaternalSurname, item.MaternalSurname, item.Name, item.Dni, item.Sex, item.BirthDate, item.Depedencies,
                    item.LaborCondition, item.LaborRegime, item.CapPositionCode, item.CapPositionName, studentGrade, institutionGrade
                    , countryGrade , item.CreatedDate, item.ActualContract == null ? "No Especifica" : item.ActualContract.BeginDate, item.ActualContract == null ? "No Especifica" : item.ActualContract.EndDate);
            }


            dt.AcceptChanges();

            var fileName = $"ReporteAdministrativos.xlsx";
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene un reporte excel de los docentes
        /// </summary>
        /// <param name="termId">Identificador del periodo</param>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("docentes/reporte-excel")]
        public async Task<IActionResult> TeacherReport(Guid termId)
        {
            var data = await _userService.GetSuneduReportForTeacher(termId);
            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Tipo de documento");
            dt.Columns.Add("Numero de documento");
            dt.Columns.Add("Apellido paterno");
            dt.Columns.Add("Apellido materno");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Genero");
            dt.Columns.Add("Nacimiento");
            dt.Columns.Add("Periodo");
            dt.Columns.Add("Tipo de dependencia");
            dt.Columns.Add("Dependencia");

            dt.Columns.Add("Facultad");
            dt.Columns.Add("Carrera");
            dt.Columns.Add("Personal academico");
            dt.Columns.Add("Cargo general");
            dt.Columns.Add("Descripción del cargo");
            dt.Columns.Add("Máximo grado academico");
            dt.Columns.Add("Descripción del grado academico");
            dt.Columns.Add("Universidad obtención grado academico");
            dt.Columns.Add("Lugar grado obtenido");
            dt.Columns.Add("País del grado obtenido");

            dt.Columns.Add("Otro grado academico");
            dt.Columns.Add("Situación de grado academico");
            dt.Columns.Add("Descripción otro grado academico");
            dt.Columns.Add("Universidad otro grado academico");
            dt.Columns.Add("Lugar obtención otro grado academico");
            dt.Columns.Add("Pais obtenido otro grado academico");
            dt.Columns.Add("Titulo universitario");
            dt.Columns.Add("Descripción titulo universitario");
            dt.Columns.Add("Clase-condición de docente");
            dt.Columns.Add("Categoria de docente");

            dt.Columns.Add("Regimen de docente");
            dt.Columns.Add("Es Investigador?");
            dt.Columns.Add("Es docente pregrado?");
            dt.Columns.Add("Horas lectivas");
            dt.Columns.Add("Horas no lectivas");
            dt.Columns.Add("Horas de investigación (semanal)");
            dt.Columns.Add("Horas de dedicación (semanal)");
            dt.Columns.Add("Es docente destacado");
            dt.Columns.Add("Fecha de Ingreso a IE");
            dt.Columns.Add("Modalidad de Ingreso");

            foreach (var item in data)
            {
                string studentGrade = "No Especifica";
                string institutionGrade = "No Especifica";
                string countryGrade = "";
                string specialityGrade = "No Especifica";

                if (item.DoctoralDegrees != null)
                {
                    studentGrade = "Doctorado";
                    institutionGrade = item.DoctoralDegrees.InsitutionName;
                    countryGrade = item.DoctoralDegrees.Country;
                    specialityGrade = item.DoctoralDegrees.Speciality;
                }
                else if (item.MasterDegrees != null)
                {
                    studentGrade = "Maestría";
                    institutionGrade = item.MasterDegrees.InsitutionName;
                    countryGrade = item.MasterDegrees.Country;
                    specialityGrade = item.MasterDegrees.Speciality;
                }
                else if (item.ProfessionalTitles != null)
                {
                    studentGrade = "Título Profesional";
                    institutionGrade = item.ProfessionalTitles.InsitutionName;
                    countryGrade = item.ProfessionalTitles.Country;
                    specialityGrade = item.ProfessionalTitles.Speciality;
                }
                else if (item.BachelorDegrees != null)
                {
                    studentGrade = "Bachiller";
                    institutionGrade = item.BachelorDegrees.InsitutionName;
                    countryGrade = item.BachelorDegrees.Country;
                    specialityGrade = item.BachelorDegrees.Speciality;
                }
                else if (item.TechnicalStudies != null)
                {
                    studentGrade = "Estudio Técnico";
                    institutionGrade = item.TechnicalStudies.InsitutionName;
                    countryGrade = item.TechnicalStudies.Country;
                    specialityGrade = item.TechnicalStudies.Speciality;
                }
                else if (item.HighSchoolStudies != null)
                {
                    studentGrade = "Secundaria";
                    institutionGrade = item.HighSchoolStudies.InsitutionName;
                    countryGrade = item.HighSchoolStudies.Country;
                    specialityGrade = item.HighSchoolStudies.Speciality;
                }
                else if (item.ElementarySchoolStudies != null)
                {
                    studentGrade = "Primaria";
                    institutionGrade = item.ElementarySchoolStudies.InsitutionName;
                    countryGrade = item.ElementarySchoolStudies.Country;
                    specialityGrade = item.ElementarySchoolStudies.Speciality;
                }

                string finalPlace = "";
                string finalCountry = "";
                if (countryGrade == "Perú")
                {
                    finalPlace = countryGrade;
                }
                else if(string.IsNullOrEmpty(countryGrade))
                {
                    finalPlace = "";
                    finalCountry = "";
                }
                else
                {
                    finalPlace = "Extranjero";
                    finalCountry = countryGrade;
                }


                dt.Rows.Add("DNI", item.Dni, item.PaternalSurname, item.MaternalSurname, item.Name, item.Sex, item.BirthDate, item.TermName,"","",
                    item.Faculty, item.Career,item.LaborCategory ?? "","Docente", "",studentGrade,specialityGrade, institutionGrade, finalPlace, finalCountry,
                    "","","","","","", item.ProfessionalTitles == null ? "No": "Sí", item.ProfessionalTitles == null ? "": item.ProfessionalTitles.Speciality, item.LaborCondition?? "", item.TeacherDedication?? "",
                    item.LaborRegime?? "","","Si",item.LectiveHours, item.NoLectiveHours, "",$"{item.LectiveHours + item.NoLectiveHours}", "",item.JoinedDate,"");
            }


            dt.AcceptChanges();

            var fileName = $"ReporteDocentes.xlsx";
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
