using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace ERP.Web.Areas.MasterFinish.Controllers
{
    [AuthLogin]
    [Area("MasterFinish")]
    public class MasterFinishController : Controller
    {
        TblMasterFinish _TblMasterFinish = new TblMasterFinish();
        IHostingEnvironment _env;
        IMasterFinishContract _iMasterFinish;

        public MasterFinishController(IHostingEnvironment env, IMasterFinishContract un)
        {
            _env = env;
            _iMasterFinish = un;
        }

        public ActionResult MasterFinishList()
        {
            try
            {
                return View();
                //return Json("Hello Unit");
            }
            catch (Exception ex)
            {
                return Json("MasterFinishList " + ex.Message);
            }
        }

        public ActionResult MasterFinishList_Partial(string search)
        {
            List<TblMasterFinish> _lstUnitDetails = new List<TblMasterFinish>();
            try
            {
                _lstUnitDetails = _iMasterFinish.GetMasterFinishList(search).Result;
            }
            catch (Exception ex)
            {
                //return Json("UnitList_Partial " + ex.Message);
            }
            return PartialView("_MasterFinishList", _lstUnitDetails);
        }

        public ActionResult CreateMasterFinish()
        {
            try
            {
                _TblMasterFinish = new TblMasterFinish();
                return View(_TblMasterFinish);
            }
            catch (Exception ex)
            {
                return Json("CreateUnit " + ex.Message);
            }
        }

        public ActionResult DeleteMasterFinish(int id)
        {
            try
            {
                _iMasterFinish.Delete(id);
                return RedirectToAction("MasterFinishList");
            }
            catch (Exception ex)
            {
                return Json("DeleteUnit " + ex.Message);
            }
        }

        public ActionResult EditMasterFinish(int id)
        {
            try
            {
                _TblMasterFinish = new TblMasterFinish();
                _TblMasterFinish = _iMasterFinish.Get(id).Result;
                return View(_TblMasterFinish);
            }
            catch (Exception ex)
            {
                return Json("EditMasterFinish " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateMasterFinish(TblMasterFinish UN)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iMasterFinish.CheckDuplicate(UN.MasterFinishName).Result;
                    if (duplicate == 0)
                    {
                        UN.MasterFinishId = _iMasterFinish.GetNewMasterFinishId().Result;
                        string result = _iMasterFinish.Post(UN).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(UN);
            }
            catch (Exception ex)
            {
                return Json("MasterFinish " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditMasterFinish")]
        public IActionResult EditMasterFinish(TblMasterFinish UN)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iMasterFinish.Put(UN).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(UN);
            }
            catch (Exception ex)
            {
                return Json("EditMasterFinish " + ex.Message);
            }
        }
    }
}
