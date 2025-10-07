using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Trimming.Controllers
{
    [AuthLogin]
    [Area("Group")]
    public class GroupController : Controller
    {
        GroupDetails _group = new GroupDetails();
        IHostingEnvironment _env;
        IGroupContract _igroup;

        public GroupController(IHostingEnvironment env, IGroupContract group)
        {
            _env = env;
            _igroup = group;
        }

        public ActionResult GroupList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("GroupList " + ex.Message);
            }
        }

        public ActionResult GroupList_Partial(String search)
        {
            try
            {
                return PartialView("_GroupList", _igroup.GetGroupList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("GroupList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateGroup()
        {
            try
            {
                _group = new GroupDetails();
                return View(_group);
            }
            catch (Exception ex)
            {
                return Json("CreateGroup " + ex.Message);
            }
        }

        public ActionResult DeleteGroup(int id)
        {
            try
            {
                _igroup.Delete(id);
                return RedirectToAction("GroupList");
            }
            catch (Exception ex)
            {
                return Json("DeleteGroup " + ex.Message);
            }
        }

        public ActionResult EditGroup(int id)
        {
            try
            {
                _group = new GroupDetails();
                _group = _igroup.Get(id).Result;
                return View(_group);
            }
            catch (Exception ex)
            {
                return Json("EditGroup " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateGroup(GroupDetails Group)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _igroup.CheckDuplicate(Group.GroupName).Result;
                    if (duplicate == 0)
                    {
                        Group.EntryDate = DateTime.Now.Date;
                        Group.SessionYear = Helper.Create_Session();
                        Group.UserID = HttpContext.Session.GetInt32("userid").Value;
                        Group.GroupId = _igroup.GetNewGroupId().Result;
                        string result = _igroup.Post(Group).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }

                }
                return View(Group);
            }
            catch (Exception ex)
            {
                return Json("CreateGroup " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditGroup")]
        public IActionResult EditGroup(GroupDetails Group)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _igroup.Put(Group).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(Group);
            }
            catch (Exception ex)
            {
                return Json("EditGroup " + ex.Message);
            }
        }
    }
}
