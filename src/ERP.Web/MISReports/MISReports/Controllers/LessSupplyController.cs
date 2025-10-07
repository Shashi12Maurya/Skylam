using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.LessSupply.Models;
using ERP.Web.Areas.Product.Models;
using ERP.Web.Areas.ProductPO.Models;
using ERP.Web.Areas.SaleOrder.Models;
using FastMember;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web
{
    [AuthLogin]
    [Area("MISReports")]
    public class LessSupplyController : Controller
    {
        LessSupplyModel _LessSupplierModel = new LessSupplyModel();

        IHostingEnvironment _env;
        ILessSupplyContract _ilesssupplier;

        public LessSupplyController(IHostingEnvironment env, ILessSupplyContract LessSupplier)
        {
            _env = env;
            _ilesssupplier = LessSupplier;
        }

     
        public ActionResult LessSupplyReport()
        {
            try
            {
                _LessSupplierModel = new LessSupplyModel();
                _LessSupplierModel.FitemCategoryList = Helper.ConvertObjectToSelectList(_ilesssupplier.GetProCategoryList().Result);
                _LessSupplierModel.FitemSubCategoryList = Helper.FillDropDownList_Empty();
              _LessSupplierModel.ProductCodeList = Helper.ConvertObjectToSelectList(_ilesssupplier.GetProductList(0).Result);
                _LessSupplierModel.PartyList = Helper.ConvertObjectToSelectList(_ilesssupplier.GetBuyerCodeList().Result);
                _LessSupplierModel.OrderNoList = Helper.FillDropDownList_Empty();
                _LessSupplierModel.ItemCodeList = Helper.ConvertObjectToSelectList(_ilesssupplier.GetItemCodeList().Result);
                _LessSupplierModel.OrderDateFrom = DateTime.Now.Date;
                _LessSupplierModel.OrderDateTo = DateTime.Now.Date;
                return View(_LessSupplierModel);
            }
            catch (Exception ex)
            {
                return Json("OrderSheetCloseList " + ex.Message);
            }
        }
        public JsonResult GetOrderNoList(long buyerid)
        {
            try
            {
                return Json(_ilesssupplier.GetOrderNoList(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetOrderNoList " + ex.Message);
            }
        }


        [HttpGet]
        public JsonResult GetSubCategoryList(long catid)
        {
            try
            {
                return Json(_ilesssupplier.GetProSubCategoryList(catid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSubCategoryList " + ex.Message);
            }
        }
        public JsonResult GetProductCodeList(long subcatId)
        {
            try
            {
                return Json(_ilesssupplier.GetProductCodeList(subcatId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductCodeList " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LessSupplierList(LessSupplySearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();
                _Obj.UserId = HttpContext.Session.GetInt32("userid").Value;
                var result = _ilesssupplier.LoadLessSupplierList(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
    }
}