using System;
using System.Threading.Tasks;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.AdministratorManagementViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.JobExchange;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/administracion")]
    public class AdministratorManagementController : BaseController
    {
        private readonly ICoordinatorCareerService _coordinatorCareerService;
        private readonly IDataTablesService _dataTablesService;

        public AdministratorManagementController(
            ICoordinatorCareerService coordinatorCareerService,
            IDataTablesService dataTablesService,
            IRoleService roleService,
            UserManager<ApplicationUser> _userManager
        ) : base(_userManager, roleService)
        {
            _coordinatorCareerService = coordinatorCareerService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Obtiene la vista inicial
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index() => View();
        /// <summary>
        /// Agrega un coordinador de seguimiento
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion del nuevo coordinador de seguimiento</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("agregar-coordinador")]
        public async Task<IActionResult> AddCoordinator(JobExchangeCoordinator model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo agregar al coordinador");
            }
            //var alreadyExist = await _coordinatorCareerService.AnyByUserId(model.UserId);

            //if (alreadyExist)
            //{
            //    return BadRequest("El coordinador ya se encuentra agregado");
            //}

            var coordinatorCareer = new CoordinatorCareer()
            {
                CareerId = model.CareerId,
                UserId = model.UserId
            };

            //Insert tiene override para agregar el rol del coordinador a este usuario
            await _coordinatorCareerService.Insert(coordinatorCareer);
            return Ok();

        }
        /// <summary>
        /// Obtiene una lista de los coordinadores de seguimiento
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("lista-coordinadores-bolsa")]
        public async Task<IActionResult> JobExchangeCoordinatorList(string searchValue, Guid? careerId)
        {

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _coordinatorCareerService.GetCoordinatorsCareerDatatable(sentParameters, careerId, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Elimina el coordinador de seguimiento de la tabla que lo vincula con la escuela profesional
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del coordinador a eliminar</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("eliminar-coordinadores")]
        public async Task<IActionResult> DeleteCoordinator(JobExchangeCoordinator model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo realizar esta acción");
            }
            //DeleteById tiene un override para eliminar el vinculo del usuario con el rol
            await _coordinatorCareerService.DeleteById(model.Id);
            return Ok();
        }

        /// <summary>
        /// Edita un coordinador de seguimiento
        /// </summary>
        /// <param name="model">Modelo que contiene los cambios del coordinador de seguimiento</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("editar-coordinadores")]
        public async Task<IActionResult> EditCoordinator(JobExchangeCoordinator model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("No se pudo realizar esta acción");
            }
            var coordinatorCareer = await _coordinatorCareerService.Get(model.Id);
            coordinatorCareer.CareerId = model.CareerId;
            coordinatorCareer.UserId = model.UserId;
            await _coordinatorCareerService.Update(coordinatorCareer);
            return Ok();
        }

        /// <summary>
        /// Obtiene un reporte en excel de los coordiandores de seguimiento
        /// </summary>
        /// <returns>Retorna un archivo en formato excel</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> GetExcel()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");
                try
                {
                    await _coordinatorCareerService.DownloadExcel(worksheet);
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }

                worksheet.RangeUsed().SetAutoFilter();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Coordinadores de seguimiento.xlsx");
                }
            }
        }
    }
}
