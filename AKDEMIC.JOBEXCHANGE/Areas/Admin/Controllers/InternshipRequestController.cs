using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/solicitudes-de-convalidacion")]
    public class InternshipRequestController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IInternshipRequestService _internshipRequestService;
        private readonly ICoordinatorCareerService _coordinatorCareerService;

        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public InternshipRequestController(
           IDataTablesService dataTablesService,
           ICoordinatorCareerService coordinatorCareerService,
           IOptions<CloudStorageCredentials> storageCredentials,
           UserManager<ApplicationUser> userManager,
           IUserService userService,
           IInternshipRequestService internshipRequestService
       ) : base(userManager, userService, coordinatorCareerService)
        {
            _dataTablesService = dataTablesService;
            _internshipRequestService = internshipRequestService;
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista inicial de solicitud de convalidacion
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene un excel con el template de subida de institutos en excel
        /// </summary>
        /// <returns></returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> GetExcelReport()
        {
            var dt = new DataTable();

            dt.TableName = "Solicitudes";

            dt.Columns.Add("Solicitante");
            dt.Columns.Add("Tipo de Convalidación");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Empresa");
            dt.Columns.Add("Fecha Inicio");
            dt.Columns.Add("Fecha Fin");
            dt.Columns.Add("Estado");

            var verification = await VerifyCoordinatorUser();
            List<Guid> careers = new List<Guid>();
            if (verification.Item1)
                careers = verification.Item2;

            var data = await _internshipRequestService.GetInternshipRequestData(careers);

            foreach (var item in data)
            {
                dt.Rows.Add(item.StudentFullName, item.ConvalidationType, item.CareerName, item.CompanyName, item.StartDate, item.EndDate, item.StatusText);
            }

            dt.AcceptChanges();

            string fileName = "solicitudesdeconvalidacion.xlsx";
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
        /// Obtiene una lista del informe de practicas
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="convalidationType">Indicador de tipo de convalidacion</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-informe-de-practicas")]
        public async Task<IActionResult> GetInternshipRequests(string searchValue, int convalidationType = 0)
        {
            var verification = await VerifyCoordinatorUser();
            List<Guid> careers = new List<Guid>();
            if (verification.Item1)
                careers = verification.Item2;

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _internshipRequestService.GetInternshipRequestDatatableTotal(sentParameters, careers, convalidationType, searchValue);
            return Ok(result);
        }
        /// <summary>
        /// Descarga el documento
        /// </summary>
        /// <param name="id">Identificador de solicitud de convalidacion</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar-documento/{id}")]
        public async Task DonwloadDocumentEnterprise(Guid id)
        {
            var internRequest = await _internshipRequestService.Get(id);
            var fileName = internRequest.Document;
            await GeneralHelpers.GetFileForDownload(HttpContext, _storageCredentials, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INTERNSHIPREQUESTS_FILES, fileName);

        }

        /// <summary>
        /// Aprueba la solicitud en caso de no estar aprobada
        /// </summary>
        /// <param name="id">Identificador de solicitud de convalicacion</param>
        /// <returns></returns>
        [HttpPost("aprobar")]
        public async Task<IActionResult> ApproveRequest(Guid id)
        {
            var internshipRequest = await _internshipRequestService.Get(id);
            if (internshipRequest == null)
                return BadRequest("No se pudo encontrar el documento a aprobar");

            var statusText = ConstantHelpers.INTERNSHIPREQUEST.Status.VALUES.ContainsKey(internshipRequest.Status) ?
                ConstantHelpers.INTERNSHIPREQUEST.Status.VALUES[internshipRequest.Status] : "";

            if (internshipRequest.Status != ConstantHelpers.INTERNSHIPREQUEST.Status.INPROCESS)
                return BadRequest($"Solo se pueden aprobar solicitudes en proceso. Estado actual de su solicitud: {statusText}");


            internshipRequest.Status = ConstantHelpers.INTERNSHIPREQUEST.Status.ACCEPTED;
            await _internshipRequestService.Update(internshipRequest);
            return Ok();
        }

        [HttpPost("rechazar")]
        public async Task<IActionResult> RejectRequest(Guid id)
        {
            var internshipRequest = await _internshipRequestService.Get(id);
            if (internshipRequest == null)
                return BadRequest("No se pudo encontrar el documento a aprobar");

            var statusText = ConstantHelpers.INTERNSHIPREQUEST.Status.VALUES.ContainsKey(internshipRequest.Status) ?
                ConstantHelpers.INTERNSHIPREQUEST.Status.VALUES[internshipRequest.Status] : "";

            if (internshipRequest.Status != ConstantHelpers.INTERNSHIPREQUEST.Status.INPROCESS)
                return BadRequest($"Solo se pueden rechazar solicitudes en proceso. Estado actual de su solicitud: {statusText}");


            internshipRequest.Status = ConstantHelpers.INTERNSHIPREQUEST.Status.REJECTED;
            await _internshipRequestService.Update(internshipRequest);
            return Ok();
        }


        [HttpPost("procesar")]
        public async Task<IActionResult> ProcessRequest(Guid id)
        {
            var internshipRequest = await _internshipRequestService.Get(id);

            if (internshipRequest == null)
                return BadRequest("No se pudo encontrar el documento a aprobar");

            var statusText = ConstantHelpers.INTERNSHIPREQUEST.Status.VALUES.ContainsKey(internshipRequest.Status) ?
                ConstantHelpers.INTERNSHIPREQUEST.Status.VALUES[internshipRequest.Status] : "";

            if (internshipRequest.Status != ConstantHelpers.INTERNSHIPREQUEST.Status.PENDING)
                return BadRequest($"Solo se pueden procesar solicitudes pendientes. Estado actual de su solicitud: {statusText}");


            internshipRequest.Status = ConstantHelpers.INTERNSHIPREQUEST.Status.INPROCESS;
            await _internshipRequestService.Update(internshipRequest);
            return Ok();
        }
    }
}
