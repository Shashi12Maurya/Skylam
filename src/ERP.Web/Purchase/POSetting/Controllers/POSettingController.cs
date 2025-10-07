using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
//using ERP.Domain.Entities.Entities;

//For more information on enabling MVC for empty projects, visit http://go.microsoft.com/fwlink/?LinkID=397860

namespace ERP.Web.Areas.POSetttings.Controllers
{
    [AuthLogin]
    [Area("POSetting")]
    public class POSettingController : Controller
    {
        POSettingsDetails _POSettingsDetails = new POSettingsDetails();
        IHostingEnvironment _env;
        IPOSettingsContract _iPOSettings;
        // GET: /<controller>/

        public POSettingController(IHostingEnvironment env, IPOSettingsContract un)
        {
            _env = env;
            _iPOSettings = un;
        }

        public ActionResult POSetting()
        {
            try
            {
                _POSettingsDetails = new POSettingsDetails();
                _POSettingsDetails = _iPOSettings.Get().Result;
                return View(_POSettingsDetails);
            }
            catch (Exception ex)
            {
                return Json("POSetting " + ex.Message);
            }
        }

        [HttpPost, ActionName("POSetting")]
        public IActionResult POSettings(POSettingsDetails _POSDetails)
        {
            try
            {
                _POSettingsDetails = new POSettingsDetails();

                _POSettingsDetails.POPrefix = _POSDetails.POPrefix;
                _POSettingsDetails.Remark = _POSDetails.Remark;
                _POSettingsDetails.ForAnyQuery = _POSDetails.ForAnyQuery;
                _POSettingsDetails.Declaration = _POSDetails.Declaration;
                _POSettingsDetails.EntryDate = DateTime.Now.Date;
                _POSettingsDetails.SessionYear = Helper.Create_Session();
                _POSettingsDetails.UserId = HttpContext.Session.GetInt32("userid").Value;
                _POSettingsDetails.POSettingID = 1;
                _POSettingsDetails.NeedApproval = _POSDetails.NeedApproval;
                _POSettingsDetails.UserName = _POSDetails.UserName;
                _POSettingsDetails.TermsAndConditions = _POSDetails.TermsAndConditions;
                string result = _iPOSettings.Put(_POSettingsDetails).Result;
                ModelState.Clear();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("EditPOSetting " + ex.Message);
            }
        }

    }
}
