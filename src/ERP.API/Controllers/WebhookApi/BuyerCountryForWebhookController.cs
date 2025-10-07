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
    public class BuyerCountryForWebhookController : ControllerBase
    {
        DBContext _context;
        public BuyerCountryForWebhookController( DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] BuyerCountryDetails value)
        {
            try
            {
                _context.BuyerCountryDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateBuyerCountry")]
        public IActionResult UpdateBuyerCountry([FromBody] BuyerCountryDetails value)
        {
            try
            {
                var existingCountry = _context.BuyerCountryDetails.Where(x => x.BuyerCountryId == value.BuyerCountryId).FirstOrDefault<BuyerCountryDetails>();
                if (existingCountry == null)
                {
                    return Ok("Not Found");
                }
                existingCountry.BuyerCountryName = value.BuyerCountryName;
                _context.BuyerCountryDetails.Update(existingCountry);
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
