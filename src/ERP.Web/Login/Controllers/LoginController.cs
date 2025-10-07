using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;

namespace ERP.Web.Controllers
{
    public class LoginController : Controller
    {
        UserDetails _user = new UserDetails();
        IHostingEnvironment _env;
        IUserContract _iuser;
        //IDBBackup _ibackup;
        private IConfiguration Configuration;
        // public LoginController(IHostingEnvironment env, IUserContract usr, IDBBackup ibackup, IConfiguration _configuration)
        public LoginController(IHostingEnvironment env, IUserContract usr, IConfiguration _configuration)
        {
            _env = env;
            _iuser = usr;
            Configuration = _configuration;
        }

        public ActionResult Login()
        {
            try
            {
                ViewData["error"] = TempData["info"];
                if (HttpContext.Session.GetInt32("userid") > 0)
                {
                    return RedirectToAction("Index", "Home", new { area = "Home" });
                }
                return View("Login");
            }
            catch (Exception ex)
            {
                return Json("Login " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult Login(UserDetails USR)
        {
            try
            {
                LoginModel _oLoginModel = _iuser.Login(USR).Result;
                if (_oLoginModel.statuscode == 200)
                {
                    HttpContext.Session.SetInt32("usertypeid", _oLoginModel.oViewUserDetails.UserTypeId);
                    HttpContext.Session.SetInt32("userid", _oLoginModel.oViewUserDetails.UserId);
                    HttpContext.Session.SetString("username", _oLoginModel.oViewUserDetails.UserName);

                    HttpContext.Session.SetInt32("allowbackdate", _oLoginModel.oViewUserDetails.AllowBackDate);
                    HttpContext.Session.SetInt32("allowedit", _oLoginModel.oViewUserDetails.AllowEdit);
                    HttpContext.Session.SetInt32("allowdel", _oLoginModel.oViewUserDetails.AllowDel);
                    HttpContext.Session.SetInt32("allowcancel", _oLoginModel.oViewUserDetails.AllowCancel);

                    string CRUrl = Configuration.GetValue<string>("WebApplicationSettings:CRUrl");
                    HttpContext.Session.SetString("crurl", CRUrl);

                    AuthStaticClass.AuthString = _oLoginModel.auth;
                    HttpContext.Session.SetInt32("RequireIPValidation", _oLoginModel.RequireIPValidation);
                    if (_oLoginModel.oViewUserDetails.UserTypeId == 6)
                    {
                        return RedirectToAction("SuperAdminDashBoard", "SuperAdminDashBoard", new { area = "SuperAdminDashBoard" });
                    }
                    //return RedirectToAction("Index", "Home", new { area = "Home" });
                    return RedirectToAction("DashBoard", "UserDashBoard", new { area = "UserDashBoard" });

                }
                else
                {
                    TempData["info"] = _oLoginModel.message;
                    return RedirectToAction("Login", "Login");
                }
            }
            catch (Exception ex)
            {
                return Json("Login " + ex.Message);
            }
        }

        public ActionResult LogOut()
        {
            try
            {
                int? UserId = HttpContext.Session.GetInt32("userid");

                if (UserId.HasValue && UserId > 0)
                {
                    LoginLogDetails _oLoginLogDetails = new LoginLogDetails
                    {
                        LogOutStatus = 1,
                        LogOutDate = DateTime.Now,
                        UserId = UserId.Value
                    };
                    string loginLogoutResult = _iuser.Logout(_oLoginLogDetails).Result;
                }

                HttpContext.Session.Clear();
                HttpContext.Session.Remove("userid");
                HttpContext.Response.Cookies.Delete(".AspNetCore.Session"); // Remove session cookie

                // Ensure logout sync across all tabs

                string loginUrl = $"{Request.PathBase}/Login/Login";

                string script = $@"
                            <script>
                                localStorage.setItem('forceLogout', 'true');
                                // Delay ensures the 'storage' event fires in other tabs
                                setTimeout(function() {{
                                    window.location.href = '{loginUrl}';
                                }}, 100);
                            </script>";

                return Content(script, "text/html");

                //string loginUrl = $"{Request.PathBase}/Login/Login";
                //return Content($"<script>localStorage.setItem('forceLogout', 'true'); window.location.href = '{loginUrl}';</script>", "text/html");
                //return RedirectToAction("Login", "Login", new { area = "Login" });
            }
            catch (Exception ex)
            {
                return Json("LogOut " + ex.Message);
            }
        }







        //public ActionResult LogOut()
        //{
        //    try
        //    {
        //        LoginLogDetails _oLoginLogDetails = new LoginLogDetails();
        //        int UserId = Convert.ToInt32(HttpContext.Session.GetInt32("userid"));
        //        _oLoginLogDetails.LogOutStatus = 1;
        //        _oLoginLogDetails.LogOutDate = DateTime.Now;
        //        _oLoginLogDetails.UserId = UserId;
        //        string loginLogoutResult = _iuser.Logout(_oLoginLogDetails).Result;

        //        HttpContext.Session.Clear(); // Clear backend session

        //        HttpContext.Session.SetInt32("usertypeid", 0);
        //        HttpContext.Session.SetInt32("userid", 0);
        //        HttpContext.Session.SetString("username", "-");

        //        HttpContext.Session.SetInt32("allowedit", 0);
        //        HttpContext.Session.SetInt32("allowdel", 0);
        //        HttpContext.Session.SetInt32("allowcancel", 0);
        //        HttpContext.Session.SetInt32("allowbackdate", 0);

        //        HttpContext.Session.SetInt32("RequireIPValidation", 0);

        //        return RedirectToAction("Login", "Login");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("LogOut " + ex.Message);
        //    }
        //}
    }
}
