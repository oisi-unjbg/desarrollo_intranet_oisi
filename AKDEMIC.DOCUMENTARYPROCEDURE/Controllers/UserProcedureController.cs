using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.UserProcedureViewModels;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Route("tramites/usuarios")]
    public class UserProcedureController : Controller
    {
        private readonly IUITService _uitService;
        private readonly IUserProcedureRecordService _userProcedureRecordService;
        private readonly IUserProcedureService _userProcedureService;

        public UserProcedureController(IUITService uitService, IUserProcedureService userProcedureService, IUserProcedureRecordService userProcedureRecordService)
        {
            _uitService = uitService;
            _userProcedureRecordService = userProcedureRecordService;
            _userProcedureService = userProcedureService;
        }

        /// <summary>
        /// Obtiene el listado de trámites
        /// </summary>
        /// <param name="sv">Texto de búsqueda</param>
        /// <returns>Listado de trámites</returns>
        [Route("{sv}/get")]
        public async Task<IActionResult> GetUserProceduresBySearchValue(string sv)
        {
            var result = await _userProcedureService.GetUserProceduresBySearchValue(sv);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene los datos del trámite
        /// </summary>
        /// <param name="id">Identificador del trámite</param>
        /// <returns></returns>
        [Route("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var uit = await _uitService.GetCurrentUIT();
            var userProcedure = await _userProcedureService.GetUserProcedure(id);
            var userProcedureRecord = await _userProcedureRecordService.GetUserProcedureRecordByUserProcedure(userProcedure.Id);
            var userProcedureViewModel = new UserProcedureViewModel
            {
                Id = userProcedure.Id,
                DependencyId = userProcedure.DependencyId,
                PaymentId = userProcedure.PaymentId,
                ProcedureId = userProcedure.ProcedureId,
                TermId = userProcedure.TermId,
                UserId = userProcedure.UserId,
                Comment = userProcedure.Comment,
                Observation = userProcedure.Observation,
                Status = userProcedure.Status,
                DependencyViewModel = (userProcedure.Dependency != null ? new DependencyViewModel
                {
                    Name = userProcedure.Dependency.Name
                } : null),
                ProcedureViewModel = (userProcedure.Procedure != null ? new ProcedureViewModel
                {
                    Name = userProcedure.Procedure.Name
                } : null),
                TermViewModel = (userProcedure.Term != null ? new TermViewModel
                {
                    Name = userProcedure.Term.Name
                } : null),
                UITViewModel = (uit != null ? new UITViewModel
                {
                    Value = uit.Value
                } : null),
                UserProcedureRecordViewModel = (userProcedureRecord != null ? new UserProcedureRecordViewModel
                {
                    EntryDate = userProcedureRecord.EntryDate,
                    FullRecordNumber = userProcedureRecord.FullRecordNumber,
                    Pages = userProcedureRecord.Pages,
                    RecordNumber = userProcedureRecord.RecordNumber,
                    Subject = userProcedureRecord.Subject
                } : null),
                UserViewModel = (userProcedure.User != null ? new UserViewModel
                {
                    FullName = userProcedure.User.FullName
                } : null)
            };

            return View(userProcedureViewModel);
        }
    }
}
