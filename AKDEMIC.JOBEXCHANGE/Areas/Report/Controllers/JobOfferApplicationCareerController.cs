// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.JOBEXCHANGE.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using ClosedXML.Excel;
using System.IO;
using System.Data;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reporte/postulaciones-por-escuela")]
    public class JobOfferApplicationCareerController : BaseController
    {

        private readonly IJobOfferApplicationService _jobOfferApplicationService;
        private readonly IDataTablesService _dataTablesService;

        public JobOfferApplicationCareerController(
            IJobOfferApplicationService jobOfferApplicationService,
            IDataTablesService dataTablesService
        ) : base()
        {
            _jobOfferApplicationService = jobOfferApplicationService;
            _dataTablesService = dataTablesService;
        }


        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("chart")]
        public async Task<IActionResult> GetChart(string careers = null)
        {
            var selectedCareers = new List<Guid>();
            if (!string.IsNullOrEmpty(careers))
            {
                selectedCareers = JsonConvert.DeserializeObject<List<Guid>>(careers);

                if (selectedCareers.Contains(Guid.Empty))
                    selectedCareers = null;
            }

            var result = await _jobOfferApplicationService.GetJobExchangeJobOfferApplicationCareerReportChart(selectedCareers, User);

            return Ok(result);
        }

        [HttpGet("datatable")]
        public async Task<IActionResult> GetDatatable(string careers = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var selectedCareers = new List<Guid>();
            if (!string.IsNullOrEmpty(careers))
            {
                selectedCareers = JsonConvert.DeserializeObject<List<Guid>>(careers);

                if (selectedCareers.Contains(Guid.Empty))
                    selectedCareers = null;
            }

            var result = await _jobOfferApplicationService.GetJobExchangeJobOfferApplicationCareerReportDatatable(sentParameters, selectedCareers, User);
            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> GetAllJobOfferPostulantExcel(string careers = null)
        {
            var dt = new DataTable();

            var selectedCareers = new List<Guid>();
            if (!string.IsNullOrEmpty(careers))
            {
                selectedCareers = JsonConvert.DeserializeObject<List<Guid>>(careers);

                if (selectedCareers.Contains(Guid.Empty))
                    selectedCareers = null;
            }

            var data = await _jobOfferApplicationService.GetAllJobOfferPostulantExcel(selectedCareers, User);


            dt.TableName = "OfertasLaborales";

            dt.Columns.Add("EMPRESA");
            dt.Columns.Add("OFERTA LABORAL");
            dt.Columns.Add("N° DE POSTULACIONES");
            dt.Columns.Add("ESCUELAS PROFESIONAL ASIGNADAS");
            dt.Columns.Add("FECHA DE INICIO DE PUBLICACIÓN");
            dt.Columns.Add("FECHA DE FIN DE PUBLICACIÓN");

            foreach (var item in data)
            {
                dt.Rows.Add(item.Company, item.Position, item.ApplicationsCount, item.Careers, item.JobOfferStartDate, item.JobOfferEndDate);
            }
            dt.AcceptChanges();
            string fileName = "reporte-ofertas-laborales.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
