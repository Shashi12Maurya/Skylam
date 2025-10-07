using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ReceiveWPController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        UserTokenInfo _UserTokenInfo;
        public ReceiveWPController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<ReceiveWPMaster> Get()
        {
            return _context.ReceiveWPMaster.AsQueryable();
        }

        [HttpGet]
        [Route("{receivewpid}")]
        public IActionResult Get(long receivewpid)
        {
            try
            {
                return Ok(_context.ReceiveWPMaster.Where(x => x.ReceiveWPID == receivewpid).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetList")]
        public IActionResult GetList(string search)
        {
            try
            {

                _UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
                var BranchIds = _context.UserBranch.Where(x => x.UserId == _UserTokenInfo.UserID).Select(x => x.BranchID).ToList();
                var BuyerIds = _context.BuyerBranch.Where(x => BranchIds.Contains(x.BranchID)).Select(x => x.BuyerId).ToList();

                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewReceiveWP.Where(x => BuyerIds.Contains(x.BuyerID))
                        .OrderByDescending(x => x.ReceiveWPID));
                else
                    return Ok(_context.ViewReceiveWP
                        .Where(x => x.PlanNo.Contains(search) || x.ContractorName.Contains(search) || x.Code.Contains(search) || x.Name.Contains(search) && BuyerIds.Contains(x.BuyerID))
                        .OrderByDescending(x => x.ReceiveWPID));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewReceiveWPID")]
        public IActionResult GetNewReceiveWPID()
        {
            try
            {
                long ReceiveWPID = 0;
                var lastreceivewp = _context.ReceiveWPMaster.OrderBy(x => x.ReceiveWPID).LastOrDefault();
                ReceiveWPID = (lastreceivewp == null ? 0 : lastreceivewp.ReceiveWPID) + 1;
                return Ok(ReceiveWPID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] ReceiveWPMaster value)
        {
            try
            {
                _context.ReceiveWPMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("PutIssueStatus/{issueid}")]
        //public IActionResult PutIssueStatus(long issueid)
        //{
        //    try
        //    {
        //        var existingIssue = _context.ReceiveWPMaster.Find(issueid);
        //        existingIssue.CancelStatus = 1;
        //        _context.ReceiveWPMaster.Update(existingIssue);

        //        _context.SaveChanges();
        //        var result = "Record Update";
        //        return Ok(result);

        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [Route("Delete/{receivewpid}")]
        public IActionResult Delete(long receivewpid)
        {
            try
            {
                var existingReceiveWP = _context.ReceiveWPMaster.Where(x => x.ReceiveWPID == receivewpid)
                    .FirstOrDefault();

                if (existingReceiveWP != null)
                {
                    _context.ReceiveWPMaster.Remove(existingReceiveWP);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
