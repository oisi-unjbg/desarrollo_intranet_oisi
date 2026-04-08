using AKDEMIC.CORE.Services;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.VISITMANAGEMENT.Controllers
{
    public class BaseController : Controller
    {
        protected readonly IDataTablesService _dataTablesService;

        protected BaseController() { }

        protected BaseController(IDataTablesService dataTablesService)
        {
            _dataTablesService = dataTablesService;
        }
    }
}