using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.MasterCodeRM.Models;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using ERP.Business;
using ERP.Web.Areas.Dryer.Models;
using ERP.Web.Areas.Product.Models;
using ERP.Web.Areas.AcrylicProduction.Models;
using Microsoft.AspNetCore.Http;

namespace ERP.Web.Areas.MasterCodeRM.Controllers
{
    [AuthLogin]
    [Area("MasterCodeRM")]
    public class MasterCodeRMController : Controller
    {
        MasterCodeRMModel _MCodeRmmodel = new MasterCodeRMModel();
        IHostingEnvironment _env;
        IMasterCodeRMContract _iMCodeRm;

        public MasterCodeRMController(IHostingEnvironment env, IMasterCodeRMContract MasterCodeRM)
        {
            _env = env;
            _iMCodeRm = MasterCodeRM;
        }
        
        public ActionResult MasterCodeRM()
        {
            try
            {

                _MCodeRmmodel.RawMaterialList = Helper.ConvertObjectToSelectList(_iMCodeRm.GetRawMaterialList().Result);
                return View(_MCodeRmmodel);
            }
            catch (Exception ex)
            {
                return Json(" ProductHSNList " + ex.Message);
            }
        }

        public ActionResult MasterCodeList_Partial(String search)
        {
            try
            {
                return PartialView("_MasterCodeList", _iMCodeRm.GetMasterCodeList(search).Result);
            }
            catch (Exception ex)
            {
                return Json(" ProductHSNList_Partial " + ex.Message);
            }
        }

        public ActionResult MasterRMList(long id, string masterCode, long masterCodeRMId)
        {
            try
            {
                MasterCodeRMModel _MCodeRmmodel = new MasterCodeRMModel();
                _MCodeRmmodel.RawMaterialList = Helper.ConvertObjectToSelectList(_iMCodeRm.GetRawMaterialList().Result);
                _MCodeRmmodel.RItem_ID = id;
                _MCodeRmmodel.MasterCode = masterCode;  // ⬅️ add master code
                _MCodeRmmodel.MasterCodeRMId = masterCodeRMId;  // ⬅️ add master code

                return PartialView("_MasterRMPartial", _MCodeRmmodel);
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult SaveRM(MasterCodeRMModel model)
        {
            try
            {
                string result = "";
                TblMasterCodeRM _oTblMasterCodeRM = new TblMasterCodeRM();

                if (model.MasterCodeRMId > 0)
                {
                    // For Update
                    _oTblMasterCodeRM.MasterCodeRMId = model.MasterCodeRMId;
                    _oTblMasterCodeRM.MasterCode = model.MasterCode;
                }
                else
                {
                    // For New Insert
                    _oTblMasterCodeRM.MasterCodeRMId = _iMCodeRm.GetMasterCodeRMId().Result;
                    _oTblMasterCodeRM.MasterCode = model.MasterCode;
                }

                // Common Properties
                _oTblMasterCodeRM.RItem_ID = model.RItem_ID;
                _oTblMasterCodeRM.SessionYear = Helper.Create_Sort_Session();
                _oTblMasterCodeRM.UserId = HttpContext.Session.GetInt32("userid") ?? 0;
                _oTblMasterCodeRM.EntryDate = DateTime.Now.Date;

                // Save
                if (model.MasterCodeRMId > 0)
                {
                    result = _iMCodeRm.Put(_oTblMasterCodeRM).Result;
                }
                else
                {
                    result = _iMCodeRm.Post(_oTblMasterCodeRM).Result;
                    ModelState.Clear();
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { message = "Save failed", error = ex.Message });
            }
        }



        //public ActionResult DeleteProductHSN(int id)
        //{
        //    try
        //    {
        //        _iproductHSN.Delete(id);
        //        return RedirectToAction("ProductHSNList");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("DeleteProductHSN " + ex.Message);
        //    }
        //}

        //[HttpPost]
        //public ActionResult CreateProductHSN(ProductHSNModel HSN)
        //{
        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            int duplicate = 0;
        //            duplicate = _iproductHSN.CheckDuplicate(HSN.ProductHSNCode).Result;
        //            if (duplicate == 0)
        //            {

        //                ProductHSNDetails _HSNMapping = new ProductHSNDetails();
        //                _HSNMapping.ProductHSNId = _iproductHSN.GetNewProductHSNId ().Result;
        //                _HSNMapping.ProductTaxId = HSN.ProductTaxId;
        //                _HSNMapping.ProductHSNCode = HSN.ProductHSNCode;
        //                _HSNMapping.Remark  = HSN.Remark;
        //                string result = _iproductHSN.Post(_HSNMapping).Result;
        //                ModelState.Clear();
        //                return Ok(result);
        //            }
        //            else
        //            {
        //                return BadRequest("1");
        //            }
        //        }
        //        return View(HSN);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("CreateProductHSN " + ex.Message);
        //    }
        //}

        //[HttpPost, ActionName("EditProductHSN")]
        //public IActionResult EditProductHSNMapping(ProductHSNModel HSN)
        //{
        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            ProductHSNDetails _HSNMapping = new ProductHSNDetails();
        //            _HSNMapping.ProductHSNId = HSN.ProductHSNId;
        //            _HSNMapping.ProductTaxId = HSN.ProductTaxId;
        //            _HSNMapping.ProductHSNCode = HSN.ProductHSNCode;
        //            _HSNMapping.Remark  = HSN.Remark;
        //            string result = _iproductHSN.Put(_HSNMapping).Result;
        //            ModelState.Clear();
        //            return Ok(result);
        //        }
        //        return View(HSN);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("EditProductHSNMapping " + ex.Message);
        //    }
        //}

        //public JsonResult RefreshProductTax()
        //{ 
        //    try
        //    {
        //        return Json(_iproductHSN.GetProductTaxList().Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("RefreshProductTex " + ex.Message);
        //    }
        //}

    }
}
