using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.RMSale.Models;
using ERP.Web.Areas.RMProperty.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Net.Http.Headers;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ERP.Business;
using ERP.Web.Areas.Issue.Models;

namespace ERP.Web.Areas.RMSale.Controllers
{
    [AuthLogin]
    [Area("RMSale")]
    public class RMSaleController : Controller
    {
        RMSaleModel _oRMSaleModel = new RMSaleModel();
        RMSaleMaster _oRMSaleMaster = new RMSaleMaster();
        IHostingEnvironment _env;
        IRMSaleContract _irmsale;

        public RMSaleController(IHostingEnvironment env, IRMSaleContract irmsale)
        {
            _env = env;
            _irmsale = irmsale;
        }

        public ActionResult CreateRMSale()
        {
            try
            {
                _oRMSaleModel = new RMSaleModel();
                _oRMSaleModel.BranchList = Helper.ConvertObjectToSelectList(_irmsale.GetListBranch().Result);
                _oRMSaleModel.BuyerList = Helper.ConvertObjectToSelectList(_irmsale.GetBuyerCodeList().Result);
                _oRMSaleModel.RMList = Helper.ConvertObjectToSelectList(_irmsale.GetRMList().Result);
                _oRMSaleModel.RackList = Helper.FillDropDownList_Empty();
                _oRMSaleModel.LotNoList = Helper.FillDropDownList_Empty();
                _oRMSaleModel.SupplierList = Helper.FillDropDownList_Empty();
                _oRMSaleModel.TaxList = Helper.ConvertObjectToSelectList(_irmsale.FillTax().Result);
                _oRMSaleModel.RMSaleNo = _irmsale.GetNewRMSaleNO().Result;
                _oRMSaleModel.RMSaleDate = DateTime.Now.Date;
                return View(_oRMSaleModel);
            }
            catch (Exception ex)
            {
                return Json("CreateRMSale" + ex.Message);
            }
        }

