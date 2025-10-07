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
using ERP.Web.Areas.Kit.Models;
using ERP.Business.Store;
using ERP.Web.Areas.RMStock.Models;
using ERP.Web.Areas.SPLHPRDPlan.Models;

namespace ERP.Web.Areas.Kit.Controllers
{
    [AuthLogin]
    [Area("Kit")]
    public class KitController : Controller
    {
        KitModel _oKitModel = new KitModel();
        IHostingEnvironment _env;
        IKitContract _iKit;

        public KitController(IHostingEnvironment env, IKitContract Kit)
        {
            _env = env;
            _iKit = Kit;
        }


        public ActionResult CreateKit()
        {
            try
            {
                _oKitModel = new KitModel();
                _oKitModel.ProductList = Helper.ConvertObjectToSelectList(_iKit.GetProductList().Result);
                _oKitModel.EntryDate = DateTime.Now;
                return View(_oKitModel);
            }
            catch (Exception ex)
            {
                return Json("CreateKit" + ex.Message);
            }
        }


        [HttpPost]
        public JsonResult Save([FromBody] KitModel KM)
        {
            try
            {
                bool status = false;
                KitMaster _KitMaster = new KitMaster();
                if (KM.EditMode == 1)
                {
                    _KitMaster.KitMasterID = KM.KitMasterID;
                    //_KitMaster.SNo = KM.SNo;
                }
                else
                {
                    _KitMaster.KitMasterID = _iKit.GetNewKitMasterID().Result;
                }

                _KitMaster.KitName = KM.KitName;
                _KitMaster.Remark = KM.Remark;
                _KitMaster.KitCode = KM.KitCode;
                _KitMaster.FItemId = KM.FItemId;
                _KitMaster.SessionYear = Helper.Create_Sort_Session();
                _KitMaster.UserID = HttpContext.Session.GetInt32("userid").Value;
                _KitMaster.EntryDate = DateTime.Now.Date;

                KitChild _PRDPlanchild;
                List<KitChild> icollection = new List<KitChild>();
                long KitChildID = _iKit.GetKitChildID().Result;
                for (int i = 0; i < KM.KitChildModel.Count; i++)
                {
                    _PRDPlanchild = new KitChild();
                    _PRDPlanchild.KitChildID = KitChildID;
                    _PRDPlanchild.KitMasterID = KM.KitMasterID;
                    _PRDPlanchild.FItemId = KM.KitChildModel[i].ProductId;
                    _PRDPlanchild.Qty = KM.KitChildModel[i].Qty;
                    _PRDPlanchild.SNo = i + 1;

                    lock (icollection)
                    {
                        icollection.Add(_PRDPlanchild);
                    }
                    KitChildID++;
                }
                _KitMaster.KitChild = icollection;
                string result = "";
                if (KM.EditMode == 1)
                {
                    result = _iKit.Put(_KitMaster).Result;
                }
                else
                {

                   result = _iKit.Post(_KitMaster).Result;
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }
        public ActionResult KitList()
        {
            try
            {

                _oKitModel = new KitModel();
                _oKitModel.KitList = Helper.ConvertObjectToSelectList(_iKit.GetKitList().Result);
                _oKitModel.KitdateFrom = DateTime.Now.Date;
                _oKitModel.KitDateTo = DateTime.Now.Date;

                return View(_oKitModel);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }
        public ActionResult KitChildList_Partial(long kitMasterID)
        {
            try
            {
                _oKitModel = new KitModel();
                List<ViewKitDetailsList> _lstViewKitDetailsList = _lstViewKitDetailsList = _iKit.GetKitChildList(kitMasterID).Result;
                _oKitModel.ViewKitDetailsList = _lstViewKitDetailsList;
                return View("_KitChilList", _oKitModel);
            }
            catch (Exception ex)
            {
                return Json("GetJobworkDetails" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(KitSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iKit.LoadKitList(_Obj).Result;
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
                var result = _iKit.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
        public ActionResult CreateDailyKitPRD()
        {
            try
            {
                _oKitModel = new KitModel();
                _oKitModel.KitList = Helper.ConvertObjectToSelectList(_iKit.GetKitList().Result);
                _oKitModel.DailyKitPRDDate = DateTime.Now;
                return View(_oKitModel);
            }
            catch (Exception ex)
            {
                return Json("CreateKit" + ex.Message);
            }
        }

        [HttpPost, ActionName("Kit_Partial")]
        public ActionResult Kit_Partial(long KitMasterID)
        {
            try
            {
                _oKitModel = new KitModel();
                List<ViewKitDetailsList> _lstViewKitDetailsList = _lstViewKitDetailsList = _iKit.GetKitChildList(KitMasterID).Result;
                _oKitModel.ViewKitDetailsList = _lstViewKitDetailsList;
                return View("_KitDetailsList", _oKitModel);

            }
            catch (Exception ex)
            {
                return Json("SaleChild_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveKitPRD([FromBody] KitModel KM)
        {
            try
            {
                bool status = false;
                DailyKitPRDMaster _DailyKitPRDMaster = new DailyKitPRDMaster();
                _DailyKitPRDMaster.DailyKitPRDMasterID = _iKit.GetNewKitPRDMasterID().Result;
                _DailyKitPRDMaster.NoOfKit = KM.NoOfKit;
                _DailyKitPRDMaster.KitMasterID = KM.KitMasterID;
                _DailyKitPRDMaster.DailyKitPRDDate = KM.DailyKitPRDDate;
                _DailyKitPRDMaster.SessionYear = Helper.Create_Sort_Session();
                _DailyKitPRDMaster.UserID = HttpContext.Session.GetInt32("userid").Value;
                _DailyKitPRDMaster.EntryDate = DateTime.Now;

                DailyKitPRDChild _DailyKitPRDChild;
                List<DailyKitPRDChild> icollection = new List<DailyKitPRDChild>();
                long DailyKitPRDChildID = _iKit.GetKitPRDChildID().Result;
                for (int i = 0; i < KM.KitChildModel.Count; i++)
                {
                    _DailyKitPRDChild = new DailyKitPRDChild();
                    _DailyKitPRDChild.DailyKitPRDChildID = DailyKitPRDChildID;
                    _DailyKitPRDChild.DailyKitPRDMasterID = KM.DailyKitPRDMasterID;
                    _DailyKitPRDChild.FItemId = KM.KitChildModel[i].ProductId;
                    _DailyKitPRDChild.UseQty = KM.KitChildModel[i].UseQty;
                    _DailyKitPRDChild.Qty = KM.KitChildModel[i].Qty;
                    _DailyKitPRDChild.SNo = i + 1;

                    lock (icollection)
                    {
                        icollection.Add(_DailyKitPRDChild);
                    }
                    DailyKitPRDChildID++;
                }
                _DailyKitPRDMaster.DailyKitPRDChild = icollection;
                string result = "";
                if (KM.EditMode == 1)
                {
                    //result = _iKit.Put(_KitMaster).Result;
                }
                else
                {

                    result = _iKit.PostKitPRD(_DailyKitPRDMaster).Result;
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }
        public ActionResult DailyKitPRDList()
        {
            try
            {

                _oKitModel = new KitModel();
                _oKitModel.ProductList = Helper.ConvertObjectToSelectList(_iKit.GetProductList().Result);
                _oKitModel.KitList = Helper.ConvertObjectToSelectList(_iKit.GetKitList().Result);
                _oKitModel.KitdateFrom = DateTime.Now.Date;
                _oKitModel.KitDateTo = DateTime.Now.Date;

                return View(_oKitModel);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult DailyKitPRDData(KitSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iKit.DailyKitPRDData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        public ActionResult DailyKitPRDChildList_Partial(long dailyKitPRDMasterID)
        {
            try
            {

                List<ViewDailyKitPRDDetails> _lstViewDailyKitPRDList = new List<ViewDailyKitPRDDetails>();
                _lstViewDailyKitPRDList = _iKit.GetDailyKitPRDChildList(dailyKitPRDMasterID).Result;
                return View("_DailyKitPRDChildList", _lstViewDailyKitPRDList);
            }
            catch (Exception ex)
            {
                return Json("GetJobworkDetails" + ex.Message);
            }
        }
        public ActionResult DailyPRDDelete(long id)
        {
            try
            {
                var result = _iKit.DailyPRDDelete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }

        public ActionResult ProductKit_Partial(long FItemId)
        {
            try
            {
                _oKitModel = new KitModel();
                _oKitModel.EditMode = 1;
                _oKitModel.ProductList = Helper.ConvertObjectToSelectList(_iKit.GetProductList().Result);
                _oKitModel.ChildProductList = Helper.ConvertObjectToSelectList(_iKit.GetProductList().Result);

                List<ViewKitDetailsList> _lstViewKitDetailsList = _iKit.GetProductKitList(FItemId).Result;

                List<KitChildModel> _lstKitChildModel = new List<KitChildModel>();
               
                    if (_lstViewKitDetailsList != null && _lstViewKitDetailsList.Count > 0)
                    {
                        _oKitModel.UserID = _lstViewKitDetailsList.FirstOrDefault().UserID;
                        _oKitModel.SessionYear = _lstViewKitDetailsList.FirstOrDefault().SessionYear;

                        _oKitModel.KitMasterID = _lstViewKitDetailsList.FirstOrDefault().KitMasterID;
                        _oKitModel.FItemId = _lstViewKitDetailsList.FirstOrDefault().FItemId;
                        _oKitModel.KitChildID = _lstViewKitDetailsList.FirstOrDefault().KitChildID;
                        _oKitModel.EntryDate = DateTime.Now.Date;
                        _oKitModel.Remark = _lstViewKitDetailsList.FirstOrDefault().Remark;
                        _oKitModel.EditMode = 1;

                        foreach (var v in _lstViewKitDetailsList)
                        {
                            KitChildModel _onerow = new KitChildModel();
                            _onerow.ProductId = v.ProductId;
                            _onerow.KitChildID = v.KitChildID;
                            _onerow.Qty = v.Qty;
                            _onerow.Name = v.Name; ;
                            _lstKitChildModel.Add(_onerow);
                        }

                    }
                    else if (_lstViewKitDetailsList.Count == 0)
                    {
                        _oKitModel.EditMode = 0;

                    }
                
                _oKitModel.KitChildModel = _lstKitChildModel;
                return PartialView("_Kit", _oKitModel);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }



    }
}
