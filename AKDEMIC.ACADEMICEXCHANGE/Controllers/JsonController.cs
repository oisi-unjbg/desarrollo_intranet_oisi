using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.ACADEMICEXCHANGE.ViewModels;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Controllers
{
    public class JsonController : BaseController
    {
        private readonly ICareerService _careerService;
        private readonly IFacultyService _facultyService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly ITermService _termService;
        private readonly ILivingCostService _livingCostService;
        private readonly IPostulationFileService _postulationFileService;
        private readonly IAcademicAgreementService _academicAgreementService;
        private readonly IScholarshipService _scholarshipService;
        private readonly IGalleryService _galleryService;
        private readonly IAdmissionTypeService admissionTypeService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IScholarshipFileService _scholarshipFileService;
        private readonly IAgreementTypeService _agreementTypeService;

        public JsonController(
            ICareerService careerService,
            IFacultyService facultyService,
            ITermService termService,
            ILivingCostService livingCostService,
            IPostulationFileService postulationFileService,
            IAcademicAgreementService academicAgreementService,
            IScholarshipService scholarshipService,
            IGalleryService galleryService,
            IAdmissionTypeService admissionTypeService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IScholarshipFileService scholarshipFileService,
            IAcademicProgramService academicProgramService,
            IAgreementTypeService agreementTypeService
            ) : base()
        {
            _careerService = careerService;
            _storageCredentials = storageCredentials;
            _scholarshipFileService = scholarshipFileService;
            _facultyService = facultyService;
            _termService = termService;
            _livingCostService = livingCostService;
            _postulationFileService = postulationFileService;
            _academicAgreementService = academicAgreementService;
            _scholarshipService = scholarshipService;
            _galleryService = galleryService;
            this.admissionTypeService = admissionTypeService;
            _academicProgramService = academicProgramService;
            _agreementTypeService = agreementTypeService;
        }

        [HttpGet("general/getCarrers/{showallitem?}")]
        public async Task<IActionResult> GetCarrers(bool showallitem = true, Guid? fid = null)
        {
            var result = await _careerService.GetAllAsSelect2ClientSide(fid, showallitem);
            return Ok(new { items = result });
        }

        [HttpGet("general/getFaculties/{showallitem?}")]
        public async Task<IActionResult> GetFaculties(bool showallitem = true)
        {
            var result = await _facultyService.GetAllAsSelect2ClientSide2(showallitem);
            return Ok(new { items = result });
        }

        [HttpGet("convenios/getExchangeStatus/{showallitem?}")]
        public IActionResult GetExchangeStatus(bool showallitem = true)
        {
            var qry = new Dictionary<int, string>();
            qry.Add(-1, "Todos");

            var q = ConstantHelpers.Status.VALUES;
            if (showallitem)
                foreach (var item in q)
                    qry.Add(item.Key, item.Value);
            else
                qry = q;

            var result = qry.Select(s => new SelectItemsViewModel
            {
                id = s.Key.ToString(),
                text = s.Value,
            });

            return Ok(new { items = result });
        }

        [HttpGet("convenios/getType")]
        public async Task<IActionResult> GetType()
        {
            var result = await _agreementTypeService.GetSelect2ClientSide();
            return Ok(new { items = result });
        }

        [HttpGet("get/convenios")]
        public async Task<IActionResult> GetAcademicAgreement(byte? type)
        {
            var result = await _academicAgreementService.GetAcademicAgreementSelect2ClientSide(type);
            return Ok(new { items = result });
        }

        [HttpGet("get/becas")]
        public async Task<IActionResult> GetScholarship(Guid? selectedId)
        {
            var result = await _scholarshipService.GetScholarshipSelect2ClientSide(selectedId);
            return Ok(new { items = result });
        }

        [HttpGet("get/periodos")]
        public async Task<IActionResult> GetTerms()
            => Ok(await _termService.GetSelect2Terms());

        [AllowAnonymous]
        [HttpGet("imagenes/{*path}")]
        public async Task DownloadImage(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers(string q, [FromQuery] Guid? fid)
        {
            var careers = await _careerService.GetCareerSelect2ClientSide(null, fid, false, null, User);
            return Json(new { items = careers });
        }
        [HttpGet("carreras/{cid}/programas/get")]
        public async Task<IActionResult> GetAcademicProgramFromCareer(Guid cid)
        {
            var result = await _academicProgramService.GetAcademicProgramByCareerSelect2ClientSide(cid);
            return Ok(new { items = result });
        }
        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties(string q)
        {
            var result = await _facultyService.GetFacultiesSelect2ClientSide(false, User);
            return Ok(new { items = result });
        }

        #region DOWNLOADS
        [AllowAnonymous]
        [HttpGet("descargar/becas/documentos/{id}")]
        public async Task DownloadScholarshipFile(Guid id)
        {
            var scholarshipFile = await _scholarshipFileService.Get(id);
            var file = scholarshipFile.UrlFile;
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileName = file;
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIPS_FILES, fileName);

                // Download file
                var text = $"attachment;filename=\"{fileName}\"";
                Response.Cookies.Append("fileDownload", "true");
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }

        [AllowAnonymous]
        [HttpGet("descargar/becas/galeria/{id}")]
        public async Task DownloadScholarshipGalleryFile(Guid id)
        {
            var galleryFile = await _galleryService.Get(id);
            var file = galleryFile.ImageUrl;
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileName = file;
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIP_GALLERY, fileName);

                // Download file
                var text = $"attachment;filename=\"{fileName}\"";
                Response.Cookies.Append("fileDownload", "true");
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }

        [HttpGet("descargar/becas/postulaciones/archivos/{id}")]
        public async Task DownloadPostulationFile(Guid id)
        {
            var postulationFile = await _postulationFileService.Get(id);
            var file = postulationFile.UrlFile;
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileName = file;
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIPS_FILES, fileName);

                // Download file
                var text = $"attachment;filename=\"{fileName}\"";
                Response.Cookies.Append("fileDownload", "true");
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }

        [HttpGet("descargar/costo-vida/archivo/{id}")]
        public async Task DownloadLivingCostFile(Guid id)
        {
            var livingCostFile = await _livingCostService.Get(id);
            var file = livingCostFile.UrlFile;
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileName = file;
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.LIVING_COST, fileName);

                // Download file
                var text = $"attachment;filename=\"{fileName}\"";
                Response.Cookies.Append("fileDownload", "true");
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }

        [HttpGet("descargar/convenios/archivo/{id}")]
        public async Task DownloadAcademicAgreementFile(Guid id)
        {
            var academicAgreement = await _academicAgreementService.Get(id);
            var file = academicAgreement.UrlFile;
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileName = file;
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.ACADEMIC_EXCHANGE_FILES, fileName);

                // Download file
                var text = $"attachment;filename=\"{fileName}\"";
                Response.Cookies.Append("fileDownload", "true");
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }

        #endregion
    }
}
