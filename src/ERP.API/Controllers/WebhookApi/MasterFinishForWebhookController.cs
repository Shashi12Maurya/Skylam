using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ERP.API.Controllers.Finish
{
    [Route("api/[controller]")]
    public class MasterFinishForWebhookController : ControllerBase
    {
        DBContext _context;
        public MasterFinishForWebhookController(DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] TblMasterFinish value)
        {
            try
            {
                _context.TblMasterFinish.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateMasterFinish")]
        public IActionResult UpdateMasterFinish([FromBody] TblMasterFinish value)
        {
            try
            {
                var existingUnit = _context.TblMasterFinish.Where(x => x.MasterFinishId == value.MasterFinishId).FirstOrDefault<TblMasterFinish>();
                if (existingUnit == null)
                {
                    return Ok("Not Found");
                }
                existingUnit.MasterFinishName = value.MasterFinishName;
                existingUnit.PRDPackFinishName = value.PRDPackFinishName;
                _context.TblMasterFinish.Update(existingUnit);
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
