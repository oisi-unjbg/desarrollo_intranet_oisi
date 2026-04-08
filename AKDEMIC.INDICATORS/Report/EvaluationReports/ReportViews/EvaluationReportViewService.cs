using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.INDICATORS.Helpers;
using AKDEMIC.INDICATORS.Report.EvaluationReports.ReportModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using static AKDEMIC.INDICATORS.Helpers.ConstantHelpers;

namespace AKDEMIC.INDICATORS.Report.EvaluationReports.ReportViews
{
    public class EvaluationReportViewService : CommonReportsService, IEvaluationReportViewService
    {
        private readonly AkdemicContext _context;

        public EvaluationReportViewService(AkdemicContext context)
        {
            _context = context;

            SystemUrl = InformationSystems.ProyeccionExtension.URL;
            SystemName = InformationSystems.ProyeccionExtension.NAME;
        }

        IActionResult IEvaluationReportViewService.GetAllOfProjectsByStatusAsView()
        {
            ReportUrl = InformationSystems.ProyeccionExtension.CANTIDAD_TOTAL_DE_PROYECTOS_DE_PROYECCION_SOCIAL_Y_EXTENSION_UNIVERSITARIA_POR_ESTADO;

            var model = new AllOfProjectsByStatus();


            return View("Report/Evaluation/ReportViews/CantidadTotalDeProyectosDeProyeccionSocialYExtensionUniversitariaPorEstado", model);
        }

        public IActionResult GetAllOfProjectsByStatusAsData(int year = 0)
        {
            var query = _context.EvaluationProjects.AsQueryable();

            if (year != 0)
                query = query.Where(x => x.StartDate.Year == year);


            var result = ConstantHelpers.INVESTIGATION_PROJECT_MODALITY.VALUES
                .Select(x => new
                {
                    Name = x.Value,
                    Data = ConstantHelpers.INVESTIGATION_PROJECT_STATUS.VALUES
                    .Select(y => query.Count(z => z.Modality == x.Key && z.Status == y.Key))
                    .ToList()
                }).ToList();

            return Ok(result);
        }
    }
}