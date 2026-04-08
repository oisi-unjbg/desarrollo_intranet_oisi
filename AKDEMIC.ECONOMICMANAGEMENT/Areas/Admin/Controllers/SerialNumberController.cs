//using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.SerialNumberViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/numero-serie")]
    public class SerialNumberController : BaseController
    {
        private readonly ISerialNumberService _serialNumberService;
        public SerialNumberController(
            UserManager<ApplicationUser> userManager,
            IConfigurationService configurationService,
            ISerialNumberService serialNumberService,
            IDataTablesService dataTablesService) : base(userManager, dataTablesService, configurationService)
        {
            _serialNumberService = serialNumberService;
        }
        /// <summary>
        /// Vista principal de la gestión de números de serie a usar en las boletas y facturas generadas
        /// </summary>
        /// <returns>Vista inicial</returns>
        public async Task<IActionResult> Index()
        {
            var selectList = new SelectList(ConstantHelpers.Treasury.DocumentType.NAMES, "Key", "Value");

            var onlinePayment = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ONLINE_PAYMENT));

            var model = new IndexViewModel
            {
                DocumentTypes = selectList
            };
            ViewBag.onlinePayment = onlinePayment;
            return View(model);
        }
        /// <summary>
        /// Retorna la lista de números de serie y su cajero asignado
        /// </summary>
        /// <param name="term">Término a filtrar</param>
        /// <returns>Objeto con la lista de números de serie</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string term)
        {

            var sentParamters = _dataTablesService.GetSentParameters();
            var result = await _serialNumberService.GetDatatable(sentParamters, term);

            return Ok(result);
        }
        /// <summary>
        /// Método para crear un nuevo número de serie
        /// </summary>
        /// <param name="model">Modelo con los datos del número de serie</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create(SerialNumberViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Revise la información ingresada");

            var isRepeated = await _serialNumberService.isRepeatedAsync(model.Series, model.DocumentType);
            if (isRepeated) return BadRequest("El número de serie ya se encuentra asignado.");

            if (!string.IsNullOrEmpty(model.UserId))
            {
                var haveOneAlready = await _serialNumberService.haveOneAlreadyAsync(model.DocumentType, model.UserId);
                if (haveOneAlready) return BadRequest("El usuario ya tiene asignado un nro. de serie");
            }

            var serialNumber = new SerialNumber
            {
                Series = model.Series,
                DocumentType = model.DocumentType,
                UserId = model.UserId,
                IsBankSerialNumber = model.IsBankSerialNumber
            };

            await _serialNumberService.InsertSerialNumber(serialNumber);
            return Ok();
        }
        /// <summary>
        /// Retorna la información del número de serie seleccionado
        /// </summary>
        /// <param name="id">Id del número de serie</param>
        /// <returns>Objeto con el número de serie</returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var _serialNumber = await _serialNumberService.GetSerialNumberIncludeUser(id);
            var serialNumber = _serialNumber
                .Select(x => new
                {
                    id = x.Id,
                    documentType = x.DocumentType,
                    series = x.Series,
                    userId = x.UserId,
                    user = x.UserId == null ? "" : $"{x.User.UserName} - {x.User.FullName.ToUpper()}",

                    isBankSerialNumber = x.IsBankSerialNumber
                }).First();

            return Ok(serialNumber);
        }
        /// <summary>
        /// Método para actualizar la información del número de serie
        /// </summary>
        /// <param name="model">Modelo con datos actualizados</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(SerialNumberViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Revise la información ingresada");

            var isRepeated = await _serialNumberService.isRepeatedAsyncById(model.Id, model.Series, model.DocumentType);
            if (isRepeated) return BadRequest("El número de serie ya se encuentra asignado.");

            if (model.UserId != null)
            {
                var haveOneAlready = await _serialNumberService.haveOneAlreadyAsync(model.DocumentType, model.UserId, model.Id);
                if (haveOneAlready) return BadRequest("El usuario ya tiene asignado un nro. de serie");
            }

            var serialNumber = await _serialNumberService.GetSerialNumber(model.Id);

            serialNumber.DocumentType = model.DocumentType;
            serialNumber.Series = model.Series;
            serialNumber.UserId = model.UserId;

            var onlinePayment = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ONLINE_PAYMENT));

            //Si la variable de configuracion esta activa, entonces si puede modificar este parametro, si no se cambiara siempre a false 
            if (onlinePayment)
            {
                serialNumber.IsBankSerialNumber = model.IsBankSerialNumber;
            }

            await _serialNumberService.Update(serialNumber);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar un número de serie
        /// </summary>
        /// <param name="id">Id del número de serie</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var serialNumber = await _serialNumberService.GetSerialNumber(id);
            await _serialNumberService.Delete(serialNumber);
            return Ok();
        }
        /// <summary>
        /// Retorna la lista de usuarios con rol de cajero para ser asignados a los números de serie
        /// </summary>
        /// <returns>Objeto con lista de usuarios cajeros</returns>
        [HttpGet("usuarios")]
        public async Task<IActionResult> GetUsuarios()
        {
            var users = await _userManager.GetUsersInRoleAsync(CORE.Helpers.ConstantHelpers.ROLES.CASHIER);

            var result = new
            {
                items = users.Select(x => new
                {
                    id = x.Id,
                    text = $"{x.UserName} - {x.FullName.ToUpper()}"
                }).ToList()
            };

            return Ok(result);
        }
    }
}
