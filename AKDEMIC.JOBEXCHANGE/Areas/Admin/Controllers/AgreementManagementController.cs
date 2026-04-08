using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.AgreementManagementVIewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.ENTITIES.Models.JobExchange;
using System.Linq;
using System.Data;
using ClosedXML.Excel;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.DEAN_SECRETARY)]
    [Area("Admin")]
    [Route("admin/convenios")]
    public class AgreementManagementController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService _dataTablesService;
        private readonly IAgreementService _agreementService;
        private readonly ICompanyService _companyService;
        private readonly IJobOfferApplicationService _jobOfferApplicationService;

        public AgreementManagementController(
            IAgreementService agreementService,
            ICompanyService companyService,
            IJobOfferApplicationService jobOfferApplicationService,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials
        ) : base(userManager)
        {
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _agreementService = agreementService;
            _companyService = companyService;
            _jobOfferApplicationService = jobOfferApplicationService;
        }

        /// <summary>
        /// Obtiene la vista inicial de los convenios
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// obtiene una lista de convenios en base a los filtros
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="isActive">Indicador si esta activo o no</param>
        /// <param name="state">Indicador del estado</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-convenios")]
        public async Task<IActionResult> GetAgreements(string searchValue, bool isActive, int state)
        {

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _agreementService.GetAgreementDatatable(sentParameters, state, isActive, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Guarda los convenios
        /// </summary>
        /// <param name="model">Modelo que contiene el nuevo convenio</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("guardar-convenios")]
        public async Task<IActionResult> SaveAgreements(AgreementViewModel model)
        {

            if(model.Document != null)
            {
                var documentFile = model.Document;

                if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                {
                    return BadRequest($"El tamaño del archivo '{documentFile.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                }
            }

            var agreement = new Agreement
            {
                Year = model.Year,
                Institution = model.Institution,
                Type = model.Type,
                Modality = model.Modality,
                Name = model.Name,
                Objective = model.Objective,
                Resolution = model.Resolution,
                Coordinator = model.Coordinator,
                StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate)
            };

            if (!string.IsNullOrEmpty(model.EndDate))
            {
                agreement.EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            }
            agreement.IsUndefined = model.IsUndefined;
            if (model.Document != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                agreement.Document = await storage.UploadFile(model.Document.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.AGREEMENT_JOB_EXCHANGE, Path.GetExtension(model.Document.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }
            await _agreementService.Insert(agreement);
            return Ok();
        }

        /// <summary>
        /// Elimina el convenio especificado
        /// </summary>
        /// <param name="id">Identificador de convenio</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("eliminar-convenio/{id}")]
        public async Task<IActionResult> DeleteAgreement(Guid id)
        {
            if (id == null)
            {
                return BadRequest("El convenio seleccionado no existe");
            }
            var agreement = await _agreementService.Get(id);
            await _agreementService.Delete(agreement);
            return Ok();
        }

        /// <summary>
        /// Obtiene los datos del convenio especificado
        /// </summary>
        /// <param name="id">Identificador del convenio</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("obtener-convenio/{id}")]
        public async Task<IActionResult> GetAgreement(Guid id)
        {
            if (id == null)
            {
                return BadRequest("El convenio no existe");
            }
            var agreement = await _agreementService.Get(id);
            var result = new
            {
                agreement.Id,
                agreement.Year,
                agreement.Institution,
                agreement.Type,
                agreement.Modality,
                agreement.Name,
                agreement.Objective,
                agreement.Resolution,
                agreement.Coordinator,
                agreement.IsUndefined,
                StartDate = agreement.StartDate.ToLocalDateFormat(),
                EndDate = agreement.EndDate.ToLocalDateFormat(),
                Document = (string.IsNullOrEmpty(agreement.Document) ? "Seleccione un archivo" : "Cambiar archivo")
            };
            return Ok(result);
        }

        /// <summary>
        /// Edita el convenio
        /// </summary>
        /// <param name="model">Modelo que contiene el convenio con los parametros a editar</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("editar-convenio")]
        public async Task<IActionResult> EditLanguage(AgreementViewModel model)
        {

            if (model.Document != null)
            {
                var documentFile = model.Document;

                if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                {
                    return BadRequest($"El tamaño del archivo '{documentFile.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                }
            }

            var agreement = await _agreementService.Get(model.Id);

            agreement.Year = model.Year;
            agreement.Institution = model.Institution;
            agreement.Type = model.Type;
            agreement.Modality = model.Modality;
            agreement.Name = model.Name;
            agreement.Objective = model.Objective;
            agreement.Resolution = model.Resolution;
            agreement.Coordinator = model.Coordinator;
            agreement.StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            if (!string.IsNullOrEmpty(model.EndDate))
            {
                agreement.EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            }
            agreement.IsUndefined = model.IsUndefined;
            if (model.Document != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                if (!string.IsNullOrEmpty(agreement.Document))
                    await storage.TryDelete(agreement.Document, ConstantHelpers.CONTAINER_NAMES.AGREEMENT_JOB_EXCHANGE);
                agreement.Document = await storage.UploadFile(model.Document.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.AGREEMENT_JOB_EXCHANGE, Path.GetExtension(model.Document.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }
            await _agreementService.Update(agreement);
            return Ok();
        }

        /// <summary>
        /// Descarga el documento del convenio especificado
        /// </summary>
        /// <param name="id">Identificador del convenio</param>
        /// <returns></returns>
        [HttpGet("descargar-documento/{id}")]
        public async Task DonwloadAgreement(Guid id)
        {
            var agreement = await _agreementService.Get(id);
            var fileName = agreement.Document;

            await GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.AGREEMENT_JOB_EXCHANGE, fileName);

        }

        /// <summary>
        /// Vincula el convenio con empresas
        /// </summary>
        /// <param name="agreementId">Identificador de convenio</param>
        /// <param name="companies">List de empresas en string</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("vincular-convenio/empresa")]
        public async Task<IActionResult> LinkAgreementToCompanies(Guid agreementId, string companies)
        {
            var companiesId = JsonConvert.DeserializeObject<List<Guid>>(companies);

            var agreement = await _agreementService.Get(agreementId);

            if (agreement == null) return BadRequest("El convenio no existe");

            var companiesDb = await _companyService.GetAllWithOutAgreement();

            companiesDb = companiesDb.Where(x => companiesId.Any(y => y == x.Id));

            foreach (var item in companiesDb)
            {
                item.AgreementId = agreement.Id;
            }

            await _companyService.Save();

            return Ok();
        }

        /// <summary>
        /// Obtiene un reporte en excel de los que postularon a convenios
        /// </summary>
        /// <returns>Retorna una archivo en formato excel</returns>
        [HttpGet("aplicacion-a-ofertas-con-convenios/reporte-excel")]
        public async Task<IActionResult> GetJobOfferApplicationWithAgreementExcel()
        {
            var dt = new DataTable();

            var data = await _jobOfferApplicationService.GetApplicationWithAgreementReportData();

            dt.TableName = $"Reporte-postulaciones";

            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre Completo");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Empresa");
            dt.Columns.Add("Convenio");
            dt.Columns.Add("Fecha de Inicio oferta");
            dt.Columns.Add("Fecha de Fin oferta");
            dt.Columns.Add("Fecha de Postulación");
            dt.Columns.Add("Estado Postulación");

            foreach (var item in data)
            {
                dt.Rows.Add(item.UserName, item.FullName, item.Career, item.Company, item.Agreement, item.JobOfferStartDate, item.JobOfferEndDate, item.ApplicationDate, item.Status);
            }
            dt.AcceptChanges();
            string fileName = $"reporte-postulaciones-convenios.xlsx";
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
    }
}
