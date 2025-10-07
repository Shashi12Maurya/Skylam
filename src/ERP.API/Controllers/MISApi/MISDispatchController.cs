using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    public class MISDispatchController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public MISDispatchController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("MISDispatchList")]
        public IActionResult MISDispatchList([FromBody] MISSearch _osearch)
        {
            try
            {
                IQueryable<ViewMISDispatchList> query = _context.ViewMISDispatchList;
                if (_osearch.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _osearch.BuyerId);

                if (_osearch.ChkDispatchCompleteDateFromInt == 1 && _osearch.ChkDispatchCompleteDateToInt == 1)
                    query = query.Where(x => x.DispatchCompleteDate.Date >= (_osearch.DispatchCompleteDateFrom) && x.DispatchCompleteDate.Date <= _osearch.DispatchCompleteDateTo && x.DispatchCompleteStatus == 2);

                if (_osearch.ChkDispatchCompleteDateFromInt == 1 && _osearch.ChkDispatchCompleteDateToInt == 0)
                    query = query.Where(x => x.DispatchCompleteDate.Date == (_osearch.DispatchCompleteDateFrom) && x.DispatchCompleteStatus == 2);

                query = query.OrderByDescending(x => x.DispatchMasterId).ThenBy(x => x.DispatchCompleteDate);
                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
    }
}