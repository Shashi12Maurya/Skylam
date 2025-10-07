using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.OpeningStock.Models;
using ERP.Web.Areas.ReceiveOrder.Models;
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
using ERP.Web.Areas.PI.Models;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System.Reflection.Emit;

namespace ERP.Web.Areas.ReceiveOrder.Controllers
{
    [AuthLogin]
    [Area("ReceiveOrder")]
    public class ReceiveOrderController : Controller
    {
        ReceiveOrderModel _oReceiveOrderModel = new ReceiveOrderModel();
        ReceiveOrderChildModel _oStoreKeepingChildModel = new ReceiveOrderChildModel();
        IHostingEnvironment _env;
        IReceiveOrderContract _iReceiveOrder;
       
        public ReceiveOrderController(IHostingEnvironment env, IReceiveOrderContract ReceiveOrder)
        {
            _env = env;
            _iReceiveOrder = ReceiveOrder;
        }

     
        public ActionResult ReceiveOrder()
        {
            try
            {
                _oReceiveOrderModel = new ReceiveOrderModel();
                string CompCode = "SPL";
                //_oReceiveOrderModel.FactoryList= Helper.ConvertObjectToSelectList(_iReceiveOrder.GetFactoryList().Result);
                // _oReceiveOrderModel.DispatchNoList = Helper.FillDropDownList_Empty();
                _oReceiveOrderModel.DispatchNoList = Helper.ConvertObjectToSelectList(_iReceiveOrder.DispatchForDepo(CompCode).Result);
                return View(_oReceiveOrderModel);
            }
            catch (Exception ex)
            {
                return Json("CreateDispatch" + ex.Message);
            }
        }

        public JsonResult DispatchForDepo(string CompCode, long factoryid)
        {
            try
            {
                var dispatchIdList = JsonConvert.DeserializeObject<List<long>>(_iReceiveOrder.GetDispatchIds(factoryid).Result);
                var filteredResult = JsonConvert.DeserializeObject<List<DispatchResult>>(_iReceiveOrder.DispatchForDepo(CompCode).Result)
                                                                                        .Where(x => !dispatchIdList.Contains(x.Id)).ToList();
                return Json(filteredResult);
            }
            catch (Exception ex)
            {
                return Json("Error: " + ex.Message);
            }
        }

