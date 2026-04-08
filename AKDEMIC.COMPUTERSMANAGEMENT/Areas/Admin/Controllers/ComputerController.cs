using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.COMPUTERSMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.ComputerManagement.Interfaces;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.Computer;
using AKDEMIC.ENTITIES.Models.ComputersManagement;
using System.IO;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.COMPUTER_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/computadoras")]
    public class ComputerController : BaseController
    {
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IComputerService _computerService;
        private readonly IComputerStateService _computerStateService;
        private readonly IComputerTypeService _computerTypeService;
        private readonly IComputerConditionFileService _computerConditionFileService;
        private readonly ISoftwareService _softwareService;
        private readonly IHardwareService _hardwareService;

        public ComputerController(
            ICloudStorageService cloudStorageService,
            IDataTablesService dataTablesService,
            IComputerService computerService,
            IComputerStateService computerStateService,
            IComputerTypeService computerTypeService,
            IComputerConditionFileService computerConditionFileService,
            ISoftwareService softwareService,
            IHardwareService hardwareService
        ) : base(dataTablesService)
        {
            _cloudStorageService = cloudStorageService;
            _computerService = computerService;
            _computerStateService = computerStateService;
            _computerTypeService = computerTypeService;
            _computerConditionFileService = computerConditionFileService;
            _softwareService = softwareService;
            _hardwareService = hardwareService;
        }

        #region - - - - - Equipos Informaticos - - - - -

        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetComputers(string searchValue, string brand, int? start_year, int? end_year, Guid? status, string start_purchase, string end_purchase, string start_createdat, string end_createdat)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _computerService.GetComputerDatatable(sentParameters, searchValue, null, brand, start_year, end_year, status, start_purchase, end_purchase, start_createdat, end_createdat);
            return Ok(result);
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> GetComputerDetail(Guid id)
        {
            var computer = await _computerService.Get(id);
            var result = new
            {
                computer.Id,
                computer.Model,
                computer.Brand,
                NSerie = computer.SerialNumber,
                computer.Code,
                PDate = computer.PurchaseDate.ToLocalDateFormat(),
                WarrantyEndDate = computer.WarrantyExpirationDate.ToLocalDateFormat(),
                computer.YearModel,
                computer.TypeId,
                computer.ComputerSupplierId,
                computer.StateId,
                computer.PersonalId,
                computer.DependencyId,
            };

            return Ok(result);
        }

        [HttpGet("nuevo")]
        public IActionResult New()
            => View();

        [HttpPost("agregar")]
        public async Task<IActionResult> AddComputer(ComputerViewModel viewModel)
        {
            var purchaseDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.PDate);
            var WarrantyEndDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.WarrantyEndDate);

            var computer = new Computer
            {
                YearModel = viewModel.YearModel,
                Model = viewModel.Model,
                SerialNumber = viewModel.NSerie,
                Code = viewModel.Code,
                Brand = viewModel.Brand,
                StateId = viewModel.StateId,
                PersonalId = viewModel.PersonalId,
                PurchaseDate = purchaseDate,
                WarrantyExpirationDate = WarrantyEndDate,
                RegistDate = DateTime.UtcNow,
                DependencyId = viewModel.DependencyId,
                ComputerSupplierId = viewModel.ComputerSupplierId,
                TypeId = viewModel.TypeId,
            };

            if (viewModel.Files != null)
            {
                var computerFiles = new List<ComputerConditionFile>();
                int MaxContentLength = 1024 * 1024 * 10; //Max 10 MB file

                for (int i = 0; i < viewModel.Files.Count; i++)
                {
                    var file = viewModel.Files[i];
                    if (file.File.FileWrapper.Length > MaxContentLength)
                        return BadRequest($"El archivo '{file.File.FileWrapper.FileName}' excede los 10MB permitidos.");

                    var extension = Path.GetExtension(file.File.FileWrapper.FileName).ToLower();
                    var url = await _cloudStorageService.UploadFile(file.File.FileWrapper.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.COMPUTER_CONDITION_FILES, extension,
                        ConstantHelpers.FileStorage.SystemFolder.COMPUTERMANAGEMENT);

                    computerFiles.Add(new ComputerConditionFile
                    {
                        FileUrl = url
                    });
                }

                computer.ComputerConditionFiles = computerFiles;
            }

            await _computerService.Insert(computer);

            return Ok(computer.Id);
        }

        [HttpGet("editar")]
        public IActionResult Edit(Guid id)
        {
            ViewBag.Id = id;
            return View();
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateComputer(ComputerViewModel viewModel)
        {
            var computer = await _computerService.Get(viewModel.Id);

            var purchaseDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.PDate);
            var warrantyEndDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.WarrantyEndDate);

            computer.YearModel = viewModel.YearModel;
            computer.Code = viewModel.Code;
            computer.SerialNumber = viewModel.NSerie;
            computer.Model = viewModel.Model;
            computer.Brand = viewModel.Brand;
            computer.StateId = viewModel.StateId;
            computer.PersonalId = viewModel.PersonalId;
            computer.PurchaseDate = purchaseDate;
            computer.WarrantyExpirationDate = warrantyEndDate;
            computer.ComputerSupplierId = viewModel.ComputerSupplierId;
            computer.DependencyId = viewModel.DependencyId;
            computer.TypeId = viewModel.TypeId;

            if (viewModel.Files != null)
            {
                int MaxContentLength = 1024 * 1024 * 10; //Max 10 MB file

                for (int i = 0; i < viewModel.Files.Count; i++)
                {

                    switch (viewModel.Files[i].ToDo)
                    {
                        case Helpers.ConstantHelpers.ToDo.CREATE:
                            var file = viewModel.Files[i].File;
                            if (file.FileWrapper.Length > MaxContentLength)
                                return BadRequest($"El archivo '{file.FileWrapper.FileName}' excede los 10MB permitidos.");

                            var extension = Path.GetExtension(file.FileWrapper.FileName).ToLower();
                            var url = await _cloudStorageService.UploadFile(file.FileWrapper.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.COMPUTER_CONDITION_FILES, extension,
                                ConstantHelpers.FileStorage.SystemFolder.COMPUTERMANAGEMENT);

                            await _computerConditionFileService.Insert(new ComputerConditionFile
                            {
                                ComputerId = computer.Id,
                                FileUrl = url
                            });
                            break;

                        case Helpers.ConstantHelpers.ToDo.DELETE:
                            var fileToUpdate = await _computerConditionFileService.Get(viewModel.Files[i].Id.Value);
                            await _computerConditionFileService.Delete(fileToUpdate);
                            break;

                        default:
                            break;
                    }
                }

            }

            await _computerService.Update(computer);

            return Ok(computer.Id);
        }

        [HttpPost("subir-condicion")]
        public IActionResult UploadConditionFile(IFormFile file)
        {
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteComputer(Guid id)
        {
            var computer = await _computerService.Get(id);
            await _computerService.Delete(computer);
            return Ok();
        }

        [HttpGet("get-files")]
        public async Task<IActionResult> GetComputerFiles(Guid computerId)
        {
            var result = await _computerConditionFileService.GetAllByComputerId(computerId);
            return Ok(result);
        }

        #endregion

        #region - - - - - Hardware - - - - -

        [HttpGet("{id}/hardware")]
        public IActionResult Hardware(Guid id)
        {
            ViewBag.Id = id;
            return View();
        }

        [HttpGet("{id}/hardware/datatable/get")]
        public async Task<IActionResult> GetComputerHardwaress(Guid id, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _hardwareService.GetHardwaresByComputerDatatable(sentParameters, id, searchValue);
            return Ok(result);
        }

        [HttpGet("hardware/{id}/get")]
        public async Task<IActionResult> GetDetailComputerHardware(Guid id)
        {
            //Id es el hardwareId
            var hardware = await _hardwareService.Get(id);

            if (hardware == null) return BadRequest();

            var result = new
            {
                HardwareId = hardware.Id,
                hardware.Model,
                hardware.Brand,
                hardware.Description,
                hardware.HardwareTypeId,
                hardware.StateId
            };

            return Ok(result);
        }

        [HttpPost("hardware/add/post")]
        public async Task<IActionResult> SetComputerHardware(HardwareViewModel viewModel)
        {
            var computer = await _computerService.Get(viewModel.Id);

            if (computer == null) return BadRequest();

            var newHardware = new Hardware
            {
                ComputerId = viewModel.Id,
                Description = viewModel.Description,
                Model = viewModel.Model,
                Brand = viewModel.Brand,
                HardwareTypeId = viewModel.HardwareTypeId,
                StateId = viewModel.StateId
            };


            await _hardwareService.Insert(newHardware);

            return Ok();
        }


        [HttpPost("hardware/delete")]
        public async Task<IActionResult> DeleteHardware(Guid id)
        {
            var hardware = await _hardwareService.Get(id);
            await _hardwareService.Delete(hardware);
            return Ok();
        }

        [HttpPost("hardware/edit/post")]
        public async Task<IActionResult> EditComputerHardware(HardwareViewModel viewModel)
        {
            var hardware = await _hardwareService.Get(viewModel.HardwareId);

            if (hardware == null) return BadRequest();

            hardware.ComputerId = viewModel.Id;
            hardware.Description = viewModel.Description;
            hardware.Model = viewModel.Model;
            hardware.Brand = viewModel.Brand;
            hardware.HardwareTypeId = viewModel.HardwareTypeId;
            hardware.StateId = viewModel.StateId;

            await _hardwareService.Update(hardware);

            return Ok();
        }


        #endregion

        #region ------- Software --------

        [HttpGet("{id}/software")]
        public IActionResult Software(Guid id)
        {
            ViewBag.Id = id;
            return View();
        }

        [HttpGet("{id}/software/datatable/get")]
        public async Task<IActionResult> GetComputerSoftwares(Guid id, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _softwareService.GetSoftwaresByComputerDatatable(sentParameters, id, searchValue);
            return Ok(result);
        }

        [HttpGet("software/{id}/get")]
        public async Task<IActionResult> GetDetailComputerSoftware(Guid id)
        {
            //Id es el softwareId
            var software = await _softwareService.Get(id);

            if (software == null) return BadRequest();

            var result = new
            {
                SoftwareId = software.Id,
                software.Name,
                software.Version,
                software.Year,
                software.Features,
                software.Serie,
                software.TypeLicense,
                software.TypeId,
                software.SubTypeId
            };

            return Ok(result);
        }

        [HttpPost("software/add/post")]
        public async Task<IActionResult> SetComputerSoftware(SoftwareViewModel viewModel)
        {
            var computer = await _computerService.Get(viewModel.Id);

            if (computer == null) return BadRequest();

            var newSoftware = new Software
            {
                ComputerId = viewModel.Id,
                Features = viewModel.Features,
                Name = viewModel.Name,
                Version = viewModel.Version,
                Year = viewModel.Year,
                Serie = viewModel.Serie,
                TypeLicense = viewModel.TypeLicense,
                TypeId = viewModel.TypeId,
                SubTypeId = viewModel.SubTypeId
            };


            await _softwareService.Insert(newSoftware);

            return Ok();
        }


        [HttpPost("software/delete")]
        public async Task<IActionResult> DeleteSoftware(Guid id)
        {
            var software = await _softwareService.Get(id);
            await _softwareService.Delete(software);
            return Ok();
        }

        [HttpPost("software/edit/post")]
        public async Task<IActionResult> EditComputerSoftware(SoftwareViewModel viewModel)
        {
            var software = await _softwareService.Get(viewModel.SoftwareId);

            if (software == null) return BadRequest();

            software.Name = viewModel.Name;
            software.Version = viewModel.Version;
            software.Year = viewModel.Year;
            software.Features = viewModel.Features;
            software.Serie = viewModel.Serie;
            software.TypeLicense = viewModel.TypeLicense;
            software.TypeId = viewModel.TypeId;
            software.SubTypeId = viewModel.SubTypeId;

            await _softwareService.Update(software);

            return Ok();
        }

        #endregion

        #region ------- Estado -------

        [HttpGet("state")]
        public IActionResult ComputerState() => View();

        [HttpGet("state/datatable/get")]
        public async Task<IActionResult> GetEComputerStates(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _computerStateService.GetComputerStateDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpPost("state/agregar")]
        public async Task<IActionResult> AddComputerState(ComputerStateViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var computerState = new ComputerState
            {
                Name = viewModel.Name,
                Description = viewModel.Description
            };

            await _computerStateService.Insert(computerState);

            return Ok();
        }

        [HttpGet("state/{id}/detalle")]
        public async Task<IActionResult> GetComputerStateDetail(Guid id)
        {
            var computerState = await _computerStateService.Get(id);
            return Ok(computerState);
        }

        [HttpPost("state/actualizar")]
        public async Task<IActionResult> UpdateComputerState(ComputerStateViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var computerState = await _computerStateService.Get(viewModel.Id);

            computerState.Name = viewModel.Name;
            computerState.Description = viewModel.Description;

            await _computerStateService.Update(computerState);

            return Ok();
        }

        [HttpPost("state/eliminar")]
        public async Task<IActionResult> DeleteComputerState(Guid id)
        {
            var computerState = await _computerStateService.Get(id);
            await _computerStateService.Delete(computerState);
            return Ok();
        }

        #endregion

        #region ------- Tipo de Equipo -------

        [HttpGet("type")]
        public IActionResult ComputerType() => View();

        [HttpGet("type/datatable/get")]
        public async Task<IActionResult> GetEComputerTypes(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _computerTypeService.GetComputerTypeDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpPost("type/agregar")]
        public async Task<IActionResult> AddComputerType(ComputerStateViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var computerType = new ComputerType
            {
                Name = viewModel.Name,
                Description = viewModel.Description
            };

            await _computerTypeService.Insert(computerType);

            return Ok();
        }

        [HttpGet("type/{id}/detalle")]
        public async Task<IActionResult> GetComputerTypeDetail(Guid id)
        {
            var computerType = await _computerTypeService.Get(id);
            return Ok(computerType);
        }

        [HttpPost("stypetate/actualizar")]
        public async Task<IActionResult> UpdateComputerType(ComputerStateViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var computerType = await _computerTypeService.Get(viewModel.Id);

            computerType.Name = viewModel.Name;
            computerType.Description = viewModel.Description;

            await _computerTypeService.Update(computerType);

            return Ok();
        }

        [HttpPost("type/eliminar")]
        public async Task<IActionResult> DeleteComputerType(Guid id)
        {
            var computerType = await _computerTypeService.Get(id);
            await _computerTypeService.Delete(computerType);
            return Ok();
        }

        #endregion
    }
}
