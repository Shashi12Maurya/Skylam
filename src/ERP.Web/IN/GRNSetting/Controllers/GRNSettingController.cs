using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
//using ERP.Domain.Entities.Entities;

//For more information on enabling MVC for empty projects, visit http://go.microsoft.com/fwlink/?LinkID=397860

namespace ERP.Web.Areas.GRNSetting.Controllers
{
    [AuthLogin]
    [Area("GRNSetting")]
    public class GRNSettingController : Controller
    {
        GRNSetUp _GRNSetUp = new GRNSetUp();
        IHostingEnvironment _env;
        IGRNSettingContract _iPOSettings;
        // GET: /<controller>/

        public GRNSettingController(IHostingEnvironment env, IGRNSettingContract un)
        {
            _env = env;
            _iPOSettings = un;
        }

        public ActionResult GRNSetting()
        {
            try
            {
                _GRNSetUp = new GRNSetUp();
                _GRNSetUp = _iPOSettings.Get().Result;
                return View(_GRNSetUp);
            }
            catch (Exception ex)
            {
                return Json("GRNSetting " + ex.Message);
            }
        }

        [HttpPost, ActionName("GRNSetting")]
        public IActionResult GRNSetting(GRNSetUp _OGRNSetUp)
        {
            try
            {
				_GRNSetUp = new GRNSetUp();

				_GRNSetUp.GRNPrefix = _OGRNSetUp.GRNPrefix;
				_GRNSetUp.ExtraReceiveAllowed = _OGRNSetUp.ExtraReceiveAllowed;
				_GRNSetUp.ExtraValue = _OGRNSetUp.ExtraValue;
				_GRNSetUp.Remark = _OGRNSetUp.Remark;
				_GRNSetUp.EntryDate = DateTime.Now.Date;
				_GRNSetUp.SessionYear = Helper.Create_Session();
				_GRNSetUp.UserId = HttpContext.Session.GetInt32("userid").Value;
				_GRNSetUp.GRNSetUpID = 1;
				_GRNSetUp.NeedApproval = _OGRNSetUp.NeedApproval;
				_GRNSetUp.UserName = _OGRNSetUp.UserName;
                string result = _iPOSettings.Put(_GRNSetUp).Result;
                //ModelState.Clear();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("EditPOSetting " + ex.Message);
            }
        }

    }
}