        [HttpPost, ActionName("Dispatch_Partial")]
        public ActionResult Dispatch_Partial(long DispatchMasterId, string CompCode)
        {
            try
            {
                _oReceiveOrderModel = new ReceiveOrderModel();
                _oReceiveOrderModel.RackNoList = Helper.ConvertObjectToSelectList(_iReceiveOrder.GetRackList().Result);
                List<ViewDispatchForReceiveOrder> _lstViewDispatchForReceiveOrder = _lstViewDispatchForReceiveOrder = _iReceiveOrder.GetDispatchProductList(DispatchMasterId, CompCode).Result;
                _oReceiveOrderModel.ViewDispatchForReceiveOrder = _lstViewDispatchForReceiveOrder;
                return View("_DispatchProductList", _oReceiveOrderModel);

            }
            catch (Exception ex)
            {
                return Json("SaleChild_Partial " + ex.Message);
            }
        }
        public JsonResult Save([FromBody] ReceiveOrderModel RO)
        {
            try
            {
                RecvOrderChild _oRecvChild = new RecvOrderChild();
                var RecvOrderMasterId = _iReceiveOrder.GetNewRecvOrderMasterId().Result;
                RecvOrderModel _oRecvOrderModel = new RecvOrderModel
                {
                    RecvOrderMaster = new RecvOrderMaster
                    {
                        RecvOrderMasterId = RecvOrderMasterId,
                        DispatchMasterId = RO.DispatchMasterId,
                        DispatchNo = RO.DispatchNo,
                        EntryDate = DateTime.Now,
                        RecvOrderDate = DateTime.Now.Date,
                        ID = RO.ID,
                        DifferIfAny = RO.DifferIfAny,
                        TotalRecv = RO.TotalRecv,
                        TotalDocQty = RO.TotalDocQty,
                        FactoryId = RO.FactoryId,
                        SessionYear = Helper.Create_Sort_Session(),
                        UserID = HttpContext.Session.GetInt32("userid").Value
                    }
                };
                string result = "";
                RecvOrderChild _salechild;
                List<RecvOrderChild> icollection = new List<RecvOrderChild>();
                long RecvOrderChildID = _iReceiveOrder.GetNewRecvOrderChild().Result;
                ProductOpStockDetails _objProductOpStockDetails;
                List<ProductOpStockDetails> icollectionProductOpStockDetails = new List<ProductOpStockDetails>();

                foreach (var onerow in RO.ReceiveOrderChildModel)
                {
                    _oRecvChild = new RecvOrderChild();
                    _oRecvChild.RecvOrderChildID = RecvOrderChildID;
                    _oRecvChild.RecvOrderMasterId = RecvOrderMasterId;
                    _oRecvChild.DocQuantity = onerow.DocQuantity;
                    _oRecvChild.RackID = onerow.RackID;
                    _oRecvChild.FitemId = onerow.FitemId;                    
                    _oRecvChild.QRCode = "-";
                    _oRecvChild.GradeCode = "-";
                    icollection.Add(_oRecvChild); // Add to collection
                    RecvOrderChildID++;
                    //int sno = 1;
                    foreach (var item in onerow.SubChildren)
                    {
                        _objProductOpStockDetails = new ProductOpStockDetails();
                        _objProductOpStockDetails.ProductId = item.FitemId;
                        _objProductOpStockDetails.RackId = item.RackID;//new
                        _objProductOpStockDetails.QRCode = item.QRCode;
                        _objProductOpStockDetails.ProductOpStockEntryDate = DateTime.Parse(item.ProductOpStockEntryDate);
                        _objProductOpStockDetails.EntryDate = DateTime.Now.Date;//new
                        _objProductOpStockDetails.SessionYear = DateTime.Now.Year.ToString();
                        _objProductOpStockDetails.UserId = HttpContext.Session.GetInt32("userid").Value;
                        _objProductOpStockDetails.Verify = item.Verify;
                        _objProductOpStockDetails.Quantity = item.DocQuantity;
                        _objProductOpStockDetails.BatchNo = item.BatchNo;
                        _objProductOpStockDetails.GradeCode = item.GradeCode;
                        _objProductOpStockDetails.PRDQR = item.PRDQR;
                        _objProductOpStockDetails.Presss = item.Presss;
                        _objProductOpStockDetails.LoadId = RO.DispatchNo;//new
                        _objProductOpStockDetails.Delite = item.Delite;
                        _objProductOpStockDetails.SNo = 0;// sno++;
                        _objProductOpStockDetails.Reason = item.Reason;
                        _objProductOpStockDetails.QRDispatchStatus = 0;//new
                        _objProductOpStockDetails.VerifiedBy = item.VerifiedBy;
                        _objProductOpStockDetails.VerifiedDate = DateTime.Parse(item.VerifiedDate);
                        _objProductOpStockDetails.ErrorCodeId = item.ErrorCodeId;
                        _objProductOpStockDetails.BatchSNo = item.BatchSNo;
                        _objProductOpStockDetails.BatchPrefix = item.BatchPrefix;
                        _objProductOpStockDetails.PRDId = item.PRDId;
                        _objProductOpStockDetails.SourceOfQR = item.SourceOfQR;
                        icollectionProductOpStockDetails.Add(_objProductOpStockDetails);
                    }
                }
                _oRecvOrderModel.RecvOrderMaster.RecvOrderChild = icollection;
                 _oRecvOrderModel.ListProductOpStockDetails = icollectionProductOpStockDetails;
                result = _iReceiveOrder.Post(_oRecvOrderModel).Result;
                //if (result == "Record Save")
                //{
                //    // Save ProductOpStockDetails
                //    result = _iReceiveOrder.PostProductOpStockDetails(icollectionProductOpStockDetails).Result;
                //}
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public ActionResult ReceiveOrderReport()
        {
            try
            {
                _oReceiveOrderModel = new ReceiveOrderModel();
                _oReceiveOrderModel.FactoryList = Helper.ConvertObjectToSelectList(_iReceiveOrder.GetFactoryList().Result);
                _oReceiveOrderModel.DispatchNoList = Helper.FillDropDownList_Empty();
                _oReceiveOrderModel.DateFrom = DateTime.Now;
                _oReceiveOrderModel.DateTo = DateTime.Now;
                return View(_oReceiveOrderModel);
            }
            catch (Exception ex)
            {
                return Json("ispatchReportArticleWise" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(DispatchSearch _osearch)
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

                var result = _iReceiveOrder.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public ActionResult RecvOrderList_Partial(long id)
        {
            try
            {
                return PartialView("_RecvOrderChildList", _iReceiveOrder.GetRecvOrderList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("_RecvOrderChildList " + ex.Message);
            }
        }
        public class DispatchResult
        {
            public long Id { get; set; }
            public string Value { get; set; }
        }
        //public JsonResult DispatchForDepo(string CompCode,long factoryid)
        //{
        //    try
        //    {
        //        var dispatchids = _iReceiveOrder.GetDispatchIds(factoryid).Result;
        //        var dispatchIdList = JsonConvert.DeserializeObject<List<long>>(dispatchids);
        //        string resultJson = _iReceiveOrder.DispatchForDepo(CompCode).Result;
        //        var result = JsonConvert.DeserializeObject<List<DispatchResult>>(resultJson);
        //        var filteredResult = result.Where(x => !dispatchIdList.Contains(x.Id)).ToList();
        //        return Json(filteredResult);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("Error: " + ex.Message);
        //    }
        //}

    }
}