        public JsonResult GetBranchDetails(int branchid)
        {
            try
            {
                return Json(_irmsale.GetBranchDetails(branchid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBranchDetails " + ex.Message);
            }
        }

        public JsonResult GetBuyerDetails(int buyerid)
        {
            try
            {
                return Json(_irmsale.GetBuyerDetails(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBuyerDetails " + ex.Message);
            }
        }

        public JsonResult GetSupplierListFromRM(long rmid)
        {
            try
            {
                return Json(_irmsale.GetSupplierListFromRM(rmid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetSupplierListFromRM " + ex.Message);
            }
        }

        public JsonResult GetRackListFromRitemNSupplierid(long ritemid, long supplierid)
        {
            try
            {
                return Json(_irmsale.GetRackListFromRitemNSupplierid(ritemid, supplierid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRackListFromRitemNSupplierid " + ex.Message);
            }
        }

        public JsonResult GetBatch_LotNoFromRM_Supp_Rack(long ritemid, long suppid, long rackid)
        {
            try
            {
                return Json(_irmsale.GetBatch_LotNoFromRM_Supp_Rack(ritemid, suppid, rackid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBatch_LotNoFromRM_Supp_Rack " + ex.Message);
            }
        }

        public JsonResult GetRMRackStock(long ritemid, long suppid, long rackid, string lotno)
        {
            try
            {
                return Json(_irmsale.GetRMRackStock(ritemid, suppid, rackid, lotno).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMRackStock " + ex.Message);
            }
        }

        public JsonResult GetLotRMRate(long rmid, long suppid, string lotno)
        {
            try
            {
                return Json(_irmsale.GetLotRMRate(rmid, suppid, lotno).Result);
            }
            catch (Exception ex)
            {
                return Json("GetLotRMRate " + ex.Message);
            }
        }

        public JsonResult GetRMDetails(int ritemid)
        {
            try
            {
                return Json(_irmsale.GetRMDetails(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMDetails " + ex.Message);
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

        [HttpPost]
        public JsonResult Save([FromBody] RMSaleModel RMSaleM)
        {
            try
            {
                APIPostResponse response = new APIPostResponse();    
                bool status = false;
                _oRMSaleMaster = new RMSaleMaster();
                _oRMSaleMaster.RMSaleMasterId = 0;
                _oRMSaleMaster.RMSaleSNo = 0;
                _oRMSaleMaster.BranchId = RMSaleM.BranchId;
                _oRMSaleMaster.BuyerId = RMSaleM.BuyerId;
                _oRMSaleMaster.RMSaleDate = RMSaleM.RMSaleDate;// DateTime.Now.Date;
                _oRMSaleMaster.RMSaleNo = RMSaleM.RMSaleNo;
                _oRMSaleMaster.RMSaleSNo = RMSaleM.RMSaleSNo;
                _oRMSaleMaster.NetAmount = RMSaleM.NetAmount;
                _oRMSaleMaster.TotalIGST = RMSaleM.TotalIGST;
                _oRMSaleMaster.TotalCGST = RMSaleM.TotalCGST;
                _oRMSaleMaster.TotalSGST = RMSaleM.TotalSGST;
                _oRMSaleMaster.TotalQty = RMSaleM.TotalQty;
                _oRMSaleMaster.TotalAmountAfterTax = RMSaleM.TotalAmtAfterTax;
                _oRMSaleMaster.Amtwords = RMSaleM.Amtwords;
                _oRMSaleMaster.SessionYear = Helper.Create_Session();
                _oRMSaleMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oRMSaleMaster.EntryDate = DateTime.Now.Date;

                RMSaleChild _oRMSaleChild;
                List<RMSaleChild> _listRMSaleChild = new List<RMSaleChild>();
                for (int i = 0; i < RMSaleM.RMSaleChildModel.Count; i++)
                {
                    _oRMSaleChild = new RMSaleChild();
                    _oRMSaleChild.RMSaleChildId = 0;
                    _oRMSaleChild.RMSaleMasterId = 0;
                    _oRMSaleChild.RItemId = RMSaleM.RMSaleChildModel[i].RItemId;
                    _oRMSaleChild.SupplierId = RMSaleM.RMSaleChildModel[i].SupplierId;
                    _oRMSaleChild.RackId = RMSaleM.RMSaleChildModel[i].RackId;
                    _oRMSaleChild.LotNo = RMSaleM.RMSaleChildModel[i].LotNo;
                    _oRMSaleChild.HSNCode = RMSaleM.RMSaleChildModel[i].HSNCode;
                    _oRMSaleChild.RMSaleQty = RMSaleM.RMSaleChildModel[i].RMSaleQty;
                    _oRMSaleChild.Rate = RMSaleM.RMSaleChildModel[i].Rate;
                    _oRMSaleChild.Amount = RMSaleM.RMSaleChildModel[i].Amount;
                    _oRMSaleChild.IGSTAmt = RMSaleM.RMSaleChildModel[i].IGSTAmt;
                    _oRMSaleChild.SGSTAmt = RMSaleM.RMSaleChildModel[i].SGSTAmt;
                    _oRMSaleChild.CGSTAmt = RMSaleM.RMSaleChildModel[i].CGSTAmt;
                    _oRMSaleChild.AmountAfterTax = RMSaleM.RMSaleChildModel[i].AmtAfterTax;
                    _oRMSaleChild.Tax = RMSaleM.RMSaleChildModel[i].TaxId;

                    
                    lock (_listRMSaleChild)
                    {
                        _listRMSaleChild.Add(_oRMSaleChild);
                    }
                }
                _oRMSaleMaster.RMSaleChild = _listRMSaleChild;
                response = _irmsale.Post(_oRMSaleMaster).Result;
                return Json(new{ status=response.Status, message = response.Message });
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public ActionResult RMSaleList()
        {
            try
            {
                _oRMSaleModel.BranchList = Helper.ConvertObjectToSelectList(_irmsale.GetListBranch().Result);
                _oRMSaleModel.BuyerList = Helper.ConvertObjectToSelectList(_irmsale.GetBuyerCodeList().Result);
                _oRMSaleModel.RMList = Helper.ConvertObjectToSelectList(_irmsale.GetRMList().Result);
                _oRMSaleModel.SupplierList = Helper.ConvertObjectToSelectList(_irmsale.GetSupplierList().Result);
                _oRMSaleModel.RackList = Helper.ConvertObjectToSelectList(_irmsale.GetRackList().Result);
                _oRMSaleModel.RMCategoryList = Helper.ConvertObjectToSelectList(_irmsale.GetCategoryList().Result);
                _oRMSaleModel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _oRMSaleModel.RMList = Helper.ConvertObjectToSelectList(_irmsale.GetRMList().Result);
                _oRMSaleModel.UnitList = Helper.ConvertObjectToSelectList(_irmsale.GetUnitList().Result);
                _oRMSaleModel.RMSaleDateFrom = DateTime.Now.Date;
                _oRMSaleModel.RMSaleDateTo = DateTime.Now.Date;
                return View(_oRMSaleModel);
            }
            catch (Exception ex)
            {
                return Json("RMSaleList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(RMSaleSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _irmsale.RMSaleList(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }

        public JsonResult CheckRMSaleNo(string rmsaleno)
        {
            try
            {
                return Json(_irmsale.CheckRMSaleNo(rmsaleno).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckRMSaleNo" + ex.Message);
            }
        }

        public ActionResult Delete(long id)
        {
            try
            {
                var result = _irmsale.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
        public JsonResult GetSubCategory(int id)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                return Json(_irmsale.GetSubCategoryList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSubCategory " + ex.Message);
            }
        }
        public JsonResult GetRMList(int subcatId)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                return Json(_irmsale.GetRMList(subcatId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMList " + ex.Message);
            }
        }
    }
}

