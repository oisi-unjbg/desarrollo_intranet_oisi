using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionTypeViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/tipos-admision")]
    public class AdmissionTypeController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IAdmissionRequirementService _admissionRequirementService;
        private readonly IPostulantCardSectionService _postulantCardSectionService;
        private readonly IConceptService _conceptService;
        private readonly ISpecialCaseService _specialCaseService;

        public AdmissionTypeController(IOptions<CloudStorageCredentials> storageCredentials,
            IAdmissionTypeService admissionTypeService,
            IAdmissionRequirementService admissionRequirementService,
            IPostulantCardSectionService postulantCardSectionService,
            IConceptService conceptService,
            IConfigurationService configurationService,
            IDataTablesService dataTablesService,
            ISpecialCaseService specialCaseService
            ) : base(configurationService, dataTablesService)
        {
            _storageCredentials = storageCredentials;
            _admissionTypeService = admissionTypeService;
            _admissionRequirementService = admissionRequirementService;
            _postulantCardSectionService = postulantCardSectionService;
            _conceptService = conceptService;
            _specialCaseService = specialCaseService;
        }

        /// <summary>
        /// Obtiene la vista inicia de los tipos de admisión
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de las categorias de los tipos de admisión
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAdmissionTypesCategories(string search, bool showInactive)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _admissionTypeService.GetAdmissionTypesCategories(sentParameters, search, showInactive);

            return Ok(result);
        }
        /// <summary>
        /// Obtiene un tipo de admisión en especifico
        /// </summary>
        /// <param name="id">Identificador del tipo de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetAdmissionType(Guid id)
        {
            var result = await _admissionTypeService.GetAdmissionTypeById(id);
            if (result == null)
                return Ok();

            var at = new AdmissionTypeViewModel()
            {
                Id = result.Id,
                Name = result.Name,
                Abreviation = result.Abbreviation,
                IsTransfer = result.IsTransfer,
                Resolution = result.Resolution,
                ResolutionDate = result.ResolutionDate.ToString("dd/MM/yyyy"),
                ResolutionFile = result.ResolutionFile,
                IsExonerated = result.IsExonerated,
                ValidityStart = result.ValidityStart.HasValue ? result.ValidityStart.Value.ToString("dd/MM/yyyy") : null,
                ValidityEnd = result.ValidityEnd.HasValue ? result.ValidityEnd.Value.ToString("dd/MM/yyyy") : null,
                IsPermanent = result.IsPermanent,
                PublicConceptId = result.PublicSchoolConceptId,
                PrivateConceptId = result.PrivateSchoolConceptId,
                Type = result.Type,
                ForeignConceptId = result.ForeignSchoolConceptId,
                IsActive = result.IsActive
            };
            return Ok(at);
        }

        /// <summary>
        /// Obtiene la vista para agregar un nuevo tipo de admision
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("agregar")]
        public async Task<IActionResult> Add()
        {
            ViewBag.DeferredConcept = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TYPE_OF_SCHOOL_PAYMENT);
            return View();
        }

        /// <summary>
        /// Agrega un tipo de admisión
        /// </summary>
        /// <param name="model">Modelo que contiene el tipo de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("registrar/post")]
        public async Task<IActionResult> AddAdmissionType(AdmissionTypeViewModel model)
        {
            ViewBag.DeferredConcept = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TYPE_OF_SCHOOL_PAYMENT);

            var at = new AdmissionType
            {
                Name = model.Name,
                Abbreviation = model.Abreviation,
                //IsValid = model.IsValid,
                Resolution = model.Resolution,
                ResolutionDate = ConvertHelpers.DatepickerToDatetime(model.ResolutionDate),
                Type = model.Type,
                //IsForGraduatedStudents = model.IsForGraduatedStudents,
                IsTransfer = model.IsTransfer,
                IsExonerated = model.IsExonerated,
                //IsRegular = model.IsRegular,
                IsPermanent = model.IsPermanent,
                IsExoneratedEnrollment = model.IsExoneratedEnrollment
            };

            if (model.ResolutionFilePath != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(at.ResolutionFile))
                    await storage.TryDelete(at.ResolutionFile, ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS);
                at.ResolutionFile = await storage.UploadFile(model.ResolutionFilePath.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.ResolutionFilePath.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);
            }

            if (model.IsPermanent != true)
            {
                at.ValidityStart = ConvertHelpers.DatepickerToDatetime(model.ValidityStart);
                at.ValidityEnd = ConvertHelpers.DatepickerToDatetime(model.ValidityEnd);
            }
            else
            {
                at.ValidityStart = null;
                at.ValidityEnd = null;
            }
            var deferredConcept = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TYPE_OF_SCHOOL_PAYMENT);

            if (!model.IsExonerated)
            {
                if (bool.Parse(deferredConcept))
                {
                    at.PublicSchoolConceptId = model.PublicConceptId;
                    at.PrivateSchoolConceptId = model.PrivateConceptId;
                    at.ForeignSchoolConceptId = model.ForeignConceptId;
                }
                else
                {
                    at.PublicSchoolConceptId = model.PublicConceptId;
                    at.PrivateSchoolConceptId = model.PublicConceptId;
                    at.ForeignSchoolConceptId = model.PublicConceptId;
                }
            }
            else
            {
                at.PublicSchoolConceptId = null;
                at.PrivateSchoolConceptId = null;
            }

            await _admissionTypeService.InsertAdmissionType(at);

            return await ReturnResult(model, at);
        }

        /// <summary>
        /// Obtiene la vista para editar el tipo de admisión
        /// </summary>
        /// <param name="id">Identificador del tipo de admisión</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            ViewBag.DeferredConcept = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TYPE_OF_SCHOOL_PAYMENT);

            return View();
        }

        /// <summary>
        /// Edita el tipo de admisión
        /// </summary>
        /// <param name="model">Modelo que contiene el tipo de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditSurvey(AdmissionTypeViewModel model)
        {
            ViewBag.DeferredConcept = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TYPE_OF_SCHOOL_PAYMENT);

            AdmissionType at;
            //begin
            if (model.Id != Guid.Empty)
                at = await _admissionTypeService.GetAdmissionTypeById(model.Id);
            else
                at = new AdmissionType();
            // fill 
            if (model.ResolutionFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(at.ResolutionFile))
                {
                    await storage.TryDelete(at.ResolutionFile, ConstantHelpers.CONTAINER_NAMES.ADMISSIONTYPE);
                }
                at.ResolutionFile = await storage.UploadProductBinary(model.ResolutionFilePath.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.ADMISSIONTYPE);
            }
            if (model.ResolutionFilePath != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(at.ResolutionFile))
                    await storage.TryDelete(at.ResolutionFile, ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS);
                at.ResolutionFile = await storage.UploadFile(model.ResolutionFilePath.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.ResolutionFilePath.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ADMISSION);
            }
            at.Name = model.Name;
            at.Abbreviation = model.Abreviation;
            at.Resolution = model.Resolution;
            at.ResolutionDate = ConvertHelpers.DatepickerToDatetime(model.ResolutionDate);
            at.Type = model.Type;
            at.IsExonerated = model.IsExonerated;
            at.IsExoneratedEnrollment = model.IsExoneratedEnrollment;
            //at.IsValid = model.IsValid;
            //at.IsRegular = model.IsRegular;
            at.IsTransfer = model.IsTransfer;
            at.IsPermanent = model.IsPermanent;
            //at.IsForGraduatedStudents = model.IsForGraduatedStudents;

            if (model.IsPermanent != true)
            {
                at.ValidityStart = ConvertHelpers.DatepickerToDatetime(model.ValidityStart);
                at.ValidityEnd = ConvertHelpers.DatepickerToDatetime(model.ValidityEnd);
            }
            else
            {
                at.ValidityStart = null;
                at.ValidityEnd = null;
            }

            var deferredConcept = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TYPE_OF_SCHOOL_PAYMENT);
            if (!model.IsExonerated)
            {
                if (bool.Parse(deferredConcept))
                {
                    at.PublicSchoolConceptId = model.PublicConceptId;
                    at.PrivateSchoolConceptId = model.PrivateConceptId;
                    at.ForeignSchoolConceptId = model.ForeignConceptId;
                }
                else
                {
                    at.PublicSchoolConceptId = model.PublicConceptId;
                    at.PrivateSchoolConceptId = model.PublicConceptId;
                    at.ForeignSchoolConceptId = model.PublicConceptId;
                }
            }
            else
            {
                at.PublicSchoolConceptId = null;
                at.PrivateSchoolConceptId = null;
            }

            at.IsActive = model.IsActive;

            if (model.Id == Guid.Empty)
                await _admissionTypeService.InsertAdmissionType(at);
            else
                await _admissionTypeService.UpdateAdmissionType(at);

            return await ReturnResult(model, at);
        }

        private async Task<IActionResult> ReturnResult(AdmissionTypeViewModel model, AdmissionType at)
        {
            var newsections = model.Sections
                            .Select(x => new PostulantCardSection
                            {
                                AdmissionTypeId = at.Id,
                                IsRequired = x.IsRequired,
                                IsVisible = x.IsVisible,
                                SectionId = x.SectionId,
                            }).ToList();
            await _postulantCardSectionService.SaveConfiguration(at.Id, newsections);

            return Ok(at.Id);
        }

        /// <summary>
        /// Elimina el tipo de admisión
        /// </summary>
        /// <param name="id">Identificador del tipo de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _admissionTypeService.DeleteAdmissionTypeById(id);

            return Ok();
        }

        /// <summary>
        /// Obtiene la lista de conceptos
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("conceptos")]
        public async Task<IActionResult> GetConcepts()
        {
            var result = await _conceptService.GetConceptsJson(null);
            return Ok(result);
        }

        /// <summary>
        /// Descarga la resolución del tipo de admisión
        /// </summary>
        /// <param name="id">Identificador del tipo de admisión</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar/{id}")]
        public async Task DownloadResolution(Guid id)
        {
            var term = await _admissionTypeService.GetAdmissionTypeById(id);
            var path = term.ResolutionFile;
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        #region requisito
        /// <summary>
        /// Agrega un requisito de admisión
        /// </summary>
        /// <param name="model">Modelo que contiene el requisito</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("registrar/requisito/post")]
        public async Task<IActionResult> AddRequirement(RequirementViewModel model)
        {
            AdmissionRequirement ar;
            if (model.Id != Guid.Empty)
                ar = await _admissionRequirementService.GetAdmissionRequirementById(model.Id);
            else
                ar = new AdmissionRequirement();
            ar.Name = model.Name;
            ar.IsOptional = model.IsOptional;
            ar.AdmissionTypeId = model.AdmissionTypeId;

            if (model.Id != Guid.Empty)
                await _admissionRequirementService.UpdateAdmissionRequirement(ar);
            else
                await _admissionRequirementService.InsertAdmissionRequirement(ar);
            return Ok();
        }

        /// <summary>
        /// Obtiene los requisitos para el tipo de admisión
        /// </summary>
        /// <param name="id">Identificador del tipo de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("requisitos/get/{id}")]
        public async Task<IActionResult> GetRequirements(Guid id)
        {
            var result = await _admissionRequirementService.GetAdmissionRequirementByAdmissionTypeId(id);

            var resultdata = new DataTablesStructs.ReturnedData<object>
            {
                Data = result
            };
            return Ok(resultdata);
        }

        /// <summary>
        /// Elimina el requisito de admisión especificado
        /// </summary>
        /// <param name="id">Identificador del requisito de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("requisito/eliminar")]
        public async Task<IActionResult> DeleteRequirement(Guid id)
        {
            await _admissionRequirementService.DeleteAdmissionRequirementById(id);
            return Ok();
        }

        /// <summary>
        /// Obtiene el requisito de admisión
        /// </summary>
        /// <param name="id">Identificador del requisito de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("requisito/get/{id}")]
        public async Task<IActionResult> GetRequirement(Guid id)
        {
            var x = await _admissionRequirementService.GetAdmissionRequirementById(id);
            var ar = new
            {
                id = x.Id,
                name = x.Name,
                isOptional = x.IsOptional
            };
            return Ok(ar);
        }
        #endregion

        #region Casos Especiales

        /// <summary>
        /// Agrega un caso especial por tipo de admisión
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros para el caso especial</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("casos-especiales/{admissionTypeId}/registrar")]
        public async Task<IActionResult> AddSpecialCase(SpecialCaseViewModel model)
        {
            var exist = await _specialCaseService.AnyByAdmissiontypeIdAndCareerId(model.AdmissionTypeId, model.SpecialCaseCareer);
            if (exist)
                return BadRequest("La modalidad ya tiene asignada esta escuela");

            var specialCase = new SpecialCase
            {
                AdmissionTypeId = model.AdmissionTypeId,
                CareerId = model.SpecialCaseCareer,
                IsExonerated = model.SpecialCaseIsExonerated
            };
            if (!model.SpecialCaseIsExonerated)
            {
                var deferredConcept = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TYPE_OF_SCHOOL_PAYMENT);
                if (bool.Parse(deferredConcept))
                {
                    specialCase.PublicConceptId = model.SpecialCasePublicConceptId;
                    specialCase.PrivateConceptId = model.SpecialCasePrivateConceptId;
                    specialCase.ForeignConceptId = model.SpecialCaseForeignConceptId;
                }
                else
                {
                    specialCase.PublicConceptId = model.SpecialCasePublicConceptId;
                    specialCase.PrivateConceptId = model.SpecialCasePublicConceptId;
                    specialCase.ForeignConceptId = model.SpecialCasePublicConceptId;
                }
            }
            else
            {
                specialCase.PublicConceptId = null;
                specialCase.PrivateConceptId = null;
                specialCase.ForeignConceptId = null;
            }
            await _specialCaseService.Insert(specialCase);
            return Ok();
        }
        /// <summary>
        /// Edita el caso especial
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros para el caso especial</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("casos-especiales/{admissionTypeId}/editar")]
        public async Task<IActionResult> EditSpecialCase(SpecialCaseViewModel model)
        {
            var exist = await _specialCaseService.AnyByAdmissiontypeIdAndCareerId(model.AdmissionTypeId, model.SpecialCaseCareer, model.SpecialCaseId);
            if (exist)
                return BadRequest("La Modalidad ya tiene asignada esta Escuela");

            var specialCase = await _specialCaseService.Get(model.SpecialCaseId);

            specialCase.CareerId = model.SpecialCaseCareer;
            specialCase.IsExonerated = model.SpecialCaseIsExonerated;
            var deferredConcept = await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.AdmissionManagement.TYPE_OF_SCHOOL_PAYMENT);

            if (!model.SpecialCaseIsExonerated)
            {
                if (bool.Parse(deferredConcept))
                {
                    specialCase.PublicConceptId = model.SpecialCasePublicConceptId;
                    specialCase.PrivateConceptId = model.SpecialCasePrivateConceptId;
                    specialCase.ForeignConceptId = model.SpecialCaseForeignConceptId;
                }
                else
                {
                    specialCase.PublicConceptId = model.SpecialCasePublicConceptId;
                    specialCase.PrivateConceptId = model.SpecialCasePublicConceptId;
                    specialCase.ForeignConceptId = model.SpecialCasePublicConceptId;
                }
            }
            else
            {
                specialCase.PublicConceptId = null;
                specialCase.PrivateConceptId = null;
                specialCase.ForeignConceptId = null;
            }
            await _specialCaseService.Update(specialCase);
            return Ok();
        }

        /// <summary>
        /// Obtiene los datos del caso especial especificado
        /// </summary>
        /// <param name="id">Identificador del caso especial</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("casos-especiales/{id}/get")]
        public async Task<IActionResult> GetSpecialCase(Guid id)
        {
            var specialCase = await _specialCaseService.Get(id);
            return Ok(specialCase);
        }
        /// <summary>
        /// Obtiene una lista de los casos especiales por tipo de admisión
        /// </summary>
        /// <param name="admissionTypeId">Identificador del tipo de admisión</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("casos-especiales/{admissionTypeId}/get-all")]
        public async Task<IActionResult> GetSpecialCases(Guid admissionTypeId)
        {
            var result = await _specialCaseService.GetSpecialCasesByAdmissionTypeId(admissionTypeId);

            var resultdata = new DataTablesStructs.ReturnedData<object>
            {
                Data = result
            };
            return Ok(resultdata);
        }

        /// <summary>
        /// Elimina el caso especial especificado
        /// </summary>
        /// <param name="id">Identificador del caso especial</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("casos-especiales/{id}/eliminar")]
        public async Task<IActionResult> DeleteSpecialCase(Guid id)
        {
            await _specialCaseService.DeleteById(id);
            return Ok();
        }

        #endregion
    }
}
