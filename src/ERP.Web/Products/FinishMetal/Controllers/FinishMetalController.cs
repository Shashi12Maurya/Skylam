using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Brand.Models;
using ERP.Web.Areas.FinishMetal.Models;
using ERP.Web.Areas.ProductionPlan.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.FinishMetal.Controllers
{
    [AuthLogin]
    [Area("FinishMetal")]
    public class FinishMetalController : Controller
    {
        FinishMetalDetails _finish = new FinishMetalDetails();
        IHostingEnvironment _env;
        IFinishMetalContract _ifinish;

        public FinishMetalController(IHostingEnvironment env, IFinishMetalContract fm)
        {
            _env = env;
            _ifinish = fm;
        }

        public ActionResult CreateFinishMetal()
        {
            try
            {
                FinishMetalModel _oFinishMetalModel = new FinishMetalModel();
                _oFinishMetalModel.MasterFinishList = Helper.ConvertObjectToSelectList(_ifinish.GetMasterFinishList().Result); //Helper.FillDropDownList_Empty();// 
                return View(_oFinishMetalModel);
            }
            catch (Exception ex)
            {
                return Json("CreateFinishMetal " + ex.Message);
            }
        }

        public ActionResult FinishMetalList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("FinishMetalList " + ex.Message);
            }
        }

        public ActionResult FinishMetalList_Partial(String search)
        {
            try
            {
                return PartialView("_FinishMetalList", _ifinish.GetFinishMetalList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("FinishMetalList_Partial " + ex.Message);
            }
        }

        [HttpPost]
       // public ActionResult CreateFinishMetal(FinishMetalDetails finish)
        public ActionResult CreateFinishMetal(FinishMetalModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    FinishMetalDetails finish = new FinishMetalDetails();
                    duplicate = _ifinish.CheckDuplicate(finish.Mfname).Result;
                    if (duplicate == 0)
                    {
                        finish.Mfid = _ifinish.GetNewFinishMetalId().Result;
                        finish.Mfname = model.Mfname;
                        finish.Description = model.Description;
                        finish.Texture = model.Texture;
                        finish.FinishDisplayLevel = model.FinishDisplayLevel;
                        finish.MasterFinishId = model.MasterFinishId;
                        finish.SessionYear = Helper.Create_Session();
                        finish.UserId = HttpContext.Session.GetInt32("userid").Value;
                        finish.EntryDate = DateTime.Now.Date;
                        string result = _ifinish.Post(finish).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(model);
            }
            catch (Exception ex)
            {
                return Json("CreateFinishMetal " + ex.Message);
            }
        }

        //[HttpPost, ActionName("EditFinishMetal")]
        //public IActionResult EditFinishMetal(FinishMetalDetails finish)
        //{
        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            string result = _ifinish.Put(finish).Result;
        //            ModelState.Clear();
        //            return Ok(result);
        //        }
        //        return View(finish);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("EditFinishMetal " + ex.Message);
        //    }
        //}
        [HttpPost, ActionName("EditFinishMetal")]
        public IActionResult EditFinishMetal(FinishMetalModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    FinishMetalDetails finish = new FinishMetalDetails();
                    duplicate = _ifinish.CheckDuplicate(finish.Mfname).Result;
                    if (duplicate == 0)
                    {
                        finish.Mfid = model.Mfid;
                        finish.Mfname = model.Mfname;
                        finish.Description = model.Description;
                        finish.Texture = model.Texture;
                        finish.FinishDisplayLevel = model.FinishDisplayLevel;
                        finish.MasterFinishId = model.MasterFinishId;
                        finish.SessionYear = Helper.Create_Session();
                        finish.UserId = HttpContext.Session.GetInt32("userid").Value;
                        finish.EntryDate = DateTime.Now.Date;
                        string result = _ifinish.Put(finish).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(model);
            }
            catch (Exception ex)
            {
                return Json("CreateFinishMetal " + ex.Message);
            }
        }
        public ActionResult EditFinishMetal(int id)
        {
            try
            {
                ViewFinishMetalDetails _oViewFinishMetalDetails = new ViewFinishMetalDetails();
                _oViewFinishMetalDetails = _ifinish.Get(id).Result;
                FinishMetalModel _oFinishMetalModel = new FinishMetalModel();
                _oFinishMetalModel.MasterFinishList = Helper.ConvertObjectToSelectList(_ifinish.GetMasterFinishList().Result); //Helper.FillDropDownList_Empty();// 
                _oFinishMetalModel.Mfid = _oViewFinishMetalDetails.MFID;
                _oFinishMetalModel.Mfname = _oViewFinishMetalDetails.MFName;
                _oFinishMetalModel.Description = _oViewFinishMetalDetails.Description;
                _oFinishMetalModel.Texture = _oViewFinishMetalDetails.Texture;
                _oFinishMetalModel.FinishDisplayLevel = _oViewFinishMetalDetails.FinishDisplayLevel;
                _oFinishMetalModel.MasterFinishId = _oViewFinishMetalDetails.MasterFinishId;
                return View(_oFinishMetalModel);
            }
            catch (Exception ex)
            {
                return Json("EditFinishMetal " + ex.Message);
            }
        }

        public ActionResult DeleteFinishMetal(int id)
        {
            try
            {
                _ifinish.Delete(id);
                return RedirectToAction("FinishMetalList");
            }
            catch (Exception ex)
            {
                return Json("DeleteFinishMetal " + ex.Message);
            }
        }

    }
}
