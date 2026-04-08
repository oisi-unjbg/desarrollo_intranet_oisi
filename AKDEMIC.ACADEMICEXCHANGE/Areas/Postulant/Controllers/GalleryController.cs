using AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.Gallery;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Controllers
{
    [Route("postulante/galeria")]
    [Area("Postulant")]
    [Authorize]
    public class GalleryController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService _dataTablesService;
        private readonly IGalleryService _galleryService;

        public GalleryController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            IGalleryService galleryService
            )
        {
            _storageCredentials = storageCredentials;
            _dataTablesService = dataTablesService;
            _galleryService = galleryService;
        }

        [HttpGet("{id}")]
        public IActionResult Index(Guid id, string type)
        {
            ViewBag.AcademicAgreementId = id;
            ViewBag.TypeName = type;
            return View();
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id, int? page, string search)
        {
            //id ---> academicAgreement id
            if (page == null)
                page = 0;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
            ViewBag.Page = page;

            var list = (await _galleryService.GetAllByAcademicAgreementId(id, search));
            ViewBag.Total = list.Count();

            var images = list
                .Select(x => new ItemGalleryViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Url = x.ImageUrl,
                    ScholarshipId = x.ScholarshipId,
                }).Skip(5 * page.Value).Take(5).ToList();
            return PartialView("_Gallery", images);
        }
    }
}