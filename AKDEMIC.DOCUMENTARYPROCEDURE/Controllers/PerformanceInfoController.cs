using System;
using System.Collections.Generic;
using System.Linq;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Controllers
{
    [Route("performance/info")]
    public class PerformanceInfoController : Controller
    {
        private readonly IPerformanceInfoService _performanceInfoService;

        public PerformanceInfoController(IPerformanceInfoService performanceInfoService)
        {
            _performanceInfoService = performanceInfoService;
        }

        public IActionResult Index()
        {
            var performanceInfos = _performanceInfoService.GetPerformanceInfo();
            var tmpPerformanceInfos = new List<PerformanceInfo>();

            for (var i = 0; i < performanceInfos.Count; i++)
            {
                var performanceInfo = performanceInfos[i];
                var cookie = Request.Cookies[performanceInfo.Name];
                var cookieName = performanceInfo.Name;
                var cookieValue = 0L;

                if (cookie != null)
                {
                    cookieValue = Convert.ToInt64(cookie);
                }

                cookieValue += performanceInfo.StopwatchEllapsedTicks;

                Response.Cookies.Append(cookieName, cookieValue.ToString());
                tmpPerformanceInfos.Add(new PerformanceInfo
                {
                    Name = cookieName,
                    StopwatchEllapsed = performanceInfo.StopwatchEllapsed,
                    StopwatchEllapsedMilliseconds = performanceInfo.StopwatchEllapsedMilliseconds,
                    StopwatchEllapsedTicks = performanceInfo.StopwatchEllapsedTicks,
                    Score = cookieValue
                });
            }

            tmpPerformanceInfos = tmpPerformanceInfos.OrderBy(x => x.Score).ToList();

            return View(tmpPerformanceInfos);
        }
    }
}