using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.Buyer
{
    [Route("api/[controller]")]
    public class BuyerStateForWebhookController : ControllerBase
    {
        DBContext _context;
        public BuyerStateForWebhookController( DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] BuyerStateDetails value)
        {
            try
            {
                _context.BuyerStateDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateBuyerState")]
        public IActionResult UpdateBuyerState([FromBody] BuyerStateDetails value)
        {
            try
            {
                var existingState = _context.BuyerStateDetails.Where(x => x.BuyerStateId == value.BuyerStateId).FirstOrDefault<BuyerStateDetails>();
                if (existingState == null)
                {
                    return Ok("Not Found");
                }
                existingState.BuyerStateName = value.BuyerStateName;
                existingState.BuyerStateCode = value.BuyerStateCode;
                existingState.BuyerCountryId = value.BuyerCountryId;
                _context.BuyerStateDetails.Update(existingState);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
