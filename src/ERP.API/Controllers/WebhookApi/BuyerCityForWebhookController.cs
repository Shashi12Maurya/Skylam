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
    public class BuyerCityForWebhookController : ControllerBase
    {
        DBContext _context;
        public BuyerCityForWebhookController( DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] BuyerCityDetails value)
        {
            try
            {
                _context.BuyerCityDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateBuyerCity")]
        public IActionResult UpdateBuyerCity([FromBody] BuyerCityDetails value)
        {
            try
            {
                var existingCity = _context.BuyerCityDetails.Where(x => x.BuyerCityId == value.BuyerCityId).FirstOrDefault<BuyerCityDetails>();
                if (existingCity == null)
                {
                    return Ok("Not Found");
                }
                existingCity.BuyerCityName = value.BuyerCityName;
                existingCity.BuyerStateId = value.BuyerStateId;
                _context.BuyerCityDetails.Update(existingCity);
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
