using AKDEMIC.CORE.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.BUDGET_OFFICE + "," + CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER + "," + ConstantHelpers.ROLES.PROCUREMENTS_UNIT + "," + ConstantHelpers.ROLES.PROGRAMMING_UNIT + "," + ConstantHelpers.ROLES.SELECTION_PROCESS_UNIT)]
    [Area("Admin")]
    [Route("listado-de-requerimientos")]
    public class RequirementController : BaseController
    {
        public RequirementController(
            UserManager<ApplicationUser> userManager) : base(userManager)
        {
        }
        public IActionResult Index()
        {
            var IsCostCenter = false;
            if (User.IsInRole(ConstantHelpers.ROLES.COST_CENTER))
            {
                IsCostCenter = true;
            }
            ViewBag.IsCostCenter = IsCostCenter;
            return View();
        }
        [HttpGet("creacion-de-requerimiento")]
        public IActionResult RequirementCreation()
        {
            return View();
        }

        //[HttpGet("detalle-del-requerimiento/{id}")]
        //public async Task<IActionResult> DetailRequirement(Guid id)
        //{
        //    var entity = await _context.Requirements.Where(x => x.Id == id).FirstOrDefaultAsync();

        //    var model = new RequirementViewModel();
        //    model.Id = entity.Id;
        //    model.Description = entity.Description;
        //    model.Folio = entity.Folio;
        //    model.Subject = entity.Subject;
        //    model.Need = entity.Need;            

        //    return View(model);
        //}

        //[HttpGet("listar-archivos/{id}")]
        //public async Task<IActionResult> GetUserRequirementFiles(Guid id)
        //{
        //    var paginationParameter = GetDataTablePaginationParameter();
        //    var userRequirement = await _context.UserRequirements.Where(x => x.RequirementId == id).FirstOrDefaultAsync();            
        //    var query =  _context.UserRequirementFiles.Where(x => x.UserRequirementId == userRequirement.Id).AsQueryable();
        //    var countAsync = query.CountAsync();
        //    var pagedListAsync = query
        //       .Skip(paginationParameter.CurrentNumber)
        //       .Take(paginationParameter.RecordsPerPage)
        //       .Select(x => new 
        //       {
        //           id = x.Id,
        //           fileName = x.FileName,                   
        //       })
        //       .AsNoTracking()
        //       .ToListAsync();
        //    var result = GetDataTablePaginationObject(await countAsync, await pagedListAsync);
        //    return Ok(result);               
        //}

        //[HttpGet("obtener-requerimientos")]
        //public async Task<IActionResult> GetRequirements(string searchValue)
        //{
        //    var query = _context.Requirements.AsQueryable();
        //    var paginationParameter = GetDataTablePaginationParameter();
        //    paginationParameter.SearchValue = searchValue;
        //    if (!string.IsNullOrEmpty(paginationParameter.SearchValue))
        //        query = query.Where(x => (x.GeneratedId + "").Contains(paginationParameter.SearchValue) ||
        //                                 x.Description.Contains(paginationParameter.SearchValue) ||
        //                                 x.Need.Contains(paginationParameter.SearchValue) ||
        //                                 x.Subject.Contains(paginationParameter.SearchValue));
        //    var countAsync = query.CountAsync();
        //    var pagedListAsync = query
        //       .Skip(paginationParameter.CurrentNumber)
        //       .Take(paginationParameter.RecordsPerPage)
        //       .Select(x => new RequirementViewModel
        //       {
        //           Id = x.Id,
        //           Code = x.GeneratedId + "",              
        //           Subject = x.Subject,
        //           Folio = x.Folio,
        //           Status = ConstantHelpers.USER_REQUIREMENTS.STATUS.VALUES[x.UserRequirements.Where(s=>s.RequirementId == x.Id).FirstOrDefault().Status]

        //       })
        //       .AsNoTracking()
        //       .ToListAsync();
        //    var result = GetDataTablePaginationObject(await countAsync, await pagedListAsync);
        //    return Ok(result);

        //}

        //[HttpPost("agregar-requerimiento")]
        //public async Task<IActionResult> Add(RequirementViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest("No se pudo agregar el requerimiento");
        //    }
        //    var userId = _userManager.GetUserId(User);
        //    var rol = await _context.Roles.Where(x => x.Name == ConstantHelpers.ROLES.COST_CENTER).FirstOrDefaultAsync();  

        //    var entity = new Requirement();
        //    entity.Description = model.Description;
        //    entity.Need = model.Need;
        //    entity.UserId = userId;
        //    entity.Subject = model.Subject;
        //    entity.Folio = model.Folio;
        //    await _context.Requirements.AddAsync(entity);                 

        //    var entityUserRequirement = new UserRequirement();
        //    entityUserRequirement.RoleId = rol.Id;
        //    entityUserRequirement.Requirement = entity;
        //    await _context.UserRequirements.AddAsync(entityUserRequirement);

        //    var documentFiles = model.DocumentFiles;

        //    if (documentFiles != null)
        //    {
        //        foreach (var documentFile in documentFiles)
        //        {
        //            var fileName = documentFile.FileName;

        //            if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
        //            {
        //                return BadRequest($"El tamaño del archivo '{fileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
        //            }

        //            if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
        //            {
        //                return BadRequest($"El contenido del archivo '{fileName}' es inválido");
        //            }
        //        }

        //        var cloudStorageService = new CloudStorageService(_storageCredentials);
        //        var userRequirementFiles = new List<UserRequirementFile>();

        //        foreach (var documentFile in documentFiles)
        //        {
        //            try
        //            {
        //                var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_REQUIREMENT_DOCUMENTS, Path.GetExtension(documentFile.FileName));

        //                userRequirementFiles.Add(new UserRequirementFile
        //                {
        //                    UserRequirementId = entityUserRequirement.Id,
        //                    FileName = documentFile.FileName,
        //                    Path = uploadFilePath,
        //                    Size = documentFile.Length
        //                });
        //            }
        //            catch (Exception)
        //            {
        //                return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
        //            }
        //        }

        //        // TODO: In case of emergency, use Transaction in .NET Core 2.1
        //        await _context.UserRequirementFiles.AddRangeAsync(userRequirementFiles);
        //    }

        //    await _context.SaveChangesAsync();
        //    return Ok();
        //}

        //[HttpPost("editar-requerimiento")]
        //public async Task<IActionResult> Edit(RequirementViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest("No se pudo agregar el requerimiento");
        //    }
        //    var entity = await _context.Requirements.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
        //    if (entity == null)
        //    {
        //        return BadRequest("No se pudo encontrar el requerimiento");
        //    }
        //    else
        //    {
        //        entity.Description = model.Description;
        //        entity.Need = model.Need;
        //        entity.Subject = model.Subject;
        //        entity.Folio = model.Folio;
        //    }
        //    await _context.SaveChangesAsync();
        //    return Ok();
        //}

        //[HttpGet("obtener-requerimiento/{id}")]
        //public async Task<IActionResult> GetRequirement(Guid id)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest("No se pudo agregar el requerimiento");
        //    }
        //    var entity = await _context.Requirements.Where(x => x.Id == id).FirstOrDefaultAsync();
        //    if (entity == null)
        //    {
        //        return BadRequest("No se pudo encontrar el requerimiento");
        //    }
        //    else
        //    {
        //        return Ok(entity);
        //    }

        //}
    }
}
