using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.TutoringAnnouncementViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using System.IO;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/comunicados")]
    public class TutoringAnnouncementController : BaseController
    {
        private readonly ITutoringAnnouncementService _tutoringAnnouncementService;
        private readonly ITutoringAnnouncementRoleService _tutoringAnnouncementRoleService;
        private readonly ITutoringAnnouncementCareerService _tutoringAnnouncementCareerService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService _dataTablesService;

        public TutoringAnnouncementController(ITutoringAnnouncementService tutoringAnnouncementService,
            ITutoringAnnouncementRoleService tutoringAnnouncementRoleService,
            ITutoringAnnouncementCareerService tutoringAnnouncementCareerService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService) : base()
        {
            _tutoringAnnouncementService = tutoringAnnouncementService;
            _tutoringAnnouncementRoleService = tutoringAnnouncementRoleService;
            _tutoringAnnouncementCareerService = tutoringAnnouncementCareerService;
            _dataTablesService = dataTablesService;
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista de inicial de comunicados
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de anuncios segun filtros
        /// </summary>
        /// <param name="published">Indicador si fue publicado</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTutoringAnnouncements(bool? published, string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringAnnouncementService.GetTutoringAnnouncementsDatatable(sentParameters, ConstantHelpers.SYSTEMS.JOBEXCHANGE, search, published);
            var newData = result.Data.Select(x => new
            {
                x.Id,
                x.Title,
                x.AllRoles,
                x.AllCareers,
                tutoringAnnouncementRoles = x.TutoringAnnouncementRoles.Select(ta => ta.Role.Name).ToList(),
                tutoringAnnouncementCareers = x.TutoringAnnouncementCareers.Select(tc => tc.Career.Name).ToList(),
                displayTime = x.DisplayTime.ToLocalDateTimeFormat(),
                endTime = x.EndTime.ToLocalDateTimeFormat()
            }).ToList();
            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = newData,
                DrawCounter = result.DrawCounter,
                RecordsTotal = result.RecordsTotal,
                RecordsFiltered = result.RecordsFiltered
            };
            return Ok(newResult);
        }

        /// <summary>
        /// Obtiene el detalle de un anuncio en especifico
        /// </summary>
        /// <param name="id">Identificador del anuncio</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetTutoringAnnouncement(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se encontró un comunicado con el Id {id}");
            var tutoringAnnouncement = await _tutoringAnnouncementService.GetWithCareersAndRolesById(id);
            return Ok(new
            {
                tutoringAnnouncement.Id,
                tutoringAnnouncement.Message,
                tutoringAnnouncement.Title,
                roles = tutoringAnnouncement.TutoringAnnouncementRoles?.Select(x => x.RoleId).ToList(),
                careers = tutoringAnnouncement.TutoringAnnouncementCareers?.Select(x => x.CareerId).ToList(),
                tutoringAnnouncement.AllCareers,
                tutoringAnnouncement.AllRoles,
                displayTime = tutoringAnnouncement.DisplayTime.ToLocalDateTimeFormat(),
                endTime = tutoringAnnouncement.EndTime.ToLocalDateTimeFormat()
            });
        }

        /// <summary>
        /// Crea un nuevo anuncio
        /// </summary>
        /// <param name="model">Modelo que contiene el anuncio</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> Create([Bind(Prefix = "Add")]TutoringAnnouncementViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var tutoringAnnouncement = new TutoringAnnouncement();

            if (string.IsNullOrEmpty(model.DisplayTime))
            {
                return BadRequest("Debe especificar una fecha de publicación");
            }

            if (string.IsNullOrEmpty(model.EndTime))
            {
                return BadRequest("Debe especificar una fecha fin de publicación");
            }

            var startDate = ConvertHelpers.DatetimepickerToUtcDateTime(model.DisplayTime);

            var endDate = ConvertHelpers.DatetimepickerToUtcDateTime(model.EndTime);

            if (startDate > endDate)
            {
                return BadRequest($"Verificar las fechas");
            }
            if (model.File != null)
            {
                var documentFile = model.File;

                if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                {
                    return BadRequest($"El tamaño del archivo '{documentFile.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                }

                if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{documentFile.FileName}' es inválido");
                }

                var cloudStorageService = new CloudStorageService(_storageCredentials);
                try
                {
                    var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(),
                        ConstantHelpers.CONTAINER_NAMES.TUTORING_ANNOUNCEMENTS, Path.GetExtension(documentFile.FileName),
                        ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
                    tutoringAnnouncement.File = uploadFilePath;
                }
                catch (Exception)
                {
                    return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
                }
            }
            await SaveTutoringAnnouncement(tutoringAnnouncement, model);

            return Ok();
        }

        /// <summary>
        /// Edita el anuncio
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros a editar del anuncio</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Edit([Bind(Prefix = "Edit")]TutoringAnnouncementViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!model.Id.HasValue || model.Id == Guid.Empty)
                return BadRequest($"No se encontró un comunicado con el Id '{model.Id}'");
            var tutoringAnnouncement = await _tutoringAnnouncementService.Get(model.Id.Value);

            if (string.IsNullOrEmpty(model.DisplayTime))
            {
                return BadRequest("Debe especificar una fecha de publicación");
            }

            if (string.IsNullOrEmpty(model.EndTime))
            {
                return BadRequest("Debe especificar una fecha fin de publicación");
            }

            var startDate = ConvertHelpers.DatetimepickerToUtcDateTime(model.DisplayTime);

            var endDate = ConvertHelpers.DatetimepickerToUtcDateTime(model.EndTime);

            if (startDate > endDate)
            {
                return BadRequest($"Verificar las fechas");
            }
            if (model.File != null)
            {
                var documentFile = model.File;

                if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                {
                    return BadRequest($"El tamaño del archivo '{documentFile.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                }

                if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{documentFile.FileName}' es inválido");
                }

                var cloudStorageService = new CloudStorageService(_storageCredentials);
                try
                {
                    var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(),
                        ConstantHelpers.CONTAINER_NAMES.TUTORING_ANNOUNCEMENTS, Path.GetExtension(documentFile.FileName),
                        ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
                    tutoringAnnouncement.File = uploadFilePath;
                }
                catch (Exception)
                {
                    return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
                }
            }
            await SaveTutoringAnnouncement(tutoringAnnouncement, model);
            return Ok();
        }

        /// <summary>
        /// Elimina el anuncio
        /// </summary>
        /// <param name="id">Identificador del comunicado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> DeleteTutoringAnnouncement(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se encontró un comunicado");
            await _tutoringAnnouncementService.DeleteById(id);
            return Ok();
        }

        /// <summary>
        /// Funcion privada que se encarga de guardar/actualizar un anuncio
        /// </summary>
        /// <param name="tutoringAnnouncement">Entidad de la BD que se va a modificar</param>
        /// <param name="model">Modelo que contiene los parametros a editar</param>
        private async Task SaveTutoringAnnouncement(TutoringAnnouncement tutoringAnnouncement, TutoringAnnouncementViewModel model)
        {
            tutoringAnnouncement.Title = model.Title;
            tutoringAnnouncement.Message = model.Message;
            tutoringAnnouncement.DisplayTime = !string.IsNullOrEmpty(model.DisplayTime) 
                ? ConvertHelpers.DatetimepickerToUtcDateTime(model.DisplayTime) : DateTime.UtcNow;
            tutoringAnnouncement.EndTime = !string.IsNullOrEmpty(model.EndTime)
                ? ConvertHelpers.DatetimepickerToUtcDateTime(model.EndTime) : DateTime.UtcNow;

            tutoringAnnouncement.AllCareers = model.AllCareers;
            tutoringAnnouncement.AllRoles = model.AllRoles;
            tutoringAnnouncement.System = ConstantHelpers.SYSTEMS.JOBEXCHANGE;

            if (model.Id.HasValue)
                await _tutoringAnnouncementService.Update(tutoringAnnouncement);
            else
                await _tutoringAnnouncementService.Insert(tutoringAnnouncement);

            if (!model.AllRoles)
            {
                if (model.TutoringAnnouncementRoleIds.Any())
                {
                    if(model.Id.HasValue)
                        await _tutoringAnnouncementRoleService.DeleteByTutoringAnnouncementId(tutoringAnnouncement.Id);
                    await _tutoringAnnouncementRoleService.InsertRange(
                            model.TutoringAnnouncementRoleIds.Select(x => new TutoringAnnouncementRole
                            {
                                TutoringAnnouncementId = tutoringAnnouncement.Id,
                                RoleId = x
                            }));
                }
            }
            if (!model.AllCareers)
            {
                if (model.TutoringAnnouncementCareerIds.Any())
                {
                    if(model.Id.HasValue)
                        await _tutoringAnnouncementCareerService.DeleteByTutoringAnnouncementId(tutoringAnnouncement.Id);
                    await _tutoringAnnouncementCareerService.InsertRange(
                            model.TutoringAnnouncementCareerIds.Select(x => new TutoringAnnouncementCareer
                            {
                                TutoringAnnouncementId = tutoringAnnouncement.Id,
                                CareerId = x
                            }));
                }
            }
        }
    }
}
