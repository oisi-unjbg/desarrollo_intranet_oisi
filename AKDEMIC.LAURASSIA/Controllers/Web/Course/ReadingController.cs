// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.ViewModels.Reading;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    //[EnableCors("CorsPolicy")]
    [Route("web/reading")]
    public class ReadingController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ReadingController(IStringLocalizer<SharedResource> sharedLocalizer,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            AkdemicContext context,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _storageCredentials = storageCredentials;
        }

        [Authorize]
        public async Task<IActionResult> Index(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            var model = new ReadingViewModel();

            if (User.IsInRole(ConstantHelpers.ROLE_TEACHER))
            {
                return RedirectToAction(nameof(IndexTeacher), new { s });
            }
            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }
                return View(model);
            }

            if (User.IsInRole(ConstantHelpers.ROLE_SUPER) || User.IsInRole(ConstantHelpers.ROLE_SUPERVISOR) || User.IsInRole(ConstantHelpers.ROLE_MANAGER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA))
            {
                return View(model);
            }

            return RedirectToAction(nameof(CourseController.Index), "Course");
        }

        //Vista de lecturas de profesor
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [HttpGet("teacher")]
        public async Task<IActionResult> IndexTeacher(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            var model = new ReadingViewModel
            {
                LstReading = await _context.Readings.Include(x => x.Content.CourseUnit).Where(x => x.Content.SectionId == s).ToListAsync()
            };

            return View(model);
        }

        //Vista de agregar y editar lectura de profesor
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [HttpGet("add"), HttpGet("edit")]
        public async Task<IActionResult> AddReading(Guid s, Guid? r)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var viewModel = new ReadingViewModel();

                if (r.HasValue)
                {
                    var obj = await _context.Readings.FirstOrDefaultAsync(x => x.Id == r.Value);

                    if (obj != null)
                    {
                        viewModel.ReadingId = obj.Id;
                        viewModel.Description = obj.Description;
                        viewModel.ContentId = obj.ContentId;
                        viewModel.Title = obj.Title;
                        viewModel.Url_String = obj.Url;
                        viewModel.HasFile = !string.IsNullOrEmpty(obj.Url);

                        return View(viewModel);
                    }
                }

                return View(viewModel);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ConexionErrorMessageAlert"]);
                return RedirectToAction(nameof(IndexTeacher), new { s });
            }
        }

        //Editar y Agregar lectura de profesor
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [HttpPost("add"), HttpGet("edit")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> AddReading(ReadingViewModel model)
        {
            try
            {
                var reading = await _context.Readings.FirstOrDefaultAsync(x => x.Id == model.ReadingId);
                var content = await _context.Contents.Where(x => x.Id == model.ContentId).FirstOrDefaultAsync();
                if (!model.ReadingId.HasValue)
                {
                    reading = new ENTITIES.Models.Laurassia.Reading();
                    reading.CreatedAt = DateTime.UtcNow;
                    reading.Show = true;
                    await _context.Readings.AddAsync(reading);
                }

                reading.Title = model.Title;
                reading.Description = model.Description;
                reading.ContentId = model.ContentId;
                //reading.SectionId = model.SectionId;
                //reading.UnitId = content.CourseUnitId;
                reading.UpdatedAt = DateTime.UtcNow;

                if (model.Url == null)
                {
                    {
                        return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = _sharedLocalizer["TextRequiredMessageAlert"].Value, ok = _sharedLocalizer["ButtonOkMessageAlert"].Value });
                    }
                }
                reading.Url = string.Empty;

                var extension = Path.GetExtension(model.Url.FileName);
                if (!(extension == ".doc" || extension == ".docx" || extension == ".txt" || extension == ".pdf" || extension == ".ppt" || extension == ".pptx" || extension == ".rar" || extension == ".zip"))
                {
                    return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = _sharedLocalizer["ExtensionValid"].Value, ok = _sharedLocalizer["ButtonOkMessageAlert"].Value });
                }

                if (model.Url != null)
                {
                    if (model.Url.Length < ConstantHelpers.MAX_CONTENTLENGTH)
                    {
                        var storage = new CloudStorageService(_storageCredentials);
                        var path = await storage.UploadFile(model.Url.OpenReadStream(), ConstantHelpers.CONTENT_CONTENT, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                        reading.Url = path;

                        await _context.SaveChangesAsync();
                        var url = Url.Action(nameof(IndexTeacher), "Reading", new { s = model.SectionId }, protocol: Request.Scheme);
                        return Ok(new { title = _sharedLocalizer["SuccesMessageAlert"].Value, message = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value, ok = _sharedLocalizer["ButtonOkMessageAlert"].Value, url2 = url });
                    }
                    else
                    {
                        return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = string.Format(_sharedLocalizer["HomeworkTextErrorWeight"].Value, ConstantHelpers.MAX_CONTENTLENGTHMB), ok = _sharedLocalizer["ButtonOkMessageAlert"].Value });
                    }

                }

                return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = "No se encontró el archivo", ok = _sharedLocalizer["ButtonOkMessageAlert"].Value });

            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = _sharedLocalizer["ConexionErrorMessageAlert"].Value, ok = _sharedLocalizer["ButtonOkMessageAlert"].Value });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [HttpGet("delete")]
        public async Task<IActionResult> DeleteReading(Guid r, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var reading = await _context.Readings.FindAsync(r);

                _context.Readings.Remove(reading);
                await _context.SaveChangesAsync();

                SweetMessage(MessageHelpers.MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["DeleteConfirm"]);
                return RedirectToAction(nameof(IndexTeacher), new { s });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageHelpers.MessageType.Error, "Error", _sharedLocalizer["DeleteError"]);
                return RedirectToAction(nameof(IndexTeacher), new { s });
            }
        }

        //~~~~~~~~~~~~~~~~~~~~ in-house services

        //Listar lecturas
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("listbysection")]
        public async Task<IActionResult> GetReadingsBySection(Guid s)
        {
            try
            {
                var data = await _context.Readings.Include(x => x.Content.CourseUnit).Where(x => x.Content.SectionId == s).ToListAsync();

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT)) {
                    data = data.Where(x => x.Show).ToList();
                }

                var result = data.Select(x => new
                {
                    id = x.Id,
                    sectionId = x.Content.SectionId,
                    title = x.Title,
                    unit = x.Content.CourseUnit.Name,
                    description = x.Description,
                    url = x.Url,
                    date = x.CreatedAt.ToDefaultTimeZone()
                }).OrderBy(x => x.date).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        ////Traer la lectura seleccionada a la vista
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("detail")]
        public async Task<IActionResult> GetReading(Guid r)
        {
            try
            {
                var result = await _context.Readings.Select(x => new
                {
                    ReadingId = x.Id,
                    x.Title,
                    x.Description,
                    Unit = x.Content.CourseUnit.Name,
                    x.Url
                }).FirstOrDefaultAsync(x => x.ReadingId == r);

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [NonAction]
        public string ReadingType(string Reading_Type)
        {
            switch (Reading_Type)
            {
                case ConstantHelpers.READING_TYPE_REQUIERED: return _sharedLocalizer["RequieredReading"];
                case ConstantHelpers.READING_TYPE_OPTIONAL: return _sharedLocalizer["OptionalReading"];
            }
            return String.Empty;
        }

        [Authorize]
        [HttpGet("archivo/{id}")]
        public async Task DownloadFile(Guid id)
        {
            var path = await _context.Readings.Where(x => x.Id == id).Select(x => x.Url).FirstAsync();

            using var mem = new MemoryStream();
            var storage = new CloudStorageService(_storageCredentials);
            await storage.TryDownload(mem, "", path);
            var fileName = Path.GetFileName(path);
            var text = $"inline;filename=\"{fileName.Normalize().FileFormat().Replace(' ', '_')}\"";

            HttpContext.Features.Get<IHttpBodyControlFeature>().AllowSynchronousIO = true;

            HttpContext.Response.Headers["Content-Disposition"] = text;
            mem.Position = 0;
            mem.CopyTo(HttpContext.Response.Body);
        }
    }
}
