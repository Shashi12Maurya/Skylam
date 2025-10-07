using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.Thickness
{
    [Route("api/[controller]")]
    public class ThicknessForWebhookController : ControllerBase
    {
        DBContext _context;
        public ThicknessForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ThicknessDetails value)
        {
            try
            {
                _context.ThicknessDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateThickness")]
        public IActionResult UpdateThickness([FromBody] ThicknessDetails value)
        {
            try
            {
                var existingThickness = _context.ThicknessDetails.Find(value.Thid);
                if (existingThickness == null)
                {
                    return Ok("Not Found");
                }
                existingThickness.Thname = value.Thname;
                existingThickness.Thdesc = value.Thdesc;
                existingThickness.ThicknessDisplayLevel = value.ThicknessDisplayLevel;
                _context.ThicknessDetails.Update(existingThickness);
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
