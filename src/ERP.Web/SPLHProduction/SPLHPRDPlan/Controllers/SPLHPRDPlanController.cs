using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.OpeningStock.Models;
using ERP.Web.Areas.ScrapProcess.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP.Web.Areas.PO.Models;
using MySqlX.XDevAPI.Common;
using ERP.Web.Areas.ProductOpeningStock.Models;
using ERP.Web.Areas.Dispatch.Models;
using ERP.Web.Areas.SPLHPRDPlan.Models;

namespace ERP.Web.Areas.SPLHPRDPlan.Controllers
{
    [AuthLogin]
    [Area("SPLHPRDPlan")]
    public class SPLHPRDPlanController : Controller
    {
        SPLHPRDPlanModel _oSPLHProductionModel = new SPLHPRDPlanModel();
        IHostingEnvironment _env;
        ISPLHPRDPlanContract _iSPLHPRDPlan;

        public SPLHPRDPlanController(IHostingEnvironment env, ISPLHPRDPlanContract SPLHPRDPlan)
        {
            _env = env;
            _iSPLHPRDPlan = SPLHPRDPlan;
        }


        public ActionResult CreateSPLHPRDPlan()
        {
            try
            {
                _oSPLHProductionModel = new SPLHPRDPlanModel();
                _oSPLHProductionModel.ProductList = Helper.ConvertObjectToSelectList(_iSPLHPRDPlan.GetProductList().Result);
                _oSPLHProductionModel.PressList = Helper.ConvertObjectToSelectList(_iSPLHPRDPlan.GetPressList().Result);
                _oSPLHProductionModel.PlanDate = DateTime.Now;
                _oSPLHProductionModel.EntryDate = DateTime.Now;
                SPLH_PRDPlanMaster _oSPLH_PRDPlanMaster = new SPLH_PRDPlanMaster();
                _oSPLH_PRDPlanMaster.EntryDate = DateTime.Now;
                _oSPLH_PRDPlanMaster.PlanDate = DateTime.Now;
                _oSPLH_PRDPlanMaster = _iSPLHPRDPlan.GetPlanNo_Session(_oSPLH_PRDPlanMaster).Result;
                _oSPLHProductionModel.PlanNo = _oSPLH_PRDPlanMaster.PlanNo;

                return View(_oSPLHProductionModel);
            }
            catch (Exception ex)
            {
                return Json("ScrapProcess" + ex.Message);
            }
        }


