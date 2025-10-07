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
    public class GRNSettingController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;


        public GRNSettingController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IActionResult Get()
        {
            GRNSetUp record = new GRNSetUp();
            try
            {
                record = _context.GRNSetUp.FirstOrDefault();

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            return Ok(record);
        }

        [HttpPut]
		public IActionResult Put([FromBody] GRNSetUp value)
		{
			string result = "";
			try
			{
				var existingPOSettingsDetails = _context.GRNSetUp
					.Where(x => x.GRNSetUpID == value.GRNSetUpID)
					.SingleOrDefault();

				if (existingPOSettingsDetails != null)
				{
					// 1. Log old data before updating (optional)
					var log = new GRNSetUpLog
					{
						
						GRNPrefix = existingPOSettingsDetails.GRNPrefix,
						Remark = existingPOSettingsDetails.Remark,
						SessionYear = existingPOSettingsDetails.SessionYear,
						UserId = existingPOSettingsDetails.UserId,
						EntryDate = DateTime.Now,
						UserName = existingPOSettingsDetails.UserName,
						NeedApproval = existingPOSettingsDetails.NeedApproval,
						ExtraReceiveAllowed = existingPOSettingsDetails.ExtraReceiveAllowed,
						ExtraValue = existingPOSettingsDetails.ExtraValue
					};
					_context.GRNSetUpLog.Add(log);

					// 2. Update main table
					existingPOSettingsDetails.Remark = value.Remark;
					existingPOSettingsDetails.GRNPrefix = value.GRNPrefix;
					existingPOSettingsDetails.NeedApproval = value.NeedApproval;
					existingPOSettingsDetails.UserName = value.UserName;
					existingPOSettingsDetails.ExtraValue = value.ExtraValue;
					existingPOSettingsDetails.ExtraReceiveAllowed = value.ExtraReceiveAllowed;

					_context.GRNSetUp.Update(existingPOSettingsDetails);
					_context.SaveChanges();

					result = "Record Updated";
				}
				else
				{

					_context.GRNSetUp.Add(value);
					_context.SaveChanges();
					result = "Record Save";
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				result = "Error: " + ex.Message;
			}

			return Ok(result);
		}

	}
}
