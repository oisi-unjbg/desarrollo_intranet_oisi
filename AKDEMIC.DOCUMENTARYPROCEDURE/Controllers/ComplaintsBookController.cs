using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ComplaintsBookViewModels;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Route("libroreclamaciones")]
    public class ComplaintsBookController : BaseController
    {
        private readonly IExternalUserService _externalUserService;
        private readonly IExternalProcedureService _externalProcedureService;
        private readonly IDependencyService _dependencyService;
        private readonly IUserExternalProcedureService _userExternalProcedureService;
        private readonly ITermService _termService;
        private readonly IComplaintsBookService _complaintsBookService;

        public ComplaintsBookController(ITermService termService,
            IExternalUserService externalUserService,
            IExternalProcedureService externalProcedureService,
            IUserExternalProcedureService userExternalProcedureService,
            IComplaintsBookService complaintsBookService,
            IDependencyService dependencyService)
        {
            _termService = termService;
            _dependencyService = dependencyService;
            _externalUserService = externalUserService;
            _externalProcedureService = externalProcedureService;
            _userExternalProcedureService = userExternalProcedureService;
            _complaintsBookService = complaintsBookService;
        }

        /// <summary>
        /// Vista principal del libro de reclamaciones
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var getall = await _externalUserService.GetAll();
            var code = getall.Max(x => x.GeneratedId) + 1;
            var model = new ComplaintsBookViewModel()
            {
                Date = DateTime.UtcNow.ToLocalDateFormat(),
                ComplaintsCode = "N° " + code.ToString().PadLeft(10, '0') + "-" + DateTime.Now.Year + "-" + GeneralHelpers.GetInstitutionAbbreviation(),
            };

            return View(model);
        }

        /// <summary>
        /// Método para agregar una reclamación
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la reclamación</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("guardar")]
        public async Task<IActionResult> Save(ComplaintsBookViewModel model)
        {
            //var user = await _userManager.GetUserAsync(User);
            //crear usuario externo si no existe
            //var externalUser = new ExternalUser();
            //var extuser = await _externalUserService.GetExternalUsersBySearchValue(model.DocumentNumber);
            //if (extuser.Count() == 0)
            //{
            //    DateTime? birthDate = null;

            //    if (model.BirthDay != null)
            //        birthDate = ConvertHelpers.DatepickerToUtcDateTime(model.BirthDay);


            //    externalUser = new ExternalUser
            //    {
            //        Name = model.Name,
            //        PaternalSurname = model.PaternalSurname,
            //        MaternalSurname = model.MaternalSurname,
            //        DocumentNumber = model.DocumentNumber,
            //        WorkPosition = model.WorkPosition,
            //        PhoneNumber = model.PhoneNumber,
            //        BirthDate = birthDate,
            //        FullName = $"{(string.IsNullOrEmpty(model.PaternalSurname) ? "" : $"{model.PaternalSurname} ")}{(string.IsNullOrEmpty(model.MaternalSurname) ? "" : $"{model.MaternalSurname}")} {(string.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}"
            //    };
            //    await _externalUserService.Insert(externalUser);
            //}
            //else
            //{
            //    if (extuser.Any(x => x.DocumentNumber == model.DocumentNumber))
            //    {
            //        externalUser = extuser.Where(x => x.DocumentNumber == model.DocumentNumber).FirstOrDefault();
            //    }
            //}

            //////////
            //var result = await _dependencyService.GetDependencyByAcronym("MES");
            //var externalprocedure = (await _externalProcedureService.GetExternalProceduresBySearchValue(string.Empty)).FirstOrDefault(x => x.Name.Contains("Reclamaciones"));
            //var userExternalProcedure = new UserExternalProcedure
            //{
            //    DependencyId = result.Id,
            //    Status = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.REQUESTED,
            //    ExternalUserId = externalUser.Id,
            //    ExternalProcedureId = externalprocedure.Id,
            //    TermId = (await _termService.GetActiveTerm()).Id
            //};

            //await _userExternalProcedureService.InsertUserExternalProcedure(userExternalProcedure);
            
            //var newComplaint = new Complaint
            //{
            //    UserExternalProcedureId = userExternalProcedure.Id,
            //    HiredService = model.HiredService,
            //    ReclaimedAmount = model.ReclaimedAmount,
            //    Description = model.Description,
            //    Type = model.Type,
            //    Details = model.Details,
            //    Request = model.Request,
            //    //ComplaintsCode = model.ComplaintsCode,
            //    Date = DateTime.UtcNow
            //};
            //await _complaintsBookService.Insert(newComplaint);
            //SuccessToastMessage();
            return Ok();
        }

        /// <summary>
        /// Obtiene al usuario en base a los siguientes parámetros
        /// </summary>
        /// <param name="dni">Dni del usuario</param>
        /// <returns>Datos del usuario</returns>
        [HttpGet("buscar-usuario")]
        public async Task<IActionResult> GetUser(string dni)
        {
            return Ok(await _externalUserService.GetByDni(dni));
        }
    }
}
