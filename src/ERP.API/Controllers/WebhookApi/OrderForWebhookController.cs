using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;

namespace ERP.API.Controllers.Order
{
    [Route("api/[controller]")]
    public class OrderForWebhookController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public OrderForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        //[HttpPost]
        //public IActionResult Post([FromBody] SaleOrderMaster value)
        //{
        //    try
        //    {
        //        _context.SaleOrderMaster.Add(value);
        //        _context.SaveChanges();
        //        return Ok(new { StatusCode = "200", message = "Record Save", orderid = value.OrderMasterID });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        public IActionResult Post([FromBody] SaleOrderMaster value)
        {
            try
            {
                var existingOrder = _context.SaleOrderMaster.Include(o => o.SaleOrderChild).FirstOrDefault(o => o.OrderMasterID == value.OrderMasterID);

                if (existingOrder != null)
                {
                    _context.SaleOrderChild.RemoveRange(existingOrder.SaleOrderChild); 
                    _context.SaleOrderMaster.Remove(existingOrder);
                    _context.SaveChanges();
                }

                _context.SaleOrderMaster.Add(value);
                _context.SaveChanges();

                return Ok(new { StatusCode = "200", message = "Record Saved", orderid = value.OrderMasterID });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpPost("PostOrderSheetClose")]
        public IActionResult PostOrderSheetClose([FromBody] OrderSheetClose value)
        {
            try
            {
                _context.OrderSheetClose.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost("PostOrderCancel")]
        public IActionResult PostOrderCancel([FromBody] SaleOrderMaster value)
        {
            try
            {
                var existingOrder = _context.SaleOrderMaster.FirstOrDefault(o => o.OrderMasterID == value.OrderMasterID);
                if (existingOrder != null)
                {
                    existingOrder.CancelStatus = 1;
                    existingOrder.CancelByUserId = value.CancelByUserId;
                    existingOrder.CancelRemark = value.CancelRemark; 
                    existingOrder.CancelDate = DateTime.Now;
                }
                _context.SaleOrderMaster.Update(existingOrder);
                _context.SaveChanges();
                return Ok(new { StatusCode = "200", message = "Record Saved", orderid = value.OrderMasterID });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
