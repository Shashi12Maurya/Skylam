using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.ProductGRN.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using ERP.Web.Areas.BatchRecipe.Models;
using ERP.Business;
using ERP.Web.Areas.ReceiveOrder.Models;
using ERP.Web.Areas.FolderProduction.Models;
using ERP.Web.Areas.Product.Models;

namespace ERP.Web.Areas.ProductGRN.Controllers
{
    [AuthLogin]
    [Area("ProductGRN")]
    public class ProductGRNController : Controller
    {
        ProductGRNModel _oProductGRNModel = new ProductGRNModel();
        IHostingEnvironment _env;
        IProductGRNContract _igrn;

        public ProductGRNController(IHostingEnvironment env, IProductGRNContract g)
        {
            _env = env;
            _igrn = g;
        }

        [HttpGet]
        public ActionResult CreateProductGRN()
        {
            try
            {
                _oProductGRNModel = new ProductGRNModel();
                _oProductGRNModel.ProductGRNDate = DateTime.Now.Date;
                _oProductGRNModel.ProductGRNNo = _igrn.GetNewProductGRNNO().Result;
                _oProductGRNModel.BranchList = Helper.ConvertObjectToSelectList(_igrn.GetListBranch().Result);
                _oProductGRNModel.SupplierList = Helper.ConvertObjectToSelectList(_igrn.GetSupplierList().Result);
                _oProductGRNModel.ProductPONoList = Helper.FillDropDownList_Empty();
                _oProductGRNModel.BillDate = DateTime.Now.Date;
                _oProductGRNModel.ChallanDate = DateTime.Now.Date;
                _oProductGRNModel.CurrentDate = DateTime.Now.Date.AddDays(1);
                _oProductGRNModel.ProductGRNDate = DateTime.Now.Date;
                _oProductGRNModel.EditMode = 0;
                return View(_oProductGRNModel);
            }
            catch (Exception ex)
            {
                return Json("CreateGRN " + ex.Message);
            }
        }

        public JsonResult GetPONoListAgainstDate(long suppid, DateTime grndate, long branchid)
        {
            try
            {
                ProductGRNSearch search = new ProductGRNSearch();
                search.SupplierId = suppid;
                search.GRNDateTo = grndate;
                search.BranchId= branchid;
                return Json(_igrn.GetPONoListAgainstDate(search).Result);
            }
            catch (Exception ex)
            {
                return Json("GetPONoList " + ex.Message);
            }
        }

