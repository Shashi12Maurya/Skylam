using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.RMCat.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.RMCat.Controllers
{
    [AuthLogin]
    [Area("RMCat")]
    public class RMCatController : Controller
    {
        RMCategory _rmcat = new RMCategory();
        IHostingEnvironment _env;
        IRMCategoryContract _irmcat;

        public RMCatController(IHostingEnvironment env, IRMCategoryContract rmc)
        {
            _env = env;
            _irmcat = rmc;
        }

        public ActionResult CreateRMCategory()
        {
            try
            {
                RMCategoryModel _modelrmcat = new RMCategoryModel();
                _modelrmcat.RMGroupList = Helper.ConvertObjectToSelectList(_irmcat.GetRMGroupList().Result);
                return View(_modelrmcat);
            }
            catch (Exception ex)
            {
                return Json("CreateRMCategory " + ex.Message);
            }
        }

        public ActionResult RMCategoryList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("RMCategoryList " + ex.Message);
            }
        }

        public ActionResult RMCategoryList_Partial(String search)
        {
            try
            {
                return PartialView("_RMCategoryList", _irmcat.GetRMCategoryList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("RMCategoryList_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateRMCategory(RMCategoryModel rmcatmodel)
        {
            try
            {
                RMCategory _rmcat = new RMCategory();
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _irmcat.CheckDuplicate(rmcatmodel.CategoryName).Result;
                    if (duplicate == 0)
                    {
                        _rmcat.ShortCode = rmcatmodel.ShortCode;
                        _rmcat.CategoryID = _irmcat.GetNewRMCategoryId().Result;
                        _rmcat.CategoryName = rmcatmodel.CategoryName;
                        _rmcat.RMGroupId = rmcatmodel.RMGroupId;
                        _rmcat.Description = rmcatmodel.Description;
                        _rmcat.DisplayOrder = rmcatmodel.DisplayOrder;
                        _rmcat.BatchStartNo = rmcatmodel.BatchStartNo;
                        _rmcat.CatLevelTermsCondition = rmcatmodel.CatLevelTermsCondition;

                        string result = _irmcat.Post(_rmcat).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(rmcatmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateRMCategory " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditRMCategory")]
        public IActionResult EditRMCategory(RMCategoryModel rmcatmodel)
        {
            RMCategory _rmcat = new RMCategory();
            try
            {
                if (ModelState.IsValid)
                {
                    _rmcat.ShortCode = rmcatmodel.ShortCode;
                    _rmcat.CategoryID = rmcatmodel.CategoryID;
                    _rmcat.CategoryName = rmcatmodel.CategoryName;
                    _rmcat.RMGroupId = rmcatmodel.RMGroupId;
                    _rmcat.Description = rmcatmodel.Description;
                    _rmcat.DisplayOrder = rmcatmodel.DisplayOrder;
                    _rmcat.BatchStartNo = rmcatmodel.BatchStartNo;
                    _rmcat.CatLevelTermsCondition = rmcatmodel.CatLevelTermsCondition;
                    string result = _irmcat.Put(_rmcat).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_rmcat);
            }
            catch (Exception ex)
            {
                return Json("EditRMCategory " + ex.Message);
            }
        }

        public ActionResult EditRMCategory(int id)
        {
            try
            {
                _rmcat = new RMCategory();
                _rmcat = _irmcat.Get(id).Result;
                RMCategoryModel rmcatmodel = new RMCategoryModel();
                rmcatmodel.RMGroupList = Helper.ConvertObjectToSelectList(_irmcat.GetRMGroupList().Result);
                rmcatmodel.CategoryID = _rmcat.CategoryID;
                rmcatmodel.CategoryName = _rmcat.CategoryName;
                rmcatmodel.ShortCode = _rmcat.ShortCode;
                rmcatmodel.RMGroupId = _rmcat.RMGroupId;
                rmcatmodel.Description = _rmcat.Description;
                rmcatmodel.DisplayOrder = _rmcat.DisplayOrder;
                rmcatmodel.BatchStartNo = _rmcat.BatchStartNo;
                rmcatmodel.CatLevelTermsCondition = _rmcat.CatLevelTermsCondition;
                return View(rmcatmodel);
            }
            catch (Exception ex)
            {
                return Json("EditRMCategory " + ex.Message);
            }
        }

        //public ActionResult DeleteRMCategory(int id)
        //{
        //    try
        //    {
        //        _irmcat.Delete(id);
        //        return RedirectToAction("RMCategoryList");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("DeleteRMCategory " + ex.Message);
        //    }
        //}
        public ActionResult DeleteRMCategory(int id)
        {
            try
            {
                string res = _irmcat.Delete(id).Result;
                return Json(res);
            }
            catch (Exception ex)
            {
                return Json("DeleteRMCategory " + ex.Message);
            }
        }
        public JsonResult GetRMGroupList()
        {
            try
            {
                return Json(_irmcat.GetRMGroupList().Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMImagePath " + ex.Message);
            }
        }
    }
}
