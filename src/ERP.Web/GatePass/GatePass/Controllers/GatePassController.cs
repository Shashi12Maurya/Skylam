using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.GatePass.Models;
using ERP.Web.Areas.SaleOrder.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MySqlX.XDevAPI.Common;
using NUglify.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.GatePass.Controllers
{
    [AuthLogin]
    [Area("GatePass")]
    public class GatePassController : Controller
    {
        GatePassModel _GatePassModel = new GatePassModel();

        IHostingEnvironment _env;
        IGatePassContract _iGatePass;

        public GatePassController(IHostingEnvironment env, IGatePassContract gatepass)
        {
            _env = env;
            _iGatePass = gatepass;
        }

        [HttpGet]
        public ActionResult CreateGatePass()
        {
            try
            {
                _GatePassModel = new GatePassModel();
                _GatePassModel.EditMode = 0;
                _GatePassModel.SupplierList = Helper.ConvertObjectToSelectList(_iGatePass.GetSupplierNameList().Result);
                _GatePassModel.GatePassTypeList = Helper.ConvertObjectToSelectList(_iGatePass.GatePassTypeList().Result);
                _GatePassModel.RMList = Helper.ConvertObjectToSelectList(_iGatePass.GetRMList().Result);

                TblGatePassMaster _oTblGatePassMaster = new TblGatePassMaster();
                _oTblGatePassMaster.GatePassDate = DateTime.Now.Date;
                _oTblGatePassMaster = _iGatePass.Get_GatePass_Session(_oTblGatePassMaster).Result;
                _GatePassModel.GatePassNo = _oTblGatePassMaster.GatePassNo;
                _GatePassModel.GatePassSerial = _oTblGatePassMaster.GatePassSerial;
                _GatePassModel.GatePassDate = DateTime.Now.Date;

                return View("GatePass", _GatePassModel);
            }
            catch (Exception ex)
            {
                return Json("CreateGatePass " + ex.Message);
            }
        }
        



        [HttpPost]
        public JsonResult SaveGatePass([FromBody] GatePassModel SoM)
        {
            try
            {
                TblGatePassMaster _oGatePassMaster = new TblGatePassMaster();
                _oGatePassMaster.GatePassMasterID = _iGatePass.GetNewGatePassMasterID().Result;
                _oGatePassMaster.SupplierId = SoM.SupplierId;
                _oGatePassMaster.VehicleNo = SoM.VehicleNo;
                _oGatePassMaster.GatePassNo = SoM.GatePassNo;
                _oGatePassMaster.GatePassSerial = SoM.GatePassSerial;
                _oGatePassMaster.GatePassDate = SoM.GatePassDate;
                _oGatePassMaster.GatePassTime = DateTime.Now;
                _oGatePassMaster.Name = SoM.Name;
                _oGatePassMaster.GatePassType = SoM.GatePassType;
                _oGatePassMaster.ToName = "-";
                _oGatePassMaster.CheckedBy = SoM.CheckedBy;
                _oGatePassMaster.SessionYear = Helper.Create_Sort_Session();
                _oGatePassMaster.UserID = HttpContext.Session.GetInt32("userid").Value;
                _oGatePassMaster.EntryDate = DateTime.Now;
                _oGatePassMaster.IsManualEntry = SoM.IsManualEntry;
                TblGatePassChild _gatepasschild;
                List<TblGatePassChild> icollection = new List<TblGatePassChild>();
                long GatePassChildID = _iGatePass.GetNewGatePassChildID().Result;
                for (int i = 0; i < SoM.GatePassChildModel.Count; i++)
                {
                        _gatepasschild = new TblGatePassChild();
                        _gatepasschild.GatePassChildID = GatePassChildID;
                        _gatepasschild.GatePassMasterID = _oGatePassMaster.GatePassMasterID;
                       _oGatePassMaster.ToName = SoM.ToName;
                        _gatepasschild.RItem_ID = SoM.GatePassChildModel[i].RItem_ID;
                        _gatepasschild.Description = SoM.GatePassChildModel[i].Description;
                        _gatepasschild.MQty = SoM.GatePassChildModel[i].MQty;
                        _gatepasschild.Remark = SoM.GatePassChildModel[i].Remark;
                    
                    lock (icollection)
                    {
                        icollection.Add(_gatepasschild);
                    }
                    GatePassChildID++;
                }

                _oGatePassMaster.TblGatePassChild = icollection;
                APIPostResponse aPIPostResponse = new APIPostResponse();
                aPIPostResponse = _iGatePass.Post(_oGatePassMaster).Result;

                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public ActionResult GatePassReport()
        {
            try
            {

                _GatePassModel = new GatePassModel();
                _GatePassModel.SupplierList = Helper.ConvertObjectToSelectList(_iGatePass.GetSupplierNameList().Result);
                _GatePassModel.GatePassTypeList = Helper.ConvertObjectToSelectList(_iGatePass.GatePassTypeList().Result);
                _GatePassModel.GatePassDateFrom = DateTime.Now.Date;
                _GatePassModel.GatePassDateTo = DateTime.Now.Date;


                return View(_GatePassModel);
            }

            catch (Exception ex)
            {
                return Json("GatePassReport " + ex.Message);
            }
        }
        [HttpPost, ActionName("GatePassReport_Partial")]
        public ActionResult GatePassReport_Partial(GatePassSearch _Obj)
        {
            try
            {

                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iGatePass.ViewGatePassList(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });

            }
            catch (Exception ex)
            {
                return Json("GatePassReport_Partial " + ex.Message);
            }
        }
        public ActionResult DeleteGatePass(int id)
        {
            try
            {
                string result = _iGatePass.DeleteGatePass(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteGatePass " + ex.Message);
            }
        }

        

        public JsonResult GetGatePassNoList(long buyerid)
        {
            try
            {
                return Json(_iGatePass.GetGatePassNoList(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetGatePassNoList " + ex.Message);
            }
        }
        
        //[HttpPost, ActionName("GetGatePassItemsList")]
        //public ActionResult GetGatePassItemsList(OrderSearch so)
        //{
        //    try
        //    {
        //        _GatePassModel = new GatePassModel();
        //        List<ViewInstallationGatePassList> _lstViewSaleChild = new List<ViewInstallationGatePassList>();
        //        _lstViewSaleChild = _iGatePass.GetGatePassItemsList(so).Result;
        //        return PartialView("_GatePassItemsList", _lstViewSaleChild);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("SaleChild_Partial " + ex.Message);
        //    }
        //}
      
      
        
    }
}


