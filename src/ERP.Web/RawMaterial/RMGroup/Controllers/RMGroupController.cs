using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.RMGroup.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Trimming.Controllers
{
    [AuthLogin]
    [Area("RMGroup")]
    public class RMGroupController : Controller
    {
        RMGroupDetails _group = new RMGroupDetails();
        RMGroupModel _rmgroupmodel = new RMGroupModel();
        IHostingEnvironment _env;
        IRMGroupContract _igroup;

        public RMGroupController(IHostingEnvironment env, IRMGroupContract group)
        {
            _env = env;
            _igroup = group;
        }

        public ActionResult RMGroupList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("RMGroupList " + ex.Message);
            }
        }

        public ActionResult RMGroupList_Partial(String search)
        {
            try
            {
                return PartialView("_RMGroupList", _igroup.GetRMGroupList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("RMGroupList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateRMGroup()
        {
            try
            {
                _rmgroupmodel = new RMGroupModel();
                return View(_rmgroupmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateRMGroup " + ex.Message);
            }
        }

        public ActionResult DeleteRMGroup(int id)
        {
            try
            {
                _igroup.Delete(id);
                return RedirectToAction("RMGroupList");
            }
            catch (Exception ex)
            {
                return Json("DeleteRMGroup " + ex.Message);
            }
        }

        public ActionResult EditRMGroup(int id)
        {
            try
            {
                _group = new RMGroupDetails();
                _group = _igroup.Get(id).Result;
                _rmgroupmodel = new RMGroupModel();
                _rmgroupmodel.RMGroupId = _group.RMGroupId;
                _rmgroupmodel.RMGroupName = _group.RMGroupName;
                _rmgroupmodel.RMGroupDesc = _group.RMGroupDesc;
                if (_group.InventryValuation == 1)
                    _rmgroupmodel.ChkIsActive = true;
                else
                    _rmgroupmodel.ChkIsActive = false;
                return View(_rmgroupmodel);
            }
            catch (Exception ex)
            {
                return Json("EditRMGroup " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateRMGroup(RMGroupModel _rmgroupmodel)
        {
            try
            {
                RMGroupDetails _rmgroup = new RMGroupDetails();
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _igroup.CheckDuplicate(_rmgroupmodel.RMGroupName).Result;
                    if (duplicate == 0)
                    {
                        if (_rmgroupmodel.ChkIsActive == true)
                            _rmgroup.InventryValuation = 1;
                        else
                            _rmgroup.InventryValuation = 0;
                        _rmgroup.EntryDate = DateTime.Now.Date;
                        _rmgroup.SessionYear = Helper.Create_Session();
                        _rmgroup.UserID = HttpContext.Session.GetInt32("userid").Value;
                        _rmgroup.RMGroupId = _igroup.GetNewRMGroupId().Result;
                        _rmgroup.RMGroupName = _rmgroupmodel.RMGroupName;
                        _rmgroup.RMGroupDesc = _rmgroupmodel.RMGroupDesc;
                        string result = _igroup.Post(_rmgroup).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }

                }
                return View(_rmgroupmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateRMGroup " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditRMGroup")]
        public IActionResult EditRMGroup(RMGroupModel _rmgroupmodel)
        {
            try
            {
                RMGroupDetails _rmgroup = new RMGroupDetails();
                if (ModelState.IsValid)
                {
                    _rmgroup.RMGroupId = _rmgroupmodel.RMGroupId;
                    _rmgroup.RMGroupName = _rmgroupmodel.RMGroupName;
                    _rmgroup.RMGroupDesc = _rmgroupmodel.RMGroupDesc;
                    if (_rmgroupmodel.ChkIsActive == true)
                        _rmgroup.InventryValuation = 1;
                    else
                        _rmgroup.InventryValuation = 0;
                    string result = _igroup.Put(_rmgroup).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_rmgroupmodel);
            }
            catch (Exception ex)
            {
                return Json("EditRMGroup " + ex.Message);
            }
        }
    }
}
