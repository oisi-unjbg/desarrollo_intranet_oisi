// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.SchoolViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/colegios")]
    public class SchoolController : BaseController
    {
        private readonly ISchoolService _schoolService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        public SchoolController(IDataTablesService dataTablesService,
            ISchoolService schoolService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService) : base(dataTablesService)
        {
            _schoolService = schoolService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetApplicationTerms(byte? type = null, string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _schoolService.GetDatatable(sentParameters, type, search);
            return Ok(result);
        }

        [HttpGet("crear")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Insert(SchoolViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Verifique la información ingresada");

            var school = new School
            {
                Name = model.Name,
                Address = model.Address,
                DepartmentId = model.DepartmentId,
                DistrictId = model.DistrictId,
                IsSchooled = model.IsSchooled,
                LocalCode = model.LocalCode,
                ModularCode = model.ModularCode,
                ProvinceId = model.ProvinceId,
                Type = model.Type,
                UbigeoCode = model.UbigeoCode
            };
            await _schoolService.Insert(school);

            return RedirectToAction("Index");
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var school = await _schoolService.Get(id);

            var model = new SchoolViewModel
            {
                Name = school.Name,
                Address = school.Address,
                DepartmentId = school.DepartmentId,
                DistrictId = school.DistrictId,
                IsSchooled = school.IsSchooled,
                LocalCode = school.LocalCode,
                ModularCode = school.ModularCode,
                ProvinceId = school.ProvinceId,
                Type = school.Type,
                UbigeoCode = school.UbigeoCode,
            };

            return View(model);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(SchoolViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Verifique la información ingresada");

            var school = await _schoolService.Get(model.Id);

            school.Name = model.Name;
            school.Address = model.Address;
            school.DepartmentId = model.DepartmentId;
            school.DistrictId = model.DistrictId;
            school.IsSchooled = model.IsSchooled;
            school.LocalCode = model.LocalCode;
            school.ModularCode = model.ModularCode;
            school.ProvinceId = model.ProvinceId;
            school.Type = model.Type;
            school.UbigeoCode = model.UbigeoCode;

            await _schoolService.Update(school);

            return RedirectToAction("Index");
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _schoolService.DeleteById(id);
            return Ok();
        }

        [HttpPost("cargar-formato")]
        public async Task<IActionResult> UploadFormat(IFormFile file)
        {
            var schools = await _schoolService.GetAll();
            var departments = await _departmentService.GetAll();
            var provinces = await _provinceService.GetAll();
            var districts = await _districtService.GetAll();

            CompareInfo comp = CultureInfo.InvariantCulture.CompareInfo;
            comp = CompareInfo.GetCompareInfo("es-ES");
            CompareOptions copt = CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreCase | CompareOptions.IgnoreSymbols;

            var observations = new List<string>();

            var newSchools = new List<School>();
            using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
            {
                var workbookPart = spreadsheetDocument.WorkbookPart;
                foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                {
                    if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart))
                        continue;

                    foreach (var row in wsPart.Worksheet.Descendants<Row>().Skip(1))
                    {
                        var cells = row.Elements<Cell>();
                        if (cells.Count() < 10) continue;

                        var modularCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(0));
                        var localCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(1));
                        var name = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(2));
                        var schooled = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(3));
                        var type = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(4));
                        var address = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(5));
                        var departmentName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(6));
                        var provinceName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(7));
                        var districtName = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(8));
                        var ubigeo = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(9));

                        if (schools.Any(x => x.Name.ToUpper() == name.ToUpper() && x.ModularCode == modularCode && x.LocalCode == localCode))
                        {
                            observations.Add($"Error: la escuela {name} ya esta registrada");
                            continue;
                        }

                        var department = departments.Where(x => comp.Compare(x.Name, departmentName, copt) == 0).FirstOrDefault();
                        if (department == null)
                        {
                            observations.Add($"Error: el departamento {departmentName} no existe");
                            continue;
                        }

                        var province = provinces.Where(x => comp.Compare(x.Name, provinceName, copt) == 0 && x.DepartmentId == department.Id).FirstOrDefault();
                        if (province == null)
                        {
                            observations.Add($"Error: la provincia {provinceName} del departamento {department.Name} no existe");
                            continue;
                        }

                        var district = districts.Where(x => comp.Compare(x.Name, districtName, copt) == 0 && x.ProvinceId == province.Id).FirstOrDefault();
                        if (district == null)
                        {
                            observations.Add($"Error: el distrito {districtName} de la provincia {province.Name} del departamento {department.Name} no existe");
                            continue;
                        }

                        var entity = new School
                        {
                            ModularCode = modularCode,
                            LocalCode = localCode,
                            Name = name.ToUpper(),
                            IsSchooled = schooled.ToUpper() == "ESCOLARIZADO",
                            Type = ConstantHelpers.Admission.School.Type.VALUES.First(x => x.Value.ToUpper() == type.ToUpper()).Key,
                            Address = address,
                            UbigeoCode = ubigeo,
                            DepartmentId = department.Id,
                            ProvinceId = province.Id,
                            DistrictId = district.Id
                        };
                        newSchools.Add(entity);
                    }
                }
            }
            await _schoolService.InsertRange(newSchools);
            return Ok(new { observations = observations, HasError = observations.Count() > 0 });
        }
    }
}
