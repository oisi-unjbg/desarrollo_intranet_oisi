using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.SubMenuViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Area("Admin")]
    [Route("administrador/sub-menu")]
    public class SubMenuController : BaseController
    {
        private readonly ITransparencySubMenuService _transparencySubMenuService;
        private readonly ITransparencySubMenuFileService _transparencySubMenuFileService;
        private readonly IDataTablesService _dataTablesService;

        public SubMenuController(
            ITransparencySubMenuService transparencySubMenuService,
            IOptions<CloudStorageCredentials> storageCredentials,
            ITransparencySubMenuFileService transparencySubMenuFileService,
            IDataTablesService dataTablesService
            ) : base(storageCredentials)
        {
            _transparencySubMenuService = transparencySubMenuService;
            _transparencySubMenuFileService = transparencySubMenuFileService;
            _dataTablesService = dataTablesService;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _transparencySubMenuService.GetTransparencySubMenuDatatable(parameters);
            return Ok(result);
        }

        public IActionResult Index()
            => View();

        [HttpGet("agregar")]
        public IActionResult Add()
            => View();

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var entity = await _transparencySubMenuService.Get(id);
            var model = new SubMenuViewModel
            {
                Content = entity.Content,
                Id = entity.Id,
                Menu = entity.Menu,
                Name = entity.Name
            };

            return View(model);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(SubMenuViewModel model)
        {
            var url = Regex.Replace(model.Name.ToLower(), @"[^0-9a-zA-Z:,]+", "");

            var entity = new TransparencySubMenu
            {
                Content = model.Content,
                Menu = model.Menu,
                Name = model.Name,
                Url = url
            };

            await _transparencySubMenuService.Insert(entity);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(SubMenuViewModel model)
        {
            var url = Regex.Replace(model.Name.ToLower(), @"[^0-9a-zA-Z:,]+", "");
            var entity = await _transparencySubMenuService.Get(model.Id.Value);
            entity.Content = model.Content;
            entity.Menu = model.Menu;
            entity.Name = model.Name;
            entity.Url = url;

            await _transparencySubMenuService.Update(entity);
            return Ok();
        }
    }
}
