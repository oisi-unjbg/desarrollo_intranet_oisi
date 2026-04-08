using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Preuniversitary;
using AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreunivresitaryPostulantViewModels;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Implementations;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("admin/postulantes")]
    public class PreuniversitaryPostulantController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IPreuniversitaryPostulantService _preuniversitaryPostulantService;
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;
        private readonly IRoleService _roleService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserService _userService;
        private readonly ICareerService _careerService;
        private readonly IPreuniversitaryGroupService _preuniversitaryGroupService;
        private readonly IPreuniversitaryCourseService _preuniversitaryCourseService;
        private readonly IPreuniversitaryUserGroupService _preuniversitaryUserGroupService;
        private readonly ISchoolService _schoolService;
        private readonly AkdemicContext _context;

        public PreuniversitaryPostulantController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            IPreuniversitaryPostulantService preuniversitaryPostulantService,
            IPreuniversitaryTermService preuniversitaryTermService,
            IRoleService roleService,
            IDataTablesService dataTablesService,
            IUserService userService,
            ICareerService careerService,
            IPreuniversitaryGroupService preuniversitaryGroupService,
            IPreuniversitaryCourseService preuniversitaryCourseService,
            IPreuniversitaryUserGroupService preuniversitaryUserGroupService,
            ISchoolService schoolService,
            AkdemicContext context
            ) : base(userManager, roleManager)
        {
            _storageCredentials = storageCredentials;
            _preuniversitaryPostulantService = preuniversitaryPostulantService;
            _preuniversitaryTermService = preuniversitaryTermService;
            _roleService = roleService;
            _dataTablesService = dataTablesService;
            _userService = userService;
            _careerService = careerService;
            _preuniversitaryGroupService = preuniversitaryGroupService;
            _preuniversitaryCourseService = preuniversitaryCourseService;
            _preuniversitaryUserGroupService = preuniversitaryUserGroupService;
            _schoolService = schoolService;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("obtener-fichas-postulantes")]
        public async Task<IActionResult> GetPostulantFiles(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryPostulantService.GetPostulantFileDatatable(parameters, searchValue);
            return Ok(result);
        }

        [HttpGet("obtener-postulantes-pre-inscritos")]
        public async Task<IActionResult> GetPostulantPreRegisters(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryPostulantService.GetPostulantPreRegistersDatatable(parameters, searchValue);
            return Ok(result);
        }

        [HttpGet("{id}/editar")]
        public async Task<IActionResult> EditPostulant(Guid id)
        {
            var data = await _preuniversitaryPostulantService.Get(id);

            School school = null;
            if (data.SecondaryEducationSchoolId.HasValue)
                school = await _schoolService.Get(data.SecondaryEducationSchoolId.Value);

            var model = new PostulantViewModel
            {
                Id = data.Id,

                Name = data.Name,
                PaternalLastName = data.PaternalSurname,
                MaternalLastName = data.MaternalSurname,

                Document = data.Document,
                InscriptionCode = data.Code,
                WebCode = data.WebCode,

                Sex = data.Sex,
                MaritalStatus = data.MaritalStatus,
                BirthDate = data.BirthDate.ToLocalDateFormat(),

                NationalityCountryCode = data.NationalityCountryId,
                NativeLanguage = data.NativeLanguage,
                SecondLanguage = data.SecondLanguage,

                BirthCountryCode = data.BirthCountryId,
                BirthDepartmentId = data.BirthDepartmentId,
                BirthProvinceId = data.BirthProvinceId,
                BirthDistrictId = data.BirthDistrictId,

                DepartmentId = data.DepartmentId,
                ProvinceId = data.ProvinceId,
                DistrictId = data.DistrictId,
                Address = data.Address,
                AddressReference = data.AddressReference,
                Zone = data.Zone,
                ZoneType = data.ZoneType,
                Road = data.Road,
                RoadType = data.RoadType,

                Email = data.Email,
                Phone = data.Phone,
                Cellphone1 = data.Cellphone1,
                Cellphone2 = data.Cellphone2,

                Representative = data.Representative,
                RepresentativeName = data.RepresentativeName,
                RepresentativePhone = data.RepresentativePhone,
                RepresentativeCellphone = data.RepresentativeCellphone,
                RepresentativeEmail = data.RepresentativeEmail,
                RepresentativeAddress = data.RepresentativeAddress,
                RepresentativeDocument = data.RepresentativeDocument,
                RepresentativeRelation = data.RepresentativeRelation,

                SecondaryEducationType = data.SecondaryEducationType,
                SecondaryEducationFinished = data.SecondaryEducationFinished,
                SecondaryEducationFinishedOther = data.SecondaryEducationFinishedOther,
                SecondaryEducationName = data.SecondaryEducationName,
                SecondaryEducationAddress = data.SecondaryEducationAddress,
                SecondaryEducationDepartmentId = school != null ? school.DepartmentId : null,
                SecondaryEducationProvinceId = school != null ? school.ProvinceId : null,
                //SecondaryEducationDistrictId = data.SecondaryEducationDistrictId,
                SecondaryEducationSchoolId = data.SecondaryEducationSchoolId,
                SecondaryEducationStarts = data.SecondaryEducationStarts.ToDefaultTimeZone().Year.ToString(),
                SecondaryEducationEnds = (data.SecondaryEducationEnds != null) ? data.SecondaryEducationEnds.Value.ToDefaultTimeZone().Year.ToString() : "",

                BroadcastMedium = data.BroadcastMedium,
                BroadcastMediumOther = data.BroadcastMediumOther,
                CareerId = data.CareerId,

                PaymentAmount = data.PaymentAmount,
                PaymentConcept = data.PaymentConcept,
                PaymentType = data.PaymentType,
                PaymentDate = data.PaymentDate.ToLocalDateFormat(),
                PaymentInvoice = data.PaymentInvoice,

                Preparation = data.Preparation,
                PostulantSituation = data.PostulantSituation,
                Postulation = data.Postulation,

                AdmissionType = data.AdmissionType,
                ChannelId = data.PreuniversitaryChannelId,
            };

            return View(model);
        }

        [HttpPost("{id}/editar")]
        public async Task<IActionResult> EditPostulant(Guid id, PostulantViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var postulant = await _preuniversitaryPostulantService.Get(id);

            postulant.Name = model.Name;
            postulant.PaternalSurname = model.PaternalLastName;
            postulant.MaternalSurname = model.MaternalLastName;
            postulant.FullName = $"{(string.IsNullOrEmpty(model.PaternalLastName) ? "" : $"{model.PaternalLastName} ")}{(string.IsNullOrEmpty(model.MaternalLastName) ? "" : $"{model.MaternalLastName}")}, {(String.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}";

            postulant.Document = model.Document;
            postulant.Code = model.InscriptionCode;
            postulant.WebCode = model.WebCode;

            postulant.Sex = model.Sex;
            postulant.MaritalStatus = model.MaritalStatus;
            postulant.BirthDate = ConvertHelpers.DatepickerToUtcDateTime(model.BirthDate);

            postulant.NationalityCountryId = model.NationalityCountryCode;
            postulant.NativeLanguage = model.NativeLanguage;
            postulant.SecondLanguage = model.SecondLanguage;

            postulant.BirthCountryId = model.BirthCountryCode;
            postulant.BirthDepartmentId = model.BirthDepartmentId;
            postulant.BirthProvinceId = model.BirthProvinceId;
            postulant.BirthDistrictId = model.BirthDistrictId;

            postulant.DepartmentId = model.DepartmentId;
            postulant.ProvinceId = model.ProvinceId;
            postulant.DistrictId = model.DistrictId;
            postulant.Address = model.Address;
            postulant.AddressReference = model.AddressReference;
            postulant.Zone = model.Zone;
            postulant.ZoneType = model.ZoneType;
            postulant.Road = model.Zone;
            postulant.RoadType = model.ZoneType;

            postulant.Email = model.Email;
            postulant.Phone = model.Phone;
            postulant.Cellphone1 = model.Cellphone1;
            postulant.Cellphone2 = model.Cellphone2;

            postulant.Representative = model.Representative;
            if (postulant.Representative != ConstantHelpers.REPRESENTATIVE_TYPE.NONE)
            {
                postulant.RepresentativeName = model.RepresentativeName;
                postulant.RepresentativePhone = model.RepresentativePhone;
                postulant.RepresentativeCellphone = model.RepresentativeCellphone;
                postulant.RepresentativeEmail = model.RepresentativeEmail;
                postulant.RepresentativeAddress = model.RepresentativeAddress;
                postulant.RepresentativeDocument = model.RepresentativeDocument;

                postulant.RepresentativeRelation = postulant.Representative == ConstantHelpers.REPRESENTATIVE_TYPE.OTHER ? model.RepresentativeRelation
                    : ConstantHelpers.REPRESENTATIVE_TYPE.VALUES[postulant.Representative];
            }

            if (model.SecondaryEducationType == ConstantHelpers.SECONDARY_EDUCATION_TYPE.FOREIGN)
            {
                //postulant.SecondaryEducationSchoolId = null;
                postulant.SecondaryEducationType = model.SecondaryEducationType;
                postulant.SecondaryEducationFinished = model.SecondaryEducationFinished;
                postulant.SecondaryEducationFinishedOther = (model.SecondaryEducationFinished != ConstantHelpers.FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE) ? "" : model.SecondaryEducationFinishedOther;

                postulant.SecondaryEducationName = model.SecondaryEducationName;
                postulant.SecondaryEducationAddress = model.SecondaryEducationAddress;

                //postulant.SecondaryEducationDepartmentId = null;
                //postulant.SecondaryEducationProvinceId = null;
                //postulant.SecondaryEducationDistrictId = null;

                postulant.SecondaryEducationStarts = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationStarts}");
                if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                    postulant.SecondaryEducationEnds = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationEnds}");
            }
            else
            {
                var school = await _schoolService.Get(model.SecondaryEducationSchoolId.Value);
                var schoolType = school.Type == ConstantHelpers.Admission.School.Type.PRIVATE_SCHOOL
                ? ConstantHelpers.SECONDARY_EDUCATION_TYPE.PRIVATE : ConstantHelpers.SECONDARY_EDUCATION_TYPE.PUBLIC;

                //postulant.SecondaryEducationSchoolId = school.Id;
                postulant.SecondaryEducationType = schoolType;
                postulant.SecondaryEducationFinished = model.SecondaryEducationFinished;
                postulant.SecondaryEducationFinishedOther = (model.SecondaryEducationFinished != ConstantHelpers.FINISHED_SECONDARY_EDUCATION.ANOTHER_CASE) ? "" : model.SecondaryEducationFinishedOther;

                postulant.SecondaryEducationName = $"{school.ModularCode} - {school.Name}";
                postulant.SecondaryEducationAddress = school.Address;

                //postulant.SecondaryEducationDepartmentId = school.DepartmentId;
                //postulant.SecondaryEducationProvinceId = school.ProvinceId;
                //postulant.SecondaryEducationDistrictId = school.DistrictId;

                postulant.SecondaryEducationStarts = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationStarts}");
                if (postulant.SecondaryEducationFinished == ConstantHelpers.FINISHED_SECONDARY_EDUCATION.YES)
                    postulant.SecondaryEducationEnds = ConvertHelpers.DatepickerToUtcDateTime($"01/01/{model.SecondaryEducationEnds}");
            }

            //postulant.IsPaid = true;

            postulant.PaymentAmount = model.PaymentAmount;
            postulant.PaymentConcept = model.PaymentConcept;
            postulant.PaymentDate = ConvertHelpers.DatepickerToUtcDateTime(model.PaymentDate);
            postulant.PaymentInvoice = model.PaymentInvoice;
            postulant.PaymentType = model.PaymentType;

            postulant.BroadcastMedium = model.BroadcastMedium;
            postulant.BroadcastMediumOther = (model.BroadcastMedium == ConstantHelpers.BROADCAST_MEDIUM.OTHER) ? "" : model.BroadcastMediumOther;

            postulant.Preparation = model.Preparation;
            postulant.Postulation = model.Postulation;
            postulant.PostulantSituation = model.PostulantSituation;

            postulant.PreuniversitaryChannelId = model.ChannelId;
            postulant.CareerId = model.CareerId;
            postulant.AdmissionType = model.AdmissionType;

            //postulant.PreuniversitaryTermId = applicationTerm.Id;
            //postulant.RegisterDate = DateTime.UtcNow;
            await _preuniversitaryPostulantService.Update(postulant);

            return Ok();
        }

        [HttpGet("pre-inscritos")]
        public IActionResult PreRegisteredPostulant()
        {
            return View();
        }

        [HttpPost("pagar/post")]
        public async Task<IActionResult> Paid(Guid id)
        {
            var lstTemporal = new List<PreuniversitaryUserGroup>();
            var postulant = await _preuniversitaryPostulantService.Get(id);
            if (postulant == null)
            {
                return BadRequest("El postulante no existe");
            }
            if (postulant.IsPaid == true)
            {
                return BadRequest("El postulante ya realizó su pago");
            }
            else
            {
                postulant.IsPaid = true;
                var currentTerm = await _preuniversitaryTermService.GetActivePreUniversitaryApplicationTerm();

                if (await _userService.AnyByEmail(postulant.Email))
                {
                    return BadRequest("Ya existe un usuario con el mismo email.");
                }
                if (await _userService.AnyByDni(postulant.Document))
                {
                    return BadRequest("Ya existe un usuario con el mismo DNI.");
                }
                if (await _careerService.Get(postulant.CareerId) == null)
                {
                    return BadRequest("No se encuentra la carrera establecida en la postulación");
                }

                var courses = await _preuniversitaryCourseService.GetAllByCareerId(postulant.CareerId);

                var lstVerificationCourses = courses;
                if (courses == null || courses.Count == 0)
                {
                    return BadRequest("Asegurese que existe algun curso para la carrera");
                }
                else
                {
                    var countCourses = courses.Count();
                }

                //using (var transaction = await _context.Database.BeginTransactionAsync())
                //{
                //    try
                //    {

                //    }
                //    catch (Exception e)
                //    {
                //        throw;
                //    }

                //}

                var entity = new ApplicationUser
                {
                    Name = postulant.Name,
                    MaternalSurname = postulant.MaternalSurname,
                    PaternalSurname = postulant.PaternalSurname,
                    FullName = $"{(string.IsNullOrEmpty(postulant.PaternalSurname) ? "" : $"{postulant.PaternalSurname} ")}{(string.IsNullOrEmpty(postulant.MaternalSurname) ? "" : $"{postulant.MaternalSurname}")} {(string.IsNullOrEmpty(postulant.Name) ? "" : $"{postulant.Name}")}",
                    Email = postulant.Email,
                    BirthDate = postulant.BirthDate,
                    Dni = postulant.Document,
                    UserName = postulant.Document,
                    CivilStatus = Byte.Parse(postulant.MaritalStatus.ToString()),
                    Address = postulant.Address,
                    DepartmentId = postulant.DepartmentId,
                    ProvinceId = postulant.ProvinceId,
                    DistrictId = postulant.DistrictId,
                    PhoneNumber = string.IsNullOrEmpty(postulant.Phone) ? postulant.Cellphone1 : postulant.Phone,
                    Sex = postulant.Sex
                };
                await _userService.Insert(entity);
                await _userService.AddToRole(entity, ConstantHelpers.ROLES.PRE_UNIVERSITARY_STUDENTS);

                foreach (var course in courses)
                {
                    var lstGroups = await _preuniversitaryGroupService.GetAllByTermIdAndCourseId(currentTerm.Id, course.Id);
                    foreach (var group in lstGroups)
                    {
                        var userGroupCount = await _preuniversitaryUserGroupService.GetCountByGroupId(group.Id);
                        if (group.Capacity == 0)
                        {
                            continue;
                        }
                        if (userGroupCount == group.Capacity)
                        {
                            continue;
                        }
                        if (lstTemporal.Where(x => x.PreuniversitaryGroup.PreuniversitaryCourseId == course.Id).Any(x => x.ApplicationUserId == entity.Id))
                        {
                            break;
                        }
                        var userGroupEntity = new PreuniversitaryUserGroup();
                        userGroupEntity.ApplicationUserId = entity.Id;
                        userGroupEntity.PreuniversitaryGroup = group;
                        lstTemporal.Add(userGroupEntity);
                    }

                }
                if (lstTemporal.Count == lstVerificationCourses.Count)
                {
                    await _preuniversitaryUserGroupService.InsertRange(lstTemporal);
                    return Ok();
                }
                else
                {
                    postulant.IsPaid = false;
                    var role = await _roleService.GetByName(ConstantHelpers.ROLES.PRE_UNIVERSITARY_STUDENTS);
                    await _userService.RemoveFromRole(entity, role);
                    await _userService.Delete(entity);
                    return BadRequest("No se pudo matricular el postulante en todos los cursos , porfavor revisar las vacantes en los grupos correspondientes");
                }
            }
        }

        [HttpPost("cargar-resultados")]
        public async Task<IActionResult> LoadExcelResults(Guid termId ,IFormFile file)
        {
            var postulants = await _context.PreuniversitaryPostulants.Where(x => x.PreuniversitaryTermId == termId && x.IsPaid).ToListAsync();
            var rowIndex = 2;

            using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                try
                {
                    var workbookPart = spreadsheetDocument.WorkbookPart;
                    foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                    {
                        if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                            continue;

                        foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                        {
                            var cells = row.Elements<Cell>();
                            if (cells.Count() < 3) continue;


                            var postulantDocument = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                            var finalScore = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));

                            if (string.IsNullOrEmpty(postulantDocument))
                                continue;

                            var postulant = postulants.FirstOrDefault(x => x.Document == postulantDocument);
                            if (postulant == null) continue;

                            var isDecimal = decimal.TryParse(finalScore, out decimal decimalFinalScore);

                            postulant.FinalScore = decimalFinalScore;

                            var entryState = CORE.Helpers.OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                            if (!string.IsNullOrEmpty(entryState))
                            {
                                switch (entryState.ToUpper())
                                {
                                    case "SI":
                                    case "SÍ":
                                        postulant.AdmissionState = ConstantHelpers.Admission.Postulant.AdmissionState.ADMITTED;
                                        break;
                                    default:
                                        postulant.AdmissionState = ConstantHelpers.Admission.Postulant.AdmissionState.NOT_ADMITTED;
                                        break;
                                }
                            }

                            rowIndex++;
                        }
                    }
                }
                catch (Exception)
                {
                    rowIndex++;
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

    }
}
