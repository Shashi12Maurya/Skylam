using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.Finish
{
    [Route("api/[controller]")]
    public class FinishForWebhookController : ControllerBase
    {
        DBContext _context;
        public FinishForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] FinishMetalDetails value)
        {
            try
            {
                _context.FinishMetalDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateFinish")]
        public IActionResult UpdateFinish([FromBody] FinishMetalDetails value)
        {
            try
            {
                var existingFinish = _context.FinishMetalDetails.Find(value.Mfid);
                if (existingFinish == null)
                {
                    return Ok("Not Found");
                }
                existingFinish.Mfname = value.Mfname;
                existingFinish.Description = value.Description;
                existingFinish.Texture = value.Texture;
                existingFinish.FinishDisplayLevel = value.FinishDisplayLevel;
                existingFinish.MasterFinishId = value.MasterFinishId;
                _context.FinishMetalDetails.Update(existingFinish);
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
