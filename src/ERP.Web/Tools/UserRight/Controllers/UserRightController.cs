using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.UserRight.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace ERP.Web.Areas.UserRight.Controllers
{
    [AuthLogin]
    [Area("UserRight")]
    public class UserRightController : Controller
    {
        UserRights _user = new UserRights();
        IHostingEnvironment _env;
        IUserRightContract _iuser;

        public UserRightController(IHostingEnvironment env, IUserRightContract user)
        {
            _env = env;
            _iuser = user;
        }

        public ActionResult Create()
        {
            try
            {
                UserModel _userm = new UserModel();
                _userm.UserList = Helper.ConvertObjectToSelectList(_iuser.GetUserList().Result);
                _userm.MenuCategoryList = Helper.ConvertObjectToSelectList(_iuser.GetMenuCatList().Result);
                return View(_userm);
            }
            catch (Exception ex)
            {
                return Json("Create " + ex.Message);
            }
        }

        public ActionResult SearchMenuChekedList(int menucatid)
        {
            try
            {
                UserModel _user = new UserModel();
                List<MenuDetails> r = _iuser.SearchMenuChekedList(menucatid).Result;
                List<UserRightModel> _UserrightModel = new List<UserRightModel>();
                UserRightModel _onemenu;
                for (var i = 0; i < r.Count; i++)
                {
                    _onemenu = new UserRightModel();
                    _onemenu.MenuId = r[i].MenuID;
                    _onemenu.MenuName = r[i].MenuName;
                    _onemenu.Selected = false;
                    lock (_UserrightModel)
                    {
                        _UserrightModel.Add(_onemenu);
                    }
                }
                _user.UserRightModel = _UserrightModel;
                return View("_SearchMenuCategoryList", _user);
            }
            catch (Exception ex)
            {
                return Json("SearchMenuChekedList " + ex.Message);
            }
        }

        public ActionResult ShowAssignedMenu(int userid)
        {
            try
            {
                UserModel _user = new UserModel();

                List<ViewUserRights> _listviewuserright = new List<ViewUserRights>();
                _listviewuserright = _iuser.GetViewMenuList(userid).Result;

                List<UserRightModel> _UserRightModel = new List<UserRightModel>();
                UserRightModel _oneMenu;
                for (var i = 0; i < _listviewuserright.Count; i++)
                {
                    _oneMenu = new UserRightModel();
                    _oneMenu.MenuId = _listviewuserright[i].MenuID;
                    _oneMenu.MenuName = _listviewuserright[i].MenuName;
                    _oneMenu.MenuCategoryID = _listviewuserright[i].MenuCategoryID;
                    _oneMenu.MenuCategoryName = _listviewuserright[i].MenuCategoryName;
                    _oneMenu.Selected = false;
                    lock (_UserRightModel)
                    {
                        _UserRightModel.Add(_oneMenu);
                    }
                }
                _user.UserRightModel = _UserRightModel;
                return View("_SearchMenuCheckedList", _user);
            }
            catch (Exception ex)
            {
                return Json("ShowAssignedMenu " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult AssignMenutoUser([FromBody] UserModel user)
        {
            try
            {
                List<UserRights> _listuserright = new List<UserRights>();
                UserRights _userright;
                string result = "";
                long userrightid = _iuser.GetNewId().Result;
                for (int i = 0; i < user.UserRightModel.Count; i++)
                {
                    _userright = new UserRights();
                    _userright.UserRightsId = userrightid;
                    _userright.UserId = user.UserRightModel[i].UserId;
                    _userright.MenuId = user.UserRightModel[i].MenuId;
                    lock (_listuserright)
                    {
                        _listuserright.Add(_userright);
                    }
                    userrightid++;
                }
                result = _iuser.PostUserMenu(_listuserright).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("AssignMenutoUser " + ex.Message);
            }
        }

        string result = "";
        [HttpPost]
        public JsonResult RemoveAssignedMenuFromMenu([FromBody] UserModel user)
        {
            try
            {
                List<UserRights> _listuserright = new List<UserRights>();
                UserRights _userright;
                for (int i = 0; i < user.UserRightModel.Count; i++)
                {
                    _userright = new UserRights();
                    _userright.UserId = user.UserRightModel[i].UserId;
                    _userright.MenuId = user.UserRightModel[i].MenuId;
                    lock (_listuserright)
                    {
                        _listuserright.Add(_userright);
                    }
                }
                result = _iuser.RemoveMenu(_listuserright).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("RemoveAssignedMenuFromMenu " + ex.Message);
            }
        }

        //Priti
        public ActionResult MenuUserList()
        {
            try
            {
                UserModel _userm = new UserModel();
                _userm.MenuList = Helper.FillDropDownList_Empty();
                _userm.MenuCategoryList = Helper.ConvertObjectToSelectList(_iuser.GetMenuCatList().Result);
                return View(_userm);
            }
            catch (Exception ex)
            {
                return Json("MenuUserList " + ex.Message);
            }
        }
        public ActionResult CategoryMenuUserList(int menuid)
        {
            try
            {
                List<ViewUserRights> _listviewuserright = new List<ViewUserRights>();

                var result = _iuser.GetViewMenuUserList(menuid).Result;


                return PartialView("_MenuUserList", result);
            }
            catch (Exception ex)
            {
                return Json("CategoryMenuUserList " + ex.Message);
            }
        }
        public ActionResult DeleteMenuUserList(int id, int userid)
        {
            try
            {
                var result = _iuser.DeleteMenuUserList(id, userid).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteMenuUserList " + ex.Message);
            }
        }
        public JsonResult GetMenuCategory(long id)
        {
            try
            {
                return Json(_iuser.GetMenuCategoryList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetMenuCategory " + ex.Message);
            }
        }
    }
}
