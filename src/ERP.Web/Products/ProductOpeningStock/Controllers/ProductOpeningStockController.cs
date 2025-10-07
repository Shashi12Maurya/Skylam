using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Dispatch.Models;
using ERP.Web.Areas.OpeningStock.Models;
using ERP.Web.Areas.ProductOpeningStock.Models;
using ERP.Web.Areas.SheetsReturn.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.ProductOpeningStock.Controllers
{
    [AuthLogin]
    [Area("ProductOpeningStock")]
    public class ProductOpeningStockController : Controller
    {
        ProductOpeningStockModel _oProductOpeningStockModel = new ProductOpeningStockModel();
        IHostingEnvironment _env;
        IProductOpeningStockContract _iopstock;

        public ProductOpeningStockController(IHostingEnvironment env, IProductOpeningStockContract ops)
        {
            _env = env;
            _iopstock = ops;
        }

        public ActionResult CreateProductOpStock()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
                _oProductOpeningStockModel.StoreNameList = Helper.ConvertObjectToSelectList(_iopstock.GetStoreList().Result);
                _oProductOpeningStockModel.RackNoList = Helper.ConvertObjectToSelectList(_iopstock.GetRackList(0).Result);
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("CreateProductOpStock" + ex.Message);
            }
        }

        public JsonResult GetRackList(long storeid)
        {
            try
            {
                return Json(_iopstock.GetRackList(storeid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRackList " + ex.Message);
            }
        }

        public ActionResult CreateProductOpStock_Partial(long productid)
        {
            try
            {
                List<ViewProductOpStockDetails> _vOpStock = new List<ViewProductOpStockDetails>();
                _vOpStock = _iopstock.GetProductOpStockDetails(productid).Result;
                return View("_CreateProductOpStock", _vOpStock);
            }
            catch (Exception ex)
            {
                return Json("CreateOpStock_Partial " + ex.Message);
            }
        }
        public JsonResult RefreshStore()
        {
            try
            {
                return Json(_iopstock.GetStoreList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshStore " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductOpStock(ProductOpeningStockModel OpStockM)
        {
            try
            {
                int duplicate = 0;
                if (OpStockM.ProductQRCodeId == 0)
                {
                    duplicate = _iopstock.CheckQRCode(OpStockM.QRCode).Result;
                }
                string result = "";
                if (duplicate == 0)
                {
                    ProductOpStockDetails _opstockdetails = new ProductOpStockDetails
                    {
                        ProductOpStockId = OpStockM.ProductQRCodeId,
                        ProductId = OpStockM.ProductId,
                        RackId = OpStockM.RackID,
                        QRCode = OpStockM.QRCode,
                        Verify = OpStockM.Verify,
                        Quantity = OpStockM.Quantity,
                        ProductOpStockEntryDate = DateTime.Now.Date,
                        EntryDate = DateTime.Now,
                        SessionYear = Helper.Create_Session(),
                        UserId = HttpContext.Session.GetInt32("userid").Value,
                    };
                    result = await _iopstock.Post(_opstockdetails);
                    ModelState.Clear();
                    return Ok(result);
                }
                else
                {
                    return BadRequest("QR Code Already Exist!");
                }
                return View(OpStockM);
            }
            catch (Exception ex)
            {
                return Json("CreateOpStock " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> VerifyProductQR([FromBody] ProductOpStockDetails _Model)
        {
            try
            {                
                string result = "";
                result = await _iopstock.Put(_Model);
                ModelState.Clear();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("CreateOpStock " + ex.Message);
            }
        }

        public ActionResult GenerateProductQRCode()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
                _oProductOpeningStockModel.RackNoList = Helper.ConvertObjectToSelectList(_iopstock.GetRackList(0).Result);
                _oProductOpeningStockModel.GradeList = Helper.ConvertObjectToSelectList(_iopstock.GetGradeCodeList().Result);
                _oProductOpeningStockModel.SourceOfQRList = Helper.ConvertObjectToSelectList(_iopstock.GetSourceOfQRList().Result);
                _oProductOpeningStockModel.GradeCode = "A";
                _oProductOpeningStockModel.BuyerList = Helper.ConvertObjectToSelectList(_iopstock.GetBuyerList().Result);
                _oProductOpeningStockModel.RefNoList = Helper.FillDropDownList_Empty();
                _oProductOpeningStockModel.SourceOfQRId = 2;
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("GenerateProductQRCode" + ex.Message);
            }
        }
        public JsonResult GetRefNoList(long BuyerId)
        {
            try
            {
                return Json(_iopstock.GetRefNoList(BuyerId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSaleOrderList " + ex.Message);
            }
        }
        [HttpGet]
        public ActionResult CreateProductMoveAway()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.RackNoList = Helper.ConvertObjectToSelectList(_iopstock.GetRackList(0).Result);
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("CreateProductMoveAway" + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> PutProductMoveAwayByQR([FromBody] ProductOpStockDetails _Model)
        {
            try
            {
                string result = "";
                result = await _iopstock.PutProductMoveAwayByQR(_Model);
                ModelState.Clear();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("CreateOpStock " + ex.Message);
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> PostGenerateProductQRCode([FromBody] ProductOpStockDetails _Model)
        //{
        //    try
        //    {
        //        string result = "";
        //        _Model.UserId = HttpContext.Session.GetInt32("userid").Value; 
        //        result = await _iopstock.PostGenerateProductQRCode(_Model);
        //        ModelState.Clear();
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("CreateOpStock " + ex.Message);
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> PostGenerateProductQRCode([FromBody] ProductOpeningStockModel _Model)
        {
            try
            {
                ReturnSheetsGenerateQRModel _oReturnSheetsGenerateQRModel = new ReturnSheetsGenerateQRModel
                {
                    BuyerId = _Model.BuyerId,
                    SheetsReturnId = _Model.SheetsReturnId,
                    ProductOpStockDetails = new ProductOpStockDetails // Assign a new instance of ProductOpStockDetails
                    {
                        RackId  = _Model.RackID,
                        ProductId = _Model.ProductId,
                        Quantity = _Model.Quantity,
                        GradeCode = _Model.GradeCode,
                        SourceOfQR = _Model.SourceOfQRId,
                        UserId = HttpContext.Session.GetInt32("userid").Value
                    }
                };
                string result = "";
                result = await _iopstock.PostGenerateProductQRCode(_oReturnSheetsGenerateQRModel);
                ModelState.Clear();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("CreateOpStock " + ex.Message);
            }
        }
        //[HttpGet]
        //public ActionResult CreateProductMoveAway()
        //{
        //    try
        //    {
        //        _oProductOpeningStockModel = new ProductOpeningStockModel();
        //        return View(_oProductOpeningStockModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("CreateProductMoveAway" + ex.Message);
        //    }
        //}

        public ActionResult ProductOpStockList()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
                _oProductOpeningStockModel.RackNoList = Helper.ConvertObjectToSelectList(_iopstock.GetRackList(0).Result);
                _oProductOpeningStockModel.UserList = Helper.ConvertObjectToSelectList(_iopstock.GetUserList().Result);
                _oProductOpeningStockModel.BrandList = Helper.ConvertObjectToSelectList(_iopstock.GetBrandList().Result);
                _oProductOpeningStockModel.FinishList = Helper.ConvertObjectToSelectList(_iopstock.GetFinishList().Result);
                _oProductOpeningStockModel.CategoryList = Helper.ConvertObjectToSelectList(_iopstock.GetProCategoryList().Result);
                _oProductOpeningStockModel.SubCategoryList = Helper.ConvertObjectToSelectList(_iopstock.GetAllProSubCategoryList().Result);
                _oProductOpeningStockModel.ProductStatusList = Helper.ConvertObjectToSelectList(_iopstock.GetProductStatusList().Result);
                _oProductOpeningStockModel.ThicknessList = Helper.ConvertObjectToSelectList(_iopstock.GetThicknessList().Result);
                _oProductOpeningStockModel.DateFrom = DateTime.Now;
                _oProductOpeningStockModel.DateTo = DateTime.Now;
                _oProductOpeningStockModel.ItemCodeList = Helper.ConvertObjectToSelectList(_iopstock.GetItemCodeList().Result);
                _oProductOpeningStockModel.MasterFinishList = Helper.ConvertObjectToSelectList(_iopstock.GetMasterFinishList().Result);
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("ProductOpStockList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(ProductOpStockSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iopstock.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        //public ActionResult ProductBarcodeDetails(string ProductQRCode)
        //{
        //    ViewProductOpStockDetails _oViewProductOpStockDetails = new ViewProductOpStockDetails();
        //    ViewProductOpStockDetails = _iproductgrn.GetProductPutAwayDetails(BarcodeProductQRCode).Result;
        //    return View("_ProductBarcodeDetails", ViewProductOpStockDetails);
        //}

        //public ActionResult ProductOpStockList()
        //{
        //    try
        //    {
        //        _oProductOpeningStockModel = new ProductOpeningStockModel();
        //        _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
        //        _oProductOpeningStockModel.DateFrom = DateTime.Now;
        //        _oProductOpeningStockModel.DateTo = DateTime.Now;
        //        return View(_oProductOpeningStockModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("ProductOpStockList" + ex.Message);
        //    }
        //}

        public ActionResult QRCodeDetails(string batchno,long rackid, long productid, string gradecode)
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                List<ViewProductOpStockDetails> _listViewProductOpStockDetails =new List<ViewProductOpStockDetails>();
                _listViewProductOpStockDetails = _iopstock.QRCodeDetails(batchno, rackid, productid, gradecode).Result;
                _oProductOpeningStockModel.ViewProductOpStockDetails = _listViewProductOpStockDetails;
                _oProductOpeningStockModel.RackNoList = Helper.ConvertObjectToSelectList(_iopstock.GetRackList(0).Result);
                return View("_ProductOpStockList", _oProductOpeningStockModel);

                //return View("_ProductOpStockList",_listViewProductOpStockDetails);
                //_oProductOpeningStockModel = new ProductOpeningStockModel();
                //List<ViewProductOpStockDetails> _listViewProductOpStockDetails = new List<ViewProductOpStockDetails>();
                //_listViewProductOpStockDetails = _iopstock.QRCodeDetails(batchno, rackid).Result;
                //_oProductOpeningStockModel.ViewProductOpStockDetails = _listViewProductOpStockDetails;
                //_oProductOpeningStockModel.RackNoList = Helper.ConvertObjectToSelectList(_iopstock.GetRackList(0).Result);
                //return View("_ProductOpStockList", _oProductOpeningStockModel);

            }
            catch (Exception ex)
            {
                return Json("GetJobworkDetails" + ex.Message);
            }
        }

        public ActionResult DeleteBatch(string batchno,long productid,long rackid)
        {
            try
            {
                int userid = HttpContext.Session.GetInt32("userid").Value;
                var result = _iopstock.Delete(batchno, userid, productid, rackid).Result;
                //return RedirectToAction("OpStockList");
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
        public JsonResult DeleteQRCode(int id)
        {
            try
            {
                int userid = HttpContext.Session.GetInt32("userid").Value;
                var result = _iopstock.DeleteQRCode(id, userid).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteQRCode " + ex.Message);
            }
        }
        public JsonResult CheckRackNo(string RackQRCode)
        {
            try
            {
                return Json(_iopstock.CheckRackNo(RackQRCode).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckRackNo" + ex.Message);
            }
        }
        public JsonResult CheckProductCode(string ProductQRCode)
        {
            try
            {
                return Json(_iopstock.CheckProductCode(ProductQRCode).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckProductCode" + ex.Message);
            }
        }
        public ActionResult ProductStockList()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
               // _oProductOpeningStockModel.ProductList = Helper.FillDropDownList_Empty();
                _oProductOpeningStockModel.GradeCodeList = Helper.ConvertObjectToSelectList(_iopstock.GetGradeCodeList().Result);
                _oProductOpeningStockModel.CategoryList = Helper.ConvertObjectToSelectList(_iopstock.GetProCategoryList().Result);
                _oProductOpeningStockModel.SubCategoryList = Helper.ConvertObjectToSelectList(_iopstock.GetAllProSubCategoryList().Result);
                _oProductOpeningStockModel.ProductStatusList = Helper.ConvertObjectToSelectList(_iopstock.GetProductStatusList().Result);
                _oProductOpeningStockModel.BrandList = Helper.ConvertObjectToSelectList(_iopstock.GetBrandList().Result);
                _oProductOpeningStockModel.FinishList = Helper.ConvertObjectToSelectList(_iopstock.GetFinishList().Result);
                _oProductOpeningStockModel.ThicknessList = Helper.ConvertObjectToSelectList(_iopstock.GetThicknessList().Result);
                _oProductOpeningStockModel.StockList = Helper.FillDropDownList_StockList();
                _oProductOpeningStockModel.Stock = 3;
                _oProductOpeningStockModel.ItemCodeList  = Helper.ConvertObjectToSelectList(_iopstock.GetItemCodeList().Result);
                _oProductOpeningStockModel.MasterFinishList = Helper.ConvertObjectToSelectList(_iopstock.GetMasterFinishList().Result);
                _oProductOpeningStockModel.AsOnDate = DateTime.Now;
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("ProductStockList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadProductStockData(ProductOpStockSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iopstock.LoadProductStockData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> MoveRack([FromBody] List<ProductOpeningStockModelForRackMove> OpStockM)
        {
            if (OpStockM == null || !OpStockM.Any())
            {
                return BadRequest("No data provided.");
            }
            try
            {
                List<ProductOpStockDetails> _lstProductOpStockDetails = new List<ProductOpStockDetails>();

                foreach (var onerecord in OpStockM)
                {
                    var _oProductOpStockDetails = new ProductOpStockDetails
                    {
                        ProductOpStockId = onerecord.ProductOpStockId,
                        RackId = onerecord.RackID
                    };
                    _lstProductOpStockDetails.Add(_oProductOpStockDetails);
                }

                string result = await _iopstock.MoveRack(_lstProductOpStockDetails);

                return Json(result);
            }
            catch (Exception ex)
            {
                // Consider using a more structured logging or error handling approach
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        public ActionResult CreateGradeChange()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.RackNoList = Helper.ConvertObjectToSelectList(_iopstock.GetRackList(0).Result);
                _oProductOpeningStockModel.GradeCodeList = Helper.ConvertObjectToSelectList(_iopstock.GetGradeCodeList().Result);
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("CreateGradeChange" + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> PutGradeChangeByQR([FromBody] ProductOpStockDetails _Model)
        {
            try
            {
                string result = "";
                _Model.UserId= HttpContext.Session.GetInt32("userid").Value;
                result = await _iopstock.PutGradeChangeByQR(_Model);
                ModelState.Clear();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("PutGradeChangeByQR " + ex.Message);
            }
        }

        public ActionResult MinMaxLevelReport()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
                _oProductOpeningStockModel.GradeCodeList = Helper.ConvertObjectToSelectList(_iopstock.GetGradeCodeList().Result);
                return View(_oProductOpeningStockModel);

            }
            catch (Exception ex)
            {
                return Json("ProductStockList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadMinMaxLevelData(ProductOpStockSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iopstock.LoadMinMaxLevelData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        public ActionResult MinimumLevelReport()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
                _oProductOpeningStockModel.GradeCodeList = Helper.ConvertObjectToSelectList(_iopstock.GetGradeCodeList().Result);
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("ProductStockList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadMinimumLevelData(ProductOpStockSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iopstock.LoadMinimumLevelData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        #region DelByQr
        public ActionResult DeleteProductByQR()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("DeleteProductByQR" + ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> CheckProductQRCode(string QRCode)
        {
            try
            {
                var result = await _iopstock.CheckProductQRCode(QRCode);
                return Json(result);
            }
            catch (Exception ex)
            {
                // Log the exception details if needed
                return StatusCode(500, new { message = "An error occurred while checking the QR code.", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProductByQR([FromBody] ProductOpStockLog _Model)
        {
            try
            {
                string result = "";
                _Model.UserId = HttpContext.Session.GetInt32("userid").Value;
                result = await _iopstock.DeleteProductByQR(_Model);
                ModelState.Clear();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteProductByQR" + ex.Message);
            }
        }

        #endregion

        //archi
        public ActionResult DeleteProductQRList()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();

                _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
                _oProductOpeningStockModel.UserList = Helper.ConvertObjectToSelectList(_iopstock.GetUserList().Result);

                _oProductOpeningStockModel.QRCodeDeleteDateTimeFrom = DateTime.Now.Date;
                _oProductOpeningStockModel.QRCodeDeleteDateTimeTo = DateTime.Now.Date;

                return View(_oProductOpeningStockModel);

            }
            catch (Exception ex)
            {
                return Json("DeleteProductQRList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadProductStockQRData(ProductOpStockSearch _obj)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iopstock.LoadProductStockQRData(_obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        public ActionResult ProductGradeChangeList()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();

                _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
                _oProductOpeningStockModel.UserList = Helper.ConvertObjectToSelectList(_iopstock.GetUserList().Result);

                _oProductOpeningStockModel.GradeUpdateTimeFrom = DateTime.Now.Date;
                _oProductOpeningStockModel.GradeUpdateTimeTo = DateTime.Now.Date;

                return View(_oProductOpeningStockModel);

            }
            catch (Exception ex)
            {
                return Json("ProductGradeChangeList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadProductGradeChangeData(ProductOpStockSearch _obj)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iopstock.LoadProductGradeChangeData(_obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public ActionResult ProductRackChangeList()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();

                _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
                _oProductOpeningStockModel.UserList = Helper.ConvertObjectToSelectList(_iopstock.GetUserList().Result);

                _oProductOpeningStockModel.MoveAwayTimeFrom = DateTime.Now.Date;
                _oProductOpeningStockModel.MoveAwayTimeTo = DateTime.Now.Date;

                return View(_oProductOpeningStockModel);

            }
            catch (Exception ex)
            {
                return Json("ProductRackChangeList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadProductRackChangeData(ProductOpStockSearch _obj)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iopstock.LoadProductRackChangeData(_obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public ActionResult QRSearch()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                return View();
            }
            catch (Exception ex)
            {
                return Json("QRSearchList " + ex.Message);
            }
        }

        [HttpGet]
        public IActionResult QRSearch_Partial(string QRCode)
        {
            try
            {
                var viewProductOpStockDetails = _iopstock.GetQRCodeList(QRCode).Result;
                return Json(viewProductOpStockDetails);

            }
            catch (Exception ex)
            {

                return Json(new { Error = "An error occurred: " + ex.Message });
            }
        }
        [HttpGet]
        public IActionResult DispatchList(string QRCode)
        {
            try
            {
                var result = _iopstock.GetDispatchList(QRCode).Result;
                return Json(result);

            }
            catch (Exception ex)
            {

                return Json(new { Error = "An error occurred: " + ex.Message });
            }
        }
        public JsonResult GetProductCodesByItemCode(string itemcode)
        {
            try
            {
                return Json(_iopstock.GetProductCodesByItemCode(itemcode).Result);
            }
            catch (Exception ex)
            {
                return Json("GetFItemCodeList " + ex.Message);
            }
        }

        public ActionResult QcScanVerified()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.GradeCode = "A";
                _oProductOpeningStockModel.GradeCodeList = Helper.ConvertObjectToSelectList(_iopstock.GetGradeCodeList().Result);
                _oProductOpeningStockModel.ErrorCodeList = Helper.ConvertObjectToSelectList(_iopstock.ErrorCodeList().Result);
                //_oProductOpeningStockModel.QCId = _iopstock.GetNewQCId().Result;
                List<ProductionQCVerifyMaster> _lstProductionQCVerifyMaster = new List<ProductionQCVerifyMaster>();
                _oProductOpeningStockModel.lstProductionQCVerifyMaster = _iopstock.GetQCVerifyMasterDetails().Result;
                _oProductOpeningStockModel.Remarks = _iopstock.GetRemarks().Result;
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("QcScanVerified " + ex.Message);
            }
        }

        //[HttpGet]
        //public async Task<IActionResult> QcScanVerified_Partial(string QRCode, string GradeCode, long ErrorCodeId)
        //{
        //    try
        //    {
        //        int VerifiedBy = HttpContext.Session.GetInt32("userid").Value;
        //        var result = await _iopstock.GetQcScanVerified(QRCode, VerifiedBy, ErrorCodeId, GradeCode);
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {

        //        return Json(new { StatusCode = 500, Message = "An error occurred: " + ex.Message });
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> PostQCVerify([FromBody] ProductOpeningStockModel _Model)
        {
            try
            {
                ProductionQCVerifyMaster _oProductionQCVerifyMaster = new ProductionQCVerifyMaster();
                ProductionQCVerifyChild _oProductionQCVerifyChild = new ProductionQCVerifyChild();
                List<ProductionQCVerifyChild> _lstProductionQCVerifyChild = new List<ProductionQCVerifyChild>();
                _oProductionQCVerifyMaster.SessionYear = Helper.Create_Session();
                _oProductionQCVerifyMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oProductionQCVerifyMaster.QCVerifyId = _Model.QCVerifyId;
                _oProductionQCVerifyMaster.QCId = _Model.QCId;
                _oProductionQCVerifyMaster.Remarks = _Model.Remarks;
                _oProductionQCVerifyMaster.QCDate = DateTime.Now.Date;
                _oProductionQCVerifyChild.GradeCode = _Model.GradeCode;
                _oProductionQCVerifyChild.ErrorCodeId = _Model.ErrorCodeId;                
                _oProductionQCVerifyChild.QRCode = _Model.QRCode;
                _oProductionQCVerifyChild.QCVerifyBy = HttpContext.Session.GetInt32("userid").Value;
                _oProductionQCVerifyChild.QCDateTime = DateTime.Now;
                _lstProductionQCVerifyChild.Add(_oProductionQCVerifyChild);
                _oProductionQCVerifyMaster.ProductionQCVerifyChild = _lstProductionQCVerifyChild;
                string result = "";
                result = await _iopstock.PostQCVerify(_oProductionQCVerifyMaster);
                ModelState.Clear();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("CreateOpStock " + ex.Message);
            }
        }
        public ActionResult QCVerifiedList()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.DateFrom = DateTime.Now.Date;
                _oProductOpeningStockModel.DateTo = DateTime.Now.Date;
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("ProductRackChangeList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadQCVerifiedData(ProductOpStockSearch _obj)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _obj.searchValue = Request.Form["search[value]"].FirstOrDefault();
                var result = _iopstock.LoadQCVerifiedData(_obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult UpdateQCStatus([FromBody] ProductionQCVerifyMaster _oProductionQCVerifyMaster)
        {
            try
            {
                string result = "";
                result = _iopstock.UpdateQCStatus(_oProductionQCVerifyMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }
        public ActionResult QRListAfterQC_Partial(long QCVerifyId)
        {
            try
            {
                List<ViewProductionQCVerifyDetails> _lstViewProductionQCVerifyDetails = new List<ViewProductionQCVerifyDetails>();
                _lstViewProductionQCVerifyDetails = _iopstock.QRListAfterQC(QCVerifyId).Result;
                return View("_QRListAfterQC", _lstViewProductionQCVerifyDetails);
            }
            catch (Exception ex)
            {
                return Json("QRListAfterQC_Partial" + ex.Message);
            }
        }
        public ActionResult ProductionReport()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.DateFrom = DateTime.Now.Date;
                _oProductOpeningStockModel.DateTo = DateTime.Now.Date;
                _oProductOpeningStockModel.PressList = Helper.ConvertObjectToSelectList(_iopstock.GetPressList().Result);
                //_oProductOpeningStockModel.ReportTypeList = Helper.ConvertObjectToSelectList(_iopstock.GetPRDReportTypeList().Result);
                _oProductOpeningStockModel.ThicknessList = Helper.ConvertObjectToSelectList(_iopstock.GetThicknessList().Result);
                _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("ProductionReport" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadProductionReport(ProductOpStockSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();
                var result = _iopstock.LoadProductionReport(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult RemoveQR([FromBody] ProductionQCVerifyChild model)
        {
            try
            {
                string result = "";
                model.QCVerifyBy = HttpContext.Session.GetInt32("userid").Value;
                result = _iopstock.RemoveQR(model).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("RemoveQR" + ex.Message);
            }
        }
        public ActionResult BalanceQRForQC()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.DateFrom = DateTime.Now.Date;
                _oProductOpeningStockModel.DateTo = DateTime.Now.Date;
                _oProductOpeningStockModel.PressList = Helper.ConvertObjectToSelectList(_iopstock.GetPressList().Result);
                //_oProductOpeningStockModel.ReportTypeList = Helper.ConvertObjectToSelectList(_iopstock.GetPRDReportTypeList().Result);
                _oProductOpeningStockModel.ThicknessList = Helper.ConvertObjectToSelectList(_iopstock.GetThicknessList().Result);
                _oProductOpeningStockModel.ProductList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("ProductionReport" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadBalanceQRForQC(ProductOpStockSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();
                var result = _iopstock.LoadBalanceQRForQC(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public ActionResult QCItemWiseList()
        {
            try
            {
                _oProductOpeningStockModel = new ProductOpeningStockModel();
                _oProductOpeningStockModel.BrandList = Helper.ConvertObjectToSelectList(_iopstock.GetBrandList().Result);
                _oProductOpeningStockModel.ThicknessList = Helper.ConvertObjectToSelectList(_iopstock.GetThicknessList().Result);
                _oProductOpeningStockModel.ProductCodeList = Helper.ConvertObjectToSelectList(_iopstock.GetProductList().Result);
                _oProductOpeningStockModel.FinishList = Helper.ConvertObjectToSelectList(_iopstock.GetFinishList().Result);
                _oProductOpeningStockModel.PartyList = Helper.ConvertObjectToSelectList(_iopstock.BuyerList().Result);
                _oProductOpeningStockModel.QCIdList = Helper.ConvertObjectToSelectList(_iopstock.QCIdList().Result);
                _oProductOpeningStockModel.ItemCodeList = Helper.ConvertObjectToSelectList(_iopstock.GetItemCodeList().Result);

                _oProductOpeningStockModel.DateFrom = DateTime.Now.Date;
                _oProductOpeningStockModel.DateTo = DateTime.Now.Date;
                return View(_oProductOpeningStockModel);
            }
            catch (Exception ex)
            {
                return Json("ProductRackChangeList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadQCItemWiseData(ProductOpStockSearch _obj)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _obj.searchValue = Request.Form["search[value]"].FirstOrDefault();
                var result = _iopstock.LoadQCItemWiseData(_obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public ActionResult UpdateQRStatus(string qrcode)
        {
            try
            {
                int userid = HttpContext.Session.GetInt32("userid").Value;
                var result = _iopstock.UpdateQRStatus(qrcode, userid).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("UpdateQRStatus" + ex.Message);
            }
        }

        public JsonResult GetNewQCId()
        {
            try
            {
                return Json(_iopstock.GetNewQCId().Result);
            }
            catch (Exception ex)
            {
                return Json("GetFItemCodeList " + ex.Message);
            }
        }
        public JsonResult GetQCDetails(long QCId)
        {
            try
            {
                return Json(_iopstock.GetQCDetails(QCId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetFItemCodeList " + ex.Message);
            }
        }
        [HttpGet]
        public IActionResult BackInStock(string QRCode)
        {
            try
            {
                var result = _iopstock.BackInStock(QRCode).Result;
                return Json(result);

            }
            catch (Exception ex)
            {

                return Json(new { Error = "An error occurred: " + ex.Message });
            }
        }
    }
}
