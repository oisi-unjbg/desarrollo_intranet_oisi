using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.EntityLoadFormatViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.BANK_COLLECTION)]
    [Area("Admin")]
    [Route("admin/formatos-batch")]
    public class EntityLoadFormatController : BaseController
    {
        private readonly IEntityLoadFormatService _entityLoadFormatService;

        public EntityLoadFormatController(IEntityLoadFormatService entityLoadFormatService,
             IDataTablesService dataTablesService) : base(dataTablesService)
        {
            _entityLoadFormatService = entityLoadFormatService;
        }
        /// <summary>
        /// Vista principal de la gestión de formatos batch
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de formatos de carga de ingresos de bancos
        /// </summary>
        /// <param name="searchValue">Término a filtrar</param>
        /// <returns>Objeto con la lista de formatos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _entityLoadFormatService.EntityLoadFormatDatatable(sentParameters, searchValue);
            return Ok(result);
        }
        /// <summary>
        /// Vista de creación de un nuevo formato de carga de pagos
        /// </summary>
        /// <returns>Vista de creación de formato</returns>
        [HttpGet("crear")]
        public IActionResult Create()
        {
            var model = new FormatViewModel();

            return View();
        }
        /// <summary>
        /// Método para insertar un nuevo formato de carga a la base de datos
        /// </summary>
        /// <param name="model">Modelo con los datos del formato</param>
        /// <returns>Redirecciona a la vista inicial</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Insert(FormatViewModel model)
        {
            var entity = new EntityLoadFormat
            {
                Description = model.Description,
                DocumentType = model.DocumentType,

                EntityCodeStartIndex = model.EntityCodeStartIndex,
                EntityCodeLength = model.EntityCodeLength,

                AgentCodeLength = model.AgentCodeLength,
                AgentCodeStartIndex = model.AgentCodeStartIndex,

                BankConditionLength = model.BankConditionLength,
                BankConditionStartIndex = model.BankConditionStartIndex,

                CashierCodeLength = model.CashierCodeLength,
                CashierCodeStartIndex = model.CashierCodeStartIndex,

                ClientDocumentStartIndex = model.ClientDocumentStartIndex,
                ClientDocumentLength = model.ClientDocumentLength,
                ClientNameLength = model.ClientNameLength,
                ClientNameStartIndex = model.ClientNameStartIndex,

                ConceptBankCodeLength = model.ConceptBankCodeLength,
                ConceptBankCodeStartIndex = model.ConceptBankCodeStartIndex,

                CurrentAccountLength = model.CurrentAccountLength,
                CurrentAccountStartIndex = model.CurrentAccountStartIndex,

                DateLength = model.DateLength,
                DateStartIndex = model.DateStartIndex,
                TimeLength = model.TimeLength,
                TimeStartIndex = model.TimeStartIndex,

                IsAmountSeparated = model.IsAmountSeparated,

                SecuenceCodeLength = model.SecuenceCodeLength,
                SecuenceCodeStartIndex = model.SecuenceCodeStartIndex,

                UserNameLength = model.UserNameLength,
                UserNameStartIndex = model.UserNameStartIndex,

                UserIdentifier = model.UserIdentifier,

                TransactionConceptId = model.TransactionConceptId,
                TransactionFee = model.TransactionFee,

                //DateStartFormat = model.DateStartFormat,
                //TimeStartFormat = model.TimeStartFormat
            };

            if (model.IsAmountSeparated)
            {
                entity.TotalAmountLength = 0;
                entity.TotalAmountStartIndex = 0;

                entity.DecimalPartAmountLength = model.DecimalPartAmountLength;
                entity.DecimalPartAmountStartIndex = model.DecimalPartAmountStartIndex;
                entity.IntegerPartAmountLength = model.IntegerPartAmountLength;
                entity.IntegerPartAmountStartIndex = model.IntegerPartAmountStartIndex;
            }
            else
            {
                entity.TotalAmountLength = model.TotalAmountLength;
                entity.TotalAmountStartIndex = model.TotalAmountStartIndex;

                entity.DecimalPartAmountLength = 0;
                entity.DecimalPartAmountStartIndex = 0;
                entity.IntegerPartAmountLength = 0;
                entity.IntegerPartAmountStartIndex = 0;
            }

            await _entityLoadFormatService.Insert(entity);
            return RedirectToAction("Index");
        }
        /// <summary>
        /// Vista de edición del formato de carga
        /// </summary>
        /// <param name="Id">Id del formato de carga</param>
        /// <returns>Vista de edición</returns>
        [HttpGet("editar/{Id}")]
        public async Task<IActionResult> Edit(Guid Id)
        {
            var entity = await _entityLoadFormatService.Get(Id);

            var model = new FormatViewModel
            {
                Id = entity.Id,
                Description = entity.Description,
                DocumentType = entity.DocumentType,

                EntityCodeStartIndex = entity.EntityCodeStartIndex,
                EntityCodeLength = entity.EntityCodeLength,

                AgentCodeLength = entity.AgentCodeLength,
                AgentCodeStartIndex = entity.AgentCodeStartIndex,

                BankConditionLength = entity.BankConditionLength,
                BankConditionStartIndex = entity.BankConditionStartIndex,

                CashierCodeLength = entity.CashierCodeLength,
                CashierCodeStartIndex = entity.CashierCodeStartIndex,

                ClientDocumentStartIndex = entity.ClientDocumentStartIndex,
                ClientDocumentLength = entity.ClientDocumentLength,
                ClientNameLength = entity.ClientNameLength,
                ClientNameStartIndex = entity.ClientNameStartIndex,

                ConceptBankCodeLength = entity.ConceptBankCodeLength,
                ConceptBankCodeStartIndex = entity.ConceptBankCodeStartIndex,

                CurrentAccountLength = entity.CurrentAccountLength,
                CurrentAccountStartIndex = entity.CurrentAccountStartIndex,

                DateLength = entity.DateLength,
                DateStartIndex = entity.DateStartIndex,
                TimeLength = entity.TimeLength,
                TimeStartIndex = entity.TimeStartIndex,

                IsAmountSeparated = entity.IsAmountSeparated,

                SecuenceCodeLength = entity.SecuenceCodeLength,
                SecuenceCodeStartIndex = entity.SecuenceCodeStartIndex,

                UserIdentifier = entity.UserIdentifier,
                UserNameLength = entity.UserNameLength,
                UserNameStartIndex = entity.UserNameStartIndex,

                DecimalPartAmountLength = entity.DecimalPartAmountLength,
                DecimalPartAmountStartIndex = entity.DecimalPartAmountStartIndex,
                IntegerPartAmountLength = entity.IntegerPartAmountLength,
                IntegerPartAmountStartIndex = entity.IntegerPartAmountStartIndex,
                TotalAmountLength = entity.TotalAmountLength,
                TotalAmountStartIndex = entity.TotalAmountStartIndex,

                TransactionConceptId = entity.TransactionConceptId,
                TransactionFee = entity.TransactionFee,

                //DateStartFormat = entity.DateStartFormat,
                //TimeStartFormat = entity.TimeStartFormat
            };

            return View(model);
        }
        /// <summary>
        /// Método para actualizar la información del formato de carga
        /// </summary>
        /// <param name="model">Modelo con los datos actualizados</param>
        /// <returns>Redirecciona a la vista inicial</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Update(FormatViewModel model)
        {
            var entity = await _entityLoadFormatService.Get(model.Id);

            entity.DocumentType = model.DocumentType;
            entity.Description = model.Description;
            entity.EntityCodeLength = model.EntityCodeLength;
            entity.EntityCodeStartIndex = model.EntityCodeStartIndex;
            entity.AgentCodeLength = model.AgentCodeLength;
            entity.AgentCodeStartIndex = model.AgentCodeStartIndex;
            entity.BankConditionLength = model.BankConditionLength;
            entity.BankConditionStartIndex = model.BankConditionStartIndex;
            entity.CashierCodeLength = model.CashierCodeLength;
            entity.CashierCodeStartIndex = model.CashierCodeStartIndex;
            entity.ClientDocumentStartIndex = model.ClientDocumentStartIndex;
            entity.ClientDocumentLength = model.ClientDocumentLength;
            entity.ClientNameLength = model.ClientNameLength;
            entity.ClientNameStartIndex = model.ClientNameStartIndex;
            entity.ConceptBankCodeLength = model.ConceptBankCodeLength;
            entity.ConceptBankCodeStartIndex = model.ConceptBankCodeStartIndex;
            entity.CurrentAccountLength = model.CurrentAccountLength;
            entity.CurrentAccountStartIndex = model.CurrentAccountStartIndex;
            entity.DateLength = model.DateLength;
            entity.DateStartIndex = model.DateStartIndex;
            entity.TimeLength = model.TimeLength;
            entity.TimeStartIndex = model.TimeStartIndex;
            entity.SecuenceCodeLength = model.SecuenceCodeLength;
            entity.SecuenceCodeStartIndex = model.SecuenceCodeStartIndex;
            entity.UserNameLength = model.UserNameLength;
            entity.UserNameStartIndex = model.UserNameStartIndex;
            entity.UserIdentifier = model.UserIdentifier;
            //entity.DateStartFormat = model.DateStartFormat;
            //entity.TimeStartFormat = model.TimeStartFormat;

            entity.IsAmountSeparated = model.IsAmountSeparated;

            if (model.IsAmountSeparated)
            {
                entity.TotalAmountLength = 0;
                entity.TotalAmountStartIndex = 0;

                entity.DecimalPartAmountLength = model.DecimalPartAmountLength;
                entity.DecimalPartAmountStartIndex = model.DecimalPartAmountStartIndex;
                entity.IntegerPartAmountLength = model.IntegerPartAmountLength;
                entity.IntegerPartAmountStartIndex = model.IntegerPartAmountStartIndex;
            }
            else
            {
                entity.TotalAmountLength = model.TotalAmountLength;
                entity.TotalAmountStartIndex = model.TotalAmountStartIndex;

                entity.DecimalPartAmountLength = 0;
                entity.DecimalPartAmountStartIndex = 0;
                entity.IntegerPartAmountLength = 0;
                entity.IntegerPartAmountStartIndex = 0;
            }

            entity.TransactionConceptId = model.TransactionConceptId;
            entity.TransactionFee = model.TransactionFee;

            await _entityLoadFormatService.Update(entity);
            return RedirectToAction("Index");
        }
        /// <summary>
        /// Método para activar un formato y ser el que se usará en las cargas
        /// </summary>
        /// <param name="id">Id del formato de carga</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("activar")]
        public async Task<IActionResult> Activate(Guid id)
        {
            //await _entityLoadFormatService.Activate(id);
            var entity = await _entityLoadFormatService.Get(id);
            entity.IsActive = true;
            await _entityLoadFormatService.Update(entity);
            return Ok();
        }
        /// <summary>
        /// Método para eliminar un formato de carga
        /// </summary>
        /// <param name="id">Id del formato de carga</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _entityLoadFormatService.DeleteById(id);
            return Ok();
        }
    }
}
