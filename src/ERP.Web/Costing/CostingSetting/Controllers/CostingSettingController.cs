using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.CostingSetting.Models;
using ERP.Web.Areas.UserRight.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Web.Areas.CostingSetting.Controllers
{
    [AuthLogin]
    [Area("CostingSetting")]
    public class CostingSettingController : Controller
    {
        CostingSettingDetails _ocostingsetting = new CostingSettingDetails();
        CostingSettingModel _ocostingsmodel = new CostingSettingModel();
        IHostingEnvironment _env;
        ICostingSettingContract _icostingsetting;

        public CostingSettingController(IHostingEnvironment env, ICostingSettingContract costingsetting)
        {
            _env = env;
            _icostingsetting = costingsetting;
        }

        public ActionResult CreateCostingSetting()
        {
            try
            {
                _ocostingsmodel = new CostingSettingModel();
                _ocostingsetting = new CostingSettingDetails();
                _ocostingsetting = _icostingsetting.GetCostingSettingDetails().Result;
                List<UserDetails> _userDetails = _icostingsetting.GetUserDetailsList().Result;
                List<UserRightModel> _UserRightModel = new List<UserRightModel>();
                UserRightModel _oneUser;
                bool user_found = false;

                if (_ocostingsetting == null)
                {
                    for (var i = 0; i < _userDetails.Count; i++)
                    {
                        _oneUser = new UserRightModel();
                        _oneUser.UserId = _userDetails[i].UserId;
                        _oneUser.UserName = _userDetails[i].UserName;
                        _oneUser.LoginName = _userDetails[i].LoginName;
                        _oneUser.Selected = false;
                        lock (_UserRightModel)
                        {
                            _UserRightModel.Add(_oneUser);
                        }
                    }
                    _ocostingsmodel = new CostingSettingModel();
                    _ocostingsmodel.CostingSettingId = 0;
                    _ocostingsmodel.SISChk = false;
                    _ocostingsmodel.SensitiveInformationStatus = 0;
                    _ocostingsmodel.UserRightModel = _UserRightModel;
                }
                else
                {
                    string users = _ocostingsetting.Users;
                    // Split users separated by a comma followed by space
                    String[] userList = users.Split(',');
                    for (var i = 0; i < _userDetails.Count; i++)
                    {
                        _oneUser = new UserRightModel();
                        _oneUser.UserId = _userDetails[i].UserId;
                        _oneUser.UserName = _userDetails[i].UserName;
                        _oneUser.LoginName = _userDetails[i].LoginName;
                        _oneUser.Selected = false;
                        foreach (var onrow in userList)
                        {
                            if (onrow == _userDetails[i].UserId.ToString())
                            {
                                _oneUser.Selected = true;
                            }
                        }
                        lock (_UserRightModel)
                        {
                            _UserRightModel.Add(_oneUser);
                        }
                    }
                    _ocostingsmodel.CostingSettingId = _ocostingsetting.CostingSettingID;
                    if (_ocostingsetting.SensitiveInformationStatus == 1)
                        _ocostingsmodel.SISChk = true;
                    else
                        _ocostingsmodel.SISChk = false;

                    _UserRightModel = _UserRightModel.OrderByDescending(x => x.Selected).ToList();
                    _ocostingsmodel.UserRightModel = _UserRightModel;
                }
                return View(_ocostingsmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateCostingSetting " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateCostingSetting(CostingSettingModel _ocostingsmodel)
        {
            try
            {
                string result;
                string str = "";

                if (ModelState.IsValid)
                {
                    _ocostingsetting = new CostingSettingDetails();
                    if (_ocostingsmodel.SISChk == true)
                        _ocostingsetting.SensitiveInformationStatus = 1;
                    else
                        _ocostingsetting.SensitiveInformationStatus = 0;

                    for (int i = 0; i < _ocostingsmodel.UserRightModel.Count; i++)
                    {
                        if (_ocostingsmodel.UserRightModel[i].Selected == true)
                            if (str == "")
                                str = _ocostingsmodel.UserRightModel[i].UserId.ToString();
                            else
                                str = str + "," + _ocostingsmodel.UserRightModel[i].UserId;

                    }
                    _ocostingsetting.Users = str;
                    if (_ocostingsmodel.CostingSettingId != 0)
                    {
                        _ocostingsetting.CostingSettingID = _ocostingsmodel.CostingSettingId;
                        _ocostingsetting.EntryDate = DateTime.Now.Date;
                        _ocostingsetting.UserId = HttpContext.Session.GetInt32("userid").Value;
                        result = _icostingsetting.Put(_ocostingsetting).Result;
                        ModelState.Clear();
                    }
                    else
                    {
                        _ocostingsetting.CostingSettingID = 1;
                        _ocostingsetting.EntryDate = DateTime.Now.Date;
                        _ocostingsetting.UserId = HttpContext.Session.GetInt32("userid").Value;
                        result = _icostingsetting.Post(_ocostingsetting).Result;
                    }
                    ModelState.Clear();
                    return Ok(result);

                }
                else
                {
                    return BadRequest("1");
                }
            }
            catch (Exception ex)
            {
                return Json("CreateCostingSetting " + ex.Message);
            }
        }
    }
}
