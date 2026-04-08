// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.ViewModels.Contest;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.LAURASSIA.Controllers.Web
{
    [Route("web/[controller]")]
    public class ContestController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDataTablesService _dataTablesService;

        public ContestController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _dataTablesService = dataTablesService;
            _storageCredentials = storageCredentials;
        }

        #region contest

        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public IActionResult Index() => View();

        [HttpGet("list")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> GetContests()
        {
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.Contests.AsNoTracking();

            var recordsTotal = await query.CountAsync();

            var recordsFiltered = await query.CountAsync();

            var data = await query.OrderBy(x => x.InscriptionStart).Skip(parameters.PagingFirstRecord).Take(parameters.RecordsPerDraw).Select(x => new
            {
                id = x.Id,
                name = x.Name,
                requirements = x.ContestRequirements.Count(),
                start = x.InscriptionStart.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                end = x.InscriptionEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                publish = x.PublishDate.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                students = x.ContestStudents.Count()
            }).ToListAsync();

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpGet("get/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> GetContest(Guid id)
        {
            var data = await _context.Contests.AsNoTracking().Where(x => x.Id == id).Select(x => new
            {
                start = x.InscriptionStart.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                end = x.InscriptionEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                publish = x.PublishDate.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                name = x.Name,
                description = x.Description,
                id = x.Id
            }).FirstAsync();

            return Ok(data);
        }

        [HttpPost("agregar")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> AddContest(AddContestViewModel viewModel)
        {
            Contest contest;

            if (viewModel.Id.HasValue)
            {
                contest = await _context.Contests.Where(x => x.Id == viewModel.Id).FirstAsync();
            }
            else
            {
                contest = new Contest();
                await _context.Contests.AddAsync(contest);
            }

            contest.Name = viewModel.Name;
            contest.Description = viewModel.Description;
            contest.InscriptionStart = viewModel.Start.ToUtcDateTime();
            contest.InscriptionEnd = viewModel.End.ToUtcDateTime();
            contest.PublishDate = viewModel.Publish.ToUtcDateTime();

            if (viewModel.URL != null)
            {
                var extension = Path.GetExtension(viewModel.URL.FileName);
                if (viewModel.URL != null && viewModel.URL.Length < ConstantHelpers.MAX_CONTENTLENGTH)
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    contest.Image = await storage.UploadFile(viewModel.URL.OpenReadStream(), ConstantHelpers.CONTENT_CONTEST, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("eliminar/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> DeleteContest(Guid id)
        {
            var contest = await _context.Contests.Where(x => x.Id == id).FirstOrDefaultAsync();

            if (contest != null)
            {
                var contestStudentRequeriments = await _context.ContestStudentRequirements.Where(x => x.ContestStudent.ContestId == id).ToListAsync();
                _context.ContestStudentRequirements.RemoveRange(contestStudentRequeriments);

                var contestRequeriments = await _context.ContestRequirements.Where(x => x.ContestId == id).ToListAsync();
                _context.ContestRequirements.RemoveRange(contestRequeriments);

                var conteststudents = await _context.ContestStudents.Where(x => x.ContestId == id).ToListAsync();
                _context.ContestStudents.RemoveRange(conteststudents);

                _context.Contests.Remove(contest);

                await _context.SaveChangesAsync();
            }

            return Ok();
        }

        [HttpGet("foto/{id}")]
        [Authorize]
        public async Task<IActionResult> PhotoContest(Guid id)
        {
            try
            {
                var requirement = await _context.Contests.Where(x => x.Id == id).Select(x => new
                {
                    fileReference = x.Image,
                    fileName = "foto"
                }).FirstOrDefaultAsync();

                var storage = new CloudStorageService(_storageCredentials);
                var file = await storage.DownloadImage(ConstantHelpers.CONTENT_CONTEST, requirement.fileReference);
                var extension = Path.GetExtension(requirement.fileReference);
                var contentType = extension == ".pdf" ? "application/pdf" : "application/octet-stream";

                if (extension == ".pdf")
                {
                    Response.Headers.Add("Content-Disposition", $"inline; filename=\"{requirement.fileName.FileFormat()}\"");
                    return File(file.ToArray(), contentType);
                }
                else
                {
                    return File(file.ToArray(), contentType, requirement.fileName);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("premios/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public IActionResult Winners(Guid id) => View();

        [HttpGet("postulantes/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> GetStudents(Guid id)
        {
            var data = await _context.ContestStudents.AsNoTracking().Where(x => x.ContestId == id).Select(x => new
            {
                id = x.Id,
                username = x.Student.User.UserName,
                fullname = x.Student.User.FullName,
                career = x.Student.Career.Name,
                approbed = x.Approbed,
                comment = x.Commentary
            }).OrderBy(x => x.username).ToListAsync();

            return Ok(data);
        }

        [HttpPost("postulante/actualizar")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> UpdateStudentContest(StudentContestViewModel model)
        {
            var contestStudent = await _context.ContestStudents.Where(x => x.Id == model.Id).FirstAsync();
            contestStudent.Approbed = model.Approbed;
            contestStudent.Commentary = model.Comment;

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("postulante/descargar/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> DownloadContestStudent(Guid id)
        {
            var contestStudentFiles = await _context.ContestStudentRequirements.Where(x => x.ContestStudentId == id).Select(x => new
            {
                fileReference = x.FileUrl,
                fileName = x.FileName
            }).ToListAsync();

            var storage = new CloudStorageService(_storageCredentials);

            var contestStudent = await _context.ContestStudents.Where(x => x.Id == id).Select(x => $"{x.Contest.Name}-{x.Student.User.FullName}").FirstOrDefaultAsync();

            byte[] archiveFile;

            var mUnitFiles = await storage.DownloadFilesInBulk(ConstantHelpers.CONTENT_CONTEST, contestStudentFiles.Select(x => x.fileReference).ToList(), contestStudentFiles.Select(x => x.fileName).ToList());

            using (var archiveStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(archiveStream, ZipArchiveMode.Create, true))
                {
                    foreach (var file in mUnitFiles)
                    {
                        var zipArchiveEntry = archive.CreateEntry(file.Item1, CompressionLevel.Fastest);
                        using (var zipStream = zipArchiveEntry.Open())
                            zipStream.Write(file.Item2.ToArray(), 0, file.Item2.ToArray().Length);
                    }
                }
                archiveFile = archiveStream.ToArray();
            }

            contestStudent = contestStudent.Replace("/", "_");

            return File(archiveFile, "application/zip", $"{contestStudent}.zip");
        }

        #endregion contest

        #region requirements

        [HttpGet("requisitos/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public ActionResult Requirements(Guid id) => View();

        [HttpGet("requisitos/list/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> GetRequirements(Guid id)
        {
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.ContestRequirements.AsNoTracking().Where(x => x.ContestId == id);

            var recordsTotal = await query.CountAsync();

            var recordsFiltered = await query.CountAsync();

            var data = await query.OrderBy(x => x.Name).Skip(parameters.PagingFirstRecord).Take(parameters.RecordsPerDraw).Select(x => new
            {
                id = x.Id,
                name = x.Name,
                Template = x.FileName
            }).ToListAsync();

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpGet("requisitos/get/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> GetRequirement(Guid id)
        {
            var data = await _context.ContestRequirements.AsNoTracking().Where(x => x.Id == id).Select(x => new
            {
                id = x.Id,
                name = x.Name,
                file = x.FileName,
                description = x.Description
            }).FirstAsync();

            return Ok(data);
        }

        [HttpPost("requisitos/agregar")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> AddRequirement(AddRequirementViewModel viewModel)
        {
            ContestRequirement requirement;

            if (viewModel.Id.HasValue)
            {
                requirement = await _context.ContestRequirements.Where(x => x.Id == viewModel.Id).FirstAsync();
            }
            else
            {
                requirement = new ContestRequirement();
                await _context.ContestRequirements.AddAsync(requirement);
            }

            requirement.Name = viewModel.Name;
            requirement.Description = viewModel.Description;
            requirement.ContestId = viewModel.ContestId;

            if (viewModel.URL != null)
            {
                var extension = Path.GetExtension(viewModel.URL.FileName);
                if (viewModel.URL != null && viewModel.URL.Length < ConstantHelpers.MAX_CONTENTLENGTH)
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    requirement.FileName = viewModel.URL.FileName;
                    requirement.FileUrl = await storage.UploadFile(viewModel.URL.OpenReadStream(), ConstantHelpers.CONTENT_REQUIREMENT, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("requisitos/eliminar/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> DeleteRequirement(Guid id)
        {
            var requirement = await _context.ContestRequirements.Where(x => x.Id == id).FirstOrDefaultAsync();
            _context.ContestRequirements.Remove(requirement);
            return Ok();
        }

        [HttpGet("requisito/descargar/{id}")]
        [Authorize]
        public async Task<IActionResult> DownloadRequirement(Guid id)
        {
            var requirement = await _context.ContestRequirements.Where(x => x.Id == id).Select(x => new
            {
                fileReference = x.FileUrl,
                fileName = x.FileName
            }).FirstOrDefaultAsync();

            var storage = new CloudStorageService(_storageCredentials);
            var file = await storage.DownloadImage(ConstantHelpers.CONTENT_REQUIREMENT, requirement.fileReference);
            return File(file.ToArray(), "application/octet-stream", requirement.fileName.FileFormat());
        }

        #endregion requirements

        #region student

        [HttpGet("concursos-disponibles")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public IActionResult AvailableContests() => View();

        [HttpGet("concursos-disponibles/list")]
        [Authorize(Roles = ConstantHelpers.ROLE_STUDENT)]
        public async Task<IActionResult> GetAvailableContests(int skip)
        {
            var user = await GetCurrentUserAsync();

            var now = DateTime.UtcNow;

            var query = _context.Contests.AsNoTracking().Where(x => x.InscriptionStart <= now && x.InscriptionEnd >= now);

            var recordsTotal = await query.CountAsync();

            var data = await query.OrderBy(x => x.InscriptionStart).Skip(skip)
                //.Take(10)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    description = x.Description,
                    requirements = x.ContestRequirements.Select(y => new
                    {
                        id = y.Id,
                        name = y.Name,
                        description = y.Description,
                        file = y.FileName
                    }).ToList(),
                    start = x.InscriptionStart.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                    end = x.InscriptionEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                    publish = x.PublishDate.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                    students = x.ContestStudents.Count(),
                    registered = x.ContestStudents.Any(y => y.Student.UserId == user.Id)
                }).ToListAsync();

            return Ok(new
            {
                data = data,
                total = recordsTotal
            });
        }

        [HttpGet("concursos-finalizados/list")]
        [Authorize(Roles = ConstantHelpers.ROLE_STUDENT)]
        public async Task<IActionResult> GetFinishedContests(int skip)
        {
            var user = await GetCurrentUserAsync();

            var now = DateTime.UtcNow;

            var query = _context.Contests.AsNoTracking().Where(x => now >= x.PublishDate);

            var recordsTotal = await query.CountAsync();

            var data = await query.OrderBy(x => x.PublishDate).Skip(skip)
                //.Take(10)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    description = x.Description,
                    start = x.InscriptionStart.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                    end = x.InscriptionEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                    publish = x.PublishDate.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                    students = x.ContestStudents.Count(),
                    contestStudent = x.ContestStudents.FirstOrDefault(y => y.Student.UserId == user.Id)
                }).ToListAsync();

            return Ok(new
            {
                data = data,
                total = recordsTotal
            });
        }

        [HttpPost("postular")]
        public async Task<IActionResult> StudentContest(StudentContestViewModel model)
        {
            var user = await GetCurrentUserAsync();
            var student = await _context.Students.FirstAsync(x => x.UserId == user.Id);

            var contestStudent = await _context.ContestStudents.Where(x => x.StudentId == student.Id && x.ContestId == model.Id).FirstOrDefaultAsync();

            if (contestStudent != null)
            {
                return BadRequest("Ya ha postulado a este concurso.");
            }

            contestStudent = new ContestStudent()
            {
                StudentId = student.Id,
                ContestId = model.Id
            };

            await _context.ContestStudents.AddAsync(contestStudent);

            var files = HttpContext.Request.Form.Files;
            var storage = new CloudStorageService(_storageCredentials);

            for (var i = 0; i < files.Count; i++)
            {
                var extension = Path.GetExtension(files[i].FileName);
                var contestStudentRequirement = new ContestStudentRequirement()
                {
                    ContestStudentId = contestStudent.Id,
                    ContestRequirementId = model.Requirements[i].Id,
                    FileName = files[i].FileName,
                    FileUrl = await storage.UploadFile(files[i].OpenReadStream(), ConstantHelpers.CONTENT_REQUIREMENT, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA)
                };

                await _context.ContestStudentRequirements.AddAsync(contestStudentRequirement);
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        #endregion student
    }
}
