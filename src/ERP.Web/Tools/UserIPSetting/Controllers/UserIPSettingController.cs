using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.User.Controllers
{
    [AuthLogin]
    [Area("UserIPSetting")]
    [Route("UserIP")]
    public class UserIPSettingController : Controller
    {
        UserDetails _user = new UserDetails();
        IHostingEnvironment _env;
        IUserIPSetingContract _iUserIPSetingContract;

        public UserIPSettingController(IHostingEnvironment env, IUserIPSetingContract contract)
        {
            _env = env;
            _iUserIPSetingContract = contract;
        }

        [HttpGet("")]
        public ActionResult UserIPSetting()
        {
            try
            {
                return PartialView("UserIPSetting", _iUserIPSetingContract.GetUserListForIpSetting().Result);
            }
            catch (Exception ex)
            {
                return Json("UserIPSetting " + ex.Message);
            }
        }

        [HttpPost("UpdateIPRestriction")]
        public IActionResult UpdateIPRestriction(TblUserIPSettings _oTblUserIPSettings)
        {
            try
            {
                _oTblUserIPSettings.EntryDate = DateTime.Now;
                _oTblUserIPSettings.EntryBy = HttpContext.Session.GetInt32("userid").Value;
                string result = _iUserIPSetingContract.UpdateIPRestriction(_oTblUserIPSettings).Result;
                ModelState.Clear();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("UpdateIPRestriction " + ex.Message);
            }
        }

    }
}
