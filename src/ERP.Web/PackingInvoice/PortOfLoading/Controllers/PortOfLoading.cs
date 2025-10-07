using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.PortOfLoading.Controllers
{
    [AuthLogin]
    [Area("PortOfLoading")]
    public class PortOfLoadingController : Controller
    {
        PortOfLoadingDetails _PortOfLoading = new PortOfLoadingDetails();
        IHostingEnvironment _env;
        IPortOfLoadingContract _iPortOfLoading;

        public PortOfLoadingController(IHostingEnvironment env, IPortOfLoadingContract PortOfLoading)
        {
            _env = env;
            _iPortOfLoading = PortOfLoading;
        }

        public ActionResult PortOfLoadingList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("PortOfLoadingList " + ex.Message);
            }
        }

        public ActionResult PortOfLoadingList_Partial(String search)
        {
            try
            {
                return PartialView("_PortOfLoadingList", _iPortOfLoading.GetPortOfLoadingList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("PortOfLoadingList_Partial " + ex.Message);
            }
        }

        public ActionResult CreatePortOfLoading()
        {
            try
            {
                _PortOfLoading = new PortOfLoadingDetails();
                return View(_PortOfLoading);
            }
            catch (Exception ex)
            {
                return Json("CreatePortOfLoading " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreatePortOfLoading(PortOfLoadingDetails POL)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iPortOfLoading.CheckDuplicate(POL.PortOfLoadingName).Result;
                    if (duplicate == 0)
                    {
                        POL.PortOfLoadingId = 0;
                        POL.EntryDate = DateTime.Now.Date;
                        POL.SessionYear = Helper.Create_Session();
                        POL.UserId = HttpContext.Session.GetInt32("userid").Value;

                        string result = _iPortOfLoading.Post(POL).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(POL);
            }
            catch (Exception ex)
            {
                return Json("CreatePortOfLoading" + ex.Message);
            }
        }

        public ActionResult EditPortOfLoading(int id)
        {
            try
            {
                _PortOfLoading = new PortOfLoadingDetails();
                _PortOfLoading = _iPortOfLoading.Get(id).Result;
                return View(_PortOfLoading);
            }
            catch (Exception ex)
            {
                return Json("EditPortOfLoading" + ex.Message);
            }
        }

        [HttpPost, ActionName("EditPortOfLoading")]
        public IActionResult EditPortOfLoading(PortOfLoadingDetails POL)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iPortOfLoading.Put(POL).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(POL);
            }
            catch (Exception ex)
            {
                return Json("EditPortOfLoading" + ex.Message);
            }
        }

        public ActionResult DeletePortOfLoading(int id)
        {
            try
            {
                string result = _iPortOfLoading.Delete(id).Result;
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("DeletePortOfLoading" + ex.Message);
            }
        }
    }
}
