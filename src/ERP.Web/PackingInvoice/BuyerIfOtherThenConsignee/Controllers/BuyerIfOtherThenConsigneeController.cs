using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.BuyerIfOtherThenConsignee.Controllers
{
    [AuthLogin]
    [Area("BuyerIfOtherThenConsignee")]
    public class BuyerIfOtherThenConsigneeController : Controller
    {
        BuyerIfOtherThenConsigneeDetails _BuyerIfOtherThenConsignee = new BuyerIfOtherThenConsigneeDetails();
        IHostingEnvironment _env;
        IBuyerIfOtherThenConsigneeContract _iBuyerIfOtherThenConsignee;

        public BuyerIfOtherThenConsigneeController(IHostingEnvironment env, IBuyerIfOtherThenConsigneeContract BuyerIfOtherThenConsignee)
        {
            _env = env;
            _iBuyerIfOtherThenConsignee = BuyerIfOtherThenConsignee;
        }
        public ActionResult BuyerIfOtherThenConsigneeList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("BuyerIfOtherThenConsigneeList " + ex.Message);
            }
        }

        public ActionResult BuyerIfOtherThenConsigneeList_Partial(String search)
        {
            try
            {
                return PartialView("_BuyerIfOtherThenConsigneeList", _iBuyerIfOtherThenConsignee.GetBuyerIfOtherThenConsigneeList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("BuyerIfOtherThenConsigneeList_Partial " + ex.Message);
            }
        }


        public ActionResult CreateBuyerIfOtherThenConsignee()
        {
            try
            {
                _BuyerIfOtherThenConsignee = new BuyerIfOtherThenConsigneeDetails();
                return View(_BuyerIfOtherThenConsignee);
            }
            catch (Exception ex)
            {
                return Json("CreateBuyerIfOtherThenConsignee" + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateBuyerIfOtherThenConsignee(BuyerIfOtherThenConsigneeDetails PTS)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iBuyerIfOtherThenConsignee.CheckDuplicate(PTS.BuyerIfOtherThenConsigneeName).Result;
                    if (duplicate == 0)
                    {
                        PTS.BuyerIfOtherThenConsigneeId = 0;
                        PTS.EntryDate = DateTime.Now.Date;
                        PTS.SessionYear = Helper.Create_Session();
                        PTS.UserId = HttpContext.Session.GetInt32("userid").Value;

                        string result = _iBuyerIfOtherThenConsignee.Post(PTS).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(PTS);
            }
            catch (Exception ex)
            {
                return Json("CreateBuyerIfOtherThenConsignee" + ex.Message);
            }
        }

        public ActionResult EditBuyerIfOtherThenConsignee(int id)
        {
            try
            {
                _BuyerIfOtherThenConsignee = new BuyerIfOtherThenConsigneeDetails();
                _BuyerIfOtherThenConsignee = _iBuyerIfOtherThenConsignee.Get(id).Result;
                return View(_BuyerIfOtherThenConsignee);
            }
            catch (Exception ex)
            {
                return Json("EditBuyerIfOtherThenConsignee" + ex.Message);
            }
        }

        [HttpPost, ActionName("EditBuyerIfOtherThenConsignee")]
        public IActionResult EditBuyerIfOtherThenConsignee(BuyerIfOtherThenConsigneeDetails PTS)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iBuyerIfOtherThenConsignee.Put(PTS).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(PTS);
            }
            catch (Exception ex)
            {
                return Json("EditBuyerIfOtherThenConsignee" + ex.Message);
            }
        }

        public ActionResult DeleteBuyerIfOtherThenConsignee(int id)
        {
            try
            {
                string result = _iBuyerIfOtherThenConsignee.Delete(id).Result;
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteBuyerIfOtherThenConsignee" + ex.Message);
            }
        }
    }
}
