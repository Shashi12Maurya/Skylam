using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Business.Store;
using ERP.Domain.Entities;
//using ERP.Web.Areas.Component.Models;
using ERP.Web.Areas.Issue.Models;
using ERP.Web.Areas.Product.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.Product.Controllers
{
    [AuthLogin]
    [Area("Product")]
    public class ProductController : Controller
    {
        ProductModel _productmodel = new ProductModel();
        IHostingEnvironment _env;
        IProductContract _iproduct;
        IProductSubCategoryContract _isubcat;

        public ProductController(IHostingEnvironment env, IProductContract product, IProductSubCategoryContract subcat)
        {
            _env = env;
            _iproduct = product;
            _isubcat = subcat;
        }

        public ActionResult ProductList()
        {
            try
            {
                _productmodel = new ProductModel();
                _productmodel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetProCategoryList().Result);
                _productmodel.FitemSubCategoryList = Helper.ConvertObjectToSelectList(_isubcat.GetMultiLevelSubCat().Result);
                _productmodel.PartyList = Helper.ConvertObjectToSelectList(_iproduct.GetBuyerCodeList().Result);
                _productmodel.ProductTypeList = Helper.ConvertObjectToSelectList(_iproduct.TypeList().Result);
                //_productmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductCodeList().Result);
                _productmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductList(0).Result);
                _productmodel.CreateDateFrom = DateTime.Now.Date;
                _productmodel.CreateDateTo = DateTime.Now.Date;
                _productmodel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetProCategoryList().Result);
                _productmodel.FitemSubCategoryList = Helper.FillDropDownList_Empty();
                _productmodel.BrandList = Helper.ConvertObjectToSelectList(_iproduct.GetBrandList().Result);
                _productmodel.ThicknessList = Helper.ConvertObjectToSelectList(_iproduct.GetThicknessList().Result);
                _productmodel.ProductStatusList = Helper.ConvertObjectToSelectList(_iproduct.GetProductStatusList().Result);                
                _productmodel.FinishsList = Helper.ConvertObjectToSelectList(_iproduct.GetFinishList().Result);
                _productmodel.ItemCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetItemCodeList().Result);
                _productmodel.ColorList = Helper.ConvertObjectToSelectList(_iproduct.GetColorList().Result);
                _productmodel.RawMaterialList = Helper.ConvertObjectToSelectList(_iproduct.GetRawMaterialList().Result);
                _productmodel.ProductPerineumList = Helper.ConvertObjectToSelectList(_iproduct.GetPerineumList().Result);
                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(ProductSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iproduct.LoadData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(new { recordsFiltered = 0, recordsTotal = 0, data = "" });
                //return Json("ProductList_Partial " + ex.Message);
            }
        }

        //public ActionResult ProductList_Partial(ProductSearch ps)
        //{
        //    try
        //    {
        //        var data = _iproduct.ProductList(ps).Result;
        //        return PartialView("_ProductList", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("ProductList_Partial " + ex.Message);
        //    }
        //}

        public ActionResult ProductListForAll()
        {
            try
            {
                _productmodel = new ProductModel();

                _productmodel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetProCategoryList().Result);
                _productmodel.FitemSubCategoryList = Helper.ConvertObjectToSelectList(_isubcat.GetMultiLevelSubCat().Result);
                _productmodel.PartyList = Helper.ConvertObjectToSelectList(_iproduct.GetBuyerCodeList().Result);
                _productmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductList(0).Result);

                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("ProductListForAll " + ex.Message);
            }
        }

        public ActionResult ProductListForAll_Partial(ProductSearch ps)
        {
            try
            {
                var data = _iproduct.ProductList(ps).Result;
                return PartialView("_ProductListForAll", data);
            }
            catch (Exception ex)
            {
                return Json("ProductListForAll_Partial " + ex.Message);
            }
        }

        public JsonResult GetProCategoryIdByBuyerCode(string val)
        {
            try
            {
                return Json(_iproduct.GetProCategoryIdByBuyerCode(val).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProCategoryIdByBuyerCode " + ex.Message);
            }
        }

        public JsonResult RawMaterialSCatList(long rmcatid)
        {
            try
            {
                return Json(_iproduct.RawMaterialSCatList(rmcatid).Result);
            }
            catch (Exception ex)
            {
                return Json("RawMaterialSCatList " + ex.Message);
            }
        }

        public JsonResult RawMaterialList(long rmscatid)
        {
            try
            {
                return Json(_iproduct.RawMaterialList(rmscatid).Result);
            }
            catch (Exception ex)
            {
                return Json("RawMaterialList " + ex.Message);
            }
        }

        [HttpGet]
        public JsonResult GetProSubCategoryList(long catid)
        {
            try
            {
                return Json(_iproduct.GetMultiLevelSubCat(catid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProSubCategoryList " + ex.Message);
            }
        }

        [HttpGet]
        public JsonResult GetIssuedByList(int Partyid)
        {
            try
            {
                return Json(_iproduct.GetIssuedByList(Partyid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetIssuedByList " + ex.Message);
            }
        }

        public JsonResult GetProductImagePath(int fitemid)
        {
            try
            {
                return Json(_iproduct.GetProductImagePath(fitemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductImagePath " + ex.Message);
            }
        }

        public ActionResult _ProductImage(int fitemid)
        {
            try
            {
                string ImagePath = _iproduct.GetProductImagePath(fitemid).Result;
                ViewProductShow _oViewProductShow = new ViewProductShow();
                _oViewProductShow.PhotoPath = ImagePath;
                return PartialView("_ProductImage", _oViewProductShow);
            }
            catch (Exception ex)
            {
                return Json("_ProductImage " + ex.Message);
            }
        }

        public JsonResult GetRMList(long rmscatid)
        {
            try
            {
                return Json(_iproduct.GetRMList(rmscatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMList " + ex.Message);
            }
        }

        public JsonResult GetNumericItemCode(long pcatid, long pscatid)
        {
            try
            {
                return Json(_iproduct.GetNumericItemCode(pcatid, pscatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetNumericItemCode " + ex.Message);
            }
        }

        public JsonResult GetCheckBarcode(string checkbarcode)
        {
            try
            {
                return Json(_iproduct.CheckBarcode(checkbarcode).Result);
            }
            catch (Exception ex)
            {
                return Json("GetCheckBarcode " + ex.Message);
            }
        }

        public JsonResult CheckProductCode(string Code, long FitemId, long BuyerId)
        {
            try
            {
                return Json(_iproduct.CheckProductCode(Code, FitemId, BuyerId).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckProductCode " + ex.Message);
            }
        }

        public ActionResult CreateProduct()
        {
            try
            {
                _productmodel = new ProductModel();
                _productmodel.PartyList = Helper.ConvertObjectToSelectList(_iproduct.GetBuyerCodeList().Result);
                _productmodel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetProCategoryList().Result);
                _productmodel.FitemSubCategoryList = Helper.FillDropDownList_Empty();
                _productmodel.ProductTypeList = Helper.ConvertObjectToSelectList(_iproduct.TypeList().Result);
                _productmodel.IssuedByList = Helper.FillDropDownList_Empty();
                _productmodel.ColorList = Helper.ConvertObjectToSelectList(_iproduct.GetColorList().Result);
                _productmodel.FinishsList = Helper.ConvertObjectToSelectList(_iproduct.GetFinishList().Result);
                _productmodel.DesignerList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetDesignerList().Result);
                _productmodel.GroupList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetGroupList().Result);
                _productmodel.ProductSizeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductSizeList().Result);
                _productmodel.StickerList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetStickerList().Result);
                _productmodel.TrimmimgList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetTrimmingList().Result);
                _productmodel.BackingList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetbackingList().Result);
                _productmodel.LinningList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetLiningList().Result);
                _productmodel.LinningColorList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetLiningColorList().Result);
                _productmodel.CarelabelsList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetCareLabelList().Result);
                _productmodel.EmbossmentList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetEmbossmentList().Result);
                _productmodel.WaxList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetWaxList().Result);
                _productmodel.WashList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetWashList().Result);
                _productmodel.QualityList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetQualityList().Result);
                _productmodel.HandtagList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetHangtagsList().Result);
                _productmodel.StitchingList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetStitchingList().Result);
                _productmodel.LabelsList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetLabelList().Result);
                _productmodel.StyleList = Helper.ConvertObjectToSelectList(_iproduct.GetStyleList().Result);
                _productmodel.RMList = Helper.FillDropDownList_Empty();

                _productmodel.SoleList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetSoleList().Result);
                _productmodel.ZipperList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetZipperList().Result);

                //_productmodel.Paper1List = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetPaperList().Result);
                //_productmodel.Paper2List = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetPaperList().Result);
                //_productmodel.Color2List = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetColorList().Result);
                //_productmodel.PrintList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetPrintList().Result);
                //_productmodel.ThicknessList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetThicknessDetails().Result);
                _productmodel.PRDWidthList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetWidthDetails().Result);
                _productmodel.ConstructionList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetConstructionList().Result);
                _productmodel.GenderList = Helper.ConvertObjectToSelectList(_iproduct.GetGenderList().Result);
                _productmodel.HeelList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetHeelList().Result);

                _productmodel.IsActiveList = Helper.FillDropDownList_YesNoWithValue();
                _productmodel.IsOpenForAllList = Helper.FillDropDownList_YesNoWithValue();
                _productmodel.UnitList = Helper.ConvertObjectToSelectList(_iproduct.GetUnitList().Result);

                _productmodel.MaterialForList = Helper.FillDropDownList_MaterialForList();
                _productmodel.Party_Date = DateTime.Now.Date;
                _productmodel.Created_Date = DateTime.Now;
                _productmodel.Item_Weight = 0;
                _productmodel.Description = "-";
                _productmodel.PhotoPath = "uploads/productphotos/productphoto.jpg";
                _productmodel.HSNList = Helper.ConvertObjectToSelectList(_iproduct.GetHSNList().Result);
                _productmodel.BrandList = Helper.ConvertObjectToSelectList(_iproduct.GetBrandList().Result);
                _productmodel.ProductStatusList = Helper.ConvertObjectToSelectList(_iproduct.GetProductStatusList().Result);
                _productmodel.ThicknessList = Helper.ConvertObjectToSelectList(_iproduct.GetThicknessList().Result);
                _productmodel.TissueOrBarrierList = Helper.ConvertObjectToSelectList(_iproduct.GetTissueOrBarrierList().Result);
                _productmodel.RangeList = Helper.ConvertObjectToSelectList(_iproduct.GetRangeList().Result);
                _productmodel.RCList = Helper.ConvertObjectToSelectList(_iproduct.GetRCList().Result);
                _productmodel.TissueOrBarrierId = 1;
                _productmodel.RangeId = 1;
                _productmodel.RCId = 1;
                _productmodel.RawMaterialList = Helper.ConvertObjectToSelectList(_iproduct.GetRawMaterialList().Result);
                _productmodel.ProductPerineumList = Helper.ConvertObjectToSelectList(_iproduct.GetPerineumList().Result);
                _productmodel.ProductPremiumTypeId = 2;
                //---------Product Multiple Size--------------
                List<ProductSizeDetails> _listsizedetails = _iproduct.GetMultiSizeList().Result;
                List<ProductMultipleSizeModel> _listpmulsizemodel = new List<ProductMultipleSizeModel>();
                ProductMultipleSizeModel _pmulsizemodel;
                for (var i = 0; i < _listsizedetails.Count; i++)
                {
                    _pmulsizemodel = new ProductMultipleSizeModel();
                    _pmulsizemodel.SizeId = _listsizedetails[i].ProductSizeId;
                    _pmulsizemodel.SizeName = _listsizedetails[i].ProductSizeName;
                    _pmulsizemodel.Selected = false;
                    _listpmulsizemodel.Add(_pmulsizemodel);
                }
                _productmodel.ProductMultipleSizeModel = _listpmulsizemodel;
                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateProduct " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductModel _productmodel, IFormFile file)
        {
            try
            {
                //if (ModelState.IsValid)
                //{
                    ProductDetails product = new ProductDetails();

                    if (_productmodel.FItem_Id == 0)
                        product.FitemId = _iproduct.GetNewProductId().Result;
                    else
                        product.FitemId = _productmodel.FItem_Id;

                    product.PhotoPath = _productmodel.PhotoPath;

                    if (file != null)
                    {
                        var webRoot = _env.WebRootPath;
                        //var uploads = Path.Combine(_env.WebRootPath, "uploads/rmphotos");
                        string productfilename = file.FileName;
                        int pos = file.FileName.LastIndexOf(".");
                        productfilename = file.FileName.Substring(0, pos);
                        productfilename = file.FileName.Replace(productfilename, product.FitemId.ToString());
                        var uploads = Path.Combine("uploads/productphotos/", productfilename);
                        var path = Path.Combine(_env.WebRootPath, uploads);
                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }
                        product.PhotoPath = uploads;
                    }
                    else
                    {
                        product.PhotoPath = "uploads/productphotos/productphoto.jpg";
                    }
                    product.UnitId = _productmodel.Uid;
                    product.Name = _productmodel.Name;
                    product.Code = _productmodel.Code;
                    product.MasterBelongTo = Convert.ToInt32(_productmodel.FItemCategory_ID);
                    product.BelongTo = Convert.ToInt32(_productmodel.FItemSubCategory_ID);
                    product.ItOrCat = 1;
                    product.Description = "-";//_productmodel.Description;
                    product.ItemWeight = _productmodel.Item_Weight;
                    product.HSNId = _productmodel.HSNId;
                    product.MRP = _productmodel.MRP;
                    product.Minlevel = _productmodel.Minlevel;
                    product.Quantity = "-";  //_productmodel.Quantity;
                    product.UpdatedBy = "-";//_productmodel.Updated_By;
                    product.CreatedDate = DateTime.Now;//_productmodel.Created_Date;
                    product.PartyDate = DateTime.Now;//_productmodel.Party_Date;
                    product.TypeOfSample = "-";//_productmodel.TypeOfSample;
                    product.SessionYear = Helper.Create_Session();
                    product.UserId = HttpContext.Session.GetInt32("userid").Value;
                    product.OrderNo = "-";//_productmodel.Order_No;

                    product.Customer = "-";
                    product.CreatedBy = "-";//_productmodel.Created_By;
                    product.Finish = _productmodel.Finish;
                    product.Color = _productmodel.Color;
                    product.Designer = "_";//_productmodel.Designer;
                    product.GroupName = "-";  //_productmodel.Group_Name;
                    product.SizeId = _productmodel.Size_Id;
                    product.Size = "NA"; //_productmodel.Size;
                    product.Sticker = "-";//_productmodel.Sticker;
                    product.Trimming = "-";  //_productmodel.Trimming;
                    product.Backing = "-";  //_productmodel.Backing;
                    product.Lining = "-";//_productmodel.Lining;
                    product.LiningColour = "-";  //_productmodel.Lining_Colour;
                    product.Labels = "-";  //_productmodel.Labels;
                    product.CareLabels = "-";//_productmodel.Care_Labels;
                    product.Embossment = "-";//_productmodel.Embossment;
                    product.Wax = "-";//_productmodel.Wax;
                    product.Wash = "-";  //_productmodel.Wash;
                    product.Quality = "-";//_productmodel.Quality;
                    product.Hangtags = "-";//_productmodel.Hangtags;
                    product.Stitching = "-";//_productmodel.Stitching;

                    product.NumericItemCode = _productmodel.NumericItemCode;
                    product.Suffix = "-";// _productmodel.Suffix;
                    product.CodeAlias = "-";// _productmodel.CodeAlias;
                    product.PartyCode = "-";// _productmodel.PartyCode;
                    product.Barcode = "-";// _productmodel.Barcode;
                    product.Logo = "-";//_productmodel.Logo;
                    product.Price = 0;//_productmodel.Price;
                    product.StyleId = 0;//_productmodel.StyleId;
                    product.RitemId = 0;//_productmodel.RitemId;
                    product.ProductTypeId = 1;// _productmodel.ProductTypeId;

                    product.ShortName = _productmodel.ShortName;
                    product.StartWith = 0;
                    product.SubCode = "-";
                    product.ItemCode = "-";
                    product.UpdatedDate = DateTime.Now;//_productmodel.Created_Date;
                    product.Supplier = "-";
                    product.SupplierContact = "-";
                    product.CustomerContact = "-";
                    product.ReqDelivery = DateTime.Now;//_productmodel.Created_Date;
                    product.DeliveryDate = DateTime.Now;//_productmodel.Created_Date;
                    product.Office = "-";
                    product.Unit = "-";// _productmodel.Unit;
                    product.DesignDesc = "-";
                    product.ColorDesc = "-";
                    product.Sketch = "-";
                    product.Note = "-";
                    product.OtherAttachment = "-";
                    product.FinishStatus = 0;
                    product.ProductionTime = 0.0;
                    product.Length = "-";
                    product.Width = "-";
                    product.Height = "-";
                    product.ManDays = 0.0;
                    product.ActualDispatchDate = DateTime.Now.Date;
                    product.MessageStatus = "-";
                    product.Treatment = 0;
                    product.TreatmentName = "-";
                    product.ItemInvoiceName = "-";
                    product.ItemInvoiceCode = "-";
                    product.ByRefrence = "-";
                    product.SizeGroupId = 0;
                    product.SoleName = "_";//_productmodel.SoleName;
                    product.ZipperName = "_";//_productmodel.ZipperName;
                    product.BuyerId = 1;
                    product.IsActive = 1;// _productmodel.IsActive;
                    product.IsOpenForAll = 0;//_productmodel.IsOpenForAll;
                    product.Online_Transfer = 0;

                    product.Paper1 = "-"; // _productmodel.Paper1;
                    product.Paper2 = "-"; //_productmodel.Paper2;
                    product.Color2 = "-"; //_productmodel.Color2;
                    product.Print = "-"; //_productmodel.Print;
                    product.Thickness = "-"; //_productmodel.Thickness;

                    product.Fabric1 = "-"; //_productmodel.Fabric1;
                    product.Fabric2 = "-"; //_productmodel.Fabric2;
                    product.BrandId = _productmodel.BrandId;
                    product.ProductStatusId = _productmodel.ProductStatusId;
                    product.FinishId = _productmodel.FinishId;
                    product.MaxLevel = _productmodel.MaxLevel;
                    product.ThicknessId = _productmodel.ThicknessId;
                    product.TissueOrBarrierId = _productmodel.TissueOrBarrierId;
                    product.RangeId = _productmodel.RangeId;
                    product.RCId = _productmodel.RCId;
                    if (_productmodel.PRDWidth == null) { product.PRDWidth = "-"; }
                    else { product.PRDWidth = _productmodel.PRDWidth; }
                    if (_productmodel.ConstrnName == null) { product.Connstruction = "-"; }
                    else { product.Connstruction = _productmodel.ConstrnName; }

                    product.GenderId = 0;// _productmodel.GenderId;
                    if (_productmodel.HeelName == null) { product.Heel = "-"; }
                    else { product.Heel = _productmodel.HeelName; }
                    product.GSM = "-"; //_productmodel.GSM;

                    product.IsSizeRun = 0;//_productmodel.IsSizeRun;
                    product.Finish = "NA";
                    product.ItemCode = _productmodel.MasterCode;
                    product.RitemId = _productmodel.RItem_ID;
                    product.ProductPremiumTypeId = _productmodel.ProductPremiumTypeId;
                    product.ProductTypeId = 1;
                    //---------Product Multiple Size--------------
                    //List < ProductMultipleSize > _listpmulsize = new List<ProductMultipleSize>();
                    //ProductMultipleSize _pmulsize;
                    //
                    //for (int i = 0; i < _productmodel.ProductMultipleSizeModel.Count; i++)
                    //{
                    //    if (_productmodel.ProductMultipleSizeModel[i].Selected == true)
                    //    {
                    //        _pmulsize = new ProductMultipleSize();
                    //        _pmulsize.ProductMultipleSizeId = ProductMultipleSizeId;
                    //        _pmulsize.FitemId = product.FitemId;
                    //        _pmulsize.SizeId = _productmodel.ProductMultipleSizeModel[i].SizeId;
                    //        _pmulsize.SizePrice = _productmodel.ProductMultipleSizeModel[i].SizePrice;
                    //        _pmulsize.SizeBarcode = _productmodel.ProductMultipleSizeModel[i].SizeBarcode;
                    //        _pmulsize.SizePartyCode = _productmodel.ProductMultipleSizeModel[i].SizePartyCode;
                    //        _pmulsize.SizeMRP = 0;// _productmodel.ProductMultipleSizeModel[i].SizeMRP;
                    //        _pmulsize.SizeDiscription = "-";//_productmodel.ProductMultipleSizeModel[i].SizeDiscription;
                    //        ProductMultipleSizeId++;
                    //        _listpmulsize.Add(_pmulsize);
                    //    }
                    //}

                    //List<ProductMultipleSize> _listpmulsize = new List<ProductMultipleSize>();
                    //ProductMultipleSize _pmulsize = new ProductMultipleSize();
                    //long ProductMultipleSizeId = _iproduct.GetNewProductMultipleSizeId().Result;
                    //_pmulsize.ProductMultipleSizeId = ProductMultipleSizeId;
                    //_pmulsize.FitemId = product.FitemId;
                    //_pmulsize.SizeId = product.SizeId;
                    //_pmulsize.SizePrice = 0;//_productmodel.ProductMultipleSizeModel[i].SizePrice;
                    //_pmulsize.SizeBarcode = "-"; //_productmodel.ProductMultipleSizeModel[i].SizeBarcode;
                    //_pmulsize.SizePartyCode = "-";// _productmodel.ProductMultipleSizeModel[i].SizePartyCode;
                    //_pmulsize.SizeMRP = 0;// _productmodel.ProductMultipleSizeModel[i].SizeMRP;
                    //_pmulsize.SizeDiscription = "-";//_productmodel.ProductMultipleSizeModel[i].SizeDiscription;
                    //_listpmulsize.Add(_pmulsize);
                    //product.ProductMultipleSize = _listpmulsize;

                    string result = _iproduct.Post(product).Result;
                    ModelState.Clear();
                    //return Ok("Record Save");
                    //return RedirectToAction("CreateProduct");
                    return Json(result);
                //}
                //return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateProduct " + ex.Message);
            }
        }

        public ActionResult EditProduct(int id)
        {
            try
            {
                _productmodel = new ProductModel(); //RMM
                //ProductDetails product = new ProductDetails(); //entity _RawMaterial
                //product = _iproduct.Get(id).Result;

                ViewProductForList viewproductforlist = new ViewProductForList();
                viewproductforlist = _iproduct.ViewProduct(id).Result;
                //add archi
                _productmodel.ShortName = viewproductforlist.ShortName;
                _productmodel.BrandId = viewproductforlist.BrandId;
                _productmodel.ProductStatusId = viewproductforlist.ProductStatusId;
                _productmodel.Uid = viewproductforlist.UnitId;
                _productmodel.HSNId = viewproductforlist.HSNId;
                _productmodel.MRP = viewproductforlist.MRP;
                _productmodel.Minlevel = viewproductforlist.Minlevel;
                _productmodel.FItem_Id = id;
                _productmodel.FItemCategory_ID = viewproductforlist.ProductCategoryID;      //product.MasterBelongTo;
                _productmodel.FItemSubCategory_ID = viewproductforlist.ProductSubCategoryID; //product.BelongTo;
                _productmodel.Code = viewproductforlist.Code;
                _productmodel.Name = viewproductforlist.Name;
                //_productmodel.Customer = viewproductshow.Customer;
                //_productmodel.Created_By = viewproductshow.CreatedBy;

                //_productmodel.Description = viewproductshow.Description;
                _productmodel.Item_Weight = viewproductforlist.ItemWeight;
                //_productmodel.Quantity = viewproductshow.Quantity;
                //_productmodel.Updated_By = viewproductshow.UpdatedBy;
                //_productmodel.Created_Date = Convert.ToDateTime(viewproductshow.CreatedDate);
                //_productmodel.Party_Date = Convert.ToDateTime(viewproductshow.PartyDate);
                //_productmodel.TypeOfSample = viewproductshow.TypeOfSample;
                //_productmodel.Order_No = viewproductshow.OrderNo;

                //_productmodel.Finish = viewproductshow.Finish;
                _productmodel.Color = viewproductforlist.Color;
                //_productmodel.Designer = viewproductshow.Designer;
                //_productmodel.Group_Name = viewproductshow.GroupName;
                _productmodel.Size_Id = viewproductforlist.SizeId;
                //_productmodel.Sticker = viewproductshow.Sticker;
                //_productmodel.Trimming = viewproductshow.Trimming;
                //_productmodel.Backing = viewproductshow.Backing;
                //_productmodel.Lining = viewproductshow.Lining;
                //_productmodel.Lining_Colour = viewproductshow.LiningColour;
                //_productmodel.Labels = viewproductshow.Labels;
                //_productmodel.Care_Labels = viewproductshow.CareLabels;
                //_productmodel.Embossment = viewproductshow.Embossment;
                //_productmodel.Wax = viewproductshow.Wax;
                //_productmodel.Wash = viewproductshow.Wash;
                //_productmodel.Quality = viewproductshow.Quality;
                //_productmodel.Hangtags = viewproductshow.Hangtags;
                //_productmodel.Stitching = viewproductshow.Stitching;

                _productmodel.NumericItemCode = viewproductforlist.NumericItemCode;
                //_productmodel.Suffix = viewproductshow.Suffix;
                _productmodel.CodeAlias = viewproductforlist.CodeAlias;
                _productmodel.PartyCode = viewproductforlist.PartyCode;
                _productmodel.Barcode = viewproductforlist.Barcode;
                //_productmodel.Logo = viewproductshow.Logo;
                //_productmodel.Price = viewproductshow.Price;
                //_productmodel.StyleId = viewproductshow.StyleId;
                //_productmodel.RMSCatId = viewproductshow.SubCategoryID;
                //_productmodel.RitemId = viewproductshow.RitemId;
                _productmodel.ProductTypeId = viewproductforlist.ProductTypeId;
                _productmodel.MaxLevel = viewproductforlist.MaxLevel;

                //_productmodel.SoleName = viewproductshow.SoleName;
                //_productmodel.ZipperName = viewproductshow.ZipperName;
                _productmodel.BuyerId = 1;
                _productmodel.IsActive = 1;// viewproductshow.IsActive;
                                           // _productmodel.IsOpenForAll = viewproductshow.IsOpenForAll;
                _productmodel.FinishId = viewproductforlist.FinishId;
                _productmodel.MasterCode = viewproductforlist.ItemCode;
                _productmodel.TissueOrBarrierId = viewproductforlist.TissueOrBarrierId;
                _productmodel.RangeId = viewproductforlist.RangeId;
                _productmodel.RCId = viewproductforlist.RCId;
                //_productmodel.Paper1 = viewproductshow.Paper1;
                //_productmodel.Paper2 = viewproductshow.Paper2;
                //_productmodel.Color2 = viewproductshow.Color2;
                //_productmodel.Print = viewproductshow.Print;
                //_productmodel.Thickness = viewproductshow.Thickness;

                //_productmodel.Fabric1 = viewproductshow.Fabric1;
                //_productmodel.Fabric2 = viewproductshow.Fabric2;
                //_productmodel.PRDWidth = viewproductshow.PRDWidth;
                //_productmodel.ConstrnName = viewproductshow.Connstruction;
                //_productmodel.GenderId = viewproductshow.GenderId;
                //_productmodel.HeelName = viewproductshow.Heel;

                _productmodel.ProductTypeList = Helper.ConvertObjectToSelectList(_iproduct.TypeList().Result);
                _productmodel.PartyList = Helper.ConvertObjectToSelectList(_iproduct.GetBuyerCodeList().Result);
                _productmodel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetProCategoryList().Result);
                _productmodel.FitemSubCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetMultiLevelSubCat(Convert.ToInt32(viewproductforlist.ProductCategoryID)).Result);
                //  _productmodel.IssuedByList = Helper.ConvertObjectToSelectList(_iproduct.GetIssuedByList(Convert.ToInt32(viewproductshow.BuyerId)).Result);
                _productmodel.ColorList = Helper.ConvertObjectToSelectList(_iproduct.GetColorList().Result);
                _productmodel.FinishsList = Helper.ConvertObjectToSelectList(_iproduct.GetFinishList().Result);
                //_productmodel.DesignerList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetDesignerList().Result);
                //_productmodel.GroupList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetGroupList().Result);
                _productmodel.ProductSizeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductSizeList().Result);
                _productmodel.HSNList = Helper.ConvertObjectToSelectList(_iproduct.GetHSNList().Result);
                //_productmodel.StickerList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetStickerList().Result);
                //_productmodel.TrimmimgList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetTrimmingList().Result);
                //_productmodel.BackingList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetbackingList().Result);
                //_productmodel.LinningList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetLiningList().Result);
                //_productmodel.LinningColorList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetLiningColorList().Result);
                //_productmodel.CarelabelsList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetCareLabelList().Result);
                //_productmodel.EmbossmentList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetEmbossmentList().Result);
                //_productmodel.WaxList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetWaxList().Result);
                //_productmodel.WashList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetWashList().Result);
                //_productmodel.QualityList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetQualityList().Result);
                //_productmodel.HandtagList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetHangtagsList().Result);
                //_productmodel.StitchingList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetStitchingList().Result);
                //_productmodel.LabelsList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetLabelList().Result);
                //_productmodel.SoleList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetSoleList().Result);
                //_productmodel.ZipperList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetZipperList().Result);
                // _productmodel.StyleList = Helper.ConvertObjectToSelectList(_iproduct.GetStyleList().Result);
                // _productmodel.RMList = Helper.ConvertObjectToSelectList(_iproduct.GetRMList(viewproductshow.SubCategoryID).Result);

                //_productmodel.Paper1List = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetPaperList().Result);
                //_productmodel.Paper2List = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetPaperList().Result);
                //_productmodel.Color2List = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetColorList().Result);
                //_productmodel.PrintList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetPrintList().Result);
                //_productmodel.ThicknessList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetThicknessDetails().Result);
                //_productmodel.PRDWidthList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetWidthDetails().Result);
                //_productmodel.ConstructionList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetConstructionList().Result);
                //_productmodel.GenderList = Helper.ConvertObjectToSelectList(_iproduct.GetGenderList().Result);
                //_productmodel.HeelList = Helper.ConvertObjectToSelectList_WithText(_iproduct.GetHeelList().Result);

                _productmodel.UnitList = Helper.ConvertObjectToSelectList(_iproduct.GetUnitList().Result);
                _productmodel.BrandList = Helper.ConvertObjectToSelectList(_iproduct.GetBrandList().Result);
                _productmodel.ProductStatusList = Helper.ConvertObjectToSelectList(_iproduct.GetProductStatusList().Result);

                _productmodel.ThicknessId = viewproductforlist.ThicknessId;
                _productmodel.ThicknessList = Helper.ConvertObjectToSelectList(_iproduct.GetThicknessList().Result);
                _productmodel.TissueOrBarrierList = Helper.ConvertObjectToSelectList(_iproduct.GetTissueOrBarrierList().Result);
                _productmodel.RangeList = Helper.ConvertObjectToSelectList(_iproduct.GetRangeList().Result);
                _productmodel.RCList = Helper.ConvertObjectToSelectList(_iproduct.GetRCList().Result);

                //_productmodel.IsActiveList = Helper.FillDropDownList_YesNoWithValue();
                //_productmodel.IsOpenForAllList = Helper.FillDropDownList_YesNoWithValue();

                //_productmodel.MaterialForList = Helper.FillDropDownList_MaterialForList();
                // _productmodel.IsSizeRun = viewproductshow.IsSizeRun;
                _productmodel.RawMaterialList = Helper.ConvertObjectToSelectList(_iproduct.GetRawMaterialList().Result);
                _productmodel.ProductPerineumList = Helper.ConvertObjectToSelectList(_iproduct.GetPerineumList().Result);
                _productmodel.ProductPremiumTypeId = viewproductforlist.ProductPremiumTypeId;
                _productmodel.RItem_ID = viewproductforlist.RitemId;
                //--------Product Multiple Size---------
                //List<ProductMultipleSize> _listexistingpmulsize = _iproduct.GetProductMultiSizeRecord(id).Result;
                //List<ProductSizeDetails> _listsizedetails = _iproduct.GetMultiSizeList().Result;

                //List<ProductMultipleSizeModel> _listpmulsizemodel = new List<ProductMultipleSizeModel>();
                //ProductMultipleSizeModel _pmulsizemodel;
                //bool size_found = false;
                ////for (var i = 0; i < _listsizedetails.Count; i++)
                ////{
                ////    size_found = false;
                ////    _pmulsizemodel = new ProductMultipleSizeModel();
                ////    _pmulsizemodel.SizeId = _listsizedetails[i].ProductSizeId;
                ////    _pmulsizemodel.SizeName = _listsizedetails[i].ProductSizeName;
                ////    _pmulsizemodel.Selected = false;
                ////    _pmulsizemodel.SizePrice = 0;

                ////    //for (var j = 0; j < _listexistingpmulsize.Count; j++)
                ////    //{
                ////    //    //if (_listexistingpmulsize[j].SizeId == _listsizedetails[i].ProductSizeId)
                ////    //    //{
                ////    //    //    size_found = true;
                ////    //    //    _pmulsizemodel.Selected = true;
                ////    //    //    _pmulsizemodel.SizePrice = _listexistingpmulsize[j].SizePrice;
                ////    //    //    _pmulsizemodel.SizeBarcode = _listexistingpmulsize[j].SizeBarcode;
                ////    //    //    _pmulsizemodel.SizePartyCode = _listexistingpmulsize[j].SizePartyCode;
                ////    //    //    _pmulsizemodel.SizeMRP = _listexistingpmulsize[j].SizeMRP;
                ////    //    //    _pmulsizemodel.SizeDiscription = _listexistingpmulsize[j].SizeDiscription;
                ////    //    //    break;
                ////    //    //}
                ////    //}

                ////    //if (size_found)
                ////    //    _pmulsizemodel.Selected = true;

                ////    _listpmulsizemodel.Add(_pmulsizemodel);
                ////}
                //_listpmulsizemodel = _listpmulsizemodel.OrderByDescending(x => x.Selected).ToList();
                //_productmodel.ProductMultipleSizeModel = _listpmulsizemodel;


                _productmodel.PhotoPath = viewproductforlist.PhotoPath;
                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("EditProduct " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditProduct")]
        public async Task<IActionResult> EditProduct(ProductModel _productmodel, IFormFile file)
        {
            try
            {
                //if (ModelState.IsValid)
                //{
                    ProductDetails product = new ProductDetails();

                    product.FitemId = _productmodel.FItem_Id;
                    product.PhotoPath = _productmodel.PhotoPath;

                    if (file != null)
                    {
                        var webRoot = _env.WebRootPath;
                        //var uploads = Path.Combine(_env.WebRootPath, "uploads/rmphotos");
                        string productfilename = file.FileName;
                        int pos = file.FileName.LastIndexOf(".");
                        productfilename = file.FileName.Substring(0, pos);
                        productfilename = file.FileName.Replace(productfilename, product.FitemId.ToString());
                        var uploads = Path.Combine("uploads/productphotos/", productfilename);
                        var path = Path.Combine(_env.WebRootPath, uploads);
                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                            //file.SaveAs(path);
                        }
                        product.PhotoPath = uploads;
                    }
                    else
                    {
                        product.PhotoPath = _productmodel.PhotoPath;
                        //if (product.PhotoPath == null)
                        //{
                        //    product.PhotoPath = "uploads/productphotos/productphoto.jpg";
                        //}
                        //else
                        //{
                        //    product.PhotoPath = _productmodel.PhotoPath;
                        //}
                    }
                    //add archi
                    product.ShortName = _productmodel.ShortName;
                    product.UnitId = _productmodel.Uid;
                    product.HSNId = _productmodel.HSNId;
                    product.Minlevel = _productmodel.Minlevel;
                    product.MRP = _productmodel.MRP;
                    product.Code = _productmodel.Code;
                    product.MasterBelongTo = _productmodel.FItemCategory_ID;
                    product.BelongTo = _productmodel.FItemSubCategory_ID;
                    product.Name = _productmodel.Name;
                    product.ItOrCat = 1;

                    product.Description = "-";//_productmodel.Description;
                    product.ItemWeight = _productmodel.Item_Weight;
                    product.Quantity = "-";//_productmodel.Quantity;
                    product.UpdatedBy = "-";//_productmodel.Updated_By;
                    product.CreatedDate = DateTime.Now;//_productmodel.Created_Date;
                    product.PartyDate = DateTime.Now;//_productmodel.Party_Date;
                    product.TypeOfSample = "-";//_productmodel.TypeOfSample;
                                               //product.SessionYear = "2016-17";
                                               //product.UserId = 1;
                    product.OrderNo = "-";//_productmodel.Order_No;

                    product.Customer = "-";

                    product.CreatedBy = "-";//_productmodel.Created_By;
                    product.Finish = "-";//_productmodel.Finish;
                    product.Color = _productmodel.Color;
                    product.Designer = "-";//_productmodel.Designer;
                    product.GroupName = "-";//_productmodel.Group_Name;
                    product.SizeId = _productmodel.Size_Id;
                    product.Sticker = "-";//_productmodel.Sticker;
                    product.Trimming = "-";//_productmodel.Trimming;
                    product.Backing = "-";//_productmodel.Backing;
                    product.Lining = "-";//_productmodel.Lining;
                    product.LiningColour = "-";//_productmodel.Lining_Colour;
                    product.Labels = "-";//_productmodel.Labels;
                    product.CareLabels = "-";//_productmodel.Care_Labels;
                    product.Embossment = "-";//_productmodel.Embossment;
                    product.Wax = "-";//_productmodel.Wax;
                    product.Wash = "-";//_productmodel.Wash;
                    product.Quality = "-";//_productmodel.Quality;
                    product.Hangtags = "-";//_productmodel.Hangtags;
                    product.Stitching = "-";//_productmodel.Stitching;

                    product.NumericItemCode = _productmodel.NumericItemCode;
                    product.Suffix = "-";//_productmodel.Suffix;
                    product.CodeAlias = "-";// _productmodel.CodeAlias;
                    product.PartyCode = "-";// _productmodel.PartyCode;
                    product.Barcode = "-";// _productmodel.Barcode;
                    product.Logo = "-";//_productmodel.Logo;
                    product.Price = 0;//_productmodel.Price;
                    product.StyleId = 0;//_productmodel.StyleId;
                    product.RitemId = 0;//_productmodel.RitemId;
                    product.ProductTypeId = 1;// _productmodel.ProductTypeId;
                    product.SoleName = "-";//_productmodel.SoleName;
                    product.ZipperName = "-";//_productmodel.ZipperName;
                    product.Unit = _productmodel.Unit;
                    product.BuyerId = 1;

                    product.IsActive = 0;// _productmodel.IsActive;
                    product.IsOpenForAll = 0;//_productmodel.IsOpenForAll;

                    product.Online_Transfer = 0;
                    product.BrandId = _productmodel.BrandId;
                    product.ProductStatusId = _productmodel.ProductStatusId;
                    product.FinishId = _productmodel.FinishId;
                    product.MaxLevel = _productmodel.MaxLevel;
                    product.ThicknessId = _productmodel.ThicknessId;
                    product.ItemCode = _productmodel.MasterCode;
                    product.TissueOrBarrierId = _productmodel.TissueOrBarrierId;
                    product.RangeId = _productmodel.RangeId;
                    product.RCId = _productmodel.RCId;
                    //product.Paper1 = _productmodel.Paper1;
                    //product.Paper2 = _productmodel.Paper2; 
                    //product.Color2 = _productmodel.Color2;
                    //product.Print = _productmodel.Print; 
                    //product.Thickness = _productmodel.Thickness;

                    //product.Fabric1 = "-"; //_productmodel.Fabric1;
                    //product.Fabric2 = "-"; //_productmodel.Fabric2;
                    if (_productmodel.PRDWidth == null) { product.PRDWidth = "-"; }
                    else { product.PRDWidth = _productmodel.PRDWidth; }
                    if (_productmodel.ConstrnName == null) { product.Connstruction = "-"; }
                    else { product.Connstruction = _productmodel.ConstrnName; }

                    product.GenderId = 0;//_productmodel.GenderId;
                    if (_productmodel.HeelName == null) { product.Heel = "-"; }
                    else { product.Heel = _productmodel.HeelName; }

                    product.IsSizeRun = 0;//_productmodel.IsSizeRun;
                    product.ProductPremiumTypeId = _productmodel.ProductPremiumTypeId;
                    product.RitemId = _productmodel.RItem_ID;
                    //---------Product Multiple Size--------------
                    //List<ProductMultipleSize> _listpmulsize = new List<ProductMultipleSize>();
                    //ProductMultipleSize _pmulsize;
                    //long ProductMultipleSizeId = _iproduct.GetNewProductMultipleSizeId().Result;
                    //for (int i = 0; i < _productmodel.ProductMultipleSizeModel.Count; i++)
                    //{
                    //    if (_productmodel.ProductMultipleSizeModel[i].Selected == true)
                    //    {
                    //        _pmulsize = new ProductMultipleSize();
                    //        _pmulsize.ProductMultipleSizeId = ProductMultipleSizeId;
                    //        _pmulsize.FitemId = product.FitemId;
                    //        _pmulsize.SizeId = _productmodel.ProductMultipleSizeModel[i].SizeId;
                    //        _pmulsize.SizePrice = _productmodel.ProductMultipleSizeModel[i].SizePrice;
                    //        _pmulsize.SizeBarcode = _productmodel.ProductMultipleSizeModel[i].SizeBarcode;
                    //        _pmulsize.SizePartyCode = _productmodel.ProductMultipleSizeModel[i].SizePartyCode;
                    //        _pmulsize.SizeMRP = _productmodel.ProductMultipleSizeModel[i].SizeMRP;
                    //        _pmulsize.SizeDiscription = _productmodel.ProductMultipleSizeModel[i].SizeDiscription;
                    //        ProductMultipleSizeId++;
                    //        _listpmulsize.Add(_pmulsize);
                    //    }
                    //}
                    //product.ProductMultipleSize = _listpmulsize;
                    //List<ProductMultipleSize> _listpmulsize = new List<ProductMultipleSize>();
                    //ProductMultipleSize _pmulsize = new ProductMultipleSize();
                    //long ProductMultipleSizeId = _iproduct.GetNewProductMultipleSizeId().Result;
                    //_pmulsize.ProductMultipleSizeId = ProductMultipleSizeId;
                    //_pmulsize.FitemId = product.FitemId;
                    //_pmulsize.SizeId = product.SizeId;
                    //_pmulsize.SizePrice = 0;//_productmodel.ProductMultipleSizeModel[i].SizePrice;
                    //_pmulsize.SizeBarcode = "-"; //_productmodel.ProductMultipleSizeModel[i].SizeBarcode;
                    //_pmulsize.SizePartyCode = "-";// _productmodel.ProductMultipleSizeModel[i].SizePartyCode;
                    //_pmulsize.SizeMRP = 0;// _productmodel.ProductMultipleSizeModel[i].SizeMRP;
                    //_pmulsize.SizeDiscription = "-";//_productmodel.ProductMultipleSizeModel[i].SizeDiscription;
                    //_listpmulsize.Add(_pmulsize);
                    //product.ProductMultipleSize = _listpmulsize;
                    string result = _iproduct.Put(product).Result;
                    ModelState.Clear();
                    //return Ok("Record Edit.");
                    return RedirectToAction("ProductList");
                //}
                ////return View("_productmodel");
                //return RedirectToAction("ProductList");
            }
            catch (Exception ex)
            {
                return Json("EditProduct " + ex.Message);
            }
        }
        public ActionResult DeleteProduct(int id)
        {
            try
            {
                var userid=HttpContext.Session.GetInt32("userid").Value;
                var result=_iproduct.Delete(id,userid).Result;
                return Json(result);
                //return RedirectToAction("ProductList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProduct " + ex.Message);
            }
        }

        public JsonResult GetProductCodeList(long subcatId)
        {
            try
            {
                return Json(_iproduct.GetProductCodeList(subcatId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductCodeList " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult MoveProduct()
        {
            try
            {
                _productmodel = new ProductModel();
                _productmodel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetProCategoryList().Result);
                _productmodel.FitemSubCategoryList = Helper.FillDropDownList_Empty();
                _productmodel.ProductCodeList = Helper.FillDropDownList_Empty();
                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("MoveProduct " + ex.Message);
            }
        }

        [HttpPost, ActionName("MoveProduct")]
        public IActionResult MoveProduct(ProductModel _productmodel)
        {
            try
            {
                ProductDetails product = new ProductDetails();
                product.FitemId = _productmodel.FItem_Id;
                product.MasterBelongTo = Convert.ToInt32(_productmodel.FItemCategory_ID);
                product.BelongTo = Convert.ToInt32(_productmodel.FItemSubCategory_ID);
                string result = _iproduct.PutMoveProduct(product).Result;
                ModelState.Clear();
                return RedirectToAction("ProductList");
            }
            catch (Exception ex)
            {
                return Json("MoveProduct " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult Upload(long id)
        {
            try
            {
                List<ViewProductFile> _list = new List<ViewProductFile>();
                _list = _iproduct.GetProductFileRecord(id).Result;
                ProductDetails _prodetails = new ProductDetails();
                _prodetails = _iproduct.Get(Convert.ToInt32(id)).Result;
                ProductFileModel _productfilemodel;
                List<ProductFileModel> _listmodel = new List<ProductFileModel>();

                for (int i = 0; i < _list.Count; i++)
                {
                    _productfilemodel = new ProductFileModel();
                    _productfilemodel.ProductFileId = _list[i].ProductFileId;
                    _productfilemodel.FitemId = _list[i].FitemId;
                    _productfilemodel.FileLocation = _list[i].FileLocation;
                    _productfilemodel.FileName = _list[i].FileName;
                    _productfilemodel.UploadDate = _list[i].UploadDate;
                    _productfilemodel.IsPhoto = _list[i].IsPhoto;
                    _productfilemodel.DocumentTypeName = _list[i].DocumentTypeName;
                    _listmodel.Add(_productfilemodel);
                }

                ProductModel _productmodel = new ProductModel();
                _productmodel.FItemId = id;
                _productmodel.ProductFileModel = _listmodel;
                if (_prodetails != null)
                {
                    _productmodel.Code = _prodetails.Code;
                    _productmodel.Name = _prodetails.Name;
                }
                _productmodel.FileUploadMessage = null;
                _productmodel.DocumentTypeList = Helper.ConvertObjectToSelectList(_iproduct.ProductDocumentTypeList(id).Result);
                return PartialView("_UploadFiles", _productmodel);
            }
            catch (Exception ex)
            {
                return Json("upload document " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Upload(ProductModel _productm, IFormFile file)  //[FromBody]ProductModel _productm, ProductFileModel filem,
        {
            try
            {
                ProductFile _productfile = new ProductFile();
                _productfile.ProductFileId = _iproduct.GetNewId().Result;

                string filename = file.FileName;
                var Directory = Path.Combine(_env.WebRootPath, "uploads/productfile/" + _productm.FItemId);

                if (!System.IO.Directory.Exists(Directory))
                {
                    System.IO.Directory.CreateDirectory(Directory);
                }

                var FileLocation = Path.Combine("uploads/productfile/" + _productm.FItemId, filename);
                var UploadPath = Path.Combine(Directory, filename);
                using (var fileStream = new FileStream(UploadPath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
                _productfile.FitemId = _productm.FItemId;
                _productfile.FileLocation = FileLocation;
                _productfile.FileName = filename;
                _productfile.UploadDate = DateTime.Now.Date;
                _productfile.IsPhoto = 1;
                _productfile.UserId = HttpContext.Session.GetInt32("userid").Value;
                _productfile.SessionYear = Helper.Create_Session();
                _productfile.DocumentTypeId = _productm.DocumentTypeId;
                string result = _iproduct.PostProductFile(_productfile).Result;
                return RedirectToAction("Upload", "Product", new RouteValueDictionary(new { Id = _productm.FItemId }));

            }
            catch (Exception ex)
            {
                return Json("file attach " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult UploadPictures(long fitemid, int processid)
        {
            try
            {
                ViewProductProcessDetails _listproductprocess = new ViewProductProcessDetails();
                _listproductprocess = _iproduct.GetProductProcessDetails(fitemid, processid).Result;

                List<ViewProductProcessPictures> _list = new List<ViewProductProcessPictures>();
                _list = _iproduct.GetProductProcessPicsRecord(fitemid, processid).Result;

                ProductProcessPicturesModel _productprocesspicsmodel;
                List<ProductProcessPicturesModel> icollection = new List<ProductProcessPicturesModel>();
                for (int i = 0; i < _list.Count; i++)
                {
                    _productprocesspicsmodel = new ProductProcessPicturesModel();
                    _productprocesspicsmodel.Name = _list[i].Name;
                    _productprocesspicsmodel.Code = _list[i].Code;
                    _productprocesspicsmodel.ProductProcessPicturesId = _list[i].ProductProcessPicturesId;
                    _productprocesspicsmodel.FitemId = _list[i].FitemId;
                    _productprocesspicsmodel.ProcessId = _list[i].ProcessId;
                    _productprocesspicsmodel.FileLocation = _list[i].FileLocation;
                    _productprocesspicsmodel.FileName = _list[i].FileName;
                    _productprocesspicsmodel.UploadDate = _list[i].UploadDate;
                    icollection.Add(_productprocesspicsmodel);
                }

                ProductModel _productmodel = new ProductModel();
                _productmodel.FItemId = fitemid;
                _productmodel.ProcessId = processid;
                _productmodel.Code = _listproductprocess.Code;
                _productmodel.Name = _listproductprocess.Name;
                _productmodel.ProcessName = _listproductprocess.ProcessName;
                _productmodel.ProductProcessPicturesModel = icollection;
                _productmodel.PhotoPath = "uploads/productphotos/productphoto.jpg";

                return PartialView("_UploadPictures", _productmodel);
            }
            catch (Exception ex)
            {
                return Json("UploadPictures " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadPictures(List<IFormFile> files, ProductModel _productm)  //[FromBody]ProductModel _productm, ProductFileModel filem,
        {
            try
            {
                ProductProcessPictures _productprocesspics;
                List<ProductProcessPictures> icollection = new List<ProductProcessPictures>();
                long ProductProcessPicturesId = _iproduct.GetNewProductProcessPicturesId().Result;

                var Directory = Path.Combine(_env.WebRootPath, "uploads/productprocesspictures/" + _productm.FItemId);
                if (!System.IO.Directory.Exists(Directory))
                {
                    System.IO.Directory.CreateDirectory(Directory);
                    Directory = Path.Combine(Directory, _productm.ProcessId.ToString());
                    System.IO.Directory.CreateDirectory(Directory);
                }
                else
                {
                    Directory = Path.Combine(Directory, _productm.ProcessId.ToString());
                    if (!System.IO.Directory.Exists(Directory))
                    {
                        System.IO.Directory.CreateDirectory(Directory);
                    }
                }

                foreach (var item in files)
                {
                    string filename = item.FileName;
                    var FileLocation = Path.Combine("uploads/productprocesspictures/" + _productm.FItemId + "/" + _productm.ProcessId, filename);
                    var UploadPath = Path.Combine(Directory, filename);
                    using (var fileStream = new FileStream(UploadPath, FileMode.Create))
                    {
                        await item.CopyToAsync(fileStream);
                    }

                    _productprocesspics = new ProductProcessPictures();
                    _productprocesspics.ProductProcessPicturesId = ProductProcessPicturesId;
                    _productprocesspics.FitemId = _productm.FItemId;
                    _productprocesspics.ProcessId = _productm.ProcessId;
                    _productprocesspics.FileLocation = FileLocation;
                    _productprocesspics.FileName = filename;
                    _productprocesspics.UploadDate = DateTime.Now.Date;
                    _productprocesspics.EntryDate = DateTime.Now.Date;
                    _productprocesspics.SessionYear = Helper.Create_Session();
                    _productprocesspics.UserId = HttpContext.Session.GetInt32("userid").Value;
                    lock (icollection)
                    {
                        icollection.Add(_productprocesspics);
                    }
                    ProductProcessPicturesId++;
                }

                string result = _iproduct.PostProductProcessPictures(icollection).Result;
                return RedirectToAction("UploadPictures", "Product", new RouteValueDictionary(new { fitemid = _productm.FItemId, processid = _productm.ProcessId }));
            }
            catch (Exception ex)
            {
                return Json("UploadPictures Post " + ex.Message);
            }
        }

        public ActionResult DeletePictures(long productprocesspicturesid)
        {
            try
            {
                ProductProcessPictures _record = new ProductProcessPictures();
                _record = _iproduct.GetProductProcessPicsRecord(productprocesspicturesid).Result;

                var status = _iproduct.DeleteProductProcessPictures(productprocesspicturesid).Result;
                if (status == 1)
                {
                    var path = Path.Combine(_env.WebRootPath, _record.FileLocation);
                    System.IO.File.Delete(path);
                }
                return Json(status);
            }
            catch (Exception ex)
            {
                return Json("DeleteRMFile " + ex.Message);
            }
        }

        public ActionResult DeleteDocument(long id, long fitemid)
        {
            try
            {
                string filename = _iproduct.ProductFileName(id).Result;
                var status = _iproduct.DeleteDocument(id).Result;
                if (status == 1)
                {
                    var path = Path.Combine(_env.WebRootPath, filename);
                    System.IO.File.Delete(path);
                }
                return Json(status);
            }
            catch (Exception ex)
            {
                return Json("DeleteRMFile " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult SampleRM(long fitemid)
        {
            try
            {
                List<ViewSampleRM> _list = new List<ViewSampleRM>();
                _list = _iproduct.GetSampleRMRecord(fitemid).Result;

                SampleRMModel _samplemodel;
                List<SampleRMModel> _listsamplemodel = new List<SampleRMModel>();

                for (int i = 0; i < _list.Count; i++)
                {
                    _samplemodel = new SampleRMModel();
                    _samplemodel.FitemId = _list[i].FitemId;
                    _samplemodel.RitemId = _list[i].RitemId;
                    _samplemodel.RMCategory = _list[i].CategoryName;
                    _samplemodel.RMSubCategory = _list[i].SubCategoryName;
                    _samplemodel.RawMaterial = _list[i].Code + " " + _list[i].Name;
                    _listsamplemodel.Add(_samplemodel);
                }

                ProductModel _productmodel = new ProductModel();
                _productmodel.FItemId = fitemid;
                _productmodel.RawMaterialCatList = Helper.ConvertObjectToSelectList(_iproduct.RawMaterialCatList().Result);
                _productmodel.RawMaterialSCatList = Helper.FillDropDownList_Empty();
                _productmodel.RawMaterialList = Helper.FillDropDownList_Empty();
                _productmodel.SampleRMModel = _listsamplemodel;
                //_productmodel.FileUploadMessage = null;

                return PartialView("_SampleRM", _productmodel);
            }
            catch (Exception ex)
            {
                return Json("SampleRM " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SampleRM([FromBody] List<SampleRMModel> _listsamplermmodel)
        {
            try
            {
                List<SampleRM> _listsamplerm = new List<SampleRM>();

                SampleRM _samplerm;
                long SampleRMID = _iproduct.GetNewSampleRMId().Result;

                for (int i = 0; i < _listsamplermmodel.Count; i++)
                {
                    _samplerm = new SampleRM();
                    _samplerm.SampleRMId = SampleRMID;
                    _samplerm.FitemId = _listsamplermmodel[i].FitemId;
                    _samplerm.RitemId = _listsamplermmodel[i].RitemId;

                    _listsamplerm.Add(_samplerm);
                    SampleRMID++;
                }

                string result;
                result = _iproduct.PutSampleRM(_listsamplerm).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SampleRM " + ex.Message);
            }
        }

        public ActionResult ProductPrint(int id)
        {
            try
            {
                IEnumerable<ViewProductShow> data = _iproduct.GetProductForPrint(id).Result;
                string path = "";
                DataTable table = new DataTable();
                table.TableName = "ViewProductShow";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                //Image im;
                table.Columns.Add("photo", Type.GetType("System.Byte[]"));
                path = table.Rows[0]["PhotoPath"].ToString();
                var webRootInfo = _env.WebRootPath;
                var file = Path.Combine(webRootInfo, path);
                if (System.IO.File.Exists(file))
                {
                    FileInfo fInfo = new FileInfo(file);
                    long numBytes = fInfo.Length;
                    FileStream fStream = new FileStream(file, FileMode.Open, FileAccess.Read);
                    BinaryReader br = new BinaryReader(fStream);
                    table.Rows[0]["photo"] = br.ReadBytes((int)numBytes);
                }
                else
                {
                    table.Rows[0]["photo"] = null;
                }
                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewProductShow.xml"), XmlWriteMode.WriteSchema);
                //Sample RM Sub Report
                IEnumerable<ViewSampleRM> datachild = _iproduct.GetSampleRMPrint(id).Result;
                DataTable tablechild = new DataTable();
                tablechild.TableName = "ViewSampleRM";
                using (var reader = ObjectReader.Create(datachild))
                {
                    tablechild.Load(reader);
                }
                tablechild.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewSampleRM.xml"), XmlWriteMode.WriteSchema);
                ReportClass rptH = new ReportClass();
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/Product.rpt");
                rptH.Load();
                rptH.SetDataSource(table);
                rptH.Subreports[0].SetDataSource(tablechild);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("ProductPrint " + ex.Message);
            }
        }

        public ActionResult ProductDiePrint(int id)
        {
            try
            {
                IEnumerable<ViewDieFitemDetails> data = _iproduct.GetProductDiePrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewDieFitemDetails";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewDieFitemDetails.xml"), XmlWriteMode.WriteSchema);
                ReportClass rptH = new ReportClass();
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTProductDie.rpt");
                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("ProductDiePrint " + ex.Message);
            }
        }

        public ActionResult ProductWithoutPhotoList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ProductWithoutPhotoList " + ex.Message);
            }
        }

        public ActionResult ProductWithoutPhotoList_Partial()
        {
            try
            {
                _productmodel = new ProductModel();
                List<ViewProductWithoutPhoto> PWithoutPhoto = new List<ViewProductWithoutPhoto>();
                PWithoutPhoto = _iproduct.ProductWithoutPhoto().Result;

                ProductModel _productModel;
                List<ProductModel> icollection = new List<ProductModel>();
                for (int i = 0; i < PWithoutPhoto.Count; i++)
                {
                    _productModel = new ProductModel();
                    _productModel.ProductCategoryName = PWithoutPhoto[i].ProductCategoryName;
                    _productModel.ProductSubCategoryName = PWithoutPhoto[i].ProductSubCategoryName;
                    _productModel.Code = PWithoutPhoto[i].Code;
                    _productModel.Name = PWithoutPhoto[i].Name;
                    _productModel.PartyCode = PWithoutPhoto[i].PartyCode;
                    _productModel.Color = PWithoutPhoto[i].Color;
                    _productModel.Size = PWithoutPhoto[i].Size;
                    _productModel.PhotoPath = PWithoutPhoto[i].PhotoPath;

                    icollection.Add(_productModel);
                }
                return PartialView("_ProductWithoutPhotoList", icollection);
            }
            catch (Exception ex)
            {
                return Json("ProductWithoutPhotoList_Partial " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult ProductProcess()
        {
            try
            {
                _productmodel = new ProductModel();
                _productmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductList(0).Result);
                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("ProductProcess " + ex.Message);
            }
        }

        public ActionResult SearchProcessChekedList(string search)
        {
            try
            {
                ProductModel _productmodel = new ProductModel();
                SearchModel obj = new SearchModel();
                obj.searchvalue = search;
                List<ProductionProcessDetails> _listproductionprocessdetails = _iproduct.SearchProcessChekedList(obj).Result;

                List<ProductProcessModel> _listproductprocessmodel = new List<ProductProcessModel>();
                ProductProcessModel _productprocessmodel;
                for (var i = 0; i < _listproductionprocessdetails.Count; i++)
                {
                    _productprocessmodel = new ProductProcessModel();
                    _productprocessmodel.ProcessID = _listproductionprocessdetails[i].ProcessID;
                    _productprocessmodel.ProcessName = _listproductionprocessdetails[i].ProcessName;
                    _productprocessmodel.Selected = false;
                    _listproductprocessmodel.Add(_productprocessmodel);
                }
                _productmodel.ProductProcessModel = _listproductprocessmodel;
                return View("_SearchProcessCheckedList", _productmodel);
            }
            catch (Exception ex)
            {
                return Json("SearchProcessChekedList " + ex.Message);
            }
        }

        public ActionResult ShowAssignedProcess(long fitemid)
        {
            try
            {
                ProductModel _productmodel = new ProductModel();

                List<ViewProductProcessDetails> _listviewproductprocessdetails = new List<ViewProductProcessDetails>();
                _listviewproductprocessdetails = _iproduct.GetViewProductProcessList(fitemid).Result;

                List<ProductProcessModel> _listproductprocessmodel = new List<ProductProcessModel>();
                ProductProcessModel _productprocessmodel;
                for (var i = 0; i < _listviewproductprocessdetails.Count; i++)
                {
                    _productprocessmodel = new ProductProcessModel();
                    _productprocessmodel.ProcessID = _listviewproductprocessdetails[i].ProcessID;
                    _productprocessmodel.ProcessName = _listviewproductprocessdetails[i].ProcessName;
                    _productprocessmodel.Selected = false;
                    _listproductprocessmodel.Add(_productprocessmodel);
                }
                _productmodel.ProductProcessModel = _listproductprocessmodel;
                return View("_ShowAssignedProcess", _productmodel);
            }
            catch (Exception ex)
            {
                return Json("ShowAssignedProcess " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult AssignProcesstoProduct([FromBody] ProductModel productmodel)
        {
            try
            {
                List<ProductProcess> _listproductprocess = new List<ProductProcess>();
                ProductProcess _productprocess;
                long productprocessid = _iproduct.GetNewProductProcessId().Result;
                int sno = _iproduct.GetNewProductProcessSNo(productmodel.ProductProcessModel[0].FitemId).Result;
                for (int i = 0; i < productmodel.ProductProcessModel.Count; i++)
                {
                    _productprocess = new ProductProcess();
                    _productprocess.ProductProcessID = productprocessid;
                    _productprocess.FitemId = productmodel.ProductProcessModel[i].FitemId;
                    _productprocess.ProcessID = productmodel.ProductProcessModel[i].ProcessID;
                    _productprocess.SNo = sno;
                    _productprocess.EntryDate = DateTime.Now.Date;
                    _productprocess.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _listproductprocess.Add(_productprocess);
                    productprocessid++;
                    sno++;
                }
                string result = _iproduct.PutProductProcess(_listproductprocess).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("AssignProcesstoProduct " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult ProcessSequencing([FromBody] ProductModel productmodel)
        {
            try
            {
                List<ProductProcess> _listproductprocess = new List<ProductProcess>();
                ProductProcess _productprocess;
                long productprocessid = _iproduct.GetNewProductProcessId().Result;
                //int sno = _iproduct.GetNewProductProcessSNo(productmodel.ProductProcessModel[0].FitemId).Result;
                for (int i = 0; i < productmodel.ProductProcessModel.Count; i++)
                {
                    _productprocess = new ProductProcess();
                    _productprocess.ProductProcessID = productprocessid;
                    _productprocess.FitemId = productmodel.ProductProcessModel[i].FitemId;
                    _productprocess.ProcessID = productmodel.ProductProcessModel[i].ProcessID;
                    _productprocess.SNo = productmodel.ProductProcessModel[i].SNo;
                    _productprocess.EntryDate = DateTime.Now.Date;
                    _productprocess.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _listproductprocess.Add(_productprocess);
                    productprocessid++;
                    //sno++;
                }
                string result = _iproduct.PutProductProcess(_listproductprocess).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("AssignProcesstoProduct " + ex.Message);
            }
        }


        [HttpPost]
        public JsonResult RemoveAssignedProcessFromProduct([FromBody] ProductModel productmodel)
        {
            try
            {
                List<ProductProcess> _listproductprocess = new List<ProductProcess>();
                ProductProcess _productprocess;
                for (int i = 0; i < productmodel.ProductProcessModel.Count; i++)
                {
                    _productprocess = new ProductProcess();
                    _productprocess.FitemId = productmodel.ProductProcessModel[i].FitemId;
                    _productprocess.ProcessID = productmodel.ProductProcessModel[i].ProcessID;
                    _listproductprocess.Add(_productprocess);
                }
                string result = _iproduct.RemoveProductProcess(_listproductprocess).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("RemoveAssignedProcessFromProduct " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult ChangeSubCat(long[] ids, int belongto)
        {
            try
            {
                SearchModel _sm = new SearchModel();
                _sm.fitemids = ids;
                _sm.belongto = belongto;
                string result = _iproduct.ChangeSubCat(_sm).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("ChangeSubCat " + ex.Message);
            }
        }

        public ActionResult ProductProcessList()
        {
            try
            {
                _productmodel = new ProductModel();
                //_productmodel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetProCategoryList().Result);
                //_productmodel.FitemSubCategoryList = Helper.ConvertObjectToSelectList(_isubcat.GetMultiLevelSubCat().Result);
                //_productmodel.PartyList = Helper.ConvertObjectToSelectList(_iproduct.GetBuyerCodeList().Result);
                //_productmodel.ProductTypeList = Helper.ConvertObjectToSelectList(_iproduct.TypeList().Result);
                //_productmodel.CreateDateFrom = DateTime.Now.Date;
                //_productmodel.CreateDateTo = DateTime.Now.Date;

                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("ProductProcessList " + ex.Message);
            }
        }

        public ActionResult ProductProcessList_Partial(ProductSearch ps)
        {
            try
            {
                var data = _iproduct.ProductProcessList(ps).Result;
                return PartialView("_ProductProcessList", data);
            }
            catch (Exception ex)
            {
                return Json("ProductProcessList_Partial " + ex.Message);
            }
        }

        public ActionResult SearchproductList(string search)
        {
            try
            {
                ProductModel _productmodel = new ProductModel();
                //SearchModel obj = new SearchModel();
                //obj.searchvalue = search;
                List<ViewProductDetails> _listproductdetails = _iproduct.SearchproductcodeList(search).Result;

                List<ProductProcessModel> _listproductprocessmodel = new List<ProductProcessModel>();
                ProductProcessModel _productprocessmodel;
                for (var i = 0; i < _listproductdetails.Count; i++)
                {
                    _productprocessmodel = new ProductProcessModel();
                    _productprocessmodel.FitemId = _listproductdetails[i].FitemId;
                    _productprocessmodel.ProductCode = _listproductdetails[i].Code;
                    _productprocessmodel.ProductCode = _listproductdetails[i].Code;
                    _listproductprocessmodel.Add(_productprocessmodel);
                }
                _productmodel.ProductProcessModel = _listproductprocessmodel;
                return View("_SearchProductCodeList", _productmodel);
            }
            catch (Exception ex)
            {
                return Json("SearchproductList " + ex.Message);
            }
        }

        #region RefreshButton

        public JsonResult RefreshProductCategory()
        {
            try
            {
                return Json(_iproduct.GetProCategoryList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshCategory " + ex.Message);
            }
        }

        public JsonResult RefreshProductSubCategory()
        {
            try
            {
                return Json(_iproduct.GetProCategoryList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshCategory " + ex.Message);
            }
        }


        public JsonResult RefreshStyle()
        {
            try
            {
                return Json(_iproduct.GetStyleList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshStyle " + ex.Message);
            }
        }
        public JsonResult RefreshBrand()
        {
            try
            {
                return Json(_iproduct.GetBrandList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshColor " + ex.Message);
            }
        }
        public JsonResult RefreshFinish()
        {
            try
            {
                return Json(_iproduct.GetFinishList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshColor " + ex.Message);
            }
        }

        public JsonResult RefreshUnit()
        {
            try
            {
                return Json(_iproduct.GetUnitList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshUnit " + ex.Message);
            }
        }

        public JsonResult RefreshDesigner()
        {
            try
            {
                return Json(_iproduct.GetDesignerList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshDesigner " + ex.Message);
            }
        }

        public JsonResult RefreshLining()
        {
            try
            {
                return Json(_iproduct.GetLiningList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshLining " + ex.Message);
            }
        }

        public JsonResult RefreshcareLabels()
        {
            try
            {
                return Json(_iproduct.GetCareLabelList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshcareLabels " + ex.Message);
            }
        }

        public JsonResult RefreshEmbossment()
        {
            try
            {
                return Json(_iproduct.GetEmbossmentList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshEmbossment " + ex.Message);
            }
        }


        public JsonResult RefreshWax()
        {
            try
            {
                return Json(_iproduct.GetWaxList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshWax " + ex.Message);
            }
        }

        public JsonResult RefreshQuality()
        {
            try
            {
                return Json(_iproduct.GetQualityList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshQuality " + ex.Message);
            }
        }

        public JsonResult RefreshHSN()
        {
            try
            {
                return Json(_iproduct.GetHSNList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshHSN " + ex.Message);
            }
        }
        public JsonResult RefreshHandTag()
        {
            try
            {
                return Json(_iproduct.GetHangtagsList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshHandTag " + ex.Message);
            }
        }

        public JsonResult RefreshStiching()
        {
            try
            {
                return Json(_iproduct.GetStitchingList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshStiching " + ex.Message);
            }
        }

        public JsonResult RefreshWidth()
        {
            try
            {
                return Json(_iproduct.GetWidthDetails().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshWidth " + ex.Message);
            }
        }

        public JsonResult RefreshGender()
        {
            try
            {
                return Json(_iproduct.GetGenderList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshGender " + ex.Message);
            }
        }

        public JsonResult RefreshHeel()
        {
            try
            {
                return Json(_iproduct.GetHeelList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshHeel " + ex.Message);
            }
        }
        public JsonResult RefreshConstruction()
        {
            try
            {
                return Json(_iproduct.GetConstructionList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshConstruction " + ex.Message);
            }
        }

        public JsonResult RefreshBuyer()
        {
            try
            {
                return Json(_iproduct.GetBuyerCodeList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshBuyer " + ex.Message);
            }
        }

        public JsonResult RefreshProductSize()
        {
            try
            {
                return Json(_iproduct.GetProductSizeList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshProductSize " + ex.Message);
            }
        }
        public JsonResult RefreshThickness()
        {
            try
            {
                return Json(_iproduct.GetThicknessList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshThickness " + ex.Message);
            }
        }
        #endregion


        #region SubItems

        public ActionResult CreateSubItems()
        {
            try
            {
                _productmodel = new ProductModel();
                //_productmodel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetProCategoryList().Result);
                //_productmodel.FitemSubCategoryList = Helper.ConvertObjectToSelectList(_isubcat.GetMultiLevelSubCat().Result);
                //_productmodel.PartyList = Helper.ConvertObjectToSelectList(_iproduct.GetBuyerCodeList().Result);
                //_productmodel.ProductTypeList = Helper.ConvertObjectToSelectList(_iproduct.TypeList().Result);
                ////_productmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductCodeList().Result);
                //_productmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductList(0).Result);
                //_productmodel.CreateDateFrom = DateTime.Now.Date;
                //_productmodel.CreateDateTo = DateTime.Now.Date;
                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateSubItems " + ex.Message);
            }
        }

        public ActionResult CreateSubItems_Partial(ProductSearch ps)
        {
            try
            {
                var data = _iproduct.ProductList(ps).Result;
                return PartialView("_CreateSubItems", data);
            }
            catch (Exception ex)
            {
                return Json("CreateSubItems_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateSubItems([FromBody] ProductSearch _oProductSearch)
        {
            try
            {
                //ProductSearch _oProductSearch = new ProductSearch();
                //_oProductSearch.FItemId = FitemId;
                //_oProductSearch.Code = SubItemCode;

                string result = _iproduct.PostCreateSubitems(_oProductSearch).Result;
                return Json("");
            }
            catch (Exception ex)
            {
                return Json("CreateSubItems " + ex.Message);
            }
        }
        #endregion

        #region ProductComponent
        [HttpGet]
        public ActionResult ItemComponent()
        {
            try
            {
                _productmodel = new ProductModel();
                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("ItemComponent " + ex.Message);
            }
        }

        //public ActionResult SearchComponantList(string search)
        //{
        //    try
        //    {
        //        ProductModel _productmodel = new ProductModel();
        //        SearchModel obj = new SearchModel();
        //        obj.searchvalue = search;
        //        List<ViewComponentDetails> _listproductdetails = _iproduct.SearchComponentList(obj).Result;

        //        List<ComponentModel> _listproductprocessmodel = new List<ComponentModel>();
        //        ComponentModel _productprocessmodel;
        //        for (var i = 0; i < _listproductdetails.Count; i++)
        //        {
        //            _productprocessmodel = new ComponentModel();
        //            _productprocessmodel.Selected = false;
        //            _productprocessmodel.CompId = _listproductdetails[i].Comp_Id;
        //            _productprocessmodel.CompName = _listproductdetails[i].Comp_Name;
        //            _listproductprocessmodel.Add(_productprocessmodel);
        //        }
        //        _productmodel.ComponentModel = _listproductprocessmodel;
        //        return View("_SearchComponantList", _productmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("SearchproductList" + ex.Message);
        //    }
        //}


        //[HttpPost]
        //public JsonResult AssignComponentToProduct([FromBody] ProductModel productmodel)
        //{
        //    try
        //    {
        //        List<ProductComponent> _listproductcomponent = new List<ProductComponent>();
        //        ProductComponent _productcomponent;
        //        long productcomponetid = _iproduct.GetNewProductComponentId().Result;
        //        int sno = _iproduct.GetNewProductComponentSNo(productmodel.ComponentModel[0].FItemId).Result;
        //        for (int i = 0; i < productmodel.ComponentModel.Count; i++)
        //        {
        //            _productcomponent = new ProductComponent();
        //            _productcomponent.ProductComponentId = productcomponetid;
        //            _productcomponent.FitemId = productmodel.ComponentModel[i].FItemId;
        //            _productcomponent.Comp_Id = productmodel.ComponentModel[i].CompId;
        //            _productcomponent.SNo = sno;
        //            _productcomponent.EntryDate = DateTime.Now.Date;
        //            _productcomponent.UserId = HttpContext.Session.GetInt32("userid").Value;
        //            _listproductcomponent.Add(_productcomponent);
        //            productcomponetid++;
        //            sno++;
        //        }
        //        string result = _iproduct.PutProductComponent(_listproductcomponent).Result;
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("AssignProcesstoProduct " + ex.Message);
        //    }
        //}

        //public ActionResult ShowSavedComponent(long fitemid)
        //{
        //    try
        //    {
        //        ProductModel _productmodel = new ProductModel();

        //        List<ViewProductComponent> _listviewproductprocessdetails = new List<ViewProductComponent>();
        //        _listviewproductprocessdetails = _iproduct.GetViewProductComponentList(fitemid).Result;

        //        List<ComponentModel> _listproductprocessmodel = new List<ComponentModel>();
        //        ComponentModel _productprocessmodel;
        //        for (var i = 0; i < _listviewproductprocessdetails.Count; i++)
        //        {
        //            _productprocessmodel = new ComponentModel();
        //            _productprocessmodel.CompId = _listviewproductprocessdetails[i].Comp_Id;
        //            _productprocessmodel.CompName = _listviewproductprocessdetails[i].Comp_Name;
        //            _productprocessmodel.Selected = false;
        //            _listproductprocessmodel.Add(_productprocessmodel);
        //        }
        //        _productmodel.ComponentModel = _listproductprocessmodel;
        //        return View("_SearchComponantList", _productmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("ShowSavedComponent " + ex.Message);
        //    }
        //}


        //[HttpPost]
        //public JsonResult RemoveSaveComponentFromProduct([FromBody] ProductModel productmodel)
        //{
        //    try
        //    {
        //        List<ProductComponent> _listproductcomponent = new List<ProductComponent>();
        //        ProductComponent _productprocess;
        //        for (int i = 0; i < productmodel.ComponentModel.Count; i++)
        //        {
        //            _productprocess = new ProductComponent();
        //            _productprocess.FitemId = productmodel.ComponentModel[i].FItemId;
        //            _productprocess.Comp_Id = productmodel.ComponentModel[i].CompId;
        //            _listproductcomponent.Add(_productprocess);
        //        }
        //        string result = _iproduct.RemoveProductComponent(_listproductcomponent).Result;
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("RemoveSaveComponentFromProduct " + ex.Message);
        //    }
        //}

        #endregion

        #region productQC


        public ActionResult ProductQCPointList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ProductQCPointList " + ex.Message);
            }
        }

        public ActionResult ProductQCPointList_Partial(String search)
        {
            try
            {
                return PartialView("_ProductQCPointList", _iproduct.GetProductQCPointList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ProductQCPointList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateProductQCPoint()
        {
            ProductQCPointMaster _QCMaster = new ProductQCPointMaster();
            return View(_QCMaster);
        }

        [HttpPost]
        public IActionResult CreateProductQCPoint(ProductQCPointMaster _QCMaster)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iproduct.CheckDuplicateProductQCPoint(_QCMaster.QCPoint).Result;
                    if (duplicate == 0)
                    {

                        _QCMaster.QCPointID = _iproduct.GetNewProductQCPointId().Result;
                        _QCMaster.EntryDate = DateTime.Now.Date;
                        _QCMaster.UserID = HttpContext.Session.GetInt32("userid").Value;
                        string result = _iproduct.PostProductQCPoint(_QCMaster).Result;
                        ModelState.Clear();
                        return Ok("Record Save");
                    }
                    else
                    {
                        return BadRequest("1");
                    }

                }
                return View(_QCMaster);
            }
            catch (Exception ex)
            {
                return Json("CreateProductQCPoint " + ex.Message);
            }
        }

        public ActionResult EditProductQCPoint(int id)
        {
            try
            {
                ProductQCPointMaster _QCMaster = new ProductQCPointMaster();
                _QCMaster = _iproduct.GetProductQCPoint(id).Result;
                return View(_QCMaster);
            }
            catch (Exception ex)
            {
                return Json("EditProductQCPoint " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditProductQCPoint")]
        public IActionResult EditProductQCPoint(ProductQCPointMaster _QCMaster)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iproduct.PutProductQCPoint(_QCMaster).Result;
                    ModelState.Clear();
                    return Ok("Record Edit.");
                }
                return View(_QCMaster);
            }
            catch (Exception ex)
            {
                return Json("EditProductQCPoint " + ex.Message);
            }
        }

        public ActionResult DeleteProductQCPoint(int id)
        {
            try
            {
                _iproduct.DeleteProductQCPoint(id);
                return RedirectToAction("ProductQCPointList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProductQCPoint " + ex.Message);
            }
        }

        public ActionResult ProductQC()
        {
            try
            {
                ProductQCModel _productQCmodel = new ProductQCModel();
                _productQCmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductList(0).Result);
                return View(_productQCmodel);
            }
            catch (Exception ex)
            {
                return Json("ProductQC " + ex.Message);
            }
        }

        public ActionResult SearchProductQCChekedList(long FitemId)
        {
            try
            {
                _productmodel = new ProductModel();

                List<ProductQCPointMaster> _listqcpoint = new List<ProductQCPointMaster>();
                _listqcpoint = _iproduct.SearchQCPointChekedList().Result;
                List<ViewProductQC> existingQCPoint = _iproduct.GetExQCPointChekedList(FitemId).Result;
                List<ProductQCModel> _ProductQCModel = new List<ProductQCModel>();
                ProductQCModel _oneQCPoint;
                bool QCPoint_found = false;
                for (var i = 0; i < _listqcpoint.Count; i++)
                {
                    QCPoint_found = false;
                    _oneQCPoint = new ProductQCModel();
                    _oneQCPoint.QCPointID = _listqcpoint[i].QCPointID;
                    _oneQCPoint.QCPoint = _listqcpoint[i].QCPoint;

                    _oneQCPoint.FItemId = FitemId;
                    _oneQCPoint.Selected = false;

                    for (var j = 0; j < existingQCPoint.Count; j++)
                    {
                        if (_listqcpoint[i].QCPointID == existingQCPoint[j].QCPointID)
                        {
                            QCPoint_found = true;
                            _oneQCPoint.StandardValue = existingQCPoint[j].StandardValue;
                            break;
                        }
                    }
                    if (QCPoint_found)
                        _oneQCPoint.Selected = true;

                    lock (_ProductQCModel)
                    {
                        _ProductQCModel.Add(_oneQCPoint);
                    }
                }
                _productmodel.ProductQCModel = _ProductQCModel;
                return View("_SearchProductQCList", _productmodel);
            }
            catch (Exception ex)
            {
                return Json("SearchProductQCChekedList " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveProductQC([FromBody] ProductModel productmodel)
        {
            try
            {
                List<ProductQC> _listproductqc = new List<ProductQC>();
                ProductQC _productqc;
                long QCID = _iproduct.GetNewQCId().Result;
                for (int i = 0; i < productmodel.ProductQCModel.Count; i++)
                {
                    _productqc = new ProductQC();
                    _productqc.QCID = QCID;
                    _productqc.FitemId = productmodel.ProductQCModel[i].FItemId;
                    _productqc.QCPointID = productmodel.ProductQCModel[i].QCPointID;
                    _productqc.StandardValue = productmodel.ProductQCModel[i].StandardValue;

                    _listproductqc.Add(_productqc);
                    QCID++;

                }
                string result = _iproduct.PutProductQC(_listproductqc).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveProductQC " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult RemoveProductQC([FromBody] ProductModel productmodel)
        {
            try
            {
                List<ProductQC> _listproductqc = new List<ProductQC>();
                ProductQC _productqc;
                long QCID = _iproduct.GetNewQCId().Result;
                for (int i = 0; i < productmodel.ProductQCModel.Count; i++)
                {
                    _productqc = new ProductQC();
                    _productqc.QCID = QCID;
                    _productqc.FitemId = productmodel.ProductQCModel[i].FItemId;
                    _productqc.QCPointID = productmodel.ProductQCModel[i].QCPointID;
                    _productqc.StandardValue = productmodel.ProductQCModel[i].StandardValue;

                    _listproductqc.Add(_productqc);
                    QCID++;

                }
                string result = _iproduct.RemoveProductQC(_listproductqc).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("RemoveProductQC " + ex.Message);
            }
        }

        public ActionResult ProductQCList()
        {
            try
            {
                ProductQCModel _productQCmodel = new ProductQCModel();
                _productQCmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductList(0).Result);
                _productQCmodel.ProductQCPointList = Helper.ConvertObjectToSelectList(_iproduct.ProductQCPointList().Result);

                return View(_productQCmodel);
            }
            catch (Exception ex)
            {
                return Json("ProductQCList " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadDataQC(ProductSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iproduct.LoadDataQC(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("ProductQCList " + ex.Message);
            }
        }
        //public ActionResult ProductQCList_Partial(ProductSearch ps)
        //{
        //    try
        //    {
        //        var data = _iproduct.ProductQCList(ps).Result;
        //        return PartialView("_ProductQCList", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("ProductQCList_Partial " + ex.Message);
        //    }
        //}

        public ActionResult ProductQCPrint(long FitemId)
        {
            try
            {
                IEnumerable<ViewProductQC> data = _iproduct.GetProductQCPrint(FitemId).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewProductQC";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewProductQC.xml"), XmlWriteMode.WriteSchema);

                ReportClass rptH = new ReportClass();
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/ProductQCPrint.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("ProductQCPrint " + ex.Message);
            }
        }
        #endregion


        [HttpGet]
        public JsonResult GetSubCategoryList(long catid)
        {
            try
            {
                return Json(_iproduct.GetProSubCategoryList(catid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSubCategoryList " + ex.Message);
            }
        }

        #region Sample

        public ActionResult SampleList()
        {
            try
            {
                _productmodel = new ProductModel();
                _productmodel.PartyList = Helper.ConvertObjectToSelectList(_iproduct.GetBuyerCodeList().Result);
                _productmodel.CreateDateFrom = DateTime.Now.Date;
                _productmodel.CreateDateTo = DateTime.Now.Date;
                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("SampleList " + ex.Message);
            }
        }

        //public ActionResult SampleList_Partial(ProductSearch ps)
        //{
        //    try
        //    {
        //        var data = _iproduct.ProductList(ps).Result;
        //        return PartialView("_SampleList", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("SampleList_Partial " + ex.Message);
        //    }
        //}

        [HttpPost]
        public IActionResult SampleConvertInProduct([FromBody] ProductModel _productmodel)
        {
            try
            {
                SampleConvertInProduct _oSampleConvertInProduct = new SampleConvertInProduct();
                _oSampleConvertInProduct.FitemId = _productmodel.FItemId;
                _oSampleConvertInProduct.ConvertSampleId = 0; // New ID get in API
                _oSampleConvertInProduct.ConvertDate = DateTime.Now.Date;
                _oSampleConvertInProduct.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oSampleConvertInProduct.ProductCode = _productmodel.Code;
                _oSampleConvertInProduct.SampleCode = _productmodel.SampleCode;
                string result = _iproduct.PostSampleConvertInProduct(_oSampleConvertInProduct).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SampleConvertInProduct " + ex.Message);
            }
        }

        public ActionResult SampleConvertInProductList()
        {
            try
            {
                _productmodel = new ProductModel();
                _productmodel.CreateDateFrom = DateTime.Now.Date;
                _productmodel.CreateDateTo = DateTime.Now.Date;
                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("SampleConvertInProductList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataSampleConvert(ProductSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iproduct.LoadDataSampleConvert(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(new { recordsFiltered = 0, recordsTotal = 0, data = "" });
                //return Json("ProductList_Partial " + ex.Message);
            }
        }

        //public ActionResult SampleConvertInProductList_Partial(ProductSearch ps)
        //{
        //    try
        //    {

        //        List<SampleConvertInProduct> _lstSampleConvertInProduct = new List<SampleConvertInProduct>();
        //        _lstSampleConvertInProduct = _iproduct.SampleConvertInProductList(ps).Result;
        //        return PartialView("_SampleConvertInProductList", _lstSampleConvertInProduct);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("_SampleConvertInProductList_Partial " + ex.Message);
        //    }
        //}

        #endregion

        #region Copy Product

        public ActionResult CopyProduct()
        {
            try
            {
                _productmodel = new ProductModel();
                _productmodel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetProCategoryList().Result);
                _productmodel.PartyList = Helper.ConvertObjectToSelectList(_iproduct.GetBuyerCodeList().Result);
                _productmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductList(0).Result);
                _productmodel.FitemSubCategoryList = Helper.FillDropDownList_Empty();
                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("SampleList " + ex.Message);
            }
        }

        public JsonResult GetProductDetails(int fitemid)
        {
            try
            {
                return Json(_iproduct.GetProductDetails(fitemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductDetails " + ex.Message);
            }
        }
        public JsonResult ProductCopy(CopyProductModel obj)
        {
            try
            {
                return Json(_iproduct.CopyProduct(obj).Result);

            }
            catch (Exception ex)
            {
                return Json("CopyProduct" + ex.Message);
            }
        }
        public JsonResult GetProductListAgainstBuyer(long buyerid)
        {
            try
            {
                return Json(_iproduct.GetProductListAgainstBuyer(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductList " + ex.Message);
            }
        }
        #endregion

        #region Import Excel For Change Product Weight Excel
        public ActionResult ProductWeightExcel()
        {
            try
            {
                ProductModel _ProductModel = new ProductModel();
                return View(_ProductModel);
            }
            catch (Exception ex)
            {
                return Json("ProductWeightExcel" + ex.Message);
            }
        }

        //[HttpPost, ActionName("ProductWeightExcel")]
        //public async Task<IActionResult> ProductWeightExcel(ProductModel _Model, IFormFile file)
        //{
        //    try
        //    {
        //        bool status = true;
        //        if (file != null)
        //        {
        //            string ConectionStr = "";
        //            string ExcelFile = file.FileName;
        //            var uploads = Path.Combine("uploads/productphotos/", file.FileName);
        //            var path = Path.Combine(_env.WebRootPath, uploads);
        //            using (var fileStream = new FileStream(path, FileMode.Create))
        //            {
        //                await file.CopyToAsync(fileStream);
        //            }
        //            if (ExcelFile.Contains(".xlsx"))
        //                ConectionStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties='Excel 8.0;HDR=YES'";

        //            else
        //                ConectionStr = "provider=Microsoft.Jet.OLEDB.4.0; " + "data source='" + path + " '; " + "Excel 8.0;HDR=Yes;IMEX=1";

        //            OleDbConnection OleConn = new OleDbConnection(ConectionStr);
        //            OleConn.Open();
        //            OleDbCommand OleCmd = new OleDbCommand();
        //            OleCmd.Connection = OleConn;
        //            OleDbDataAdapter OleDa;
        //            DataSet ds = new DataSet();
        //            DataTable dt;

        //            using (DataTable Sheets = OleConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null))
        //            {
        //                for (int i = 0; i < Sheets.Rows.Count; i++)
        //                {
        //                    string worksheets = Sheets.Rows[i]["TABLE_NAME"].ToString();
        //                    OleCmd = new OleDbCommand(String.Format("SELECT * FROM [{0}]", worksheets), OleConn);
        //                    OleDa = new OleDbDataAdapter();
        //                    OleDa.SelectCommand = OleCmd;
        //                    dt = new DataTable(worksheets);
        //                    OleDa.Fill(dt);
        //                    ds.Tables.Add(dt);
        //                }
        //                OleConn.Close();
        //            }

        //            List<ProductDetails> _lstProductDetails = new List<ProductDetails>();
        //            if (ds.Tables.Count > 0)
        //            {
        //                dt = ds.Tables[0];
        //                foreach (DataRow _dr in dt.Rows)
        //                {

        //                    ProductDetails _opoduct = new ProductDetails();

        //                    if (string.IsNullOrEmpty(Convert.ToString(_dr["MinimumLevel"].ToString()))) { continue; }
        //                    _opoduct.ItemWeight = Convert.ToInt32(_dr["ItemWeight"].ToString());
        //                    _opoduct.FitemId = Convert.ToInt32(_dr["FitemId"].ToString());

        //                    // _objRitemMaster.Description = Convert.ToString(_dr["Description"].ToString());

        //                    lock (_lstProductDetails)
        //                    {
        //                        _lstProductDetails.Add(_opoduct);
        //                    }
        //                }
        //            }


        //            //List<ProductDetails> _lstProductDetails = new List<ProductDetails>();
        //            //ProductDetails _objProductDetails = new ProductDetails();
        //            ////First entry
        //            //_objProductDetails = new ProductDetails();
        //            //_objProductDetails.ItemWeight = 0.009;
        //            //_objProductDetails.FitemId = 20368;
        //            //lock (_lstProductDetails)
        //            //{
        //            //    _lstProductDetails.Add(_objProductDetails);
        //            //}

        //            ////second entry
        //            //_objProductDetails = new ProductDetails();
        //            //_objProductDetails.ItemWeight = 0.007;
        //            //_objProductDetails.FitemId = 20369;
        //            //lock (_lstProductDetails)
        //            //{
        //            //    _lstProductDetails.Add(_objProductDetails);
        //            //}

        //            string result = _iproduct.PutProductWeightExcel(_lstProductDetails).Result;
        //            ViewBag.importmsg = result;
        //            //ViewBag.importmsg = "OPStock Import Successfully. Please check OP Stock list.";
        //        }
        //        ModelState.Clear();
        //        return View("ProductWeightExcel", _Model);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("ProductWeightExcel" + ex.Message);
        //    }
        //}

        #endregion

        [HttpPost]
        public ActionResult EditProductPhoto(long id)
        {
            try
            {
                ViewProductForList viewproductforlist = new ViewProductForList();
                viewproductforlist = _iproduct.ViewProduct(id).Result;
                return PartialView("_EditProductPhoto", viewproductforlist);
            }
            catch (Exception ex)
            {
                return Json("EditProductPhoto " + ex.Message);
            }

        }

        [HttpPost, ActionName("UpdateProductPhoto")]
        public async Task<IActionResult> UpdateProductPhoto(ProductModel _productmodel, IFormFile file)
        {
            try
            {

                ProductDetails _oProductDetails = new ProductDetails();

                if (file != null)
                {
                    var webRoot = _env.WebRootPath;
                    //var uploads = Path.Combine(_env.WebRootPath, "uploads/rmphotos");
                    string productfilename = file.FileName;
                    int pos = file.FileName.LastIndexOf(".");
                    productfilename = file.FileName.Substring(0, pos);
                    productfilename = file.FileName.Replace(productfilename, _productmodel.FItemId.ToString());
                    var uploads = Path.Combine("uploads/productphotos/", productfilename);
                    var path = Path.Combine(_env.WebRootPath, uploads);
                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await file.CopyToAsync(fileStream);
                        //file.SaveAs(path);
                    }
                    _oProductDetails.PhotoPath = uploads;
                    _oProductDetails.FitemId = _productmodel.FItemId;
                    APIPostResponse result = await _iproduct.UpdateProductPhoto(_oProductDetails);
                    if (result.Status == 200)
                    {
                        return Ok(result.Message);
                    }
                    else
                    {
                        return BadRequest(result.Message);
                    }

                }
                else
                {
                    return BadRequest("Please Upload a file first");
                }

            }
            catch (Exception ex)
            {
                return Json("EditProductPhoto", ex);
            }

        }

        public IActionResult Part(long id)
        {
            try
            {
                ProductModel _oProductModel = new ProductModel();
                //ViewProductForList viewproductforlist = new ViewProductForList();
                //viewproductforlist = _iproduct.ViewProduct(id).Result;
                _oProductModel.FItemId = id;
                //_oProductModel.Code = viewproductforlist.Code;
                _oProductModel.ComponentList = Helper.ConvertObjectToSelectList(_iproduct.GetComponentList().Result);
                _oProductModel.RMList = Helper.ConvertObjectToSelectList(_iproduct.GetRMList().Result);
                _oProductModel.ComponentTypeList = Helper.ConvertObjectToSelectList(_iproduct.GetComponentTypeList().Result);
                return PartialView(_oProductModel);
            }
            catch (Exception ex)
            {
                return Json("Part " + ex.Message);
            }
        }
        public JsonResult GetPartCode(int compid, long fitemid)
        {
            try
            {
                return Json(_iproduct.GetPartCode(compid, fitemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetPartCode " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult PostPart([FromBody] ProductModel PM)
        {
            try
            {
                TblPart _oTblPart = new TblPart();
                if (PM.EditMode == 1)
                {
                    _oTblPart.PartID = PM.PartID;
                }
                else
                {
                    _oTblPart.PartID = 0;
                }
                _oTblPart.ComponentTypeID = PM.ComponentTypeID;
                _oTblPart.CompId = PM.CompId;
                _oTblPart.FitemId = PM.FItemId;
                _oTblPart.DWGNo = PM.DWGNo;
                _oTblPart.PartCode = PM.PartCode;
                _oTblPart.MAT = PM.MAT;
                _oTblPart.RitemId = PM.RitemId;
                _oTblPart.Weight = PM.Weight;
                _oTblPart.Recovery = PM.Recovery;
                _oTblPart.SheetThikness = PM.SheetThikness;
                _oTblPart.SurfaceTreatment = PM.SurfaceTreatment;
                _oTblPart.Qty = PM.Qty;
                _oTblPart.Remark = PM.Remark;
                _oTblPart.EntryDate = DateTime.Now;
                _oTblPart.SessionYear = Helper.Create_Sort_Session();
                _oTblPart.UserId = HttpContext.Session.GetInt32("userid").Value;
                //string result = _iproduct.PostPart(_oTblPart).Result;
                string result = "";
                if (PM.EditMode == 1)
                {
                   result = _iproduct.PutPart(_oTblPart).Result;
                }
                else
                {
                    result = _iproduct.PostPart(_oTblPart).Result;
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("PostPart " + ex.Message);
            }
        }

        public ActionResult Part_Partial(long fitemid)
        {
            try
            {
                List<ViewPart> _oViewPart = new List<ViewPart>();
                _oViewPart = _iproduct.GetPartList(fitemid).Result;

                return PartialView("_Part", _oViewPart);
            }
            catch (Exception ex)
            {
                return Json("Part_Partial " + ex.Message);
            }
        }
        public ActionResult ProductBom_Partial(long fitemid)
        {
            try
            {
                List<ViewPart> _oViewPart = new List<ViewPart>();
                _oViewPart = _iproduct.GetPartList(fitemid).Result;

                return PartialView("_ProductBOM", _oViewPart);
            }
            catch (Exception ex)
            {
                return Json("ProductBom_Partial " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult ProductBOM()
        {
            try
            {
                ProductModel _oProductModel = new ProductModel();
                // _oProductModel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductList(0).Result);
                _oProductModel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductCodeandNameList().Result);
                _oProductModel.Qty = 1;
                return View(_oProductModel);
            }
            catch (Exception ex)
            {
                return Json("ProductBOM " + ex.Message);
            }
        }
        public JsonResult UpdateQty(long id, int partqty)
        {
            try
            {
                return Json(_iproduct.UpdateQty(id, partqty).Result);
            }
            catch (Exception ex)
            {
                return Json("UpdateQty " + ex.Message);
            }
        }
        public ActionResult DeletePart(int id)
        {
            try
            {
                _iproduct.DeletePart(id);
                return RedirectToAction("Part");
            }
            catch (Exception ex)
            {
                return Json("DeletePart " + ex.Message);
            }
        }

        public ActionResult view(long id)
        {
            try
            {
                _productmodel = new ProductModel();

                ViewProductForList _productList = new ViewProductForList();

                _productList = _iproduct.ViewProduct(id).Result;
                _productmodel.PhotoPath = _productList.PhotoPath;
                _productmodel.Name = _productList.Name;
                _productmodel.FItemCategory = _productList.ProductCategoryName;
                _productmodel.FItemSubCategory = _productList.ProductSubCategoryName;
                _productmodel.CodeAlias = _productList.CodeAlias;
                _productmodel.Code = _productList.Code;
                _productmodel.Barcode = _productList.Barcode;
                _productmodel.MFName = _productList.MFName;
                _productmodel.Unit = _productList.ProductUName;
                _productmodel.MRP = _productList.MRP;
                _productmodel.Minlevel = _productList.Minlevel;
                _productmodel.PartCode = _productList.PartyCode;
                _productmodel.Created_Date = _productList.CreatedDate;
                _productmodel.Weight = _productList.ItemWeight;
                //_productmodel.HSNCode = _productList.HSNCode;
                _productmodel.HSNCode = _productList.ProductHSNCode;
                //_productmodel.CLName = _productList.CLName;
                _productmodel.CLName = _productList.ProductColorName;
                _productmodel.ProductTypeName = _productList.ProductTypeName;
                //add archi
                _productmodel.BrandName = _productList.BrandName;
                _productmodel.ProductStatusName = _productList.ProductStatusName;
                _productmodel.ProductSizeName = _productList.ProductSizeName;
                //20-01-25
                _productmodel.Item_Weight = _productList.ItemWeight;
                _productmodel.RCName = _productList.RCName;
                _productmodel.RangeName = _productList.RangeName;
                _productmodel.TissueOrBarrierName = _productList.TissueOrBarrierName;
                _productmodel.MaxLevel = _productList.MaxLevel;
                _productmodel.ProductPremiumType = _productList.ProductPremiumType;
                _productmodel.RawMaterialCode = _productList.RawMaterialCode;
                _productmodel.NumericItemCode = _productList.NumericItemCode;
                _productmodel.ShortName = _productList.ShortName;
                _productmodel.MasterCode = _productList.ItemCode;
                _productmodel.Thickness = _productList.THName;


                return View("_Getview", _productmodel);
            }
            catch (Exception ex)
            {
                return Json("_Getview " + ex.Message);
            }
        }
        public ActionResult SampleFileComponentStock(long fitemid)
        {
            try
            {
                List<ViewPart> _oViewPart = new List<ViewPart>();
                _oViewPart = _iproduct.GetPartList(fitemid).Result;

                return PartialView("_SampleFileComponentStock", _oViewPart);
            }
            catch (Exception ex)
            {
                return Json("SampleFileComponentStock " + ex.Message);
            }
        }
        public JsonResult UpdateWeight(long id, float partweight)
        {
            try
            {
                return Json(_iproduct.UpdateWeight(id, partweight).Result);
            }
            catch (Exception ex)
            {
                return Json("UpdateWeight " + ex.Message);
            }
        }
        public JsonResult UpdateRecovery(long id, string partrecovery)
        {
            try
            {
                return Json(_iproduct.UpdateRecovery(id, partrecovery).Result);
            }
            catch (Exception ex)
            {
                return Json("UpdateRecovery " + ex.Message);
            }
        }
        public ActionResult EditPart(long id)
        {
            try
            {
                TblPart _oTblPart = new TblPart();
                _oTblPart = _iproduct.GetPart(id).Result;
                ProductModel _oProductModel = new ProductModel();
                _oProductModel.ComponentList = Helper.ConvertObjectToSelectList(_iproduct.GetComponentList().Result);
                _oProductModel.RMList = Helper.ConvertObjectToSelectList(_iproduct.GetRMList().Result);
                _oProductModel.ComponentTypeList = Helper.ConvertObjectToSelectList(_iproduct.GetComponentTypeList().Result);
                _oProductModel.PartID = _oTblPart.PartID;
                _oProductModel.ComponentTypeID = _oTblPart.ComponentTypeID;
                _oProductModel.CompId = _oTblPart.CompId;
                _oProductModel.FItemId = _oTblPart.FitemId;
                _oProductModel.DWGNo = _oTblPart.DWGNo;
                _oProductModel.PartCode = _oTblPart.PartCode;
                _oProductModel.MAT = _oTblPart.MAT;
                _oProductModel.RitemId = _oTblPart.RitemId;
                _oProductModel.Weight = _oTblPart.Weight;
                _oProductModel.Recovery = _oTblPart.Recovery;
                _oProductModel.SheetThikness = _oTblPart.SheetThikness;
                _oProductModel.SurfaceTreatment = _oTblPart.SurfaceTreatment;
                _oProductModel.Qty = _oTblPart.Qty;
                _oProductModel.Remark = _oTblPart.Remark;
                _oProductModel.EditMode = 1;
                
                return View("Part", _oProductModel);
            }
            catch (Exception ex)
            {
                return Json("EditPart " + ex.Message);
            }
        }
        #region ProductLedger
        public ActionResult ProductLedger()
        {
            try
            {
                ProductModel _oProductModel = new ProductModel();
                _oProductModel.ProductList = Helper.ConvertObjectToSelectList(_iproduct.GetProductList(0).Result);
                _oProductModel.CreateDateFrom = DateTime.Now;
                _oProductModel.CreateDateTo = DateTime.Now;
                return View(_oProductModel);
            }
            catch (Exception ex)
            {
                return Json("ProductLedger" + ex.Message);
            }
        }

        public ActionResult ProductLedger_Partial(ProductSearch _search)
        {
            try
            {
                List<ProductLedgerView> _lisProductLedgerView = new List<ProductLedgerView>();
                _lisProductLedgerView = _iproduct.GetViewProductLedger(_search).Result;
                return View("_ProductLedger", _lisProductLedgerView);
            }
            catch (Exception ex)
            {
                return Json("ProductLedger_Partial " + ex.Message);
            }
        }
        #endregion

        public ActionResult ProductListForUser()
        {
            try
            {
                _productmodel = new ProductModel();
                _productmodel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetProCategoryList().Result);
                _productmodel.FitemSubCategoryList = Helper.ConvertObjectToSelectList(_isubcat.GetMultiLevelSubCat().Result);
                _productmodel.PartyList = Helper.ConvertObjectToSelectList(_iproduct.GetBuyerCodeList().Result);
                _productmodel.ProductTypeList = Helper.ConvertObjectToSelectList(_iproduct.TypeList().Result);
                //_productmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductCodeList().Result);
                _productmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetProductList(0).Result);
                _productmodel.CreateDateFrom = DateTime.Now.Date;
                _productmodel.CreateDateTo = DateTime.Now.Date;
                _productmodel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iproduct.GetProCategoryList().Result);
                _productmodel.FitemSubCategoryList = Helper.FillDropDownList_Empty();
                _productmodel.BrandList = Helper.ConvertObjectToSelectList(_iproduct.GetBrandList().Result);
                _productmodel.ThicknessList = Helper.ConvertObjectToSelectList(_iproduct.GetThicknessList().Result);
                _productmodel.ProductStatusList = Helper.ConvertObjectToSelectList(_iproduct.GetProductStatusList().Result);
                _productmodel.FinishsList = Helper.ConvertObjectToSelectList(_iproduct.GetFinishList().Result);
                _productmodel.ItemCodeList = Helper.ConvertObjectToSelectList(_iproduct.GetItemCodeList().Result);
                _productmodel.ColorList = Helper.ConvertObjectToSelectList(_iproduct.GetColorList().Result);
                _productmodel.RawMaterialList = Helper.ConvertObjectToSelectList(_iproduct.GetRawMaterialList().Result);
                _productmodel.ProductPerineumList = Helper.ConvertObjectToSelectList(_iproduct.GetPerineumList().Result);
                return View(_productmodel);
            }
            catch (Exception ex)
            {
                return Json("ProductListForUser " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataProductForUser(ProductSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iproduct.LoadDataProductForUser(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(new { recordsFiltered = 0, recordsTotal = 0, data = "" });
                //return Json("ProductList_Partial " + ex.Message);
            }
        }

        public ActionResult ProductVerifyList()
        {
            try
            {
                List<ViewProductVerifyDetails> _lstViewProductVerifyDetails = new List<ViewProductVerifyDetails>();
                _lstViewProductVerifyDetails = _iproduct.ProductVerifyList().Result;
                return View(_lstViewProductVerifyDetails);
            }
            catch (Exception ex)
            {
                return Json("BuyerListForApproval " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult ProductVerify([FromBody] ProductModel SM)
        {
            try
            {
                ProductVerify _ProductVerify = new ProductVerify();
                _ProductVerify.VerifyBy = HttpContext.Session.GetInt32("userid").Value;
                _ProductVerify.FitemId = SM.FItemId;
                _ProductVerify.IsVerify = 1;
                _ProductVerify.VerifyDate = DateTime.Now.Date;
                string result = _iproduct.ProductVerify(_ProductVerify).Result;

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveApprovedStatus " + ex.Message);
            }
        }

    }
}
