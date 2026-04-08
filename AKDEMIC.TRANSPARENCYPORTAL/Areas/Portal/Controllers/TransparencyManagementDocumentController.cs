using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.TransparencyManagementViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("documentos-gestion")]
    [Area("Portal")]
    public class TransparencyManagementDocumentController : BaseController
    {
        private readonly ITransparencyManagementDocumentService _transparencyManagementDocumentService;

        public TransparencyManagementDocumentController(
            ITransparencyManagementDocumentService transparencyManagementDocumentService
            )
        {
            _transparencyManagementDocumentService = transparencyManagementDocumentService;
        }

        public async Task<IActionResult> Index()
        {
            var documents = await _transparencyManagementDocumentService.GetAll();
            var model = documents
                .OrderByDescending(x=>x.CreatedAt)
                .Select(x => new DocumentViewModel
            {
                IsLink = x.IsLink,
                Title = x.Title,
                Url = x.Url
            }).ToList();

            return View(model);
        }
    }
}
