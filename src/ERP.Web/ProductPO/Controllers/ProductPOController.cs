using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.ProductPO.Models;
using ERP.Web.Areas.ProductPO.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Web.Areas.ProductPO.Controllers
{
    [AuthLogin]
    [Area("ProductPO")]
    public class ProductPOController : Controller
    {
        ProductPOMaster _oProductPOMaster = new ProductPOMaster();
        IHostingEnvironment _env;
        IProductPOContract _iIProductPO;
        ProductPOModel _oProductPOModel = new ProductPOModel();

        public ProductPOController(IHostingEnvironment env, IProductPOContract _IIProductPO)
        {
            _env = env;
            _iIProductPO = _IIProductPO;
        }

        #region ProductPO
        public ActionResult CreateProductPO()
        {
            try
            {
                _oProductPOModel = new ProductPOModel();
                _oProductPOModel.POTypeList = Helper.ConvertObjectToSelectList(_iIProductPO.GetPOTypeList().Result);
                _oProductPOModel.EditMode = 0;
                _oProductPOModel.BranchList = Helper.ConvertObjectToSelectList(_iIProductPO.GetListBranch().Result);
                _oProductPOModel.SupplierList = Helper.ConvertObjectToSelectList(_iIProductPO.GetSupplierList().Result);
                _oProductPOModel.TaxList = Helper.ConvertObjectToSelectList(_iIProductPO.FillTax().Result);
                _oProductPOModel.Dldate = DateTime.Now.Date;
                _oProductPOModel.ProductPODate = DateTime.Now.Date;
                _oProductPOModel.POTypeId = 1;
                _oProductPOModel.PaymentTermList = Helper.ConvertObjectToSelectList_WithText(_iIProductPO.GetListPOPT().Result);
                _oProductPOModel.DeliveryTermList = Helper.ConvertObjectToSelectList_WithText(_iIProductPO.GetListPODT().Result);
                _oProductPOModel.TransportList = Helper.ConvertObjectToSelectList_WithText(_iIProductPO.GetListPOT().Result);
                _oProductPOModel.SupplierCurrencyList = Helper.FillDropDownList_Empty();
                _oProductPOModel.ProductList = Helper.ConvertObjectToSelectList(_iIProductPO.GetProductList(0).Result);
                _oProductPOModel.ProductPONo = _iIProductPO.GetNewProductPONO().Result;
                return View(_oProductPOModel);
            }
            catch (Exception ex)
            {
                return Json("CreatePO " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Save([FromBody] ProductPOModel PO)
        {
            try
            {
                bool status = false;
                ProductPOMaster POM = new ProductPOMaster();
                if (PO.EditMode == 1)
                {
                    POM.ProductPOId = PO.ProductPOId;
                    POM.ProductPONo = PO.ProductPONo;
                    POM.ProductPOSNo = PO.ProductPOSNo;
                    POM.SessionYear = PO.SessionYear;
                }
                else
                {
                    POM.ProductPOId = 0;
                    POM.ProductPONo = PO.ProductPONo;
                    POM.SessionYear = PO.SessionYear;
                }
                POM.POTypeId = PO.POTypeId;
                POM.BranchId = PO.BranchId;
                POM.SupplierId = PO.SupplierId;
                POM.CurrencyId = PO.SupplierCurrencyId;
                POM.ProductPODate = PO.ProductPODate;
                POM.DLDate = PO.Dldate;
                POM.PaymentTerm = PO.PT;
                POM.DeliveryTerm = PO.DT;
                POM.Transport = PO.POTransport;

                if (PO.PORemark == "") { POM.Remark = "-"; }
                else { POM.Remark = PO.PORemark; }
                if (PO.Declaration == "") { POM.Declaration = "-"; }
                else { POM.Declaration = PO.Declaration; }
                if (PO.ForAnyQuery == "") { POM.ForAnyQuery = "-"; }
                else { POM.ForAnyQuery = PO.ForAnyQuery; }
                POM.TotalIGST = PO.TotalIGST;
                POM.TotalCGST = PO.TotalCGST;
                POM.TotalSGST = PO.TotalSGST;
                POM.AMTWords = PO.Amtwords;
                POM.TotalAmtAfterTax = PO.TotalAmtAfterTax;
                POM.SH = PO.SH;
                POM.Freight = PO.Freight;
                POM.Other = PO.Other;
                POM.RoundOff = PO.RoundOff;
                POM.NetAmount = PO.NetAmount;
                POM.UserId = HttpContext.Session.GetInt32("userid").Value;
                POM.EntryDate = DateTime.Now.Date;
                POM.SessionYear = Helper.Create_Session();
                POM.RMTotal = PO.RMTotal;
                POM.TaxAmount = PO.TaxAmount;
                ProductPOChild _pochild;
                List<ProductPOChild> icollection = new List<ProductPOChild>();
                for (int i = 0; i < PO.ProductPOChildModel.Count; i++)
                {
                    _pochild = new ProductPOChild();
                    _pochild.ProductPOChildId = 0;
                    _pochild.ProductPOId = POM.ProductPOId;
                    _pochild.FItemId = PO.ProductPOChildModel[i].FItemId;
                    _pochild.ProductPOQty = PO.ProductPOChildModel[i].Qty;
                    _pochild.ProductPORate = PO.ProductPOChildModel[i].ProductPORate;
                    _pochild.ProductPOAmount = PO.ProductPOChildModel[i].ProductPOAmount;
                    _pochild.HSNCode = PO.ProductPOChildModel[i].HSNCode;
                    _pochild.TaxId = PO.ProductPOChildModel[i].TaxId;
                    _pochild.IGSTPer = PO.ProductPOChildModel[i].IGSTPer;
                    _pochild.IGSTAmt = PO.ProductPOChildModel[i].IGSTAmt;
                    _pochild.CGSTPer = PO.ProductPOChildModel[i].CGSTPer;
                    _pochild.CGSTAmt = PO.ProductPOChildModel[i].CGSTAmt;
                    _pochild.SGSTPer = PO.ProductPOChildModel[i].SGSTPer;
                    _pochild.SGSTAmt = PO.ProductPOChildModel[i].SGSTAmt;
                    _pochild.AmtAfterTax = PO.ProductPOChildModel[i].AmtAfterTax;
                    icollection.Add(_pochild);
                }
                POM.ProductPOChild = icollection;
                APIPostResponse aPIPostResponse = new APIPostResponse();
               aPIPostResponse = _iIProductPO.Post(POM).Result;
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public JsonResult GetTaxRate(int taxid)
        {
            try
            {
                return Json(_iIProductPO.GetTaxRate(taxid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetTaxRate " + ex.Message);
            }
        }

        public JsonResult GetCurrencyofSupplier(long suppid)
        {
            try
            {
                return Json(_iIProductPO.GetCurrencyofSupplier(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetCurrencyofSupplier " + ex.Message);
            }
        }

        public JsonResult GetBranchDetails(int branchid)
        {
            try
            {
                return Json(_iIProductPO.GetBranchDetails(branchid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBranchDetails " + ex.Message);
            }
        }

        public JsonResult GetSupplierDetails(int suppid)
        {
            try
            {
                return Json(_iIProductPO.GetSupplierDetails(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSupplierDetails " + ex.Message);
            }
        }

        public JsonResult GetAmtinWords(string value)
        {
            try
            {
                return Json(Helper.ConvertDoubletoWords(value));
            }
            catch (Exception ex)
            {
                return Json("GetAmtinWords " + ex.Message);
            }
        }

        public JsonResult RefreshBranch()
        {
            try
            {
                return Json(_iIProductPO.GetListBranch().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshBranch " + ex.Message);
            }
        }
        public JsonResult RefreshSupplier()
        {
            try
            {
                return Json(_iIProductPO.GetSupplierList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshSupplier " + ex.Message);
            }
        }

        public JsonResult GetSupplierCurrencyList(long suppid)
        {
            try
            {
                return Json(_iIProductPO.GetSupplierCurrencyList(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSupplierCurrencyList " + ex.Message);
            }
        }

        public JsonResult GetFitemDetails(long fitemid)
        {
            try
            {
                var productdetails = _iIProductPO.GetFitemDetails(fitemid).Result;
                return Json(productdetails);
            }
            catch (Exception ex)
            {
                return Json("GetFitemDetails" + ex.Message);
            }
        }
        public ActionResult ProductPOList()
        {
            try
            {
                _oProductPOModel = new ProductPOModel();
                _oProductPOModel.BranchList = Helper.ConvertObjectToSelectList(_iIProductPO.GetListBranch().Result);
                _oProductPOModel.SupplierList = Helper.ConvertObjectToSelectList(_iIProductPO.GetSupplierList().Result);
                _oProductPOModel.ProductPONoList = Helper.ConvertObjectToSelectList(_iIProductPO.GetProductPONoList().Result);
                _oProductPOModel.DateFrom = DateTime.Now.Date;
                _oProductPOModel.DateTo = DateTime.Now.Date;
                return View(_oProductPOModel);
            }
            catch (Exception ex)
            {
                return Json("ProductPOList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(ProductPOSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();
                var result = _iIProductPO.LoadData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("ProductPOList" + ex.Message);
            }
        }
        #endregion
    }
}
