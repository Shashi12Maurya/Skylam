using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Heel.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;

namespace ERP.Web.Areas.Heel.Controllers
{
    [AuthLogin]
    [Area("Heel")]
    public class HeelController : Controller
    {
        HeelModel _heelmodel = new HeelModel();
        IHostingEnvironment _env;
        IHeelContract _iheel;

        public HeelController(IHostingEnvironment env, IHeelContract heel)
        {
            _env = env;
            _iheel = heel;
        }

        public ActionResult HeelList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("HeelList " + ex.Message);
            }
        }

        public ActionResult HeelList_Partial(String search)
        {
            try
            {
                return PartialView("_HeelList", _iheel.GetHeelList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("HeelList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateHeel()
        {
            try
            {
                _heelmodel = new HeelModel();
                //_heelmodel.BuyerList = Helper.ConvertObjectToSelectList(_iheel.GetBuyerList().Result);
                return View(_heelmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateHeel " + ex.Message);
            }
        }

        public ActionResult EditHeel(int id)
        {
            try
            {
                HeelDetails _Heel = new HeelDetails();
                _Heel = _iheel.Get(id).Result;

                _heelmodel = new HeelModel();
                //_heelmodel.BuyerList = Helper.ConvertObjectToSelectList(_iheel.GetBuyerList().Result);

                _heelmodel.HeelId = _Heel.HeelId;
                _heelmodel.HeelName = _Heel.HeelName;
                _heelmodel.HeelDesc = _Heel.HeelDesc;

                return View(_heelmodel);
            }
            catch (Exception ex)
            {
                return Json("EditHeel " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateHeel(HeelModel Heelm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iheel.CheckDuplicate(Heelm.HeelName).Result;
                    if (duplicate == 0)
                    {
                        HeelDetails _Heel = new HeelDetails();
                        _Heel.EntryDate = DateTime.Now.Date;
                        _Heel.SessionYear = Helper.Create_Session();
                        _Heel.UserId = HttpContext.Session.GetInt32("userid").Value;
                        _Heel.HeelId = _iheel.GetNewHeelId().Result;
                        _Heel.HeelName = Heelm.HeelName;
                        _Heel.HeelDesc = Heelm.HeelDesc;
                        //_Heel.BuyerId = Heelm.BuyerId;

                        string result = _iheel.Post(_Heel).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(Heelm);
            }
            catch (Exception ex)
            {
                return Json("CreateHeel " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditHeel")]
        public IActionResult EditHeel(HeelModel Heelm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    HeelDetails _Heel = new HeelDetails();
                    _Heel.HeelId = Heelm.HeelId;
                    _Heel.HeelName = Heelm.HeelName;
                    _Heel.HeelDesc = Heelm.HeelDesc;
                    //_Heel.BuyerId = Heelm.BuyerId;

                    string result = _iheel.Put(_Heel).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(Heelm);
            }
            catch (Exception ex)
            {
                return Json("EditHeel " + ex.Message);
            }
        }

        public ActionResult DeleteHeel(int id)
        {
            try
            {
                _iheel.Delete(id);
                return RedirectToAction("HeelList");
            }
            catch (Exception ex)
            {
                return Json("DeleteHeel " + ex.Message);
            }
        }

    }
}
