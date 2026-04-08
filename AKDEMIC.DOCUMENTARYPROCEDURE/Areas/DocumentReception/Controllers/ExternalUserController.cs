using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.ExternalUserViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.Controllers
{
    [Area("DocumentReception")]
    [Route("mesa-partes/usuarios-externos")]
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    public class ExternalUserController : Controller
    {
        private readonly IUserService _userService;
        private readonly IExternalUserService _externalUserService;
        private readonly IDataTablesService _dataTablesService;

        public ExternalUserController(
            IExternalUserService externalUserService,
            IUserService userService,
            IDataTablesService dataTablesService
        )
        {
            _userService = userService;
            _externalUserService = externalUserService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Vista principal para la gestión de usuarios externos
        /// </summary>
        /// <returns>Vista principal</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los datos de la persona segun los registros en el PIDE
        /// </summary>
        /// <param name="dni">Documento de Identidad</param>
        /// <returns>Datos de la persona</returns>
        [HttpGet("reniec/{dni}")]
        public async Task<IActionResult> GetReniecUsers(string dni)
        {
            var result = await _userService.GetReniecUserByDni(dni);

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de usuarios externos para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Listado de usuarios externos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetExternalUsers(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _externalUserService.GetExternalUsersDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Método para añadir un usuario externo
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos del usuario externo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> AddExternalUser(ExternalUserViewModel viewModel)
        {
            if (await _externalUserService.IsDniDuplicated(viewModel.DocumentNumber) && viewModel.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI)
                return BadRequest("El DNI ingresado ya existe");

            DateTime? birthDate = null;

            if (!string.IsNullOrEmpty(viewModel.BirthDate))
                birthDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.BirthDate);

            var externalUser = new ExternalUser();

            if(viewModel.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC)
            {
                externalUser.Name = viewModel.Name;
                externalUser.BusinessName = viewModel.Name;
                externalUser.DocumentNumber = viewModel.DocumentNumber;
                externalUser.DocumentType = viewModel.DocumentType;
                externalUser.FullName = $"{(string.IsNullOrEmpty(viewModel.PaternalSurname) ? "" : $"{viewModel.PaternalSurname} ")}{(string.IsNullOrEmpty(viewModel.MaternalSurname) ? "" : $"{viewModel.MaternalSurname}")} {(string.IsNullOrEmpty(viewModel.Name) ? "" : $"{viewModel.Name}")}";
            }
            else
            {
                externalUser.Name = viewModel.Name;
                externalUser.PaternalSurname = viewModel.PaternalSurname;
                externalUser.MaternalSurname = viewModel.MaternalSurname;
                externalUser.DocumentNumber = viewModel.DocumentNumber;
                externalUser.DocumentType = viewModel.DocumentType;
                externalUser.BusinessName = viewModel.BussinessName;
                externalUser.WorkPosition = viewModel.WorkPosition;
                externalUser.PhoneNumber = viewModel.PhoneNumber;
                externalUser.Email = viewModel.Email;
                externalUser.BirthDate = birthDate;
                externalUser.FullName = $"{(string.IsNullOrEmpty(viewModel.PaternalSurname) ? "" : $"{viewModel.PaternalSurname} ")}{(string.IsNullOrEmpty(viewModel.MaternalSurname) ? "" : $"{viewModel.MaternalSurname}")} {(string.IsNullOrEmpty(viewModel.Name) ? "" : $"{viewModel.Name}")}";
            }

            await _externalUserService.Insert(externalUser);

            var result = new
            {
                id = externalUser.Id,
                fullName = externalUser.FullName
            };

            return Ok(result);
        }

        /// <summary>
        /// Método para editar un usuario externo
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos actualizados del usuario externo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditExternalUser(ExternalUserViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            if (await _externalUserService.IsDniDuplicated(viewModel.DocumentNumber, viewModel.Id) && viewModel.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI)
                return BadRequest("El DNI ingresado ya existe");

            var externalUser = await _externalUserService.Get(viewModel.Id);

            if (externalUser == null)
                return BadRequest();

            DateTime? birthDate = null;
            if (viewModel.BirthDate != null)
                birthDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.BirthDate);

            externalUser.Name = viewModel.Name;
            externalUser.PaternalSurname = viewModel.PaternalSurname;
            externalUser.MaternalSurname = viewModel.MaternalSurname;
            externalUser.DocumentNumber = viewModel.DocumentNumber;
            externalUser.DocumentType = viewModel.DocumentType;
            externalUser.BusinessName = viewModel.BussinessName;
            externalUser.WorkPosition = viewModel.WorkPosition;
            externalUser.PhoneNumber = viewModel.PhoneNumber;
            externalUser.Email = viewModel.Email;
            externalUser.BirthDate = birthDate;
            externalUser.FullName = $"{(string.IsNullOrEmpty(viewModel.PaternalSurname) ? "" : $"{viewModel.PaternalSurname} ")}{(string.IsNullOrEmpty(viewModel.MaternalSurname) ? "" : $"{viewModel.MaternalSurname}")} {(string.IsNullOrEmpty(viewModel.Name) ? "" : $"{viewModel.Name}")}";

            await _externalUserService.Update(externalUser);

            return Ok();
        }

        /// <summary>
        /// Método para obtener los detalles del usuario externo
        /// </summary>
        /// <param name="id">Identificador del usuario externo</param>
        /// <returns>Detalles del usuario externo</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> DetailExternalUser(Guid id)
        {
            var externalUser = await _externalUserService.Get(id);

            if (externalUser == null)
                return BadRequest();

            var viewModel = new ExternalUserViewModel
            {
                Id = externalUser.Id,
                Name = externalUser.Name,
                PaternalSurname = externalUser.PaternalSurname,
                MaternalSurname = externalUser.MaternalSurname,
                DocumentNumber = externalUser.DocumentNumber,
                DocumentType = externalUser.DocumentType.HasValue ? externalUser.DocumentType.Value : 0,
                PhoneNumber = externalUser.PhoneNumber,
                WorkPosition = externalUser.WorkPosition,
                BirthDate = externalUser.BirthDate.ToLocalDateFormat(),
                BussinessName = externalUser.BusinessName,
                Email = externalUser.Email
            };

            return Ok(viewModel);
        }

        /// <summary>
        /// Método para eliminar un usuario externo
        /// </summary>
        /// <param name="id">Identificador del usuario externo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> DeleteExternalUser(Guid id)
        {
            var externalUser = await _externalUserService.Get(id);

            if (externalUser == null)
                return BadRequest();

            var hasAnyUserExternalProcedure = await _externalUserService.HasAnyUserExternalProcedure(externalUser.Id);

            if (hasAnyUserExternalProcedure)
                return BadRequest();

            await _externalUserService.Delete(externalUser);

            return Ok();
        }

        [HttpGet("actualiza-fullname")]
        public async Task<IActionResult> UpdateFullName()
        {
            var users = await _externalUserService.GetAll();
            foreach (var item in users)
            {
                item.FullName = $"{(string.IsNullOrEmpty(item.PaternalSurname) ? "" : $"{item.PaternalSurname} ")}{(string.IsNullOrEmpty(item.MaternalSurname) ? "" : $"{item.MaternalSurname}")} {(string.IsNullOrEmpty(item.Name) ? "" : $"{item.Name}")}";
            }
            await _externalUserService.Update(new ExternalUser());
            return Ok("Actualizacion finalizada");
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> ExcelReport()
        {
            var users = await _externalUserService.GetAll();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Tipo Documento");
            dt.Columns.Add("Documento");
            dt.Columns.Add("Teléfono");
            dt.Columns.Add("Correo electrónico");
            dt.Columns.Add("Fecha nacimiento");
            dt.Columns.Add("Empresa");
            dt.Columns.Add("Cargo");

            foreach (var item in users)
                dt.Rows.Add(item.FullName,
                    item.DocumentType.HasValue && CORE.Helpers.ConstantHelpers.DOCUMENT_TYPES.VALUES.ContainsKey(item.DocumentType.Value)
                    ? CORE.Helpers.ConstantHelpers.DOCUMENT_TYPES.VALUES[item.DocumentType.Value]
                    : "-",
                    item.DocumentNumber, item.PhoneNumber, item.Email, item.BirthDateString, item.BusinessName, item.WorkPosition);

            dt.AcceptChanges();

            //var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de Usuarios Externos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Usuarios Externos", null, 8);
                //ws.AddHeaderToWorkSheet("Listado de Usuarios Externos", img, 8);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
