using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class KitController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        UserTokenInfo _UserTokenInfo;
        public KitController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

     
        //[Route("GetSPLHPRDPlan/{id}")]
        //public IActionResult GetSPLHPRDPlan(long id)
        //{
        //    List<ViewSPLH_PRDPlanDetailsList> result = new List<ViewSPLH_PRDPlanDetailsList>();
        //    try
        //    {
        //        result = _context.ViewSPLH_PRDPlanDetailsList.Where(x => x.PRDPlanMasterID == id).ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        //return Ok(ex.InnerException);
        //    }
        //    return Ok(result);
        //}
     
        [HttpPost]
        public IActionResult Post([FromBody] KitMaster value)
        {
            try
            {
                _context.KitMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
                }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewKitMasterID")]
        public IActionResult NewKitMasterID()
        {
            try
            {
                long orderid = 0;
                var lastOrder = _context.KitMaster.OrderBy(x => x.KitMasterID).LastOrDefault();
                orderid = (lastOrder == null ? 0 : lastOrder.KitMasterID) + 1;
                return Ok(orderid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewKitChildID")]
        public IActionResult NewKitChildID()
        {
            try
            {
                long OrderChildID = 0;
                var lastOrderChild = _context.KitChild.OrderBy(x => x.KitChildID).LastOrDefault();
                OrderChildID = (lastOrderChild == null ? 0 : lastOrderChild.KitChildID) + 1;
                return Ok(OrderChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("KitList")]
        public IActionResult KitList([FromBody] KitSearch _search)
        {
            try
            {
                IQueryable<ViewKitList> query = _context.ViewKitList;
                if (_search.KitMasterID > 0)
                    query = query.Where(x => x.KitMasterID == _search.KitMasterID);
                if (!string.IsNullOrEmpty(_search.KitCode))
                    query = query.Where(x => x.KitCode.Contains(_search.KitCode));
                if (!string.IsNullOrEmpty(_search.KitName))
                    query = query.Where(x => x.KitName.Contains(_search.KitName));
                if (_search.ChkKitDateFromInt == 1 && _search.ChkKitDateToInt == 1)
                    query = query.Where(x => x.EntryDate >= (_search.KitdateFrom) && x.EntryDate <= _search.KitDateTo);
                if (_search.ChkKitDateFromInt == 1 && _search.ChkKitDateToInt == 0)
                    query = query.Where(x => x.EntryDate == (_search.KitdateFrom));

                query = query.OrderByDescending(x => x.KitMasterID);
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
                var isReferenced = _context.DailyKitPRDMaster.Any(x => x.KitMasterID == id);
                if (isReferenced)
                {
                    return Ok("This record cannot be deleted because the kit is currently being used in the Daily PRD.");
                }

                var existingMaster = _context.KitMaster.Where(x => x.KitMasterID == id).Include(x => x.KitChild).FirstOrDefault();
                if (existingMaster != null)
                {
                    _context.KitMaster.RemoveRange(existingMaster);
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

        [HttpGet]
        [Route("GetKitList")]
        public IActionResult GetKitList()
        {
            try
            {
                var ProductL = _context.ViewKitList
                       .OrderBy(c => c.KitMasterID)
                          .Select(x => new { Id = x.KitMasterID, Value = x.ProductName+ " @ " + x.ProductCode }).ToList();

                return Ok(ProductL);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [Route("GetKitChildList/{id}")]
        public IQueryable<ViewKitDetailsList> GetKitChildList(long id)
        {
            var data = _context.ViewKitDetailsList.Where(x => x.KitMasterID == id).AsQueryable();
            return data;
        }
        [HttpPost]
        [Route("KitPRD")]
        public IActionResult KitPRD([FromBody] DailyKitPRDMaster value)
        {
            try
            {
                _context.DailyKitPRDMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewKitPRDMasterID")]
        public IActionResult NewKitPRDMasterID()
        {
            try
            {
                long orderid = 0;
                var lastOrder = _context.DailyKitPRDMaster.OrderBy(x => x.DailyKitPRDMasterID).LastOrDefault();
                orderid = (lastOrder == null ? 0 : lastOrder.DailyKitPRDMasterID) + 1;
                return Ok(orderid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewKitPRDChildID")]
        public IActionResult NewKitPRDChildID()
        {
            try
            {
                long OrderChildID = 0;
                var lastOrderChild = _context.DailyKitPRDChild.OrderBy(x => x.DailyKitPRDChildID).LastOrDefault();
                OrderChildID = (lastOrderChild == null ? 0 : lastOrderChild.DailyKitPRDChildID) + 1;
                return Ok(OrderChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("KitChildList/{kitMasterID}")]
        public IActionResult KitChildList(long kitMasterID)
        {
            try
            {
                return Ok((_context.ViewKitDetailsList.Where(x => x.KitMasterID == kitMasterID)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("DailyKitPRDList")]
        public IActionResult DailyKitPRDList([FromBody] KitSearch _search)
        {
            try
            {
                IQueryable<ViewDailyKitPRDList> query = _context.ViewDailyKitPRDList;
                if (_search.KitMasterID > 0)
                    query = query.Where(x => x.KitMasterID == _search.KitMasterID);
                //if (!string.IsNullOrEmpty(_search.KitCode))
                //    query = query.Where(x => x.KitCode.Contains(_search.KitCode));
                //if (!string.IsNullOrEmpty(_search.KitName))
                //    query = query.Where(x => x.KitName.Contains(_search.KitName));
                if (_search.ChkKitDateFromInt == 1 && _search.ChkKitDateToInt == 1)
                    query = query.Where(x => x.DailyKitPRDDate >= (_search.KitdateFrom) && x.DailyKitPRDDate <= _search.KitDateTo);
                if (_search.ChkKitDateFromInt == 1 && _search.ChkKitDateToInt == 0)
                    query = query.Where(x => x.DailyKitPRDDate == (_search.KitdateFrom));

                query = query.OrderByDescending(x => x.DailyKitPRDMasterID);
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

        [HttpGet]
        [Route("GetDailyKitChildList/{dailyKitPRDMasterID}")]
        public IActionResult GetDailyKitChildList(long dailyKitPRDMasterID)
        {
            try
            {
                return Ok((_context.ViewDailyKitPRDDetails.Where(x => x.DailyKitPRDMasterID == dailyKitPRDMasterID)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetProductPOPList")]
        public IActionResult GetProductPOPList()
        {
            try
            {
                var ProductL = _context.ViewProductForList
     .Where(p => p.ProductCategoryName == "POP" &&! _context.ViewDailyKitPRDList.Any(v => v.FitemId == p.FitemId))
     .OrderBy(c => c.Code)
     .Select(x => new { Id = x.FitemId, Value = x.Code })
     .ToList();

                return Ok(ProductL);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpDelete]
        [Route("DailyPRDDelete/{id}")]
        public IActionResult DailyPRDDelete(long id)
        {
            try
            {
                var existingMaster = _context.DailyKitPRDMaster.Where(x => x.DailyKitPRDMasterID== id).Include(x => x.DailyKitPRDChild).FirstOrDefault();
                if (existingMaster != null)
                {
                    _context.DailyKitPRDMaster.RemoveRange(existingMaster);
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


        [Route("GetProductKitList/{id}")]
        public IActionResult GetProductKitList(long id)
        {
            List<ViewKitDetailsList> result = new List<ViewKitDetailsList>();

           
            try
            {
               
                result = _context.ViewKitDetailsList.Where(x => x.FItemId == id).ToList();
            }
            catch (Exception ex)
            {

            }
            return Ok(result);
        }
        //[Route("GetProductKitList/{id}")]
        //public IActionResult GetProductKitList(long id)
        //{
        //    List<ViewKitDetailsList> result = new List<ViewKitDetailsList>();


        //    try
        //    {

        //        result = _context.ViewKitDetailsList.Where(x => x.FItemId == id).ToList();
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return Ok(result);
        //}
        [HttpPut]
        public IActionResult Put([FromBody] KitMaster value)
        {
            try
            {
                var existingJobcard = _context.KitMaster
                        .Where(x => x.KitMasterID == value.KitMasterID)
                        .Include(x => x.KitChild)
                        .SingleOrDefault();

                if (existingJobcard != null)
                {
                    // Update parent
                    _context.Entry(existingJobcard).CurrentValues.SetValues(value);

                    // Delete children
                    foreach (var ExistingJobWorkChild in existingJobcard.KitChild.ToList())
                    {

                        _context.KitChild.Remove(ExistingJobWorkChild);
                    }
                    KitChild newChild;
                    // Update and Insert children
                    foreach (var childjobcard in value.KitChild)
                    {
                        // Insert child 1
                        newChild = new KitChild();
                        newChild.KitChildID = childjobcard.KitChildID;
                        newChild.FItemId = childjobcard.FItemId;
                        newChild.Qty = childjobcard.Qty;
                        newChild.SNo = childjobcard.SNo;
                        existingJobcard.KitChild.Add(newChild);
                    }
                    _context.SaveChanges();

                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}