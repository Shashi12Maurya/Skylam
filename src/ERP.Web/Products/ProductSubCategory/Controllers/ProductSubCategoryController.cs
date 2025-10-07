using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.ProductSubCategory.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ERP.Web.Areas.ProductSubCategory.Controllers
{
    [AuthLogin]
    [Area("ProductSubCategory")]
    public class ProductSubCategoryController : Controller
    {
        ProductSubCategoryModel _subcatmodel = new ProductSubCategoryModel();
        IHostingEnvironment _env;
        IProductSubCategoryContract _iProSubCat;

        public ProductSubCategoryController(IHostingEnvironment env, IProductSubCategoryContract rmc)
        {
            _env = env;
            _iProSubCat = rmc;
        }


        public ActionResult MCreateProductSubCategory()
        {
            try
            {
                ViewData["msg"] = TempData["msg"];
                _subcatmodel = new ProductSubCategoryModel();
                _subcatmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_iProSubCat.ProductCategoryList().Result);
                return View(_subcatmodel);
            }
            catch (Exception ex)
            {
                return Json("MCreateProductSubCategory " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> MCreateProductSubCategory(ProductSubCategoryModel PSC, IFormFile file)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ProductSubCategoryDetails _subcate = new ProductSubCategoryDetails();
                    int duplicate = 0;
                    duplicate = _iProSubCat.CheckDuplicate(PSC.ProductSubCategoryName).Result;
                    if (duplicate == 0)
                    {
                        _subcate.ProductSubCategoryID = _iProSubCat.GetNewProductSubCategoryId().Result;
                        if (file != null)
                        {
                            var webRoot = _env.WebRootPath;
                            string filename = file.FileName;
                            int pos = file.FileName.LastIndexOf(".");
                            filename = file.FileName.Substring(0, pos);
                            filename = file.FileName.Replace(filename, _subcate.ProductSubCategoryID.ToString());
                            var uploads = Path.Combine("uploads/subcatimage/", filename);
                            var path = Path.Combine(_env.WebRootPath, uploads);
                            using (var fileStream = new FileStream(path, FileMode.Create))
                            {
                                await file.CopyToAsync(fileStream);
                            }
                            _subcate.SubCatImagePath = uploads;
                        }
                        else
                        {
                            _subcate.SubCatImagePath = @"uploads/subcatbgimage/subcatbgimage.jpg";
                        }

                        //_subcate.ProductCategoryID = Psc.ProductCategoryID;
                        _subcate.Description = PSC.Description;
                        _subcate.SessionYear = Helper.Create_Session();
                        _subcate.UserID = HttpContext.Session.GetInt32("userid").Value;
                        _subcate.ProductSubCategoryName = PSC.ProductSubCategoryName;
                        _subcate.ProductShortCode = PSC.ProductShortCode;
                        _subcate.ProductStartWith = 0;// Psc.ProductStartWith;
                        _subcate.Belongto = PSC.Belongto;
                        _subcate.CatLevel = 2;//Psc.CatLevel;
                        _subcate.Online_Transfer = 0;
                        _subcate.QRPrefix = PSC.QRPrefix;
                        _subcate.CouponValue = PSC.CouponValue;
                        string result = _iProSubCat.MPost(_subcate).Result;
                        ModelState.Clear();
                        TempData["msg"] = "Record Save";
                        //return Ok(result);
                        return RedirectToAction("MCreateProductSubCategory", "ProductSubCategory");
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(PSC);
            }
            catch (Exception ex)
            {
                return Json("MCreateProductSubCategory " + ex.Message);
            }
        }

        public ActionResult MProductSubCategoryList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("MProductSubCategoryList " + ex.Message);
            }
        }

        public ActionResult MProductSubCategoryList_Partial(String search)
        {
            try
            {
                return PartialView("_MProductSubCategoryList", _iProSubCat.GetProductSubCategoryList(search).Result);

            }
            catch (Exception ex)
            {
                return Json("MProductSubCategoryList_Partial " + ex.Message);
            }
        }

        public ActionResult MEditProductSubCategory(int id)
        {
            try
            {
                ProductSubCategoryDetails _subcate = new ProductSubCategoryDetails();
                _subcate = _iProSubCat.Get(id).Result;
                _subcatmodel = new ProductSubCategoryModel();
                _subcatmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_iProSubCat.GetMultiLevelSubCat().Result);
                _subcatmodel.ProductSubCategoryID = _subcate.ProductSubCategoryID;
                _subcatmodel.ProductCategoryID = _subcate.ProductCategoryID;
                _subcatmodel.Belongto = _subcate.Belongto;
                _subcatmodel.ProductSubCategoryName = _subcate.ProductSubCategoryName;
                _subcatmodel.Description = _subcate.Description;
                _subcatmodel.ProductShortCode = _subcate.ProductShortCode;
                _subcatmodel.ProductStartWith = _subcate.ProductStartWith;
                _subcatmodel.SubCatImagePath = _subcate.SubCatImagePath;
                _subcatmodel.QRPrefix = _subcate.QRPrefix;
                _subcatmodel.CouponValue = _subcate.CouponValue;
                return View(_subcatmodel);
            }
            catch (Exception ex)
            {
                return Json("MEditProductSubCategory " + ex.Message);
            }
        }

        [HttpPost, ActionName("Edit")]
        public async Task<IActionResult> Edit(ProductSubCategoryModel PSC, IFormFile file)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ProductSubCategoryDetails _subcate = new ProductSubCategoryDetails();
                    _subcate.Belongto = PSC.Belongto;
                    _subcate.ProductSubCategoryID = PSC.ProductSubCategoryID;
                    _subcate.Description = PSC.Description;
                    _subcate.ProductSubCategoryName = PSC.ProductSubCategoryName;
                    _subcate.ProductShortCode = PSC.ProductShortCode;
                    _subcate.ProductStartWith = 0;// rmc.ProductStartWith;
                    _subcate.ProductCategoryID = PSC.ProductCategoryID;
                    _subcate.CatLevel = PSC.CatLevel;
                    _subcate.Online_Transfer = 0;
                    //add archi
                    _subcate.DispatchWithQR = PSC.DispatchWithQR;
                    _subcate.QRPrefix = PSC.QRPrefix;

                    if (file != null)
                    {
                        var webRoot = _env.WebRootPath;
                        string filename = file.FileName;
                        int pos = file.FileName.LastIndexOf(".");
                        filename = file.FileName.Substring(0, pos);
                        filename = file.FileName.Replace(filename, _subcate.ProductSubCategoryID.ToString());
                        var uploads = Path.Combine("uploads/subcatimage/", filename);
                        var path = Path.Combine(_env.WebRootPath, uploads);
                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }
                        _subcate.SubCatImagePath = uploads;
                    }
                    else
                    {
                        _subcate.SubCatImagePath = PSC.SubCatImagePath;
                    }
                    _subcate.CouponValue = PSC.CouponValue;
                    string result = _iProSubCat.Put(_subcate).Result;
                    ModelState.Clear();
                    return RedirectToAction("List", "ProductSubCategory");
                }
                return View(PSC);
            }
            catch (Exception ex)
            {
                return Json("ZEditProductSubCategory " + ex.Message);
            }
        }
        public ActionResult Create()
        {
            try
            {
                ViewData["msg"] = TempData["msg"];
                _subcatmodel = new ProductSubCategoryModel();
                _subcatmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_iProSubCat.ProductCategoryList().Result);
                return View(_subcatmodel);
            }
            catch (Exception ex)
            {
                return Json("Create " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductSubCategoryModel PSC, IFormFile file)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ProductSubCategoryDetails _subcate = new ProductSubCategoryDetails();
                    int duplicate = 0;
                    duplicate = _iProSubCat.CheckDuplicate(PSC.ProductSubCategoryName).Result;
                    if (duplicate == 0)
                    {
                        _subcate.ProductSubCategoryID = _iProSubCat.GetNewProductSubCategoryId().Result;
                        if (file != null)
                        {
                            var webRoot = _env.WebRootPath;
                            string filename = file.FileName;
                            int pos = file.FileName.LastIndexOf(".");
                            filename = file.FileName.Substring(0, pos);
                            filename = file.FileName.Replace(filename, _subcate.ProductSubCategoryID.ToString());
                            var uploads = Path.Combine("uploads/subcatimage/", filename);
                            var path = Path.Combine(_env.WebRootPath, uploads);
                            using (var fileStream = new FileStream(path, FileMode.Create))
                            {
                                await file.CopyToAsync(fileStream);
                            }
                            _subcate.SubCatImagePath = uploads;
                        }
                        else
                        {
                            _subcate.SubCatImagePath = @"uploads/subcatbgimage/subcatbgimage.jpg";
                        }

                        _subcate.ProductCategoryID = PSC.Belongto;
                        _subcate.Description = PSC.Description;
                        _subcate.SessionYear = Helper.Create_Session();
                        _subcate.UserID = HttpContext.Session.GetInt32("userid").Value;
                        _subcate.ProductSubCategoryName = PSC.ProductSubCategoryName;
                        _subcate.ProductShortCode = PSC.ProductShortCode;
                        _subcate.ProductStartWith = 0;// Psc.ProductStartWith;
                        _subcate.Belongto = PSC.Belongto;
                        _subcate.CatLevel = 2;//Psc.CatLevel;
                        _subcate.Online_Transfer = 0;
                        //add archi
                        _subcate.DispatchWithQR = PSC.DispatchWithQR;
                        _subcate.QRPrefix = PSC.QRPrefix;
                        _subcate.CouponValue = PSC.CouponValue;
                        string result = _iProSubCat.Post(_subcate).Result;
                        ModelState.Clear();
                        TempData["msg"] = "Record Save";
                        return RedirectToAction("Create", "ProductSubCategory");
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(PSC);
            }
            catch (Exception ex)
            {
                return Json("ZCreateProductSubCategory " + ex.Message);
            }
        }
        public ActionResult Edit(int id)
        {
            try
            {
                ProductSubCategoryDetails _subcate = new ProductSubCategoryDetails();
                _subcate = _iProSubCat.Get(id).Result;
                _subcatmodel = new ProductSubCategoryModel();
                _subcatmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_iProSubCat.ProductCategoryList().Result);
                _subcatmodel.ProductSubCategoryID = _subcate.ProductSubCategoryID;
                _subcatmodel.ProductCategoryID = _subcate.ProductCategoryID;
                _subcatmodel.Belongto = _subcate.Belongto;
                _subcatmodel.ProductSubCategoryName = _subcate.ProductSubCategoryName;
                _subcatmodel.Description = _subcate.Description;
                _subcatmodel.ProductShortCode = _subcate.ProductShortCode;
                _subcatmodel.ProductStartWith = _subcate.ProductStartWith;
                _subcatmodel.SubCatImagePath = _subcate.SubCatImagePath;
                //add archi
                _subcatmodel.DispatchWithQR = _subcate.DispatchWithQR;
                _subcatmodel.QRPrefix = _subcate.QRPrefix;
                _subcatmodel.CouponValue = _subcate.CouponValue;
                return View(_subcatmodel);
            }
            catch (Exception ex)
            {
                return Json("Edit " + ex.Message);
            }
        }



        public ActionResult List()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("List " + ex.Message);
            }
        }

        public ActionResult List_Partial(String search)
        {
            try
            {
                return PartialView("_List", _iProSubCat.GetProductSubCategoryList(search).Result);

            }
            catch (Exception ex)
            {
                return Json("List_Partial " + ex.Message);
            }
        }


        public ActionResult DeleteProductSubCategory(int id)
        {
            try
            {
                _iProSubCat.Delete(id);
                return RedirectToAction("MProductSubCategoryList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProductSubCategory " + ex.Message);
            }
        }
        public JsonResult GetProductCategoryList()
        {
            try
            {
                return Json(_iProSubCat.ProductCategoryList().Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductCategoryList " + ex.Message);
            }
        }

    }
}
