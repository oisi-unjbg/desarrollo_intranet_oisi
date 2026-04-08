// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuneduTestApiController : ControllerBase
    {
        private readonly AkdemicContext _context;

        public SuneduTestApiController(AkdemicContext context)
        {
            _context = context;
        }

        [AllowAnonymous, HttpPost("adjuntar")]
        public async Task<ActionResult<bool>> CreatePayment(IFormFile archivo)
        {
            try
            {
                if (archivo.Length > 0)
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
