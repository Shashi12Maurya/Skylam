using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
namespace ERP.Api
{
    // Add line to test on git
    [Route("api/[controller]")]
    public class POSettingController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;


        public POSettingController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IActionResult Get()
        {
            POSettingsDetails record = new POSettingsDetails();
            try
            {
                record = _context.POSettingsDetails.FirstOrDefault();

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            return Ok(record);
        }

        [HttpPut]
        public IActionResult Put([FromBody] POSettingsDetails value)
        {
            var result = "";
            try
            {
                var existingPOSettingsDetails = _context.POSettingsDetails
                        .Where(x => x.POSettingID == value.POSettingID)
                            .SingleOrDefault();

                if (existingPOSettingsDetails != null)
                {
                    // Update parent
                    //archi
                    existingPOSettingsDetails.TermsAndConditions = value.TermsAndConditions;
                    existingPOSettingsDetails.Declaration = value.Declaration;
                    existingPOSettingsDetails.ForAnyQuery = value.ForAnyQuery;
                    existingPOSettingsDetails.Remark = value.Remark;
                    existingPOSettingsDetails.POPrefix = value.POPrefix;
                    existingPOSettingsDetails.NeedApproval = value.NeedApproval;
                    existingPOSettingsDetails.UserName = value.UserName;
                    _context.POSettingsDetails.Update(existingPOSettingsDetails);
                    _context.SaveChanges();
                    result = "Record Update";
                }
                else
                {
                    _context.POSettingsDetails.Add(value);
                    _context.SaveChanges();
                    result = "Record Save";
                }

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            return Ok(result);

        }
    }
}
