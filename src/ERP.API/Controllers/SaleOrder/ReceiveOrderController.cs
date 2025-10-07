using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class ReceiveOrderController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ReceiveOrderController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        [Route("NewReceiveOrderMasterID")]
        public IActionResult NewReceiveOrderMasterID()
        {
            try
            {
                long recvordermasterid = 0;
                var lastrecvordermaster = _context.RecvOrderMaster.OrderBy(x => x.RecvOrderMasterId).LastOrDefault();
                recvordermasterid = (lastrecvordermaster == null ? 0 : lastrecvordermaster.RecvOrderMasterId) + 1;
                return Ok(recvordermasterid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewReceiveOrderChildID")]
        public IActionResult NewReceiveOrderChildID()
        {
            try
            {
                long recvorderChildID = 0;
                var lastrecvorderChild = _context.RecvOrderChild.OrderBy(x => x.RecvOrderChildID).LastOrDefault();
                recvorderChildID = (lastrecvorderChild == null ? 0 : lastrecvorderChild.RecvOrderChildID) + 1;
                return Ok(recvorderChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        public IActionResult Post([FromBody] RecvOrderModel value)
        {
            try
            {
                // var data=_context.ViewDispatchQR.Where(x => x.DispatchMasterId==value.DispatchMasterId).ToList();
                //var checkDispatch = _context.DispatchMaster.Where(x=>x.DispatchMasterId == value.RecvOrderMaster.DispatchMasterId).Select(x=>x.DispatchMasterId).FirstOrDefault();
                var checkDispatch = _context.RecvOrderMaster.Where(x=>x.DispatchMasterId == value.RecvOrderMaster.DispatchMasterId).Select(x=>x.DispatchMasterId).FirstOrDefault();
                if(checkDispatch == value.RecvOrderMaster.DispatchMasterId)
                {
                    return Ok("Already Received!");
                }
                var lastOpStock = _context.ProductOpStockDetails.OrderBy(x => x.ProductOpStockId).LastOrDefault();
                long ProductOpStockId = (lastOpStock == null ? 0 : lastOpStock.ProductOpStockId)+1;
                List<ProductOpStockDetails> _lstProductOpStockDetails = new List<ProductOpStockDetails>();
                foreach (var item in value.ListProductOpStockDetails)
                {
                    item.ProductOpStockId = ProductOpStockId;
                    _lstProductOpStockDetails.Add(item);
                    ProductOpStockId++;
                }
                value.ListProductOpStockDetails = _lstProductOpStockDetails;
                _context.RecvOrderMaster.Add(value.RecvOrderMaster);
                _context.ProductOpStockDetails.AddRange(value.ListProductOpStockDetails);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostProductOpStockDetails")]
        public IActionResult PostProductOpStockDetails([FromBody] List<ProductOpStockDetails> value)
        {
            try
            {


                //long ProductOpStockId = 0;
                //var lastrecvorderChild = _context.ProductOpStockDetails.OrderBy(x => x.ProductOpStockId).LastOrDefault();
                //ProductOpStockId = (lastrecvorderChild == null ? 0 : lastrecvorderChild.ProductOpStockId) + 1;
                foreach (var item in value)
                {
                    //item.ProductOpStockId = ProductOpStockId;
                    _context.ProductOpStockDetails.Add(item);
                    //ProductOpStockId++;
                }

                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [Route("GetReceiveOrderChildList/{id}")]
        public IQueryable<ViewReceiveOrderChildList> GetPackDetailsList(long id)
        {
            var data = _context.ViewReceiveOrderChildList.Where(x => x.RecvOrderMasterId == id).AsQueryable();
            return data;
        }

        [HttpPost]
        [Route("ViewReceiveOrderDetailsList")]
        public IActionResult ViewReceiveOrderDetailsList([FromBody] DispatchSearch _osearch)
        {
            try
            {
                IQueryable<ViewReceiveOrderDetailsList> query = _context.ViewReceiveOrderDetailsList;
                if (_osearch.FactoryId > 0)
                    query = query.Where(x => x.FactoryId == _osearch.FactoryId);
                if (_osearch.DispatchMasterId > 0)
                    query = query.Where(x => x.DispatchMasterId == _osearch.DispatchMasterId);
                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.RecvOrderDate >= (_osearch.DateFrom) && x.RecvOrderDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.RecvOrderDate == (_osearch.DateFrom));
                query = query.OrderByDescending(x => x.RecvOrderMasterId);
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
        [HttpGet]
        [Route("GetDispatchNoList")]
        public IActionResult GetDispatchNoList()
        {
            try
            {
                var dispatchList = _context.RecvOrderMaster
                                        .Select(x => new { Id = x.DispatchMasterId, Value = x.DispatchNo })
                                        .OrderBy(c => c.Id)  
                                        .ToList();

                return Ok(dispatchList);
            }
            catch (Exception ex)
            {
                // Return a 500 error if an exception occurs
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet]
        [Route("GetDispatchIds/{factoryid}")]
        public IActionResult GetDispatchIds(long factoryid)
        {
            try
            {
                var dispatchIds = _context.RecvOrderMaster
                                 .Where(x => x.FactoryId == factoryid)
                                 .Select(x => x.DispatchMasterId).ToList();
                return Ok(dispatchIds);
            }
            catch (Exception ex)
            {
                // Return a 500 error if an exception occurs
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
    }
}
