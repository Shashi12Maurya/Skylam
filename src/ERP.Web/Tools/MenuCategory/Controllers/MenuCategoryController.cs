using System;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using System.Collections.Generic;
using Microsoft.AspNetCore.Routing;
using System.Linq;
using ERP.Business;
using System.Drawing;

namespace ERP.Web.Areas.MenuCategory.Controllers
{
    [AuthLogin]
    [Area("MenuCategory")]
    public class MenuCategoryController : Controller
    {
        MenuCategoryDetails _MenuCategory_Details = new MenuCategoryDetails();
        IHostingEnvironment _env;
        IMenuCategoryContract _iMenuCategory_Details;

        public MenuCategoryController(IHostingEnvironment env, IMenuCategoryContract un)
        {
            _env = env;
            _iMenuCategory_Details = un;
        }

        public ActionResult MenuCategoryList()
        {
            try
            {
                return View();
                //return Json("Hello Unit");
            }
            catch (Exception ex)
            {
                return Json("MenuCategoryList " + ex.Message);
            }
        }

        public ActionResult MenuCategoryList_Partial(string search)
        {
            List<MenuCategoryDetails> _lstMenuCategory_Details = new List<MenuCategoryDetails>();
            try
            {
                _lstMenuCategory_Details = _iMenuCategory_Details.GetMenuCategoryList(search).Result;
            }
            catch (Exception ex)
            {
                //return Json("UnitList_Partial " + ex.Message);
            }
            return PartialView("_MenuCategoryList", _lstMenuCategory_Details);
        }

        public ActionResult CreateMenuCategory()
        {
            try
            {
                _MenuCategory_Details = new MenuCategoryDetails();
                return View(_MenuCategory_Details);
            }
            catch (Exception ex)
            {
                return Json("CreateMenuCategory " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateMenuCategory(MenuCategoryDetails _cdetailsObj)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iMenuCategory_Details.CheckDuplicate(_cdetailsObj.MenuCategoryName).Result;
                    if (duplicate == 0)
                    {
                        _cdetailsObj.MenuCategoryID = _iMenuCategory_Details.GetNewMenuCategoryId().Result;
                        string result = _iMenuCategory_Details.Post(_cdetailsObj).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }

                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(_cdetailsObj);
            }
            catch (Exception ex)
            {
                return Json("CreateMenuCategory " + ex.Message);
            }
        }

        public ActionResult DeleteMenuCategory(int id)
        {
            try
            {
                _iMenuCategory_Details.Delete(id);
                return RedirectToAction("MenuCategoryList");
            }
            catch (Exception ex)
            {
                return Json("DeleteMenuCategory" + ex.Message);
            }
        }

        public ActionResult EditMenuCategory(int id)
        {
            try
            {
             
                _MenuCategory_Details = new MenuCategoryDetails();
                _MenuCategory_Details = _iMenuCategory_Details.Get(id).Result;
           
                return View(_MenuCategory_Details);
            }
            catch (Exception ex)
            {
                return Json("EditMenuCategory " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditMenuCategory")]
        public IActionResult EditUnit(MenuCategoryDetails _cdetailsObj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iMenuCategory_Details.Put(_cdetailsObj).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_cdetailsObj);
            }
            catch (Exception ex)
            {
                return Json("EditMenuCategory " + ex.Message);
            }
        }
    }
}
