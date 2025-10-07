using CrystalDecisions.CrystalReports.Engine;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Dispatch.Models;
using ERP.Web.Areas.ProductionPlan.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Web.Areas.ProductionPlan.Controllers
{
    [AuthLogin]
    [Area("ProductionPlan")]
    public class ProductionPlanController : Controller
    {
        ProductionPlanModel _oProductionPlanModel = new ProductionPlanModel();
        IHostingEnvironment _env;
        IProductionPlanContract _iprdplan;

        public ProductionPlanController(IHostingEnvironment env, IProductionPlanContract iprdplan)
        {
            _env = env;
            _iprdplan = iprdplan;
        }

        public ActionResult CreateProductionPlan()
        {
            try
            {
                _oProductionPlanModel = new ProductionPlanModel();
                _oProductionPlanModel.LoadNo = 0;// _iprdplan.GetNewLoadNo().Result;
                _oProductionPlanModel.PRDId = _iprdplan.GetNewPRDID().Result;
                _oProductionPlanModel.PlanDate = DateTime.Now.Date;
                _oProductionPlanModel.PressList = Helper.ConvertObjectToSelectList(_iprdplan.GetPressList().Result);
                // _oProductionPlanModel.DayLiteList =Helper.ConvertObjectToSelectList(_iprdplan.GetDayLiteList().Result);
                // _oProductionPlanModel.ProductList =Helper.ConvertObjectToSelectList(_iprdplan.GetProductList(0).Result);
                _oProductionPlanModel.MasterFinishList = Helper.ConvertObjectToSelectList(_iprdplan.GetMasterFinishList().Result); //Helper.FillDropDownList_Empty();// 
                //_oProductionPlanModel.ThicknessList = Helper.ConvertObjectToSelectList(_iprdplan.GetThicknessList().Result);
                _oProductionPlanModel.ProductionSideList = Helper.ConvertObjectToSelectList(_iprdplan.GetProductionSideList().Result);
                _oProductionPlanModel.OrderNoList = Helper.ConvertObjectToSelectList(_iprdplan.GetOrderListForPrdPlan().Result);
                _oProductionPlanModel.ProductList = Helper.ConvertObjectToSelectList(_iprdplan.GetProductList(0).Result);// Helper.FillDropDownList_Empty();
                _oProductionPlanModel.ShiftList = Helper.ConvertObjectToSelectList(_iprdplan.GetShiftList().Result);// Helper.FillDropDownList_Empty();
                //_oProductionPlanModel.OrderNoList = Helper.ConvertObjectToSelectList(_iprdplan.GetOrderNoList().Result);
                _oProductionPlanModel.FinishList = Helper.ConvertObjectToSelectList(_iprdplan.GetMasterFinish().Result);
                _oProductionPlanModel.ThicknessList = Helper.ConvertObjectToSelectList(_iprdplan.GetThicknessList().Result);
                //_oProductionPlanModel.ProductList = Helper.ConvertObjectToSelectList(_iprdplan.GetProductList(0).Result);
                return View(_oProductionPlanModel);
            }
            catch (Exception ex)
            {
                return Json("CreateProductionPlan" + ex.Message);
            }
        }
        public JsonResult GetProductByMFinish(long mfid)
        {
            try
            {
                return Json(_iprdplan.GetProductByMFinish(mfid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProSubCategory " + ex.Message);
            }
        }
        //public JsonResult GetMasterFinishList(long productid)
        //{
        //    try
        //    {
        //        return Json(_iprdplan.GetMasterFinishList(productid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetMasterFinishList" + ex.Message);
        //    }
        //}

        //public JsonResult GetThicknessList(long productid)
        //{
        //    try
        //    {
        //        return Json(_iprdplan.GetThicknessList(productid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetThicknessList" + ex.Message);
        //    }
        //}

        [HttpPost]
        public JsonResult Save([FromBody] ProductionPlanModel PPM)
        {
            try
            {
                APIPostResponse _oAPIPostResponse = new APIPostResponse();
                //int userid = HttpContext.Session.GetInt32("userid").Value;
                //if (userid == 0)
                //{
                //    _oAPIPostResponse.Status = 500;
                //    return Json(_oAPIPostResponse);
                //}
                ProductionPlanMaster _oProductionPlanMaster = new ProductionPlanMaster();
                _oProductionPlanMaster.ProductionPlanId = PPM.ProductionPlanId;
                _oProductionPlanMaster.PressId = PPM.PressId;
                _oProductionPlanMaster.ProductionSideId = PPM.ProductionSideId;
                _oProductionPlanMaster.LoadNo = PPM.LoadNo;
                _oProductionPlanMaster.Remarks = PPM.Remarks;
                _oProductionPlanMaster.PRDId = PPM.PRDId;
                _oProductionPlanMaster.PlanDate = PPM.PlanDate;
                _oProductionPlanMaster.TotalPlanQty = PPM.TotalPlanQty;
                _oProductionPlanMaster.SessionYear = Helper.Create_Session();

                _oProductionPlanMaster.PlanBy = HttpContext.Session.GetInt32("userid").Value;
                _oProductionPlanMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oProductionPlanMaster.EntryDate = DateTime.Now;
                _oProductionPlanMaster.ShiftId = PPM.ShiftId;
                _oProductionPlanMaster.ApprovedBy = 0;
                _oProductionPlanMaster.ApproveStatus = 0;
                _oProductionPlanMaster.ApproveDate = DateTime.Now;
                _oProductionPlanMaster.BatchNo = "-";
                ProductionPlanChild _oProductionPlanChild;
                List<ProductionPlanChild> icollection = new List<ProductionPlanChild>();
                for (int i = 0; i < PPM.ProductionPlanChildModel.Count; i++)
                {
                    _oProductionPlanChild = new ProductionPlanChild();
                    _oProductionPlanChild.ProductionPlanChildId = PPM.ProductionPlanChildModel[i].ProductionPlanChildId;// 0;// from API ProductionPlanChildId;
                    _oProductionPlanChild.ProductionPlanId = PPM.ProductionPlanId;// from API ProductionPlanId;
                    _oProductionPlanChild.DayLiteId = PPM.ProductionPlanChildModel[i].DayLiteId;
                    _oProductionPlanChild.ProductId = PPM.ProductionPlanChildModel[i].ProductId;
                    _oProductionPlanChild.MasterFinishId = PPM.ProductionPlanChildModel[i].MasterFinishId;
                    _oProductionPlanChild.ThicknessId = PPM.ProductionPlanChildModel[i].ThicknessId;
                    _oProductionPlanChild.PlanQty = 0;// PPM.ProductionPlanChildModel[i].PlanQty;
                    _oProductionPlanChild.OrderId = PPM.ProductionPlanChildModel[i].OrderId;
                    _oProductionPlanChild.SNo = PPM.ProductionPlanChildModel[i].SNo;
                    _oProductionPlanChild.TissueOrBarrierId = 1;// PPM.ProductionPlanChildModel[i].TissueOrBarrierId;
                    _oProductionPlanChild.RangeId = 1;// PPM.ProductionPlanChildModel[i].RangeId;
                    _oProductionPlanChild.RCId = 1;// PPM.ProductionPlanChildModel[i].RCId;
                    _oProductionPlanChild.QCGrade = "-";// PPM.ProductionPlanChildModel[i].QCGrade;
                    _oProductionPlanChild.ErrorCodeId = 0;// PPM.ProductionPlanChildModel[i].ErrorCodeId;
                    _oProductionPlanChild.NoOfPlate = PPM.ProductionPlanChildModel[i].NoOfPlate;//Math.Ceiling(PPM.ProductionPlanChildModel[i].PlanQty/2);*/// 
                    //_oProductionPlanChild.NoOfPlate = (int)Math.Ceiling(PPM.ProductionPlanChildModel[i].PlanQty / 2.0);
                    _oProductionPlanChild.RunningDayLiteId = PPM.ProductionPlanChildModel[i].RunningDayLiteId;
                    _oProductionPlanChild.ChildEntryDate = DateTime.Now;

                    lock (icollection)
                    {
                        icollection.Add(_oProductionPlanChild);
                    }
                }
                _oProductionPlanMaster.ProductionPlanChild = icollection;
                //string result = "";
                //if (PPM.EditMode == 1)
                //{
                //    _oAPIPostResponse = _iprdplan.Post(_oProductionPlanMaster).Result;
                //}
                //else
                //{
                //    _oAPIPostResponse = _iprdplan.Post(_oProductionPlanMaster).Result;
                //}
                _oAPIPostResponse = _iprdplan.Post(_oProductionPlanMaster).Result;
                return Json(_oAPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("Save" + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult UpdatePRDPlanChild([FromBody] ProductionPlanChildModel PPCM)
        {
            try
            {
                APIPostResponse _oAPIPostResponse = new APIPostResponse();
                ProductionPlanChild _oProductionPlanChild = new ProductionPlanChild();
                _oProductionPlanChild.ProductionPlanChildId = PPCM.ProductionPlanChildId;// 0;// from API ProductionPlanChildId;
                _oProductionPlanChild.ProductionPlanId = PPCM.ProductionPlanId;// from API ProductionPlanId;
                _oProductionPlanChild.DayLiteId = PPCM.DayLiteId;
                _oProductionPlanChild.ProductId = PPCM.ProductId;
                _oProductionPlanChild.MasterFinishId = PPCM.MasterFinishId;
                _oProductionPlanChild.ThicknessId = PPCM.ThicknessId;
                _oProductionPlanChild.PlanQty = PPCM.PlanQty;
                _oProductionPlanChild.OrderId = PPCM.OrderId;
                _oProductionPlanChild.SNo = PPCM.SNo;
                _oProductionPlanChild.TissueOrBarrierId = 1;
                _oProductionPlanChild.RangeId = 1;
                _oProductionPlanChild.RCId = 1;
                _oProductionPlanChild.QCGrade = "-";
                _oProductionPlanChild.ErrorCodeId = 0;
                _oProductionPlanChild.NoOfPlate = PPCM.NoOfPlate;
                _oProductionPlanChild.RunningDayLiteId = PPCM.RunningDayLiteId;
                _oProductionPlanChild.ChildEntryDate = DateTime.Now;
                string result = "";
                result = _iprdplan.UpdatePRDPlanChild(_oProductionPlanChild).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save" + ex.Message);
            }
        }

        public ActionResult ProductionPlanList()
        {
            try
            {
                _oProductionPlanModel = new ProductionPlanModel();
                _oProductionPlanModel.DateFrom = DateTime.Now;
                _oProductionPlanModel.DateTo = DateTime.Now;
                _oProductionPlanModel.PressList = Helper.ConvertObjectToSelectList(_iprdplan.GetPressList().Result);
                _oProductionPlanModel.ReportTypeList= Helper.ConvertObjectToSelectList(_iprdplan.GetPRDReportTypeList().Result);
                _oProductionPlanModel.ThicknessList = Helper.ConvertObjectToSelectList(_iprdplan.GetThicknessList().Result);
                _oProductionPlanModel.ProductList = Helper.ConvertObjectToSelectList(_iprdplan.GetProductList(0).Result);
                return View(_oProductionPlanModel);
            }
            catch (Exception ex)
            {
                return Json("ProductionPlanList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadProductionPlanMasterData(ProductionPlanSearch _osearch)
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
                var result = _iprdplan.LoadProductionPlanMasterData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        //public ActionResult EditProductionPlan(long id)
        //{
        //    try
        //    {
        //        ViewProductionPlanMaster _oViewProductionPlanMaster = new ViewProductionPlanMaster();
        //        _oViewProductionPlanMaster = _iprdplan.GetProductionPlanMasterDetails(id).Result;
        //        _oProductionPlanModel = new ProductionPlanModel();
        //        long ProductionPlanId = _oViewProductionPlanMaster.ProductionPlanId;
        //        _oProductionPlanModel.ProductionPlanId = ProductionPlanId;
        //        _oProductionPlanModel.LoadNo = _oViewProductionPlanMaster.LoadNo;
        //        _oProductionPlanModel.PRDId = _oViewProductionPlanMaster.PRDId;
        //        _oProductionPlanModel.PlanDate = DateTime.Now.Date;
        //        _oProductionPlanModel.PressList = Helper.ConvertObjectToSelectList(_iprdplan.GetPressList().Result);
        //        _oProductionPlanModel.ProductionSideList = Helper.ConvertObjectToSelectList(_iprdplan.GetProductionSideList().Result);
        //        _oProductionPlanModel.MasterFinishList = Helper.ConvertObjectToSelectList(_iprdplan.GetMasterFinishList().Result);
        //        _oProductionPlanModel.FinishList = Helper.ConvertObjectToSelectList(_iprdplan.GetMasterFinish().Result);
        //        _oProductionPlanModel.OrderNoList = Helper.ConvertObjectToSelectList(_iprdplan.GetOrderListForPrdPlan().Result);
        //        _oProductionPlanModel.ProductList = Helper.ConvertObjectToSelectList(_iprdplan.GetProductList(0).Result);
        //        _oProductionPlanModel.ShiftList = Helper.ConvertObjectToSelectList(_iprdplan.GetShiftList().Result);
        //        _oProductionPlanModel.ThicknessList = Helper.ConvertObjectToSelectList(_iprdplan.GetThicknessList().Result);
        //        _oProductionPlanModel.PressId = _oViewProductionPlanMaster.PressId;
        //        _oProductionPlanModel.ProductionSideId = _oViewProductionPlanMaster.ProductionSideId;
        //        _oProductionPlanModel.LoadNo = _oViewProductionPlanMaster.LoadNo;
        //        _oProductionPlanModel.Remarks = _oViewProductionPlanMaster.Remarks;
        //        _oProductionPlanModel.PlanDate = _oViewProductionPlanMaster.PlanDate;
        //        _oProductionPlanModel.PRDId = _oViewProductionPlanMaster.PRDId;
        //        _oProductionPlanModel.TotalPlanQty = _oViewProductionPlanMaster.TotalPlanQty;
        //        _oProductionPlanModel.ShiftId = _oViewProductionPlanMaster.ShiftId;
        //        _oProductionPlanModel.EditMode = 1;
        //        _oProductionPlanModel.EditModeConfirmation = "Production Plan In Edit Mode";
        //        ProductionPlanChildModel _oProductionPlanChildModel;
        //        List<ProductionPlanChildModel> _lstProductionPlanChildModel = new List<ProductionPlanChildModel>();
        //        List<ViewProductionPlanDetails> icollection = new List<ViewProductionPlanDetails>();
        //        icollection = _iprdplan.GetProductionPlanDetails(id).Result;
        //        List<ViewProductionPlanDetails> _lstViewProductionPlanDetails = _iprdplan.GetDayLitePlanForEdit(_oProductionPlanModel.ProductionSideId, _oProductionPlanModel.PressId, _oProductionPlanModel.PRDId).Result;
        //        List<TblDayLite> _lstTblDayLite = _iprdplan.GetDayLiteDetails().Result;

        //        foreach (var daylite in _lstTblDayLite)
        //        {
        //            var onedeliterow = icollection.Where(x => x.DayLiteId == daylite.DayLiteId).OrderBy(x => x.DayLiteId).ThenBy(x => x.SNo).ToList();
        //            int totalPlates = onedeliterow.Sum(x => x.NoOfPlate);
        //            if (onedeliterow.Count > 0)
        //            {
        //                foreach (var onerecord in onedeliterow)
        //                {
        //                    _oProductionPlanChildModel = new ProductionPlanChildModel();
        //                    _oProductionPlanChildModel.ProductionPlanId = ProductionPlanId;
        //                    _oProductionPlanChildModel.ProductionPlanChildId = onerecord.ProductionPlanChildId;
        //                    _oProductionPlanChildModel.DayLiteId = onerecord.DayLiteId;
        //                    _oProductionPlanChildModel.ProductId = onerecord.ProductId;
        //                    _oProductionPlanChildModel.MasterFinishId = onerecord.MasterFinishId;
        //                    _oProductionPlanChildModel.FinishId = onerecord.FinishId;
        //                    _oProductionPlanChildModel.ThicknessId = onerecord.ThicknessId;
        //                    _oProductionPlanChildModel.PlanQty = onerecord.PlanQty;
        //                    _oProductionPlanChildModel.OrderId = onerecord.OrderId;
        //                    _oProductionPlanChildModel.OrderNo = onerecord.OrderNo;
        //                    _oProductionPlanChildModel.FinishName = onerecord.FinishName;
        //                    _oProductionPlanChildModel.MasterFinish = onerecord.MasterFinishName;
        //                    _oProductionPlanChildModel.ThicknessName = onerecord.THName;
        //                    _oProductionPlanChildModel.ProductCode = onerecord.Code;
        //                    _oProductionPlanChildModel.DayLite = onerecord.DayLite;
        //                    _oProductionPlanChildModel.SNo = onerecord.SNo;
        //                    _oProductionPlanChildModel.TissueOrBarrierId = onerecord.TissueOrBarrierId;
        //                    _oProductionPlanChildModel.TissueOrBarrierName = onerecord.TissueOrBarrierName;
        //                    _oProductionPlanChildModel.RangeId = onerecord.RangeId;
        //                    _oProductionPlanChildModel.RangeName = onerecord.RangeName;
        //                    _oProductionPlanChildModel.RCId = onerecord.RCId;
        //                    _oProductionPlanChildModel.RCName = onerecord.RCName;
        //                    _oProductionPlanChildModel.ErrorCode = "-";
        //                    _oProductionPlanChildModel.NoOfPlate = onerecord.NoOfPlate;
        //                    _oProductionPlanChildModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
        //                    _oProductionPlanChildModel.RunningDayLiteId = onerecord.RunningDayLiteId;
        //                    lock (_lstProductionPlanChildModel)
        //                    {
        //                        _lstProductionPlanChildModel.Add(_oProductionPlanChildModel);
        //                    }
        //                }
        //                if (totalPlates < 10)
        //                {
        //                    int remainingPlates = 10 - totalPlates;

        //                    _oProductionPlanChildModel = new ProductionPlanChildModel
        //                    {
        //                        ProductionPlanId = ProductionPlanId,
        //                        ProductionPlanChildId = 0,
        //                        DayLiteId = daylite.DayLiteId,
        //                        ProductId = 0,
        //                        MasterFinishId = 0,
        //                        FinishId = 0,
        //                        ThicknessId = 0,
        //                        PlanQty = 0,
        //                        OrderId = 0,
        //                        OrderNo = "-",
        //                        FinishName = "-",
        //                        MasterFinish = "-",
        //                        ThicknessName = "-",
        //                        ProductCode = "-",
        //                        DayLite = daylite.DayLite,
        //                        SNo = onedeliterow.LastOrDefault().SNo+1,
        //                        TissueOrBarrierId = 1,
        //                        TissueOrBarrierName = "-",
        //                        RangeId = 1,
        //                        RangeName = "-",
        //                        RCId = 1,
        //                        RCName = "-",
        //                        ErrorCode = "-",
        //                        NoOfPlate = remainingPlates, // Assign the remaining plates
        //                        RunningDayLiteList = Helper.FillDropDownList_RunningDayLite(),
        //                        RunningDayLiteId = 0
        //                    };

        //                    lock (_lstProductionPlanChildModel)
        //                    {
        //                        _lstProductionPlanChildModel.Add(_oProductionPlanChildModel);
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                var existingDayLiteIds = onedeliterow.Select(y => y.DayLiteId).ToList();
        //                var onedelitepreviousrow = _lstViewProductionPlanDetails.Where(x => x.DayLiteId == daylite.DayLiteId && !existingDayLiteIds.Contains(x.DayLiteId))
        //                                                                        .OrderBy(x => x.DayLiteId).ThenBy(x => x.SNo).ToList();
        //                if (onedelitepreviousrow.Count > 0)
        //                {
        //                    foreach (var onepreviousrecord in onedelitepreviousrow)
        //                    {
        //                        _oProductionPlanChildModel = new ProductionPlanChildModel();
        //                        _oProductionPlanChildModel.ProductionPlanId = ProductionPlanId;
        //                        _oProductionPlanChildModel.ProductionPlanChildId = 0;
        //                        _oProductionPlanChildModel.DayLiteId = onepreviousrecord.DayLiteId;
        //                        _oProductionPlanChildModel.ProductId = 0;
        //                        _oProductionPlanChildModel.MasterFinishId = onepreviousrecord.MasterFinishId;
        //                        _oProductionPlanChildModel.FinishId = onepreviousrecord.FinishId;
        //                        _oProductionPlanChildModel.ThicknessId = onepreviousrecord.ThicknessId;
        //                        _oProductionPlanChildModel.PlanQty = onepreviousrecord.PlanQty;
        //                        _oProductionPlanChildModel.OrderId = 0;
        //                        _oProductionPlanChildModel.OrderNo = "-";
        //                        _oProductionPlanChildModel.FinishName = onepreviousrecord.FinishName;
        //                        _oProductionPlanChildModel.MasterFinish = onepreviousrecord.MasterFinishName;
        //                        _oProductionPlanChildModel.ThicknessName = onepreviousrecord.THName;
        //                        _oProductionPlanChildModel.ProductCode = "-";
        //                        _oProductionPlanChildModel.DayLite = onepreviousrecord.DayLite;
        //                        _oProductionPlanChildModel.SNo = onepreviousrecord.SNo;
        //                        _oProductionPlanChildModel.TissueOrBarrierId = onepreviousrecord.TissueOrBarrierId;
        //                        _oProductionPlanChildModel.TissueOrBarrierName = onepreviousrecord.TissueOrBarrierName;
        //                        _oProductionPlanChildModel.RangeId = onepreviousrecord.RangeId;
        //                        _oProductionPlanChildModel.RangeName = onepreviousrecord.RangeName;
        //                        _oProductionPlanChildModel.RCId = onepreviousrecord.RCId;
        //                        _oProductionPlanChildModel.RCName = onepreviousrecord.RCName;
        //                        _oProductionPlanChildModel.ErrorCode = "-";
        //                        _oProductionPlanChildModel.NoOfPlate = onepreviousrecord.NoOfPlate;
        //                        _oProductionPlanChildModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
        //                        _oProductionPlanChildModel.RunningDayLiteId = onepreviousrecord.RunningDayLiteId;
        //                        lock (_lstProductionPlanChildModel)
        //                        {
        //                            _lstProductionPlanChildModel.Add(_oProductionPlanChildModel);
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    _oProductionPlanChildModel = new ProductionPlanChildModel();
        //                    _oProductionPlanChildModel.DayLiteId = daylite.DayLiteId;
        //                    _oProductionPlanChildModel.DayLite = daylite.DayLite;
        //                    _oProductionPlanChildModel.OrderNo = "-";
        //                    _oProductionPlanChildModel.ProductCode = "-";
        //                    _oProductionPlanChildModel.FinishName = "SHG";
        //                    _oProductionPlanChildModel.MasterFinish = "ASH-HZ";
        //                    _oProductionPlanChildModel.ThicknessName = ".5 MM";
        //                    _oProductionPlanChildModel.ProductId = 0;
        //                    _oProductionPlanChildModel.FinishId = 35;
        //                    _oProductionPlanChildModel.MasterFinishId = 1;
        //                    _oProductionPlanChildModel.ThicknessId = 1;
        //                    _oProductionPlanChildModel.OrderId = 0;
        //                    _oProductionPlanChildModel.PlanQty = 20;
        //                    _oProductionPlanChildModel.NoOfPlate = 10;
        //                    _oProductionPlanChildModel.QCGrade = "-";
        //                    _oProductionPlanChildModel.TissueOrBarrierId = 1;
        //                    _oProductionPlanChildModel.RangeId = 1;
        //                    _oProductionPlanChildModel.RCId = 1;
        //                    _oProductionPlanChildModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
        //                    _oProductionPlanChildModel.RunningDayLiteId = 0;
        //                    _oProductionPlanChildModel.ProductionPlanChildId = 0;
        //                    _oProductionPlanChildModel.SNo = 0;
        //                    lock (_lstProductionPlanChildModel)
        //                    {
        //                        _lstProductionPlanChildModel.Add(_oProductionPlanChildModel);
        //                    }
        //            }

        //        }
        //        }

        //        //for (int i = 0; i < icollection.Count; i++)
        //        //{
        //        //    _oProductionPlanChildModel = new ProductionPlanChildModel();
        //        //    _oProductionPlanChildModel.ProductionPlanId = icollection[i].ProductionPlanId;
        //        //    _oProductionPlanChildModel.ProductionPlanChildId = icollection[i].ProductionPlanChildId;
        //        //    _oProductionPlanChildModel.DayLiteId = icollection[i].DayLiteId;
        //        //    _oProductionPlanChildModel.ProductId = icollection[i].ProductId;
        //        //    _oProductionPlanChildModel.MasterFinishId = icollection[i].MasterFinishId;
        //        //    _oProductionPlanChildModel.FinishId = icollection[i].FinishId;
        //        //    _oProductionPlanChildModel.ThicknessId = icollection[i].ThicknessId;
        //        //    _oProductionPlanChildModel.PlanQty = (int)icollection[i].PlanQty;
        //        //    _oProductionPlanChildModel.OrderId = icollection[i].OrderId;
        //        //    _oProductionPlanChildModel.OrderNo = icollection[i].OrderNo;
        //        //    _oProductionPlanChildModel.FinishName = icollection[i].FinishName;
        //        //    _oProductionPlanChildModel.MasterFinish = icollection[i].MasterFinishName;
        //        //    _oProductionPlanChildModel.ThicknessName = icollection[i].THName;
        //        //    _oProductionPlanChildModel.ProductCode = icollection[i].Code;
        //        //    _oProductionPlanChildModel.DayLite = icollection[i].DayLite;
        //        //    _oProductionPlanChildModel.SNo = icollection[i].SNo;
        //        //    _oProductionPlanChildModel.TissueOrBarrierId = icollection[i].TissueOrBarrierId;
        //        //    _oProductionPlanChildModel.TissueOrBarrierName = icollection[i].TissueOrBarrierName;
        //        //    _oProductionPlanChildModel.RangeId = icollection[i].RangeId;
        //        //    _oProductionPlanChildModel.RangeName = icollection[i].RangeName;
        //        //    _oProductionPlanChildModel.RCId = icollection[i].RCId;
        //        //    _oProductionPlanChildModel.RCName = icollection[i].RCName;
        //        //    _oProductionPlanChildModel.ErrorCode = "-";
        //        //    _oProductionPlanChildModel.NoOfPlate = icollection[i].NoOfPlate;
        //        //    _oProductionPlanChildModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
        //        //    _oProductionPlanChildModel.RunningDayLiteId = icollection[i].RunningDayLiteId;
        //        //    lock (_lstProductionPlanChildModel)
        //        //    {
        //        //        _lstProductionPlanChildModel.Add(_oProductionPlanChildModel);
        //        //    }
        //    //}
        //        _oProductionPlanModel.ProductionPlanChildModel = _lstProductionPlanChildModel;
        //        return View("CreateProductionPlan", _oProductionPlanModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("EditProductionPlan" + ex.Message);
        //    }
        //}

        public ActionResult EditProductionPlan(long id)
        {
            try
            {
                ViewProductionPlanMaster _oViewProductionPlanMaster = new ViewProductionPlanMaster();
                _oViewProductionPlanMaster = _iprdplan.GetProductionPlanMasterDetails(id).Result;

                _oProductionPlanModel = new ProductionPlanModel();
                long ProductionPlanId = _oViewProductionPlanMaster.ProductionPlanId;
                _oProductionPlanModel.ProductionPlanId = ProductionPlanId;
                _oProductionPlanModel.LoadNo = _oViewProductionPlanMaster.LoadNo;
                _oProductionPlanModel.PRDId = _oViewProductionPlanMaster.PRDId;
                _oProductionPlanModel.PlanDate = DateTime.Now.Date;
                _oProductionPlanModel.PressList = Helper.ConvertObjectToSelectList(_iprdplan.GetPressList().Result);
                _oProductionPlanModel.ProductionSideList = Helper.ConvertObjectToSelectList(_iprdplan.GetProductionSideList().Result);
                _oProductionPlanModel.MasterFinishList = Helper.ConvertObjectToSelectList(_iprdplan.GetMasterFinishList().Result);
                _oProductionPlanModel.FinishList = Helper.ConvertObjectToSelectList(_iprdplan.GetMasterFinish().Result);
                _oProductionPlanModel.OrderNoList = Helper.ConvertObjectToSelectList(_iprdplan.GetOrderListForPrdPlan().Result);
                _oProductionPlanModel.ProductList = Helper.ConvertObjectToSelectList(_iprdplan.GetProductList(0).Result);
                _oProductionPlanModel.ShiftList = Helper.ConvertObjectToSelectList(_iprdplan.GetShiftList().Result);
                _oProductionPlanModel.ThicknessList = Helper.ConvertObjectToSelectList(_iprdplan.GetThicknessList().Result);
                _oProductionPlanModel.PressId = _oViewProductionPlanMaster.PressId;
                _oProductionPlanModel.ProductionSideId = _oViewProductionPlanMaster.ProductionSideId;
                _oProductionPlanModel.LoadNo = _oViewProductionPlanMaster.LoadNo;
                _oProductionPlanModel.Remarks = _oViewProductionPlanMaster.Remarks;
                _oProductionPlanModel.PlanDate = _oViewProductionPlanMaster.PlanDate;
                _oProductionPlanModel.PRDId = _oViewProductionPlanMaster.PRDId;
                _oProductionPlanModel.TotalPlanQty = _oViewProductionPlanMaster.TotalPlanQty;
                _oProductionPlanModel.ShiftId = _oViewProductionPlanMaster.ShiftId;
                _oProductionPlanModel.EditMode = 1;
                _oProductionPlanModel.EditModeConfirmation = "Production Plan In Edit Mode";
                ProductionPlanChildModel _oProductionPlanChildModel;
                List<ProductionPlanChildModel> _lstProductionPlanChildModel = new List<ProductionPlanChildModel>();
                List<ViewProductionPlanDetails> icollection = new List<ViewProductionPlanDetails>();
                icollection = _iprdplan.GetProductionPlanDetails(id).Result;
                List<ViewProductionPlanDetails> _lstViewProductionPlanDetails = _iprdplan.GetDayLitePlanForEdit(_oProductionPlanModel.ProductionSideId, _oProductionPlanModel.PressId, _oProductionPlanModel.PRDId).Result;
                List<TblDayLite> _lstTblDayLite = _iprdplan.GetDayLiteDetails().Result;

                foreach (var daylite in _lstTblDayLite)
                {
                    var onedeliterow = icollection.Where(x => x.DayLiteId == daylite.DayLiteId).OrderBy(x => x.DayLiteId).ThenBy(x => x.SNo).ToList();
                    if (onedeliterow.Count > 0)
                    {
                        foreach (var onerecord in onedeliterow)
                        {
                            _oProductionPlanChildModel = new ProductionPlanChildModel();
                            _oProductionPlanChildModel.ProductionPlanId = ProductionPlanId;
                            _oProductionPlanChildModel.ProductionPlanChildId = onerecord.ProductionPlanChildId;
                            _oProductionPlanChildModel.DayLiteId = onerecord.DayLiteId;
                            _oProductionPlanChildModel.ProductId = onerecord.ProductId;
                            _oProductionPlanChildModel.MasterFinishId = onerecord.MasterFinishId;
                            _oProductionPlanChildModel.FinishId = onerecord.FinishId;
                            _oProductionPlanChildModel.ThicknessId = onerecord.ThicknessId;
                            _oProductionPlanChildModel.PlanQty = onerecord.PlanQty;
                            _oProductionPlanChildModel.OrderId = onerecord.OrderId;
                            _oProductionPlanChildModel.OrderNo = onerecord.OrderNo;
                            _oProductionPlanChildModel.FinishName = onerecord.FinishName;
                            _oProductionPlanChildModel.MasterFinish = onerecord.MasterFinishName;
                            _oProductionPlanChildModel.ThicknessName = onerecord.THName;
                            _oProductionPlanChildModel.ProductCode = onerecord.Code;
                            _oProductionPlanChildModel.DayLite = onerecord.DayLite;
                            _oProductionPlanChildModel.SNo = onerecord.SNo;
                            _oProductionPlanChildModel.TissueOrBarrierId = onerecord.TissueOrBarrierId;
                            _oProductionPlanChildModel.TissueOrBarrierName = onerecord.TissueOrBarrierName;
                            _oProductionPlanChildModel.RangeId = onerecord.RangeId;
                            _oProductionPlanChildModel.RangeName = onerecord.RangeName;
                            _oProductionPlanChildModel.RCId = onerecord.RCId;
                            _oProductionPlanChildModel.RCName = onerecord.RCName;
                            _oProductionPlanChildModel.ErrorCode = "-";
                            _oProductionPlanChildModel.NoOfPlate = onerecord.NoOfPlate;
                            _oProductionPlanChildModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
                            _oProductionPlanChildModel.RunningDayLiteId = onerecord.RunningDayLiteId;
                            lock (_lstProductionPlanChildModel)
                            {
                                _lstProductionPlanChildModel.Add(_oProductionPlanChildModel);
                            }
                        }
                    }
                    else
                    {
                        var existingDayLiteIds = onedeliterow.Select(y => y.DayLiteId).ToList();
                        var onedelitepreviousrow = _lstViewProductionPlanDetails.Where(x => x.DayLiteId == daylite.DayLiteId && !existingDayLiteIds.Contains(x.DayLiteId))
                                                                                .OrderBy(x => x.DayLiteId).ThenBy(x => x.SNo).ToList();
                        if (onedelitepreviousrow.Count > 0)
                        {
                            foreach (var onepreviousrecord in onedelitepreviousrow)
                            {
                                _oProductionPlanChildModel = new ProductionPlanChildModel();
                                _oProductionPlanChildModel.ProductionPlanId = ProductionPlanId;
                                _oProductionPlanChildModel.ProductionPlanChildId = 0;
                                _oProductionPlanChildModel.DayLiteId = onepreviousrecord.DayLiteId;
                                _oProductionPlanChildModel.ProductId = 0;
                                _oProductionPlanChildModel.MasterFinishId = onepreviousrecord.MasterFinishId;
                                _oProductionPlanChildModel.FinishId = onepreviousrecord.FinishId;
                                _oProductionPlanChildModel.ThicknessId = onepreviousrecord.ThicknessId;
                                _oProductionPlanChildModel.PlanQty = onepreviousrecord.PlanQty;
                                _oProductionPlanChildModel.OrderId = 0;
                                _oProductionPlanChildModel.OrderNo = "-";
                                _oProductionPlanChildModel.FinishName = onepreviousrecord.FinishName;
                                _oProductionPlanChildModel.MasterFinish = onepreviousrecord.MasterFinishName;
                                _oProductionPlanChildModel.ThicknessName = onepreviousrecord.THName;
                                _oProductionPlanChildModel.ProductCode = "-";
                                _oProductionPlanChildModel.DayLite = onepreviousrecord.DayLite;
                                _oProductionPlanChildModel.SNo = onepreviousrecord.SNo;
                                _oProductionPlanChildModel.TissueOrBarrierId = onepreviousrecord.TissueOrBarrierId;
                                _oProductionPlanChildModel.TissueOrBarrierName = onepreviousrecord.TissueOrBarrierName;
                                _oProductionPlanChildModel.RangeId = onepreviousrecord.RangeId;
                                _oProductionPlanChildModel.RangeName = onepreviousrecord.RangeName;
                                _oProductionPlanChildModel.RCId = onepreviousrecord.RCId;
                                _oProductionPlanChildModel.RCName = onepreviousrecord.RCName;
                                _oProductionPlanChildModel.ErrorCode = "-";
                                _oProductionPlanChildModel.NoOfPlate = onepreviousrecord.NoOfPlate;
                                _oProductionPlanChildModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
                                _oProductionPlanChildModel.RunningDayLiteId = onepreviousrecord.RunningDayLiteId;
                                lock (_lstProductionPlanChildModel)
                                {
                                    _lstProductionPlanChildModel.Add(_oProductionPlanChildModel);
                                }
                            }
                        }
                        else
                        {
                            _oProductionPlanChildModel = new ProductionPlanChildModel();
                            _oProductionPlanChildModel.DayLiteId = daylite.DayLiteId;
                            _oProductionPlanChildModel.DayLite = daylite.DayLite;
                            _oProductionPlanChildModel.OrderNo = "-";
                            _oProductionPlanChildModel.ProductCode = "-";
                            _oProductionPlanChildModel.FinishName = "SHG";
                            _oProductionPlanChildModel.MasterFinish = "ASH-HZ";
                            _oProductionPlanChildModel.ThicknessName = ".5 MM";
                            _oProductionPlanChildModel.ProductId = 0;
                            _oProductionPlanChildModel.FinishId = 35;
                            _oProductionPlanChildModel.MasterFinishId = 1;
                            _oProductionPlanChildModel.ThicknessId = 1;
                            _oProductionPlanChildModel.OrderId = 0;
                            _oProductionPlanChildModel.PlanQty = 20;
                            _oProductionPlanChildModel.NoOfPlate = 10;
                            _oProductionPlanChildModel.QCGrade = "-";
                            _oProductionPlanChildModel.TissueOrBarrierId = 1;
                            _oProductionPlanChildModel.RangeId = 1;
                            _oProductionPlanChildModel.RCId = 1;
                            _oProductionPlanChildModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
                            _oProductionPlanChildModel.RunningDayLiteId = 0;
                            _oProductionPlanChildModel.ProductionPlanChildId = 0;
                            _oProductionPlanChildModel.SNo = 0;
                            lock (_lstProductionPlanChildModel)
                            {
                                _lstProductionPlanChildModel.Add(_oProductionPlanChildModel);
                            }
                        }

                    }
                }

                //for (int i = 0; i < icollection.Count; i++)
                //{
                //    _oProductionPlanChildModel = new ProductionPlanChildModel();
                //    _oProductionPlanChildModel.ProductionPlanId = icollection[i].ProductionPlanId;
                //    _oProductionPlanChildModel.ProductionPlanChildId = icollection[i].ProductionPlanChildId;
                //    _oProductionPlanChildModel.DayLiteId = icollection[i].DayLiteId;
                //    _oProductionPlanChildModel.ProductId = icollection[i].ProductId;
                //    _oProductionPlanChildModel.MasterFinishId = icollection[i].MasterFinishId;
                //    _oProductionPlanChildModel.FinishId = icollection[i].FinishId;
                //    _oProductionPlanChildModel.ThicknessId = icollection[i].ThicknessId;
                //    _oProductionPlanChildModel.PlanQty = (int)icollection[i].PlanQty;
                //    _oProductionPlanChildModel.OrderId = icollection[i].OrderId;
                //    _oProductionPlanChildModel.OrderNo = icollection[i].OrderNo;
                //    _oProductionPlanChildModel.FinishName = icollection[i].FinishName;
                //    _oProductionPlanChildModel.MasterFinish = icollection[i].MasterFinishName;
                //    _oProductionPlanChildModel.ThicknessName = icollection[i].THName;
                //    _oProductionPlanChildModel.ProductCode = icollection[i].Code;
                //    _oProductionPlanChildModel.DayLite = icollection[i].DayLite;
                //    _oProductionPlanChildModel.SNo = icollection[i].SNo;
                //    _oProductionPlanChildModel.TissueOrBarrierId = icollection[i].TissueOrBarrierId;
                //    _oProductionPlanChildModel.TissueOrBarrierName = icollection[i].TissueOrBarrierName;
                //    _oProductionPlanChildModel.RangeId = icollection[i].RangeId;
                //    _oProductionPlanChildModel.RangeName = icollection[i].RangeName;
                //    _oProductionPlanChildModel.RCId = icollection[i].RCId;
                //    _oProductionPlanChildModel.RCName = icollection[i].RCName;
                //    _oProductionPlanChildModel.ErrorCode = "-";
                //    _oProductionPlanChildModel.NoOfPlate = icollection[i].NoOfPlate;
                //    _oProductionPlanChildModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
                //    _oProductionPlanChildModel.RunningDayLiteId = icollection[i].RunningDayLiteId;
                //    lock (_lstProductionPlanChildModel)
                //    {
                //        _lstProductionPlanChildModel.Add(_oProductionPlanChildModel);
                //    }
                //}
                _oProductionPlanModel.ProductionPlanChildModel = _lstProductionPlanChildModel;
                return View("CreateProductionPlan", _oProductionPlanModel);
            }
            catch (Exception ex)
            {
                return Json("EditProductionPlan" + ex.Message);
            }
        }

        public ActionResult Delete(long id)
        {
            try
            {
                var userid = HttpContext.Session.GetInt32("userid").Value;
                var result = _iprdplan.Delete(id, userid).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
        //public ActionResult FillProduct(long orderid)
        //{
        //    try
        //    {
        //        return Json(_iprdplan.FillProduct(orderid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("FillProduct " + ex.Message);
        //    }
        //}

        //public ActionResult CreateProductionPlan_Partial(string _osearch)
        //{
        //    try
        //    {
        //        var result = _iprdplan.GetBalanceOrderForProduction(_osearch).Result;
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(" " + ex.Message);
        //    }
        //}

        //public ActionResult CreateProductionPlan_Partial1(ProductionPlanSearch _osearch)
        //{
        //    try
        //    {
        //        List<ViewBalanceOrderForProduction> _lstViewBalanceOrderWithScanQty = _iprdplan.GetBalanceOrderForProduction(_osearch).Result;
        //        List<ProductionPlanModel> _lstProductionPlanModel = new List<ProductionPlanModel>();

        //        if (_lstViewBalanceOrderWithScanQty.Any())
        //        {
        //            foreach (var onerecord in _lstViewBalanceOrderWithScanQty)
        //            {
        //                var productionPlan = new ProductionPlanModel
        //                {
        //                    OrderNo = onerecord.OrderNo,
        //                    ProductCode = onerecord.Code,
        //                    OrderQty = onerecord.OrderQty,
        //                    BalanceForScanning = onerecord.OrderQty - onerecord.ScanQty,
        //                    MasterFinish = onerecord.MasterFinish,
        //                    THName = onerecord.THName,
        //                    ProductId = onerecord.FitemId,
        //                    MasterFinishId = onerecord.FinishId,
        //                    ThicknessId = onerecord.ThicknessId,
        //                    OrderId = onerecord.OrderMasterID,
        //                    PlannedQty = Convert.ToInt32(onerecord.PlannedQty),
        //                    BalanceForProductionPlan = ((onerecord.OrderQty - onerecord.ScanQty) - (onerecord.PlannedQty)),
        //                    PlanQty = 0,
        //                    DayLiteList = Helper.ConvertObjectToSelectList(_iprdplan.GetDayLiteList().Result),
        //                    TissueOrBarrierList = Helper.ConvertObjectToSelectList(_iprdplan.GetTissueOrBarrierList().Result),
        //                    RangeList = Helper.ConvertObjectToSelectList(_iprdplan.GetRangeList().Result),
        //                    RCList = Helper.ConvertObjectToSelectList(_iprdplan.GetRCList().Result),
        //                    QCGrade = "A",
        //                    ErrorCodeList = Helper.ConvertObjectToSelectList(_iprdplan.GetErrorCodeList().Result),
        //                };
        //                _lstProductionPlanModel.Add(productionPlan);
        //            }
        //        }

        //        return PartialView("_CreateProductionPlan", _lstProductionPlanModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("CreateProductionPlan_Partial " + ex.Message);
        //    }
        //}

        public ActionResult ViewPrdPackDetails_Partial(long productionPlanId)
        {
            try
            {
                List<ViewProductionPlanPackDetails> _lstViewProductionPlanPackDetails = new List<ViewProductionPlanPackDetails>();
                _lstViewProductionPlanPackDetails = _iprdplan.ViewPrdPackDetails(productionPlanId).Result;
                return View("ProductionPackDetails", _lstViewProductionPlanPackDetails);
            }
            catch (Exception ex)
            {
                return Json("DispatchedQRList_Partial" + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SavePrdPlanPackDetails([FromBody] List<ProductionPlanPack> PPP)
        {
            try
            {
                string result = "";
                result = _iprdplan.PostPrdPlanPackDetails(PPP).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save" + ex.Message);
            }
        }
        //Production Plan New 
        public ActionResult DayLitePlan_Partial(int sideid, int pressid)
        {
            try
            {
                List<ViewProductionPlanDetails> _lstViewProductionPlanDetails = _iprdplan.GetDayLitePlan(sideid, pressid).Result;

                List<ViewProductionPlanDetails> _lstRunningDaylite = _iprdplan.GetRunningDayLite(pressid).Result;
                var runningdaylite = _lstRunningDaylite.Select(y => y.DayLiteId).ToList();

                List<ProductionPlanModel> _lstProductionPlanModel = new List<ProductionPlanModel>();
                ProductionPlanModel _oProductionPlanModel = new ProductionPlanModel();
                List<TblDayLite> _lstTblDayLite = _iprdplan.GetDayLiteDetails().Result;

                if (_lstViewProductionPlanDetails.Count == 0)
                {
                    //List<TblDayLite> _lstTblDayLite = _iprdplan.GetDayLiteDetails().Result;
                    foreach (var daylite in _lstTblDayLite)
                    {
                        _oProductionPlanModel = new ProductionPlanModel();
                        _oProductionPlanModel.DayLiteId = daylite.DayLiteId;
                        _oProductionPlanModel.DayLite = daylite.DayLite;
                        _oProductionPlanModel.OrderNo = "-";
                        _oProductionPlanModel.ProductCode = "-";
                        _oProductionPlanModel.OrderQty = 0;
                        _oProductionPlanModel.BalanceForScanning = 0;
                        _oProductionPlanModel.FinishName = "SHG";
                        _oProductionPlanModel.MasterFinish = "ASH-HZ";
                        _oProductionPlanModel.THName = ".5 MM";
                        _oProductionPlanModel.ProductId = 0;
                        _oProductionPlanModel.FinishId = 35;
                        _oProductionPlanModel.MasterFinishId = 1;
                        _oProductionPlanModel.ThicknessId = 1;
                        _oProductionPlanModel.OrderId = 0;
                        _oProductionPlanModel.PlannedQty = 0;
                        _oProductionPlanModel.BalanceForProductionPlan = 0;
                        _oProductionPlanModel.PlanQty = 20;
                        _oProductionPlanModel.NoOfPlate = 10;
                        _oProductionPlanModel.QCGrade = "-";
                        _oProductionPlanModel.TissueOrBarrierId = 1;
                        _oProductionPlanModel.RangeId = 1;
                        _oProductionPlanModel.RCId = 1;
                        _oProductionPlanModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
                        _oProductionPlanModel.RunningDayLiteId = 0;
                        _oProductionPlanModel.ProductionPlanChildId = 0;
                        _oProductionPlanModel.SNo = 0;
                        _lstProductionPlanModel.Add(_oProductionPlanModel);
                    }
                }
                else
                {
                    foreach (var daylite in _lstTblDayLite)
                    {
                        //if running daylite found
                        if (runningdaylite.Contains(daylite.DayLiteId))
                        {
                            var runningrow = _lstRunningDaylite.Where(x => x.DayLiteId == daylite.DayLiteId).OrderBy(x => x.DayLiteId).ThenByDescending(x => x.SNo).ToList();
                            foreach (var onerecord in runningrow)
                            {
                                var matchingRunningDayLite = _lstRunningDaylite.First(y => y.DayLiteId == onerecord.DayLiteId);
                                _oProductionPlanModel = new ProductionPlanModel();
                                _oProductionPlanModel.DayLiteId = matchingRunningDayLite.DayLiteId;
                                _oProductionPlanModel.DayLite = matchingRunningDayLite.DayLite;
                                _oProductionPlanModel.OrderNo = "-";
                                _oProductionPlanModel.ProductCode = "-";
                                _oProductionPlanModel.OrderQty = 0;
                                _oProductionPlanModel.BalanceForScanning = 0;
                                _oProductionPlanModel.MasterFinish = onerecord.MasterFinishName;
                                _oProductionPlanModel.FinishName = onerecord.FinishName;
                                _oProductionPlanModel.THName = onerecord.THName;
                                _oProductionPlanModel.ProductId = 0;
                                _oProductionPlanModel.FinishId = onerecord.FinishId;
                                _oProductionPlanModel.MasterFinishId = onerecord.MasterFinishId;
                                _oProductionPlanModel.ThicknessId = onerecord.ThicknessId;
                                _oProductionPlanModel.OrderId = 0;
                                _oProductionPlanModel.PlannedQty = onerecord.PlannedQty;
                                _oProductionPlanModel.BalanceForProductionPlan = 0;
                                _oProductionPlanModel.PlanQty = onerecord.PlanQty;
                                _oProductionPlanModel.NoOfPlate = onerecord.NoOfPlate;
                                _oProductionPlanModel.QCGrade = "-";
                                _oProductionPlanModel.TissueOrBarrierId = 1;
                                _oProductionPlanModel.RangeId = 1;
                                _oProductionPlanModel.RCId = 1;
                                _oProductionPlanModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
                                _oProductionPlanModel.RunningDayLiteId = onerecord.RunningDayLiteId;
                                _oProductionPlanModel.SNo = onerecord.SNo;
                                _oProductionPlanModel.ProductionPlanChildId = 0;

                                _lstProductionPlanModel.Add(_oProductionPlanModel);
                            }
                        }
                        else
                        {
                            var onedeliterow = _lstViewProductionPlanDetails.Where(x => x.DayLiteId == daylite.DayLiteId).OrderBy(x => x.DayLiteId).ThenByDescending(x => x.SNo).ToList();
                            if (onedeliterow.Count > 0)
                            {
                                foreach (var onerecord in onedeliterow)
                                {
                                    _oProductionPlanModel = new ProductionPlanModel();
                                    _oProductionPlanModel.DayLiteId = onerecord.DayLiteId;
                                    _oProductionPlanModel.DayLite = onerecord.DayLite;
                                    _oProductionPlanModel.OrderNo = "-";// onerecord.OrderNo;
                                    _oProductionPlanModel.ProductCode = "-";// onerecord.Code;
                                    _oProductionPlanModel.OrderQty = 0;
                                    _oProductionPlanModel.BalanceForScanning = 0;
                                    _oProductionPlanModel.MasterFinish = onerecord.MasterFinishName;
                                    _oProductionPlanModel.FinishName = onerecord.FinishName;
                                    _oProductionPlanModel.THName = onerecord.THName;
                                    _oProductionPlanModel.ProductId = 0;// onerecord.ProductId;
                                    _oProductionPlanModel.FinishId = onerecord.FinishId;
                                    _oProductionPlanModel.MasterFinishId = onerecord.MasterFinishId;
                                    _oProductionPlanModel.ThicknessId = onerecord.ThicknessId;
                                    _oProductionPlanModel.OrderId = 0;// onerecord.OrderId;
                                    _oProductionPlanModel.PlannedQty = onerecord.PlannedQty;
                                    _oProductionPlanModel.BalanceForProductionPlan = 0;
                                    _oProductionPlanModel.PlanQty = onerecord.PlanQty;
                                    _oProductionPlanModel.NoOfPlate = onerecord.NoOfPlate;
                                    //_oProductionPlanModel.DayLiteList = Helper.ConvertObjectToSelectList(_iprdplan.GetDayLiteList().Result);
                                    //_oProductionPlanModel.TissueOrBarrierList = Helper.ConvertObjectToSelectList(_iprdplan.GetTissueOrBarrierList().Result);
                                    //_oProductionPlanModel.RangeList = Helper.ConvertObjectToSelectList(_iprdplan.GetRangeList().Result);
                                    //_oProductionPlanModel.RCList = Helper.ConvertObjectToSelectList(_iprdplan.GetRCList().Result);
                                    _oProductionPlanModel.QCGrade = "-";
                                    //_oProductionPlanModel.ErrorCodeList = Helper.ConvertObjectToSelectList(_iprdplan.GetErrorCodeList().Result);
                                    _oProductionPlanModel.TissueOrBarrierId = 1;
                                    _oProductionPlanModel.RangeId = 1;
                                    _oProductionPlanModel.RCId = 1;
                                    _oProductionPlanModel.PlannedQty = onerecord.PlannedQty;
                                    _oProductionPlanModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
                                    _oProductionPlanModel.RunningDayLiteId = 0;
                                    _oProductionPlanModel.ProductionPlanChildId = 0; //onerecord.ProductionPlanChildId;
                                    _oProductionPlanModel.SNo = 0;
                                    _lstProductionPlanModel.Add(_oProductionPlanModel);
                                }
                            }
                            else
                            {
                                _oProductionPlanModel = new ProductionPlanModel();
                                _oProductionPlanModel.DayLiteId = daylite.DayLiteId;
                                _oProductionPlanModel.DayLite = daylite.DayLite;
                                _oProductionPlanModel.OrderNo = "-";
                                _oProductionPlanModel.ProductCode = "-";
                                _oProductionPlanModel.OrderQty = 0;
                                _oProductionPlanModel.BalanceForScanning = 0;
                                _oProductionPlanModel.FinishName = "SHG";
                                _oProductionPlanModel.MasterFinish = "ASH-HZ";
                                _oProductionPlanModel.THName = ".5 MM";
                                _oProductionPlanModel.ProductId = 0;
                                _oProductionPlanModel.FinishId = 35;
                                _oProductionPlanModel.MasterFinishId = 1;
                                _oProductionPlanModel.ThicknessId = 1;
                                _oProductionPlanModel.OrderId = 0;
                                _oProductionPlanModel.PlannedQty = 0;
                                _oProductionPlanModel.BalanceForProductionPlan = 0;
                                _oProductionPlanModel.PlanQty = 20;
                                _oProductionPlanModel.NoOfPlate = 10;
                                _oProductionPlanModel.QCGrade = "-";
                                _oProductionPlanModel.TissueOrBarrierId = 1;
                                _oProductionPlanModel.RangeId = 1;
                                _oProductionPlanModel.RCId = 1;
                                _oProductionPlanModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
                                _oProductionPlanModel.RunningDayLiteId = 0;
                                _oProductionPlanModel.ProductionPlanChildId = 0;
                                _lstProductionPlanModel.Add(_oProductionPlanModel);
                            }
                        }
                    }
                }

                return PartialView("_DayLitePlan", _lstProductionPlanModel);
            }
            catch (Exception ex)
            {
                return Json("CreateProductionPlan_Partial " + ex.Message);
            }
        }

        //public ActionResult OrderSearch_Partial(int FinishId, int OrderId, int ProductId, int ThicknessId, int MasterFinishId)
        //{
        //    try
        //    {
        //        List<ViewBalanceOrderForProduction> _lstViewBalanceOrderForProduction = _iprdplan.GetOrderSearch(FinishId, OrderId, ProductId, ThicknessId, MasterFinishId).Result;
        //        return PartialView("_OrderSearch", _lstViewBalanceOrderForProduction);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("CreateProductionPlan_Partial " + ex.Message);
        //    }
        //}

        [HttpPost]
        public ActionResult OrderSearch_Partial(ProductionPlanSearch _osearch)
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
                var result = _iprdplan.GetOrderSearch(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        public ActionResult ProductionQC()
        {
            try
            {
                _oProductionPlanModel = new ProductionPlanModel();
                _oProductionPlanModel.PRDIdList = Helper.ConvertObjectToSelectList(_iprdplan.GetPRDIdList().Result);
                return View(_oProductionPlanModel);
            }
            catch (Exception ex)
            {
                return Json("CreateProductionPlan" + ex.Message);
            }
        }
        public ActionResult ProductionQC_Partial(int productionplanid)
        {
            try
            {
                List<ViewProductionPlanDetails> _lstViewProductionPlanDetails = _iprdplan.GetProductionPlanDetails(productionplanid).Result;
                List<ProductionPlanModel> _lstProductionPlanModel = new List<ProductionPlanModel>();
                ProductionPlanModel _oProductionPlanModel = new ProductionPlanModel();
                if (_lstViewProductionPlanDetails.Count != 0)
                {
                    foreach (var onerecord in _lstViewProductionPlanDetails)
                    {
                        _oProductionPlanModel = new ProductionPlanModel();
                        _oProductionPlanModel.DayLiteId = onerecord.DayLiteId;
                        _oProductionPlanModel.DayLite = onerecord.DayLite;
                        _oProductionPlanModel.OrderNo = onerecord.OrderNo;
                        _oProductionPlanModel.ProductCode = onerecord.Code;
                        _oProductionPlanModel.MasterFinish = onerecord.MasterFinish;
                        _oProductionPlanModel.FinishName = onerecord.FinishName;
                        _oProductionPlanModel.THName = onerecord.THName;
                        _oProductionPlanModel.ProductId = onerecord.ProductId;
                        _oProductionPlanModel.FinishId = onerecord.FinishId;
                        _oProductionPlanModel.ThicknessId = onerecord.ThicknessId;
                        _oProductionPlanModel.OrderId = onerecord.OrderId;
                        _oProductionPlanModel.PlannedQty = onerecord.PlannedQty;
                        _oProductionPlanModel.PlanQty = onerecord.PlanQty;
                        _oProductionPlanModel.NoOfPlate = onerecord.NoOfPlate;
                        _oProductionPlanModel.TissueOrBarrierId = onerecord.TissueOrBarrierId;
                        _oProductionPlanModel.TissueOrBarrierName = onerecord.TissueOrBarrierName;
                        _oProductionPlanModel.RangeId = onerecord.RangeId;
                        _oProductionPlanModel.RangeName = onerecord.RangeName;
                        _oProductionPlanModel.RCId = onerecord.RCId;
                        _oProductionPlanModel.RCName = onerecord.RCName;
                        _oProductionPlanModel.ProductionPlanChildId = onerecord.ProductionPlanChildId;
                        _oProductionPlanModel.ErrorCodeList = Helper.ConvertObjectToSelectList(_iprdplan.GetErrorCodeList().Result);
                        _lstProductionPlanModel.Add(_oProductionPlanModel);
                    }
                }

                return PartialView("_ProductionQC", _lstProductionPlanModel);
            }
            catch (Exception ex)
            {
                return Json("CreateProductionPlan_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveProductionQC([FromBody] List<ProductionPlanQC> PPQC)
        {
            try
            {
                string result = "";
                result = _iprdplan.PostProductionQC(PPQC).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save" + ex.Message);
            }
        }

        public JsonResult UpdatePrdStatus(long productionid)
        {
            try
            {
                var userid = HttpContext.Session.GetInt32("userid").Value;
                return Json(_iprdplan.UpdatePrdStatus(productionid, userid).Result);
            }
            catch (Exception ex)
            {
                return Json("PutRMReviewStatus " + ex.Message);
            }
        }
        //public JsonResult GetLoadNo(long pressid,long sideid)
        public JsonResult GetLoadNo(long pressid)
        {
            try
            {
                //return Json(_iprdplan.GetLoadNo(pressid, sideid).Result);
                return Json(_iprdplan.GetLoadNo(pressid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProSubCategoryFromBuyer " + ex.Message);
            }
        }

        public ActionResult DeleteProductionChild(long prdchildid)
        {
            try
            {
                var result = _iprdplan.DeleteProductionChild(prdchildid).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
        //public ActionResult QuartineStockList()
        //{
        //    try
        //    {
        //        _oProductionPlanModel = new ProductionPlanModel();
        //        _oProductionPlanModel.DateFrom = DateTime.Now;
        //        _oProductionPlanModel.DateTo = DateTime.Now;
        //        _oProductionPlanModel.PressList = Helper.ConvertObjectToSelectList(_iprdplan.GetPressList().Result);
        //        return View(_oProductionPlanModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("QuartineStockList" + ex.Message);
        //    }
        //}
        [HttpPost]
        public ActionResult LoadQuartineStockList(ProductionPlanSearch _osearch)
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
                var result = _iprdplan.LoadQuartineStockList(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        public ActionResult QuartineStockList()
        {
            try
            {
                _oProductionPlanModel = new ProductionPlanModel();
                _oProductionPlanModel.DateFrom = DateTime.Now;
                _oProductionPlanModel.DateTo = DateTime.Now;
                _oProductionPlanModel.PressList = Helper.ConvertObjectToSelectList(_iprdplan.GetPressList().Result);
                _oProductionPlanModel.ItemCodeList = Helper.ConvertObjectToSelectList(_iprdplan.GetItemCodeList().Result);
                _oProductionPlanModel.ProductCodeList = Helper.FillDropDownList_Empty();
                return View(_oProductionPlanModel);
            }
            catch (Exception ex)
            {
                return Json("QuartineStockList" + ex.Message);
            }
        }

        public JsonResult GetProductCodesByItemCode(string itemcode)
        {
            try
            {
                return Json(_iprdplan.GetProductCodesByItemCode(itemcode).Result);
            }
            catch (Exception ex)
            {
                return Json("GetFItemCodeList " + ex.Message);
            }
        }

        public ActionResult UpdateRemarks(long PRDPlanId, string remarks)
        {
            try
            {
                var result = _iprdplan.UpdateRemarks(PRDPlanId, remarks).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("UpdateRemarks" + ex.Message);
            }
        }

        public ActionResult MoveToNextLoad()
        {
            try
            {
                var result = _iprdplan.MoveToNextLoad().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }

        public ActionResult ProductionPlanArticleWiseList()
        {
            try
            {
                _oProductionPlanModel = new ProductionPlanModel();
                _oProductionPlanModel.DateFrom = DateTime.Now;
                _oProductionPlanModel.DateTo = DateTime.Now;
                _oProductionPlanModel.PressList = Helper.ConvertObjectToSelectList(_iprdplan.GetPressList().Result);
                _oProductionPlanModel.ReportTypeList = Helper.ConvertObjectToSelectList(_iprdplan.GetPRDReportTypeList().Result);
                _oProductionPlanModel.ThicknessList = Helper.ConvertObjectToSelectList(_iprdplan.GetThicknessList().Result);
                _oProductionPlanModel.ProductList = Helper.ConvertObjectToSelectList(_iprdplan.GetProductList(0).Result);
                _oProductionPlanModel.OrderNoList = Helper.ConvertObjectToSelectList(_iprdplan.GetOrderNoList().Result);
                _oProductionPlanModel.BuyerList = Helper.ConvertObjectToSelectList(_iprdplan.GetBuyerCodeList().Result);
                _oProductionPlanModel.ItemCodeList = Helper.ConvertObjectToSelectList(_iprdplan.GetItemCodeList().Result);
                return View(_oProductionPlanModel);
            }
            catch (Exception ex)
            {
                return Json("ProductionPlanList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadProductionPlanArticleWiseData(ProductionPlanSearch _osearch)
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
                var result = _iprdplan.LoadProductionPlanArticleWiseData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        //public ActionResult ProductionPlan_Partial(long productionplanid)
        //{
        //    try
        //    {
        //        ProductionPlanModel _oProductionPlanModel = new ProductionPlanModel();
        //        List<ViewProductionPlanDetails> _lstViewProductionPlanDetails = _iprdplan.GetProductionPlanDetails(productionplanid).Result;
        //        _oProductionPlanModel.ViewProductionPlanDetails = _lstViewProductionPlanDetails;
        //        _oProductionPlanModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
        //        List<ViewProductionPlanDetails> updatedPlanDetails = new List<ViewProductionPlanDetails>();
        //        // Grouping by DayLiteId to ensure we check total plates per DayLite
        //        var groupedByDayLite = _lstViewProductionPlanDetails.GroupBy(x => x.DayLiteId);

        //        foreach (var group in groupedByDayLite)
        //        {
        //            int totalPlates = group.Sum(x => x.NoOfPlate); // Calculate total plates for the DayLite

        //            // Add existing records first
        //            updatedPlanDetails.AddRange(group);

        //            // If total plates are less than 10, add an extra row
        //            if (totalPlates < 10)
        //            {
        //                int remainingPlates = 10 - totalPlates; // Calculate missing plates

        //                ViewProductionPlanDetails extraRow = new ViewProductionPlanDetails
        //                {
        //                    DayLiteId = group.Key,
        //                    DayLite = group.First().DayLite, // Keep same DayLite Name
        //                    OrderNo = "-",
        //                    Code = "-",
        //                    OrderId = 0,
        //                    ProductId = 0,
        //                    MasterFinishId = 1,
        //                    MasterFinishName = "-",//ASH-HZ",
        //                    FinishId = 0,//35,
        //                    FinishName ="-",// "SHG",
        //                    ThicknessId =0,// 1,
        //                    THName ="-",// ".5 MM",
        //                    PlanQty = 0,
        //                    NoOfPlate = remainingPlates, // Set remaining plates
        //                    RunningDayLiteId = 0,
        //                    SNo = group.LastOrDefault().SNo +1,
        //                    ProductionPlanChildId = 0
        //                };

        //                updatedPlanDetails.Add(extraRow);
        //            }
        //        }

        //        _oProductionPlanModel.ViewProductionPlanDetails = updatedPlanDetails;
        //        return PartialView("_ProductionPlan", _oProductionPlanModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("ProductionPlan_Partial " + ex.Message);
        //    }
        //}

        public ActionResult ProductionPlan_Partial(long productionplanid)
        {
            try
            {
                ProductionPlanModel _oProductionPlanModel = new ProductionPlanModel();
                List<ViewProductionPlanDetails> _lstViewProductionPlanDetails = _iprdplan.GetProductionPlanDetails(productionplanid).Result;
                _oProductionPlanModel.ViewProductionPlanDetails = _lstViewProductionPlanDetails;
                _oProductionPlanModel.RunningDayLiteList = Helper.FillDropDownList_RunningDayLite();
                return PartialView("_ProductionPlan", _oProductionPlanModel);
            }
            catch (Exception ex)
            {
                return Json("ProductionPlan_Partial " + ex.Message);
            }
        }

    }
}
