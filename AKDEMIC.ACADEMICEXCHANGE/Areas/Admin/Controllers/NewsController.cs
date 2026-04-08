using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.News;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/gestion-noticias")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN)]
    public class NewsController : BaseController
    {
        private readonly IAcademicExchangeNewsService _academicExchangeNewsService;

        public NewsController(IDataTablesService dataTablesService, IAcademicExchangeNewsService academicExchangeNewsService) : base(dataTablesService)
        {
            _academicExchangeNewsService = academicExchangeNewsService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _academicExchangeNewsService.GetAcademicExchangeNewsDatatable(parameters, search);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(NewsViewModel model)
        {
            var entity = new AcademicExchangeNews
            {
                Title = model.Title,
                Description = model.Description,
                Url = model.Url
            };

            await _academicExchangeNewsService.Insert(entity);
            return Ok();
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(NewsViewModel model)
        {
            var entity = await _academicExchangeNewsService.Get(model.Id.Value);
            entity.Title = model.Title;
            entity.Description = model.Description;
            entity.Url = model.Url;

            await _academicExchangeNewsService.Update(entity);
            return Ok();
        }

        [HttpGet("detalles")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var entity = await _academicExchangeNewsService.Get(id);
            var result = new
            {
                entity.Id,
                entity.Title,
                entity.Description,
                entity.Url
            };

            return Ok(result);
        }

        [HttpGet("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _academicExchangeNewsService.Get(id);
            await _academicExchangeNewsService.Delete(entity);
            return Ok();
        }
    }
}
