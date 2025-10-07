using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.ProductCategory.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;
namespace ERP.Web.Areas.ProductCategory.Controllers
{
    [AuthLogin]
    [Area("ProductCategory")]
    public class ProductCategoryController : Controller
    {
        ProductCategoryDetails _Productcat = new ProductCategoryDetails();
        ProductCategoryModel _productCatModel = new ProductCategoryModel();
        IHostingEnvironment _env;
        IProductCategoryContract _cc;

        public ProductCategoryController(IHostingEnvironment env, IProductCategoryContract Productc)
        {
            _env = env;
            _cc = Productc;
        }

        public ActionResult CreateProductCategory()
        {
            try
            {
                _productCatModel = new ProductCategoryModel();
                _productCatModel.EditMode = false;
                _productCatModel.PositionList = Helper.ConvertObjectToSelectList(_cc.GetPositionList().Result);
                _productCatModel.PDFCatelogStatusList = Helper.FillDropDownList_YesNoWithValue();
                _productCatModel.ActiveList = Helper.FillDropDownList_YesNoWithValue();
                _productCatModel.ShowInMeneList = Helper.FillDropDownList_YesNoWithValue();
                return View(_productCatModel);
            }
            catch (Exception ex)
            {
                return Json("CreateProductCategory " + ex.Message);
            }
        }

