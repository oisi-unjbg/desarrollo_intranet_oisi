// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Student.Models.ConvocationViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Student.Controllers
{
    [Authorize(Roles =
    ConstantHelpers.ROLES.STUDENTS
    )]
    [Area("Student")]
    [Route("estudiante/convocatorias")]
    public class ConvocationController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IUserService _userService;

        public ConvocationController(
            AkdemicContext context,
            IDataTablesService dataTablesService,
            ICloudStorageService cloudStorageService,
            IUserService userService
            )
        {
            _context = context;
            _dataTablesService = dataTablesService;
            _cloudStorageService = cloudStorageService;
            _userService = userService;
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> Get(string search, byte type)
        {
            var user = await _userService.GetUserByClaim(User);
            var student = await _context.Students.Where(x => x.UserId == user.Id).FirstOrDefaultAsync();
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.WelfareConvocations
                .Where(x => x.Type == type)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Name.ToLower().Trim().Contains(search.Trim().ToLower()));

            var recordsFiltered = await query.CountAsync();

            var data = await query
              .Skip(parameters.PagingFirstRecord)
              .Take(parameters.RecordsPerDraw)
              .Select(x => new
              {
                  x.Id,
                  x.Code,
                  x.Name,
                  postulationStartDate = x.PostulationStartDate.ToDateFormat(),
                  postulationEndDate = x.PostulationEndDate.ToDateFormat(),
                  startDate = x.StartDate.ToDateFormat(),
                  endDate = x.EndDate.ToDateFormat(),
                  hasPostulated = x.Postulants.Any(y => y.StudentId == student.Id),
                  postulationStatus = x.Postulants.Where(y => y.StudentId == student.Id).Select(x => x.Status).FirstOrDefault()
              })
              .ToListAsync();

            var recordsTotal = data.Count;

            return Ok(new
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpGet("comedor-estudiantil")]
        public IActionResult Cafeteria()
            => View();

        [HttpGet("comedor-estudiantil/{id}/detalles")]
        public async Task<IActionResult> CafeteriaDetail(Guid id)
        {
            var user = await _userService.GetUserByClaim(User);
            var student = await _context.Students.Where(x => x.UserId == user.Id).FirstOrDefaultAsync();
            var postulant = await _context.WelfareConvocationPostulants.Where(x => x.WelfareConvocationId == id && x.StudentId == student.Id).FirstOrDefaultAsync();

            var model = await _context.WelfareConvocations.Where(x => x.Id == id)
                .Select(x => new ConvocationViewModel
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    EndDate = x.EndDate.ToDateFormat(),
                    StartDate = x.StartDate.ToDateFormat(),
                    PostulationStartDate = x.PostulationStartDate.ToDateFormat(),
                    PostulationEndDate = x.PostulationEndDate.ToDateFormat(),
                    Type = x.Type,
                    Formats = x.Formats.Select(y => new FormatViewModel
                    {
                        Code = y.Code,
                        FileUrl = y.FileUrl,
                        Id = y.Id,
                        Name = y.Name
                    }).ToList(),
                    Requirements = x.Requirements.Select(y => new RequirementViewModel
                    {
                        Name = y.Name,
                        Code = y.Code,
                        Description = y.Description,
                        Id = y.Id
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (postulant != null)
            {
                var postulantFiles = await _context.WelfareConvocationPostulantFiles.Where(x => x.WelfareConvocationPostulantId == postulant.Id).ToListAsync();

                model.PostulationStatus = postulant.Status;
                model.PostulationDate = postulant.CreatedAt.ToLocalDateTimeFormat();

                foreach (var item in model.Requirements)
                {
                    item.PostulationFileUrl = postulantFiles.Where(x => x.WelfareConvocationRequirementId == item.Id).Select(x => x.FileUrl).FirstOrDefault();
                }
            }

            return View(model);
        }

        [HttpGet("residencia-estudiantil")]
        public IActionResult Residence()
            => View();

        [HttpGet("residencia-estudiantil/{id}/detalles")]
        public async Task<IActionResult> ResidenceDetail(Guid id)
        {
            var user = await _userService.GetUserByClaim(User);
            var student = await _context.Students.Where(x => x.UserId == user.Id).FirstOrDefaultAsync();
            var postulant = await _context.WelfareConvocationPostulants.Where(x => x.WelfareConvocationId == id && x.StudentId == student.Id).FirstOrDefaultAsync();

            var model = await _context.WelfareConvocations.Where(x => x.Id == id)
                .Select(x => new ConvocationViewModel
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    EndDate = x.EndDate.ToDateFormat(),
                    StartDate = x.StartDate.ToDateFormat(),
                    PostulationStartDate = x.PostulationStartDate.ToDateFormat(),
                    PostulationEndDate = x.PostulationEndDate.ToDateFormat(),
                    Type = x.Type,
                    Formats = x.Formats.Select(y => new FormatViewModel
                    {
                        Code = y.Code,
                        FileUrl = y.FileUrl,
                        Id = y.Id,
                        Name = y.Name
                    }).ToList(),
                    Requirements = x.Requirements.Select(y => new RequirementViewModel
                    {
                        Name = y.Name,
                        Code = y.Code,
                        Description = y.Description,
                        Id = y.Id
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (postulant != null)
            {
                var postulantFiles = await _context.WelfareConvocationPostulantFiles.Where(x => x.WelfareConvocationPostulantId == postulant.Id).ToListAsync();

                model.PostulationStatus = postulant.Status;
                model.PostulationDate = postulant.CreatedAt.ToLocalDateTimeFormat();

                foreach (var item in model.Requirements)
                {
                    item.PostulationFileUrl = postulantFiles.Where(x => x.WelfareConvocationRequirementId == item.Id).Select(x => x.FileUrl).FirstOrDefault();
                }
            }

            return View(model);
        }

        [HttpPost("postular")]
        public async Task<IActionResult> Postulate(ConvocationViewModel model)
        {
            var user = await _userService.GetUserByClaim(User);
            var student = await _context.Students.Where(x => x.UserId == user.Id).FirstOrDefaultAsync();

            var entity = new WelfareConvocationPostulant
            {
                StudentId = student.Id,
                WelfareConvocationId = model.Id,
                Status = AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.CONVOCATION_POSTULATION_STATUS.PENDING,
                Files = new List<WelfareConvocationPostulantFile>()
            };


            foreach (var item in model.Requirements)
            {
                entity.Files.Add(new WelfareConvocationPostulantFile
                {
                    WelfareConvocationRequirementId = item.Id,
                    FileUrl = await _cloudStorageService.UploadFile(item.PostulationFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_WELFARE_CONVOCATION_POSTULANT_FILES, Path.GetExtension(item.PostulationFile.FileName))
                });
            }

            await _context.WelfareConvocationPostulants.AddAsync(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
