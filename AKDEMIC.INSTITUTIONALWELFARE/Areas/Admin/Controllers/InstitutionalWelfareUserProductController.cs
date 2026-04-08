using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareUserProductViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    [Area("Admin")]
    [Route("admin/prestamo-de-bienes")]
    public class InstitutionalWelfareUserProductController : BaseController
    {

        private readonly IInstitutionalWelfareUserProductService _institutionalWelfareUserProductService;
        private readonly IInstitutionalWelfareProductService _institutionalWelfareProductService;
        private readonly IPaymentService _paymentService;

        public InstitutionalWelfareUserProductController(
            IInstitutionalWelfareUserProductService institutionalWelfareUserProductService,
            IInstitutionalWelfareProductService institutionalWelfareProductService,
            IDataTablesService dataTablesService,
            IPaymentService paymentService
        ) : base(dataTablesService)
        {
            _institutionalWelfareUserProductService = institutionalWelfareUserProductService;
            _institutionalWelfareProductService = institutionalWelfareProductService;
            _paymentService = paymentService;
        }

        /// <summary>
        /// Obtiene la vista inicial de prestamo de bienes
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de bienes para bienestar institucional
        /// </summary>
        /// <returns>Retorna una lista para el select</returns>
        [HttpGet("obtener-bienes-select2")]
        public async Task<IActionResult> GetInstitutionalWelfareProductsSelect2()
        {
            var result = await _institutionalWelfareProductService.InstitutionalWelfareProductSelect2();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los prestamos de bienes
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-prestamos")]
        public async Task<IActionResult> GetInstitutionalWelfareProducts(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _institutionalWelfareUserProductService.GetUserProductDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Guarda un nuevo prestamo de un bien del bienestar institucional
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del prestamo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-prestamo")]
        public async Task<IActionResult> SaveInstitutionalWelfareProduct(InstitutionalWelfareUserProductViewModel model)
        {

            if (CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndTime) < CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartTime))
            {
                return BadRequest("Revisar las fechas escogidas");
            }
            var entity = new InstitutionalWelfareUserProduct
            {
                InstitutionalWelfareProductId = model.InstitutionalWelfareProductId,
                //Quantity = model.Quantity,
                StartTime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartTime),
                EndTime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndTime),
                UserId = model.UserId                
            };
            await _institutionalWelfareUserProductService.Insert(entity);
            return Ok();
        }

        /// <summary>
        /// Elimina un prestamo de un bien institucional
        /// </summary>
        /// <param name="id">Identificador del prestamo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-prestamo/{id}")]
        public async Task<IActionResult> DeleteInstitutionalWelfareProduct(Guid id)
        {
            var userProduct = await _institutionalWelfareUserProductService.Get(id);
            await _institutionalWelfareUserProductService.Delete(userProduct);
            return Ok();
        }

        /// <summary>
        /// Obtiene el prestamo de un bien institucional
        /// </summary>
        /// <param name="id">Identificador del prestamo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-prestamo/{id}")]
        public async Task<IActionResult> GetInstitutionalWelfareProduct(Guid id)
        {
            var entity = await _institutionalWelfareUserProductService.Get(id);
            return Ok(entity);
        }

        /// <summary>
        /// Edita el prestamo de un bien
        /// </summary>
        /// <param name="model">Modelo que contiene el prestamo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-prestamo")]
        public async Task<IActionResult> UpdateInstitutionalWelfareProduct(InstitutionalWelfareUserProductViewModel model)
        {
            var userproduct = await _institutionalWelfareUserProductService.Get(model.Id);

            if (CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndTime) < CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartTime))
            {
                return BadRequest("Revisar las fechas escogidas");
            }
            userproduct.InstitutionalWelfareProductId = model.InstitutionalWelfareProductId;
            //userproduct.Quantity = model.Quantity;
            userproduct.StartTime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.StartTime);
            userproduct.EndTime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.EndTime);
            await _institutionalWelfareUserProductService.Update(userproduct);
            return Ok();
        }

        /// <summary>
        /// Actualiza un prestamo de un bien
        /// </summary>
        /// <param name="model">Modelo que contiene el prestamo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("actualizar-prestamo")]
        public async Task<IActionResult> ChangeStateInstitutionalWelfareProduct(InstitutionalWelfareUserProductViewModel model)
        {
            var userProduct = await _institutionalWelfareUserProductService.Get(model.Id);
            userProduct.WasReturned = true;
            userProduct.Commentary = model.Commentary;
            userProduct.ReturnDate = DateTime.UtcNow;
            await _institutionalWelfareUserProductService.Update(userProduct);
            return Ok();
        }

        /// <summary>
        /// Genera un pago por el prestamo del bien
        /// </summary>
        /// <param name="viewModel">Modelo que contiene los parametros para el pago del prestamo del bien</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("generar-deuda")]
        public async Task<IActionResult> GeneratePayment(PaymentViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un Error");

            var userProduct = await _institutionalWelfareUserProductService.GetWithIncludes(viewModel.InstitutionalWelfareUserProductId);

            if (userProduct == null) return BadRequest("Sucedio un Error");

            if (viewModel.PaymentAmount <= 0) return BadRequest("El monto de la deuda debe ser mayor a 0");

            var payment = new Payment
            {
                UserId = userProduct.UserId,
                Description = $"Compensación por {userProduct.InstitutionalWelfareProduct.Name} - {userProduct.EndTime.ToLocalDateFormat()}",
                Total = viewModel.PaymentAmount
            };

            await _paymentService.Insert(payment);

            return Ok();
        }
    }
}
