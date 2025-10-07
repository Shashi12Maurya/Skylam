using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class QCPrintController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        string sort_session = "";
        UserTokenInfo _UserTokenInfo;
        public QCPrintController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            sort_session = API.Helper.Create_Sort_Session();
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetQCPrintItemWise/{QCVerifyId}")]
        public IActionResult GetPRDQCPrint(long QCVerifyId)
        {
            var result = _context.QC_ViewItemWise.Where(x => x.QCVerifyId == QCVerifyId).OrderByDescending(x => x.Code).ToList();
            return Ok(result);
        }
    }
}
