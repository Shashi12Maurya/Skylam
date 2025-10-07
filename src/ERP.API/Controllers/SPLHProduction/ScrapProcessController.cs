using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ScrapProcessController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        UserTokenInfo _UserTokenInfo;
        public ScrapProcessController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }


        [HttpPost]
        [Route("GetNewProcessNo")]
        public IActionResult GetNewProcessNo([FromBody] ScrapProcessMaster _oScrapProcessMaster)
        {
            ScrapProcessMaster _ScrapProcessMaster = new ScrapProcessMaster();
            _ScrapProcessMaster = NewProcessNo(_oScrapProcessMaster);
            return Ok(_ScrapProcessMaster);
        }

        public ScrapProcessMaster NewProcessNo(ScrapProcessMaster _oScrapProcessMaster)
        {
            ScrapProcessMaster _lastScrapProcessMaster = new ScrapProcessMaster();
            ScrapProcessMaster _ReturnScrapProcessMaster = new ScrapProcessMaster();
            try
            {
                string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oScrapProcessMaster.ScrapProcessDate));
                //_lastSaleOrderMaster = _context.SaleOrderMaster.Where(x => x.SessionYear == session).OrderBy(x => x.OrderDate).LastOrDefault();
                //DateTime LastDateOfOrder_AgainstSession = (_lastSaleOrderMaster == null ? DateTime.Now.Date : _lastSaleOrderMaster.OrderDate);

                int SerialNo = 0;
                ScrapProcessMaster lastOrderSerial = _context.ScrapProcessMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SNo).LastOrDefault();
                SerialNo = (lastOrderSerial == null ? 0 : lastOrderSerial.SNo) + 1;

                String ProcessNo = "SC/" + session + "/";

                switch (3)
                {
                    case 3:
                        ProcessNo += string.Format("{0:000}", SerialNo);
                        break;
                    default:
                }
                _ReturnScrapProcessMaster.ScrapProcessNo = ProcessNo;
                _ReturnScrapProcessMaster.SNo = SerialNo;
                _ReturnScrapProcessMaster.SessionYear = session;
            }
            catch (Exception ex)
            {

            }
            return _ReturnScrapProcessMaster;
        }
        [HttpPost]
        public IActionResult Post([FromBody] ScrapProcessMaster value)
        {
            try
            {
                ScrapProcessMaster _OSaleOrderMaster = NewProcessNo(value);
                value.SNo = _OSaleOrderMaster.SNo;
                value.SessionYear = _OSaleOrderMaster.SessionYear;
                value.ScrapProcessNo = _OSaleOrderMaster.ScrapProcessNo;
                _context.ScrapProcessMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
                //return Ok(new { StatusCode = "200", message = "Record Save", orderid = value.ScrapProcessMasterID });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewProcessMasterID")]
        public IActionResult NewProcessMasterID()
        {
            try
            {
                long orderid = 0;
                var lastOrder = _context.ScrapProcessMaster.OrderBy(x => x.ScrapProcessMasterID).LastOrDefault();
                orderid = (lastOrder == null ? 0 : lastOrder.ScrapProcessMasterID) + 1;
                return Ok(orderid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewProcessChildID")]
        public IActionResult NewProcessChildID()
        {
            try
            {
                long OrderChildID = 0;
                var lastOrderChild = _context.ScrapProcessChild.OrderBy(x => x.ScrapProcessChildID).LastOrDefault();
                OrderChildID = (lastOrderChild == null ? 0 : lastOrderChild.ScrapProcessChildID) + 1;
                return Ok(OrderChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("ScrapProcessList")]
        public IActionResult ScrapProcessList([FromBody] ScrapProcessSearch _search)
        {
            try
            {
                IQueryable<ViewScrapProcessList> query = _context.ViewScrapProcessList;
                
                if (_search.ShiftId > 0)
                    query = query.Where(x => x.ShiftId == _search.ShiftId);
                if (_search.RItem_ID > 0)
                    query = query.Where(x => x.RItem_ID == _search.RItem_ID);
                if (!string.IsNullOrEmpty(_search.ScrapProcessNo))
                    query = query.Where(x => x.ScrapProcessNo.Contains(_search.ScrapProcessNo));
                if (_search.ChkProcessDateFromInt == 1 && _search.ChkProcessDateToInt == 1)
                    query = query.Where(x => x.ScrapProcessDate >= (_search.ProcessdateFrom) && x.ScrapProcessDate <= _search.ProcessDateTo);
                if (_search.ChkProcessDateFromInt == 1 && _search.ChkProcessDateToInt == 0)
                    query = query.Where(x => x.ScrapProcessDate == (_search.ProcessdateFrom));

                query = query.OrderByDescending(x => x.ScrapProcessMasterID);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(long id)
        {
            try
            {
                var existingMaster = _context.ScrapProcessMaster.Where(x => x.ScrapProcessMasterID == id).Include(x => x.ScrapProcessChild).FirstOrDefault();
                if (existingMaster != null)
                {
                    _context.ScrapProcessMaster.RemoveRange(existingMaster);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}