        [HttpPost]
        public JsonResult Save([FromBody] SPLHPRDPlanModel SoM)
        {
            try
            {
                bool status = false;
                SPLH_PRDPlanMaster _PRDMaster = new SPLH_PRDPlanMaster();
                if (SoM.EditMode == 1)
                {
                    _PRDMaster.PRDPlanMasterID = SoM.PRDPlanMasterID;
                    _PRDMaster.SNo = SoM.SNo;
                }
                else
                {
                    _PRDMaster.PRDPlanMasterID = _iSPLHPRDPlan.GetNewPlanMasterID().Result;
                }

                _PRDMaster.PlanNo = SoM.PlanNo;
                _PRDMaster.Remark = SoM.Remark;
                _PRDMaster.PlanName = SoM.PlanName;
                _PRDMaster.PressMasterId = SoM.PressMasterId;
                _PRDMaster.PlanDate = SoM.PlanDate;
                _PRDMaster.SessionYear = Helper.Create_Sort_Session();
                _PRDMaster.UserID = HttpContext.Session.GetInt32("userid").Value;
                _PRDMaster.EntryDate = DateTime.Now.Date;

                SPLH_PRDPlanChild _PRDPlanchild;
                List<SPLH_PRDPlanChild> icollection = new List<SPLH_PRDPlanChild>();
                long PRDPlanChildID = _iSPLHPRDPlan.GetPlanChildID().Result;
                for (int i = 0; i < SoM.SPLHPRDPlanChildModel.Count; i++)
                {
                    _PRDPlanchild = new SPLH_PRDPlanChild();
                    _PRDPlanchild.PRDPlanChildID = PRDPlanChildID;
                    _PRDPlanchild.PRDPlanMasterID = SoM.PRDPlanMasterID;
                    _PRDPlanchild.RItem_ID = SoM.SPLHPRDPlanChildModel[i].RItem_ID;
                    _PRDPlanchild.FItemId = SoM.SPLHPRDPlanChildModel[i].FItemId;
                    _PRDPlanchild.NoofQR = SoM.SPLHPRDPlanChildModel[i].NoofQR;
                    _PRDPlanchild.NoofRole = SoM.SPLHPRDPlanChildModel[i].NoofRole;
                    _PRDPlanchild.SNo = i + 1;

                    lock (icollection)
                    {
                        icollection.Add(_PRDPlanchild);
                    }
                    PRDPlanChildID++;
                }
                _PRDMaster.SPLH_PRDPlanChild = icollection;
                string result = "";
                if (SoM.EditMode == 1)
                {
                    result = _iSPLHPRDPlan.Put(_PRDMaster).Result;
                }
                else
                {

                    result = _iSPLHPRDPlan.Post(_PRDMaster).Result;
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }
        public ActionResult PRDPlanList()
        {
            try
            {

                _oSPLHProductionModel = new SPLHPRDPlanModel();
                _oSPLHProductionModel.ProductList = Helper.ConvertObjectToSelectList(_iSPLHPRDPlan.GetProductList().Result);
                _oSPLHProductionModel.PressList = Helper.ConvertObjectToSelectList(_iSPLHPRDPlan.GetPressList().Result);
                _oSPLHProductionModel.PlandateFrom = DateTime.Now.Date;
                _oSPLHProductionModel.PlanDateTo = DateTime.Now.Date;

                return View(_oSPLHProductionModel);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(ScrapProcessSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iSPLHPRDPlan.LoadPRDPlanList(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }

        public ActionResult Delete(long id)
        {
            try
            {
                var result = _iSPLHPRDPlan.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
        public ActionResult GetRMDetails(long ProductId)
        {
            try
            {
                ViewProductForList _product = new ViewProductForList();
                _product = _iSPLHPRDPlan.GetRMDetails(ProductId).Result;
                return Json(new { Success = true, _product });
            }
            catch (Exception ex)
            {
                // Return error as JSON
                return Json(new { Success = false, ErrorMessage = "GetBuyerDetails: " + ex.Message });
            }
        }
        public ActionResult EditPRDPlan(int id)
        {
            try
            {
                _oSPLHProductionModel = new SPLHPRDPlanModel();
                _oSPLHProductionModel.EditMode = 1;
                _oSPLHProductionModel.ProductList = Helper.ConvertObjectToSelectList(_iSPLHPRDPlan.GetProductList().Result);
                _oSPLHProductionModel.PressList = Helper.ConvertObjectToSelectList(_iSPLHPRDPlan.GetPressList().Result);

                List<ViewSPLH_PRDPlanDetailsList> _lstViewPRDPlanList = _iSPLHPRDPlan.GetSPLHPRDPlan(id).Result;
                List<SPLHPRDPlanChildModel> _lstPRDPlanChildModel = new List<SPLHPRDPlanChildModel>();
                _oSPLHProductionModel.UserID = _lstViewPRDPlanList.FirstOrDefault().UserID;
                _oSPLHProductionModel.SessionYear = _lstViewPRDPlanList.FirstOrDefault().SessionYear;
                _oSPLHProductionModel.PressMasterId = _lstViewPRDPlanList.FirstOrDefault().PressMasterId;
                if (_lstViewPRDPlanList != null && _lstViewPRDPlanList.Count > 0)
                {
                    _oSPLHProductionModel.PressMasterId = _lstViewPRDPlanList.FirstOrDefault().PressMasterId;
                    _oSPLHProductionModel.PlanDate = _lstViewPRDPlanList.FirstOrDefault().PlanDate;
                    _oSPLHProductionModel.PlanNo = _lstViewPRDPlanList.FirstOrDefault().PlanNo;
                    _oSPLHProductionModel.SNo = _lstViewPRDPlanList.FirstOrDefault().SNo;
                    _oSPLHProductionModel.PRDPlanMasterID = _lstViewPRDPlanList.FirstOrDefault().PRDPlanMasterID;
                    _oSPLHProductionModel.PlanName = _lstViewPRDPlanList.FirstOrDefault().PlanName;
                    _oSPLHProductionModel.Remark = _lstViewPRDPlanList.FirstOrDefault().Remark;

                    foreach (var v in _lstViewPRDPlanList)
                    {
                        SPLHPRDPlanChildModel _onerow = new SPLHPRDPlanChildModel();
                        _onerow.PRDPlanMasterID = v.PRDPlanMasterID;
                        _onerow.FItemId = v.FItemId;
                        _onerow.RItem_ID = v.RItem_ID;
                        _onerow.Name = v.Name;
                        _onerow.RawMaterialCode = v.RawMaterialCode;
                        _onerow.NoofQR = v.NoofQR;
                        _onerow.NoofRole = v.NoofRole;
                        _lstPRDPlanChildModel.Add(_onerow);
                    }
                }
                _oSPLHProductionModel.SPLHPRDPlanChildModel = _lstPRDPlanChildModel;
                return View("CreateSPLHPRDPlan", _oSPLHProductionModel);
            }
            catch (Exception ex)
            {
                return Json("EditJobCard " + ex.Message);
            }
        }
        public JsonResult UpdatePrdStatus(long prdPlanId)
        {
            try
            {
                var userid = HttpContext.Session.GetInt32("userid").Value;
                return Json(_iSPLHPRDPlan.UpdatePrdStatus(prdPlanId, userid).Result);
            }
            catch (Exception ex)
            {
                return Json("UpdatePrdStatus " + ex.Message);
            }
        }
    }
}
