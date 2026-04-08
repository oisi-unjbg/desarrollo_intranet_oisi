using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Controllers
{
    [Route("jobs")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    public class JobController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IPostulantService _postulantService;

        public JobController(AkdemicContext context, IConfigurationService configurationService,
            IPostulantService postulantService) : base(configurationService)
        {
            _context = context;
            _postulantService = postulantService;
        }

        /// <summary>
        /// Genera los codigos de los estudiantes
        /// </summary>
        /// <param name="format">Formato para el codigo</param>
        /// <param name="year">Año</param>
        /// <param name="period">Periodo</param>
        /// <param name="career">Escuela profesional</param>
        /// <param name="modality">Modalidad de Admisión</param>
        /// <param name="correlative">Correlativo</param>
        /// <returns>Retorna el codigo del estudiante</returns>
        private string GenerateStudentCode(string format, string year, string period, string career, string modality, string correlative)
        {
            var array = format.ToCharArray();
            var result = "";

            var prevChar = "";
            var text = "";

            foreach (var c in array)
            {
                if (prevChar != "")
                {
                    if (prevChar == c.ToString())
                    {
                        text = $"{text}{c}";
                    }
                    else
                    {
                        var length = text.Length;
                        var part = "";
                        switch (prevChar)
                        {
                            case "y":
                                part = year.PadLeft(length, '0');
                                part = part.Substring(part.Length - length);
                                result = $"{result}{part}";
                                break;
                            case "p":
                                part = period.PadLeft(length, '0');
                                part = part.Substring(part.Length - length);
                                result = $"{result}{part}";
                                break;
                            case "c":
                                part = career.PadLeft(length, '0');
                                part = part.Substring(part.Length - length);
                                result = $"{result}{part}";
                                break;
                            case "m":
                                part = modality.PadLeft(length, '0');
                                part = part.Substring(part.Length - length);
                                result = $"{result}{part}";
                                break;
                            case "r":
                                part = correlative.PadLeft(length, '0');
                                part = part.Substring(part.Length - length);
                                result = $"{result}{part}";
                                break;
                            default:
                                result = $"{result}{text}";
                                break;
                        }

                        text = c.ToString();
                        prevChar = c.ToString();
                    }
                }
                else
                {
                    text = c.ToString();
                    prevChar = c.ToString();
                }
            }

            if (prevChar != "")
            {
                var length = text.Length;
                string part;
                switch (prevChar)
                {
                    case "y":
                        part = year.PadLeft(length, '0');
                        part = part.Substring(part.Length - length);
                        result = $"{result}{part}";
                        break;
                    case "p":
                        part = period.PadLeft(length, '0');
                        part = part.Substring(part.Length - length);
                        result = $"{result}{part}";
                        break;
                    case "c":
                        part = career.PadLeft(length, '0');
                        part = part.Substring(part.Length - length);
                        result = $"{result}{part}";
                        break;
                    case "m":
                        part = modality.PadLeft(length, '0');
                        part = part.Substring(part.Length - length);
                        result = $"{result}{part}";
                        break;
                    case "r":
                        part = correlative.PadLeft(length, '0');
                        part = part.Substring(part.Length - length);
                        result = $"{result}{part}";
                        break;
                    default:
                        result = $"{result}{text}";
                        break;
                }
            }

            return result;
        }


        /// <summary>
        /// Genera una cantidad deseada de postulantes
        /// </summary>
        /// <param name="count">Cantidad</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [AllowAnonymous]
        [HttpGet("registrar/postulantes")]
        [HttpGet("registrar/postulantes/{count}")]
        public async Task<IActionResult> CreatePostulants(int count = 1)
        {
            var applicationTerms = await _context.ApplicationTerms
                .Where(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE)
                .Include(x => x.Term)
                .ToListAsync();

            var district = await _context.Districts.OrderBy(x => Guid.NewGuid()).FirstOrDefaultAsync();
            var province = await _context.Provinces.Where(x => x.Id == district.ProvinceId).FirstOrDefaultAsync();
            var department = await _context.Departments.Where(x => x.Id == province.DepartmentId).FirstOrDefaultAsync();
            var country = await _context.Countries.Where(x => x.Id == department.CountryId).FirstOrDefaultAsync();

            var careers = await _context.Careers.ToListAsync();
            var academicPrograms = await _context.AcademicPrograms.ToListAsync();
            var campuses = await _context.Campuses.ToListAsync();

            var birthDate = CORE.Helpers.ConvertHelpers.DatepickerToDatetime("01/01/1990");
            var emailSuffix = "@akdemic.pe";

            var postulantCodeFormat = await GetConfigurationValue(ConstantHelpers.Configuration.AdmissionManagement.POSTULANT_CODE_FORMAT);

            var isPrevPayment = bool.Parse(await GetConfigurationValueByKey(ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_BANK));

            foreach (var applicationTerm in applicationTerms)
            {
                var admissionTypes = await _context.ApplicationTermAdmissionTypes
                    .Where(x => x.ApplicationTermId == applicationTerm.Id)
                    .Select(x => x.AdmissionType)
                    .ToListAsync();

                if (admissionTypes.Count == 0) continue;

                var rnd = new Random();
                var postulants = new List<Postulant>();

                for (var i = 0; i < count; i++)
                {
                    var dni = rnd.Next(10000000, 99999999);
                    var admissionType = admissionTypes[rnd.Next(admissionTypes.Count)];
                    var career = careers[rnd.Next(careers.Count)];
                    var academicProgram = academicPrograms.FirstOrDefault(x => x.CareerId == career.Id);
                    var campus = campuses[rnd.Next(campuses.Count)];

                    var postulant = new Postulant
                    {
                        AdmissionTypeId = admissionType.Id,
                        ApplicationTermId = applicationTerm.Id,
                        BirthCountryId = country.Id,
                        BirthDepartmentId = department.Id,
                        BirthDistrictId = district.Id,
                        BirthProvinceId = province.Id,

                        SecondaryEducationDepartmentId = department.Id,
                        SecondaryEducationProvinceId = province.Id,
                        SecondaryEducationDistrictId = district.Id,
                        SecondaryEducationName = "---",
                        SecondaryEducationType = ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC,
                        SecondaryEducationFinished = ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES,
                        SecondaryEducationStarts = ConvertHelpers.DatepickerToDatetime("01/01/2010"),
                        SecondaryEducationEnds = ConvertHelpers.DatepickerToDatetime("10/12/2014"),

                        AcademicProgramId = academicProgram != null ? academicProgram.Id : (Guid?)null,
                        CareerId = career.Id,
                        DepartmentId = department.Id,
                        DistrictId = district.Id,
                        NationalityCountryId = country.Id,
                        ProvinceId = province.Id,

                        Name = GetRandomName(rnd),
                        PaternalSurname = GetRandomLastName(rnd),
                        MaternalSurname = GetRandomLastName(rnd),

                        Document = dni.ToString(),
                        Sex = CORE.Helpers.ConstantHelpers.SEX.MALE,
                        BirthDate = birthDate,
                        MaritalStatus = ConstantHelpers.MARITAL_STATUS.SINGLE,
                        Address = "---",
                        Email = $"{dni}{emailSuffix}",
                        WorkingCurrently = false,
                        Representative = ConstantHelpers.REPRESENTATIVE_TYPE.NONE,
                        Childrens = 0,
                        BroadcastMedium = ConstantHelpers.BROADCAST_MEDIUM.INTERNET,
                        AdmissionState = 0,
                        RegisterDate = DateTime.UtcNow,
                        HasOtherSuperiorEducation = false,
                        SuperiorEducationStarts1 = DateTime.UtcNow,
                        HasTwoSuperiorEducations = false,
                        SuperiorEducationStarts2 = DateTime.UtcNow,
                        Campus = campus,

                        PaidAdmission = admissionType.IsExonerated || isPrevPayment
                    };

                    //var userCodePrefix = "";

                    //if (careerFlag) userCodePrefix = $"{userCodePrefix}{career.Code}";
                    //if (documentFlag) userCodePrefix = $"{userCodePrefix}{postulant.Document}";

                    //if (codeCorrelativeDigits > 0)
                    //{
                    //    var usersWithCodeExist = await _context.Postulants
                    //    .Where(x => x.Code.ToUpper().StartsWith(userCodePrefix) && x.ApplicationTermId == applicationTerm.Id)
                    //    .OrderByDescending(x => x.Code)
                    //    .Select(x => x.Code)
                    //    .FirstOrDefaultAsync();

                    //    var userCodeSufix = usersWithCodeExist == null ? 1 : int.Parse(usersWithCodeExist.Substring(userCodePrefix.Length)) + 1;
                    //    postulant.Code = userCodePrefix + userCodeSufix.ToString().PadLeft(codeCorrelativeDigits, '0');

                    //    while (await _context.Postulants.AnyAsync(x => x.Code == postulant.Code && x.ApplicationTermId == applicationTerm.Id) || postulants.Any(x => x.Code == postulant.Code && x.ApplicationTermId == applicationTerm.Id))
                    //    {
                    //        userCodeSufix++;
                    //        postulant.Code = userCodePrefix + userCodeSufix.ToString().PadLeft(codeCorrelativeDigits, '0');
                    //    }
                    //}
                    //else
                    //{
                    //    postulant.Code = userCodePrefix;
                    //}

                    var year = applicationTerm.Term.Year.ToString();
                    var period = applicationTerm.Term.Number ?? "0";

                    var correlative = 1;

                    var lastCreatedPostulant = await _context.Postulants
                        .Where(x => x.ApplicationTermId == postulant.ApplicationTermId)
                        .OrderByDescending(x => x.CreatedAt)
                        .FirstOrDefaultAsync();

                    var correlativeStart = postulantCodeFormat.IndexOf('r');
                    var correlativeEnd = postulantCodeFormat.LastIndexOf('r');
                    var correlativeLength = correlativeStart >= 0 ? correlativeEnd - correlativeStart + 1 : 0;
                    if (lastCreatedPostulant != null)
                    {
                        var text = lastCreatedPostulant.Code.Substring(correlativeStart, correlativeLength);
                        if (!string.IsNullOrEmpty(text))
                            correlative = int.Parse(lastCreatedPostulant.Code.Substring(correlativeStart, correlativeLength)) + 1;
                    }

                    var userCode = GenerateStudentCode(postulantCodeFormat, year, period, career.Code, admissionType.Abbreviation, correlative.ToString());

                    //var additionalFormat = "";
                    //if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNAJMA)
                    //{
                    //    var characters = "abcdefghijk";
                    //    var rand = new Random();
                    //    var index = rand.Next(characters.Length);
                    //    additionalFormat = characters[index].ToString();
                    //}
                    //userCode += additionalFormat;

                    var currentPostulants = await _context.Postulants.Where(x => x.ApplicationTermId == postulant.ApplicationTermId).Select(x => x.Code).ToListAsync();
                    var test = currentPostulants.Any(x => int.Parse(x.Substring(correlativeStart, correlativeLength)) == correlative);

                    while (currentPostulants.Any(x => int.Parse(x.Substring(correlativeStart, correlativeLength)) == correlative)
                        || postulants.Any(x => int.Parse(x.Code.Substring(correlativeStart, correlativeLength)) == correlative && x.ApplicationTermId == applicationTerm.Id))
                    //while (await _context.Postulants.AnyAsync(x => x.Code.ToUpper() == userCode.ToUpper() && x.ApplicationTermId == postulant.ApplicationTermId)
                    //    || postulants.Any(x => x.Code.ToUpper() == userCode.ToUpper() && x.ApplicationTermId == applicationTerm.Id))
                    {
                        correlative++;
                        userCode = GenerateStudentCode(postulantCodeFormat, year, period, career.Code, admissionType.Abbreviation, correlative.ToString());
                        //userCode += additionalFormat;
                    }

                    postulant.Code = userCode;

                    postulants.Add(postulant);
                }

                await _context.Postulants.AddRangeAsync(postulants);
                await _context.SaveChangesAsync();

                var concepts = await _context.Concepts.ToListAsync();

                var payments = new List<Payment>();
                foreach (var postulant in postulants)
                {
                    var admissionType = admissionTypes.FirstOrDefault(x => x.Id == postulant.AdmissionTypeId);
                    if (admissionType.IsExonerated) continue;

                    var inscriptionFeeCost = 0.00M;
                    var inscriptionFeeSubtotal = 0.00M;
                    var inscriptionFeeIgv = 0.00M;
                    var inscriptionConceptId = postulant.SecondaryEducationType == CORE.Helpers.ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE ? admissionType.PrivateSchoolConceptId
                        : admissionType.PublicSchoolConceptId;

                    if (!inscriptionConceptId.HasValue) continue;

                    var inscripcionConcept = concepts.FirstOrDefault(x => x.Id == inscriptionConceptId);
                    inscriptionFeeCost = inscripcionConcept.Amount;
                    inscriptionFeeSubtotal = inscriptionFeeCost / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                    inscriptionFeeIgv = inscriptionFeeCost - inscriptionFeeSubtotal;

                    var payment = new Payment
                    {
                        EntityId = postulant.Id,
                        Description = inscripcionConcept.Description,
                        SubTotal = inscriptionFeeSubtotal,
                        IgvAmount = inscriptionFeeIgv,
                        Discount = 0,
                        Total = inscriptionFeeCost,
                        Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.POSTULANT_PAYMENT,
                        ConceptId = inscripcionConcept.Id,
                        Status = isPrevPayment ? CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID : CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PENDING,
                        IsBankPayment = isPrevPayment,
                        OperationCodeB = isPrevPayment ? "JOB" : null,
                        OperationType = isPrevPayment ? ConstantHelpers.PAYMENT.OperationType.BANK : ConstantHelpers.PAYMENT.OperationType.NONE
                    };

                    payments.Add(payment);
                }

                await _context.Payments.AddRangeAsync(payments);
                await _context.SaveChangesAsync();
            }

            return Ok($"Se cargaron {count} registros nuevos de postulantes por cada proceso activo");
        }

        /// <summary>
        /// Obtiene un Nombre aleatorio
        /// </summary>
        /// <param name="rnd">Objeto para el random</param>
        /// <returns>Retorna el nombre</returns>
        private string GetRandomName(Random rnd)
        {
            var names = new[]
            {
                "Rashad",
                "London",
                "Adelyn",
                "Ayana",
                "Destiny",
                "Gideon",
                "Leia",
                "Kendrick",
                "Amiah",
                "Julius",
                "Micah",
                "Issac",
                "Jase",
                "Sophia",
                "Isis",
                "Liliana",
                "Jordan",
                "Jay",
                "Aubrie",
                "Adison",
                "Allen",
                "Todd",
                "Micaela",
                "Julissa",
                "Annika",
                "Peyton",
                "Tiana",
                "Beau",
                "Max",
                "Johnathan",
                "Fiona",
                "Rayan",
                "Amelia",
                "Frank",
                "Gunnar",
                "Adrienne",
                "Miah",
                "Lincoln",
                "Jeremy",
                "Heath",
                "Camila",
                "Pamela",
                "Braxton",
                "Warren",
                "Gavyn",
                "Jazmine",
                "Nikhil",
                "Mekhi",
                "Jamie",
                "Eli"
            };
            return names[rnd.Next(names.Length)];
        }

        /// <summary>
        /// Obtiene el apellido aleatorio
        /// </summary>
        /// <param name="rnd">Objeto para el random</param>
        /// <returns>Retorna el apellido</returns>
        private string GetRandomLastName(Random rnd)
        {
            var lastnames = new[]
            {
                "Arellano",
                "Dunn",
                "Friedman",
                "Mclaughlin",
                "Norris",
                "Olson",
                "Santana",
                "Bass",
                "Evans",
                "Ho",
                "Davenport",
                "Marks",
                "Chandler",
                "Osborne",
                "Fuller",
                "Combs",
                "Bradford",
                "Curtis",
                "Green",
                "Vega",
                "Peck",
                "Love",
                "Moreno",
                "Mcdonald",
                "Ramirez",
                "Carter",
                "Spence",
                "Acevedo",
                "Solomon",
                "Schmitt",
                "Hicks",
                "Key",
                "Hampton",
                "Whitehead",
                "Schwartz",
                "Frye",
                "Webster",
                "Wagner",
                "Riddle",
                "Montes",
                "Gamble",
                "Allen",
                "Sparks",
                "Hays",
                "Walsh",
                "Reilly",
                "Ramos",
                "Tucker",
                "Morales",
                "Miles"
            };
            return lastnames[rnd.Next(lastnames.Length)];
        }

        /// <summary>
        /// Obtiene la configuración segun la llave
        /// </summary>
        /// <param name="key">Llave de configuracion</param>
        /// <returns>Retorna la configuración</returns>
        private async Task<string> GetConfigurationValueByKey(string key)
        {
            var configuration = await _context.Configurations.FirstOrDefaultAsync(x => x.Key == key);

            if (configuration == null)
            {
                var value = ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.EconomicManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.EconomicManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.DegreeManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.DegreeManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.DocumentaryProcedureManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.DocumentaryProcedureManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.AdmissionManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.AdmissionManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.IntranetManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.IntranetManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.JobExchangeManagement.DEFAULT_VALUES.ContainsKey(key) ? ConstantHelpers.Configuration.JobExchangeManagement.DEFAULT_VALUES[key]
                    : ConstantHelpers.Configuration.General.DEFAULT_VALUES[key];

                configuration = new ENTITIES.Models.Configuration
                {
                    Key = key,
                    Value = value
                };

                await _context.Configurations.AddAsync(configuration);
                await _context.SaveChangesAsync();
            }

            return configuration.Value;
        }

        [HttpGet("cargar-escuelas")]
        public async Task<IActionResult> CreateSchoolsFromPostulants()
        {
            var postulantSchools = await _context.Postulants
                .Where(x => !string.IsNullOrEmpty(x.SecondaryEducationName))
                .Select(x => new
                {
                    x.SecondaryEducationAddress,
                    x.SecondaryEducationDepartmentId,
                    x.SecondaryEducationDistrictId,
                    x.SecondaryEducationProvinceId,
                    x.SecondaryEducationName,
                    x.SecondaryEducationType,
                    x.DepartmentId,
                    x.ProvinceId,
                    x.DistrictId
                })
                .ToListAsync();

            var schools = await _context.Schools.ToListAsync();
            var newSchools = new List<School>();
            foreach (var item in postulantSchools)
            {
                var school = new School
                {
                    Address = item.SecondaryEducationAddress,
                    DepartmentId = item.SecondaryEducationDepartmentId.HasValue ? item.SecondaryEducationDepartmentId.Value : item.DepartmentId,
                    DistrictId = item.SecondaryEducationDistrictId.HasValue ? item.SecondaryEducationDistrictId.Value : item.DistrictId,
                    IsSchooled = true,
                    LocalCode = null,
                    ModularCode = null,
                    Name = item.SecondaryEducationName.ToUpper(),
                    ProvinceId = item.SecondaryEducationProvinceId.HasValue ? item.SecondaryEducationProvinceId.Value : item.ProvinceId,
                    Type = item.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC ? ConstantHelpers.Admission.School.Type.DIRECT_MANAGEMENT_PUBLIC_SCHOOL
                    : item.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE ? ConstantHelpers.Admission.School.Type.PRIVATE_SCHOOL
                    : ConstantHelpers.Admission.School.Type.DIRECT_MANAGEMENT_PUBLIC_SCHOOL,
                    UbigeoCode = null
                };

                if (schools.Any(x => x.Name.ToUpper() == school.Name && x.DistrictId == school.DistrictId)
                    || newSchools.Any(x => x.Name.ToUpper() == school.Name && x.DistrictId == school.DistrictId))
                    continue;

                newSchools.Add(school);
            }

            await _context.Schools.AddRangeAsync(newSchools);
            await _context.SaveChangesAsync();

            schools = await _context.Schools.ToListAsync();

            var postulants = await _context.Postulants.Where(x => !string.IsNullOrEmpty(x.SecondaryEducationName)).ToListAsync();

            foreach (var item in postulants)
            {
                var schoolDistrictId = item.SecondaryEducationDistrictId.HasValue ? item.SecondaryEducationDistrictId : item.DistrictId;
                var school = schools.FirstOrDefault(x => x.Name.ToUpper() == item.SecondaryEducationName.ToUpper() && x.DistrictId == schoolDistrictId);

                item.SecondaryEducationSchoolId = school.Id;
            }
            await _context.SaveChangesAsync();

            return Ok($"Se cargaron {newSchools.Count} escuelas nuevas");
        }

        public async Task<IActionResult> TestGeneratePostulantCode()
        {
            var applicationTerm = await _context.ApplicationTerms
                .Where(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE)
                .FirstOrDefaultAsync();
            var admissionType = await _context.AdmissionTypes.FirstOrDefaultAsync();
            var career = await _context.Careers.FirstOrDefaultAsync();

            var postulant = new Postulant
            {
                CareerId = career.Id,
                AdmissionTypeId = admissionType.Id,
                ApplicationTermId = applicationTerm.Id,
            };

            await _postulantService.InsertPostulant(postulant, false);

            return Ok("Finalizo");
        }
    }
}
