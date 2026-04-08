using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.UserExternalProcedureViewModels;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Route("tramites/externos/usuarios")]
    public class UserExternalProcedureController : Controller
    {
        private readonly IUITService _uitService;
        private readonly AkdemicContext _context;
        private readonly IUserExternalProcedureRecordService _userExternalProcedureRecordService;
        private readonly IUserExternalProcedureService _userExternalProcedureService;
        private readonly IUserInternalProcedureService _userInternalProcedureService;

        public UserExternalProcedureController(IUITService uitService,
            AkdemicContext context,
            IUserInternalProcedureService userInternalProcedureService,
            IUserExternalProcedureService userExternalProcedureService, IUserExternalProcedureRecordService userExternalProcedureRecordService)
        {
            _uitService = uitService;
            _context = context;
            _userExternalProcedureRecordService = userExternalProcedureRecordService;
            _userExternalProcedureService = userExternalProcedureService;
            _userInternalProcedureService = userInternalProcedureService;
        }


        /// <summary>
        /// Obtiene el listado trámites externos
        /// </summary>
        /// <param name="sv">Búsqueda</param>
        /// <param name="type">Tipo de documento</param>
        /// <returns></returns>
        [Route("{sv}/get")]
        public async Task<IActionResult> GetUserExternalProceduresBySearchValue(string sv, int type)
        {
            //var result = await _userExternalProcedureService.GetUserExternalProceduresBySearchValue(sv);
            var result = await _userExternalProcedureService.GetUserExternalInternalProcedure(sv, type);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del trámite externo
        /// </summary>
        /// <param name="id">Identificador del trámite externo</param>
        /// <returns></returns>
        [Route("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var uit = await _uitService.GetCurrentUIT();

            var userInternalProcedure = await _userInternalProcedureService.GetByUserExternalProcedure(id);
            var userExternalProcedure = await _userExternalProcedureService.GetUserExternalProcedure(id);
            var userExternalProcedureRecord = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordByUserExternalProcedure(userExternalProcedure.Id);

            var userExternalProcedureViewModel = new UserExternalProcedureViewModel
            {
                Id = userExternalProcedure.Id,
                DependencyId = userExternalProcedure.DependencyId,
                PaymentId = userExternalProcedure.PaymentId,
                ExternalProcedureId = userExternalProcedure.ExternalProcedureId,
                ExternalUserId = userExternalProcedure.ExternalUserId,
                TermId = userExternalProcedure.TermId,
                UserInternalProcedureId = userInternalProcedure?.Id,
                InternalProcedureId = userExternalProcedure.InternalProcedureId,
                Observation = userExternalProcedure.Observation,
                Status = userExternalProcedure.Status,
                DependencyViewModel = new DependencyViewModel
                {
                    Name = "-"
                },
                ExternalProcedureViewModel = (userExternalProcedure.ExternalProcedure != null ? new ExternalProcedureViewModel
                {
                    Name = userExternalProcedure.ExternalProcedure.Name
                } : null),
                ExternalUserViewModel = (userExternalProcedure.ExternalUser != null ? new ExternalUserViewModel
                {
                    FullName = userExternalProcedure.ExternalUser.FullName
                } : null),
                TermViewModel = (userExternalProcedure.Term != null ? new TermViewModel
                {
                    Name = userExternalProcedure.Term.Name
                } : null),
                UITViewModel = (uit != null ? new UITViewModel
                {
                    Value = uit.Value
                } : null),
                UserExternalProcedureRecordViewModel = (userExternalProcedureRecord != null ? new UserExternalProcedureRecordViewModel
                {
                    EntryDate = userExternalProcedureRecord.EntryDate,
                    EntryDateString = userExternalProcedureRecord.EntryDate.ToLocalDateTimeFormat(),
                    FullRecordNumber = userExternalProcedureRecord.FullRecordNumber,
                    Pages = userExternalProcedureRecord.Pages,
                    RecordNumber = userExternalProcedureRecord.RecordNumber,
                    Subject = userExternalProcedureRecord.Subject
                } : null),
                StatusInternal = userInternalProcedure != null ? userInternalProcedure.Status : 0,
                StatusStr = userInternalProcedure is null ? "Pendiente" : ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES[userInternalProcedure.Status]
            };

            if (userInternalProcedure != null)
            {
                var relatedDocuments = await _userInternalProcedureService.GetRelatedUserInternalProceduresByInternalProcedure(userInternalProcedure.InternalProcedureId, null, null, userInternalProcedure.Id);
                var dependency = relatedDocuments.Select(x => x.Dependency.Name).FirstOrDefault();

                userExternalProcedureViewModel.DependencyViewModel = new DependencyViewModel
                {
                    Name = string.IsNullOrEmpty(dependency) ? "-" : dependency
                };
            }

            if (userInternalProcedure != null)
            {
                var result = await _userInternalProcedureService.GetRelatedUserInternalProceduresByInternalProcedure(userInternalProcedure.InternalProcedureId, null, null, userInternalProcedure.Id);

                var list = result
                    .OrderByDescending(x => x.CreatedAt)
                    .Select(a => new
                    {
                        id = a.Id,
                        from = a.InternalProcedure.User?.FullName,
                        to = a.User?.FullName,
                        fromdependency = a.InternalProcedure.Dependency?.Name,
                        todependency = a.Dependency.Name,
                        documenttype = a.InternalProcedure.DocumentType?.Name,
                        date = a.ParsedCreatedAt,
                        status = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES[a.Status],
                        statusInt = a.Status,
                        observation = a.Observation
                    }).ToList();

                userExternalProcedureViewModel.StatusStr = list.Select(x => x.status).FirstOrDefault();
                userExternalProcedureViewModel.Observation = list.Select(x => x.observation).FirstOrDefault();
                userExternalProcedureViewModel.DependencyViewModel.Name = list.Select(x => x.todependency).FirstOrDefault();
            }


            return View(userExternalProcedureViewModel);
        }
    }
}