        public ActionResult ProductCategoryList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ProductCategoryList " + ex.Message);
            }
        }

        public ActionResult ProductCategoryList_Partial(String search)
        {
            try
            {
                return PartialView("_ProductCategoryList", _cc.GetProductCategoryList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ProductCategoryList_Partial " + ex.Message);
            }
        }


        [HttpPost]
        public async Task<IActionResult> CreateProductCategory(ProductCategoryModel PCM, IFormFile file, IFormFile file1, IFormFile file2)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _cc.CheckDuplicate(PCM.ProductCategoryName).Result;
                    ProductCategoryDetails pcd = new ProductCategoryDetails();
                    if (duplicate == 0)
                    {
                        pcd.ProductCategoryID = _cc.GetNewProductCategoryId().Result;
                        pcd.BackgroundImagePath = PCM.BackgroundImagePath;
                        if (file != null)  //for category background image
                        {
                            var webRoot = _env.WebRootPath;
                            string catbgimagefilename = file.FileName;
                            int pos = file.FileName.LastIndexOf(".");
                            catbgimagefilename = file.FileName.Substring(0, pos);
                            catbgimagefilename = file.FileName.Replace(catbgimagefilename, pcd.ProductCategoryID.ToString());
                            var uploads = Path.Combine("uploads/catbgimage/", catbgimagefilename);
                            var path = Path.Combine(_env.WebRootPath, uploads);
                            using (var fileStream = new FileStream(path, FileMode.Create))
                            {
                                await file.CopyToAsync(fileStream);
                            }
                            pcd.BackgroundImagePath = uploads;
                        }
                        else
                        {
                            pcd.BackgroundImagePath = @"uploads/catbgimage/catbgimage.jpg";
                        }
                        if (file1 != null) //for category image
                        {
                            var webRoot = _env.WebRootPath;
                            string catimagefilename = file1.FileName;
                            int pos = file1.FileName.LastIndexOf(".");
                            catimagefilename = file1.FileName.Substring(0, pos);
                            catimagefilename = file1.FileName.Replace(catimagefilename, pcd.ProductCategoryID.ToString());

                            var uploads = Path.Combine("uploads/catimage/", catimagefilename);
                            var path = Path.Combine(_env.WebRootPath, uploads);
                            using (var fileStream = new FileStream(path, FileMode.Create))
                            {
                                await file1.CopyToAsync(fileStream);
                            }
                            pcd.CategoryImagePath = uploads;
                        }
                        else
                        {
                            pcd.CategoryImagePath = @"uploads/catimage/catimage.jpg";
                        }

                        if (file2 != null) //for pdf catelog
                        {
                            var webRoot = _env.WebRootPath;
                            string catpdffilename = file2.FileName;
                            int pos = file2.FileName.LastIndexOf(".");
                            catpdffilename = file2.FileName.Substring(0, pos);
                            catpdffilename = file2.FileName.Replace(catpdffilename, pcd.ProductCategoryID.ToString());
                            var uploads = Path.Combine("uploads/catpdf/", catpdffilename);
                            var path = Path.Combine(_env.WebRootPath, uploads);
                            using (var fileStream = new FileStream(path, FileMode.Create))
                            {
                                await file2.CopyToAsync(fileStream);
                            }
                            pcd.PDFCatelogPath = uploads;
                        }
                        else
                        {
                            pcd.PDFCatelogPath = "-";

                        }
                        //pcd.ProductCategoryID = _cc.GetNewProductCategoryId().Result;
                        pcd.ProductCategoryName = PCM.ProductCategoryName;

                        pcd.ProductShortCode = PCM.ProductShortCode;
                        pcd.ProductStartWith = 0;
                        pcd.Description = PCM.Description;
                        pcd.SessionYear = Helper.Create_Session();
                        pcd.UserID = HttpContext.Session.GetInt32("userid").Value;
                        pcd.BuyerId = 0;
                        pcd.Position = PCM.Position;
                        pcd.PDFCatelogStatus = PCM.PDFCatelogStatus;
                        pcd.Active = PCM.Active;
                        pcd.ShowInMenu = PCM.ShowInMenu;
                        pcd.Online_Transfer = 0;
                        pcd.IsPromotionalItem = PCM.IsPromotionalItem;
                        string result = _cc.Post(pcd).Result;
                    }
                    //else
                    //{
                    //  return BadRequest("1");
                    //}
                    ModelState.Clear();
                    //return Ok("Record Save");
                    return RedirectToAction("CreateProductCategory");
                }
                return View(PCM);
            }
            catch (Exception ex)
            {
                return Json("CreateProductCategory " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditProductCategory(ProductCategoryModel PCM, IFormFile file, IFormFile file1, IFormFile file2)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ProductCategoryDetails pcd = new ProductCategoryDetails();
                    pcd.BackgroundImagePath = PCM.BackgroundImagePath;
                    pcd.ProductCategoryID = PCM.ProductCategoryID;
                    if (file != null)  //for category background image
                    {
                        var webRoot = _env.WebRootPath;
                        string catbgimagefilename = file.FileName;
                        int pos = file.FileName.LastIndexOf(".");
                        catbgimagefilename = file.FileName.Substring(0, pos);
                        catbgimagefilename = file.FileName.Replace(catbgimagefilename, pcd.ProductCategoryID.ToString());
                        var uploads = Path.Combine("uploads/catbgimage", catbgimagefilename);
                        var path = Path.Combine(_env.WebRootPath, uploads);
                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }
                        pcd.BackgroundImagePath = uploads;
                    }
                    else
                    {
                        pcd.BackgroundImagePath = PCM.BackgroundImagePath;
                    }
                    if (file1 != null) //for category image
                    {
                        var webRoot = _env.WebRootPath;
                        string catimagefilename = file1.FileName;
                        int pos = file1.FileName.LastIndexOf(".");
                        catimagefilename = file1.FileName.Substring(0, pos);
                        catimagefilename = file1.FileName.Replace(catimagefilename, pcd.ProductCategoryID.ToString());
                        var uploads = Path.Combine("uploads/catimage", catimagefilename);
                        var path = Path.Combine(_env.WebRootPath, uploads);
                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await file1.CopyToAsync(fileStream);
                        }
                        pcd.CategoryImagePath = uploads;
                    }
                    else
                    {
                        pcd.CategoryImagePath = PCM.CategoryImagePath;
                    }

                    if (file2 != null) //for pdf catelog
                    {
                        var webRoot = _env.WebRootPath;
                        string catpdffilename = file2.FileName;
                        int pos = file2.FileName.LastIndexOf(".");
                        catpdffilename = file2.FileName.Substring(0, pos);
                        catpdffilename = file2.FileName.Replace(catpdffilename, pcd.ProductCategoryID.ToString());
                        var uploads = Path.Combine("uploads/catpdf", catpdffilename);
                        var path = Path.Combine(_env.WebRootPath, uploads);
                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await file2.CopyToAsync(fileStream);
                        }
                        pcd.PDFCatelogPath = uploads;
                    }
                    else
                    {
                        pcd.PDFCatelogPath = PCM.PDFCatelogPath;

                    }

                    pcd.ProductCategoryName = PCM.ProductCategoryName;
                    pcd.ProductShortCode = PCM.ProductShortCode;
                    pcd.ProductStartWith = 0;
                    pcd.Description = PCM.Description;
                    pcd.Position = PCM.Position;
                    pcd.PDFCatelogStatus = PCM.PDFCatelogStatus;
                    pcd.Active = PCM.Active;
                    pcd.ShowInMenu = PCM.ShowInMenu;
                    pcd.Online_Transfer = 0;
                    pcd.IsPromotionalItem = PCM.IsPromotionalItem;
                    string result = _cc.Put(pcd).Result;
                    ModelState.Clear();
                    return RedirectToAction("ProductCategoryList");
                }
                // ModelState.Clear();
                return RedirectToAction("ProductCategoryList");
            }
            catch (Exception ex)
            {
                return Json("EditProductCategory " + ex.Message);
            }
        }

        public ActionResult EditProductCategory(int id)
        {
            try
            {
                ProductCategoryModel PCM = new ProductCategoryModel();
                _Productcat = new ProductCategoryDetails();
                _Productcat = _cc.Get(id).Result;
                PCM.PositionList = Helper.ConvertObjectToSelectList(_cc.GetModifyPositionList().Result);
                PCM.PDFCatelogStatusList = Helper.FillDropDownList_YesNoWithValue();
                PCM.ActiveList = Helper.FillDropDownList_YesNoWithValue();
                PCM.ShowInMeneList = Helper.FillDropDownList_YesNoWithValue();

                PCM.Position = _Productcat.Position;
                PCM.PDFCatelogStatus = _Productcat.PDFCatelogStatus;
                PCM.Active = _Productcat.Active;
                PCM.ShowInMenu = _Productcat.ShowInMenu;
                PCM.ProductCategoryID = _Productcat.ProductCategoryID;
                PCM.ProductCategoryName = _Productcat.ProductCategoryName;
                PCM.ProductShortCode = _Productcat.ProductShortCode;
                PCM.Description = _Productcat.Description;
                PCM.BackgroundImagePath = _Productcat.BackgroundImagePath;
                PCM.CategoryImagePath = _Productcat.CategoryImagePath;
                PCM.PDFCatelogPath = _Productcat.PDFCatelogPath;
                PCM.IsPromotionalItem = _Productcat.IsPromotionalItem;
                return View(PCM);
            }
            catch (Exception ex)
            {
                return Json("EditProductCategory " + ex.Message);
            }
        }

        public ActionResult DeleteProductCategory(int id)
        {
            try
            {
                _cc.Delete(id);
                return RedirectToAction("ProductCategoryList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProductCategory " + ex.Message);
            }
        }

    }
}