        public ActionResult CreateProductGRN_Partial(long[] poids)
        {
            try
            {
                List<ViewProductPOForProductGRN> _vpochild = new List<ViewProductPOForProductGRN>();
                _vpochild = _igrn.GetMultiPOChildRecord(poids).Result;

                List<ProductGRNModel> _ListgrnModel = new List<ProductGRNModel>();
                ProductGRNModel _grnmodel;

                for (int i = 0; i < _vpochild.Count; i++)
                {
                    _grnmodel = new ProductGRNModel();
                    _grnmodel.ProductPOChildId = _vpochild[i].ProductPOChildId;
                    _grnmodel.FItemId = _vpochild[i].FItemId;
                    //_grnmodel.SizeId = _vpochild[i].SizeId ;
                    //_grnmodel.ColorId = _vpochild[i].ColorId;
                    _grnmodel.ProductName = _vpochild[i].Name;
                    _grnmodel.ProductCode = _vpochild[i].Code;
                    _grnmodel.ProductPOQty = string.Format("{0:0.000}", _vpochild[i].ProductPOQty);
                    _grnmodel.ReceivedGRNQty = _vpochild[i].GRNQty ;
                    _grnmodel.GRNQty = 0;
                    _grnmodel.Balance = (_vpochild[i].ProductPOQty - _grnmodel.ReceivedGRNQty);
                    _grnmodel.Rate = _vpochild[i].ProductPORate;
                    _grnmodel.Amount = 0.00;
                    _grnmodel.ProductPONo = _vpochild[i].ProductPONo;
                    _grnmodel.BranchId = _vpochild[i].BranchId;
                    _grnmodel.TaxId = _vpochild[i].TaxId;
                    _grnmodel.TaxFullName = _vpochild[i].TaxFullName;
                    _grnmodel.TaxPer = _vpochild[i].TaxPer;
                    _grnmodel.CGSTPer = _vpochild[i].CGSTPer;
                    _grnmodel.CGSTAmt = 0;
                    _grnmodel.SGSTAmt = 0;
                    _grnmodel.SGSTPer = _vpochild[i].SGSTPer;
                    _grnmodel.CGSTAmt = 0;
                    _grnmodel.IGSTAmt = 0;
                    _grnmodel.IGSTPer = _vpochild[i].IGSTPer;
                    _grnmodel.CGSTAmt = 0;
                    lock (_ListgrnModel)
                    {
                        _ListgrnModel.Add(_grnmodel);
                    }
                }
                return View("_CreateProductGRN_multipo", _ListgrnModel);
            }
            catch (Exception ex)
            {
                return Json("CreateGRN_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveGRN([FromBody] ProductGRNModel GRNM)
        {
            try
            {
                bool status = false;
                ProductGRNMaster grnMaster = new ProductGRNMaster();
                grnMaster.ProductGRNId = GRNM.ProductGRNId;
                grnMaster.ProductGRNDate = GRNM.ProductGRNDate;
                grnMaster.ProductGRNNo = GRNM.ProductGRNNo;
                grnMaster.ProductGRNSNo = GRNM.ProductGRNSNo;
                grnMaster.BranchId = GRNM.BranchId;
                grnMaster.SupplierId = GRNM.SupplierId;
                grnMaster.BillNo = GRNM.BillNo;
                grnMaster.BillDate = GRNM.BillDate;
                grnMaster.ChallanNo = GRNM.ChallanNo;
                grnMaster.ChallanDate = GRNM.ChallanDate;
                grnMaster.ReferenceNumber = GRNM.ReferenceNumber;
                grnMaster.VehicleNo = GRNM.VehicleNo;
                grnMaster.DriverName = GRNM.DriverName;
                grnMaster.Remark = GRNM.Remark;
                grnMaster.TotalQty = GRNM.TotalQty;
                grnMaster.TotalAmount = GRNM.TotalAmount;
                grnMaster.TotalCGSTAmt = GRNM.TotalCGSTAmt;
                grnMaster.TotalSGSTAmt = GRNM.TotalSGSTAmt;
                grnMaster.TotalIGSTAmt = GRNM.TotalIGSTAmt;
                grnMaster.TotalTaxAmt = GRNM.TotalTaxAmt;
                grnMaster.TotalAmtAfterTax = GRNM.TotalAmtAfterTax;
                grnMaster.GrandTotal = GRNM.TotalAmtAfterTax;

                grnMaster.EntryDate = DateTime.Now;
                grnMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                grnMaster.SessionYear = Helper.Create_Session();
                ProductGRNChild _grnchild;
                List<ProductGRNChild> icollection = new List<ProductGRNChild>();
                int sno = 1;
                for (int i = 0; i < GRNM.ProductGRNChildModel.Count; i++)
                {
                    if (GRNM.ProductGRNChildModel[i].GRNQty <= 0) { continue; }
                    _grnchild = new ProductGRNChild();
                    _grnchild.ProductGRNChildId = 0;
                    _grnchild.ProductGRNId = grnMaster.ProductGRNId;
                    _grnchild.ProductPOChildId = GRNM.ProductGRNChildModel[i].ProductPOChildId;
                    _grnchild.FItemId = GRNM.ProductGRNChildModel[i].FItemId;
                    _grnchild.GRNQty = GRNM.ProductGRNChildModel[i].GRNQty;
                    _grnchild.SNo = sno;
                    _grnchild.Rate = GRNM.ProductGRNChildModel[i].Rate;
                    _grnchild.Amount = GRNM.ProductGRNChildModel[i].Amount;
                    _grnchild.TaxId = GRNM.ProductGRNChildModel[i].TaxId;

                    _grnchild.CGSTPer = GRNM.ProductGRNChildModel[i].CGSTPer;
                    _grnchild.CGSTAmt = GRNM.ProductGRNChildModel[i].CGSTAmt;

                    _grnchild.SGSTPer = GRNM.ProductGRNChildModel[i].SGSTPer;
                    _grnchild.SGSTAmt = GRNM.ProductGRNChildModel[i].SGSTAmt;

                    _grnchild.IGSTPer = GRNM.ProductGRNChildModel[i].IGSTPer;
                    _grnchild.IGSTAmt = GRNM.ProductGRNChildModel[i].IGSTAmt;

                    _grnchild.AmtAfterTax = GRNM.ProductGRNChildModel[i].AmtAfterTax;
                    _grnchild.ProductPOChildId = GRNM.ProductGRNChildModel[i].ProductPOChildId;

                    _grnchild.SizeId = GRNM.ProductGRNChildModel[i].SizeId;
                    _grnchild.ColorId = GRNM.ProductGRNChildModel[i].ColorId;
                    lock (icollection)
                    {
                        icollection.Add(_grnchild);
                    }
                    sno++;
                }
                grnMaster.ProductGRNChild = icollection;
                string result = _igrn.Post(grnMaster).Result;
                status = true;
                return Json(new { status = status });
            }
            catch (Exception ex)
            {
                return Json("SaveGRN " + ex.Message);
            }
        }

        public ActionResult ProductGRNList()
        {
            try
            {
                _oProductGRNModel = new ProductGRNModel();
                _oProductGRNModel.BranchList = Helper.ConvertObjectToSelectList(_igrn.GetListBranch().Result);
                _oProductGRNModel.SupplierList = Helper.ConvertObjectToSelectList(_igrn.GetSupplierList().Result);
                _oProductGRNModel.ProductCodeList = Helper.ConvertObjectToSelectList(_igrn.GetProductList(0).Result);

                _oProductGRNModel.FitemCategoryList = Helper.ConvertObjectToSelectList(_igrn.GetProCategoryList().Result);
                _oProductGRNModel.FitemSubCategoryList = Helper.ConvertObjectToSelectList(_igrn.GetMultiLevelSubCat().Result);
                _oProductGRNModel.GRNDateFrom = DateTime.Now.Date;
                _oProductGRNModel.GRNDateTo = DateTime.Now.Date;
                return View(_oProductGRNModel);
            }
            catch (Exception ex)
            {
                return Json("GRNList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataGRNList(ProductGRNSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _igrn.LoadDataGRNList(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("" + ex.Message);
            }
        }
        public ActionResult RacKList()
        {
            try
            {
                _oProductGRNModel = new ProductGRNModel();
                _oProductGRNModel.RackNoList = Helper.ConvertObjectToSelectList(_igrn.GetRackList().Result);

                return View("_CreateQR", _oProductGRNModel);
            }
            catch (Exception ex)
            {
                return Json("GRNList " + ex.Message);
            }
        }


        public ActionResult CreateGRNQR(long ProductGRNChildId, long RackID)
        {
            try
            {
                ProductGRNQRLog _grnmodel = new ProductGRNQRLog();

                // Get one item (or the first one)
                var _vpochildList = _igrn.CreateGRNQR(ProductGRNChildId).Result;
                _oProductGRNModel.ViewProductGRNList = _vpochildList;
                _grnmodel.EntryDate = DateTime.Now;
                _grnmodel.UserId = HttpContext.Session.GetInt32("userid").Value;
                _grnmodel.SessionYear = Helper.Create_Session();
                if (_vpochildList != null )
                {
                    var item = _vpochildList;

                    _grnmodel.ProductPOChildId = item.ProductPOChildId;
                    _grnmodel.ProductGRNId = item.ProductGRNId;
                    _grnmodel.ProductGRNChildId = item.ProductGRNChildId;
                    _grnmodel.FItemId = item.FItemId;
                   _grnmodel.SizeId = item.SizeId;
                   _grnmodel.ColorId = item.ColorId;
                    _grnmodel.SNo = item.SNo;
                    _grnmodel.Rate = item.Rate;
                    _grnmodel.Amount = item.Amount;
                    _grnmodel.GRNQty = item.GRNQty;
                    _grnmodel.TaxId = item.TaxId;
                    _grnmodel.CGSTPer = item.CGSTPer;
                    _grnmodel.CGSTAmt = item.CGSTAmt;
                    _grnmodel.SGSTPer = item.SGSTPer;
                    _grnmodel.SGSTAmt = item.SGSTAmt;
                    _grnmodel.IGSTPer = item.IGSTPer;
                    _grnmodel.IGSTAmt = item.IGSTAmt;
                    _grnmodel.AmtAfterTax = item.AmtAfterTax;
                    _grnmodel.RackID = RackID;
                    _grnmodel.ProductGRNQRLogId = 0;
                }
                string result = _igrn.PostQR(_grnmodel).Result;
            
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Json("CreateGRN_Partial " + ex.Message);
            }
        }

      
        public ActionResult QRCodeDetails(long productGRNChildId)
        {
            try
            {
                _oProductGRNModel = new ProductGRNModel();
                List<ViewProductOpStockDetails> _listViewProductOpStockDetails = new List<ViewProductOpStockDetails>();
                _listViewProductOpStockDetails = _igrn.QRCodeDetails(productGRNChildId).Result;
                _oProductGRNModel.ViewProductOpStockDetails = _listViewProductOpStockDetails;
                return View("_ProductGRNQRCode", _oProductGRNModel);

            }
            catch (Exception ex)
            {
                return Json("GetJobworkDetails" + ex.Message);
            }
        }
        public JsonResult GetProductCodeList(long subcatId)
        {
            try
            {
                return Json(_igrn.GetProductList(subcatId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductCodeList " + ex.Message);
            }
        }

        [HttpGet]
        public JsonResult GetSubCategoryList(long catid)
        {
            try
            {
                return Json(_igrn.GetProSubCategoryList(catid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSubCategoryList " + ex.Message);
            }
        }
        public ActionResult Delete(long id)
        {
            try
            {
                var result = _igrn.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
    }
}

