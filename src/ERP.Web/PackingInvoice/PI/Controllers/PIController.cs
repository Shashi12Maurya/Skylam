using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.PI.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace ERP.Web.Areas.PI.Controllers
{
    [AuthLogin]
    [Area("PI")]
    public class PIController : Controller
    {
        PIModel _pimodel = new PIModel();
        IHostingEnvironment _env;
        IPIContract _ipi;

        public PIController(IHostingEnvironment env, IPIContract iproformaI)
        {
            _env = env;
            _ipi = iproformaI;
        }

        [HttpGet]
        public ActionResult PIList()
        {
            try
            {
                _pimodel = new PIModel();
                _pimodel.DateFrom = DateTime.Now.Date;
                _pimodel.DateTo = DateTime.Now.Date;
                _pimodel.BuyerList = Helper.ConvertObjectToSelectList(_ipi.GetBuyerCodeList().Result);
                return View(_pimodel);
            }
            catch (Exception ex)
            {
                return Json("PIList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(PISearch _obj)
        {
            try
            {
                _obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _ipi.LoadPI(_obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("PIList " + ex.Message);
            }
        }
        //[HttpPost]
        //public ActionResult PIList_Partial(PackingSearch PS)
        //{
        //    try
        //    {
        //        return PartialView("_PIList", _ipi.Get(PS).Result);     //search
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("PIList_Partial " + ex.Message);
        //    }
        //}

        [HttpGet]
        public ActionResult CreatePI()
        {
            try
            {
                _pimodel = new PIModel();
                _pimodel.BuyerList = Helper.ConvertObjectToSelectList(_ipi.GetBuyerCodeList().Result);
                _pimodel.OrderNoList = Helper.FillDropDownList_Empty();
                _pimodel.ConsigneeList = Helper.ConvertObjectToSelectList(_ipi.GetConsigneeNameList().Result);
                _pimodel.PINo = _ipi.GetNewPINO().Result;
                _pimodel.PISNo = _ipi.GetNewPISerial().Result;
                _pimodel.PIDate = DateTime.Now.Date;
                _pimodel.FOBCIFList = Helper.ConvertObjectToSelectList(_ipi.FOBCIFList().Result);
                _pimodel.PlaceofReceipt = "KANPUR INDIA";
                _pimodel.CountryofOrigin = "INDIA";
                _pimodel.EditMode = 0;

                return View(_pimodel);
            }
            catch (Exception ex)
            {
                return Json("CreatePI " + ex.Message);
            }
        }

        public JsonResult GetBuyerDetails(long buyerid)
        {
            try
            {
                return Json(_ipi.GetBuyerDetails(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBuyerDetails " + ex.Message);
            }
        }

        public JsonResult GetOrderNoList(long buyerid)
        {
            try
            {
                return Json(_ipi.GetOrderNoListForPI(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetOrderNoList " + ex.Message);
            }
        }

        public ActionResult CreatePI_Partial(long orderid)
        {
            try
            {
                _pimodel = new PIModel();

                List<ViewSaleOrderDetailsForPI> listorderitems = new List<ViewSaleOrderDetailsForPI>();
                listorderitems = _ipi.GetOrderItems(orderid).Result;

                List<PIChildModel> listinvchildmodel = new List<PIChildModel>();
                PIChildModel pichildmodel;
                if (listorderitems != null)
                {
                    int totalqty = 0;
                    double totalamount = 0.0;
                    foreach (var orderitem in listorderitems)
                    {
                        pichildmodel = new PIChildModel();
                        pichildmodel.PartyCode = orderitem.PartyCode;
                        pichildmodel.Code = orderitem.Code;
                        pichildmodel.Description = orderitem.Description;
                        pichildmodel.CLName = orderitem.CLName;
                        pichildmodel.ProductSizeName = orderitem.ProductSizeName;
                        totalqty += orderitem.Qty;
                        pichildmodel.Qty = orderitem.Qty;
                        pichildmodel.Unit = orderitem.Unit;
                        pichildmodel.Price = orderitem.Price;
                        //pichildmodel.Pricestr = string.Format("{0:0.000}", listVpacking[i].Price);
                        totalamount += orderitem.Qty * orderitem.Price;
                        pichildmodel.Amount = orderitem.Qty * orderitem.Price;
                        pichildmodel.FitemID = orderitem.FitemId;
                        pichildmodel.OrderChildID = orderitem.OrderChildID;
                        pichildmodel.SizeId = orderitem.Size;

                        lock (listinvchildmodel)
                        {
                            listinvchildmodel.Add(pichildmodel);
                        }
                    }
                    _pimodel.PIChildModel = listinvchildmodel;
                    _pimodel.TotalQty = totalqty;
                    _pimodel.TotalAmount = totalamount;
                    _pimodel.PIAmount = totalamount;
                    _pimodel.AmtWords = listorderitems.FirstOrDefault().CSName + " " + Helper.ConvertDoubletoWords(Convert.ToString(totalamount)) + " ONLY";

                }

                return PartialView("_CreatePI", _pimodel);
            }
            catch (Exception ex)
            {
                return Json("CreatePI_Partial " + ex.Message);
            }
        }

        public JsonResult GetConsigneeRecord(long consigneeid)
        {
            try
            {
                return Json(_ipi.GetConsigneeRecord(consigneeid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetConsigneeRecord " + ex.Message);
            }
        }

        public JsonResult GetAmtinWords(string invoiceamt)
        {
            try
            {
                return Json(Helper.ConvertDoubletoWords(invoiceamt));
            }
            catch (Exception ex)
            {
                return Json("GetAmtinWords " + ex.Message);
            }
        }

        public ActionResult EditPI(long pimasterid)
        {
            try
            {
                ViewPI _viewpi = new ViewPI();
                _viewpi = _ipi.Get(pimasterid).Result;

                PIModel _pimodel = new PIModel();

                _pimodel.BuyerList = Helper.ConvertObjectToSelectList(_ipi.GetBuyerCodeList().Result);
                _pimodel.OrderNoList = Helper.ConvertObjectToSelectList(_ipi.GetSingleOrderNo(_viewpi.OrderId).Result);
                _pimodel.ConsigneeList = Helper.ConvertObjectToSelectList(_ipi.GetConsigneeNameList().Result);
                _pimodel.FOBCIFList = Helper.ConvertObjectToSelectList(_ipi.FOBCIFList().Result);

                _pimodel.PIMasterId = _viewpi.PIMasterId;
                _pimodel.PINo = _viewpi.PINo;
                _pimodel.PISNo = _viewpi.PISNo;
                _pimodel.PIDate = _viewpi.PIDate;

                _pimodel.BuyerID = _viewpi.BuyerID;
                _pimodel.ConsigneeId = _viewpi.ConsigneeId;
                _pimodel.ConsigneeAdd = _viewpi.ConsigneeAdd;
                _pimodel.Notify = _viewpi.Notify;
                _pimodel.Precarrigeby = _viewpi.Precarrigeby;
                _pimodel.PortofLoading = _viewpi.PortofLoading;
                _pimodel.BuyerOrderno = _viewpi.BuyerOrderno;
                _pimodel.PortofDelivery = _viewpi.PortofDelivery;
                _pimodel.CountryofOrigin = _viewpi.CountryofOrigin;
                _pimodel.PlaceofReceipt = _viewpi.PlaceofReceipt;
                _pimodel.PortofDischarge = _viewpi.PortofDischarge;
                _pimodel.FOBCIFID = _viewpi.ModeShipmentID;  //0; 
                _pimodel.PayemntTerm = _viewpi.PayemntTerm;
                _pimodel.CountryofDestination = _viewpi.CountryofDestination;
                _pimodel.FinalDestination = _viewpi.FinalDestination;
                _pimodel.AwbbINo = _viewpi.AwbbINo;
                _pimodel.OrderId = _viewpi.OrderId;
                _pimodel.CID = _viewpi.CID;      //  Currency
                _pimodel.CSName = _viewpi.CSName;
                _pimodel.EditMode = 1;

                return View("CreatePI", _pimodel);
            }
            catch (Exception ex)
            {
                return Json("EditPI " + ex.Message);
            }
        }

        public ActionResult EditCreatePI_Partial(long pimasterid)
        {
            try
            {
                PIChildModel _pichildmodel;
                List<PIChildModel> _listpichildmodel = new List<PIChildModel>();

                List<ViewPIChild> icollection = new List<ViewPIChild>();
                icollection = _ipi.GetChild(pimasterid).Result;
                if (icollection != null)
                {
                    foreach (var pichild in icollection)
                    {
                        _pichildmodel = new PIChildModel();

                        _pichildmodel.PartyCode = pichild.PartyCode;
                        _pichildmodel.Code = pichild.Code;
                        _pichildmodel.Description = pichild.Description;
                        _pichildmodel.CLName = pichild.CLName;
                        _pichildmodel.ProductSizeName = pichild.ProductSizeName;
                        _pichildmodel.Qty = pichild.Qty;
                        _pichildmodel.Unit = pichild.Unit;
                        _pichildmodel.Price = pichild.Price;
                        _pichildmodel.Amount = pichild.Amount;
                        _pichildmodel.FitemID = pichild.FitemID;
                        _pichildmodel.OrderChildID = pichild.OrderChildID;
                        _pichildmodel.SizeId = pichild.SizeId;

                        lock (_listpichildmodel)
                        {
                            _listpichildmodel.Add(_pichildmodel);
                        }
                    }

                    _pimodel.PIChildModel = _listpichildmodel;

                    _pimodel.TotalQty = icollection.FirstOrDefault().TotalQty;
                    _pimodel.TotalAmount = Convert.ToDouble(icollection.FirstOrDefault().PIAmount);
                    _pimodel.AmtWords = icollection.FirstOrDefault().AmtWords;

                }

                return PartialView("_CreatePI", _pimodel);
            }
            catch (Exception ex)
            {
                return Json("EditCreatePI_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SavePI([FromBody] PIModel _pimodel)
        {
            try
            {
                PIMaster _pimaster = new PIMaster();

                if (_pimodel.EditMode == 1)
                {
                    _pimaster.PIMasterId = _pimodel.PIMasterId;
                    _pimaster.PINo = _pimodel.PINo;
                    _pimaster.PISNo = _pimodel.PISNo;
                }
                else
                {
                    _pimaster.PIMasterId = 0;// from  Api
                    _pimaster.PINo = "-"; //_ipi.GetNewPINO().Result; from api
                    _pimaster.PISNo = 0; //_ipi.GetNewPISerial().Result; from api
                }

                _pimaster.PIDate = _pimodel.PIDate;
                _pimaster.BuyerID = _pimodel.BuyerID;
                _pimaster.ConsigneeId = _pimodel.ConsigneeId;
                _pimaster.ConsigneeAdd = _pimodel.ConsigneeAdd;
                _pimaster.OrderId = _pimodel.OrderId;
                _pimaster.CompanyId = 1; // _pimodel.CompanyId;  
                _pimaster.BranchId = 1; // _pimodel.BranchId; 
                _pimaster.CID = _pimodel.CID;     //Currency

                _pimaster.Notify = _pimodel.Notify;
                _pimaster.Precarrigeby = _pimodel.Precarrigeby;
                _pimaster.PortofLoading = _pimodel.PortofLoading;
                _pimaster.BuyerOrderno = _pimodel.BuyerOrderno;
                _pimaster.PortofDelivery = _pimodel.PortofDelivery;
                _pimaster.CountryofOrigin = _pimodel.CountryofOrigin;
                _pimaster.PlaceofReceipt = _pimodel.PlaceofReceipt;
                _pimaster.PortofDischarge = _pimodel.PortofDischarge;
                _pimaster.PayemntTerm = _pimodel.PayemntTerm;
                _pimaster.CountryofDestination = _pimodel.CountryofDestination;
                _pimaster.FinalDestination = _pimodel.FinalDestination;
                _pimaster.ModeShipmentID = _pimodel.FOBCIFID;  //0; 
                _pimaster.AwbbINo = _pimodel.AwbbINo;

                _pimaster.TotalQty = _pimodel.TotalQty;
                _pimaster.TotalAmount = _pimodel.TotalAmount;
                _pimaster.PIAmount = _pimodel.PIAmount;
                _pimaster.AmtWords = _pimodel.AmtWords;

                _pimaster.SessionYear = Helper.Create_Session();
                _pimaster.UserID = HttpContext.Session.GetInt32("userid").Value;

                _pimaster.BuyerifOther = "-"; // _pimodel.BuyerifOther;
                _pimaster.OtherRefrence = "-"; //_pimodel.OtherRefrence;
                _pimaster.Transport = "-"; //_pimodel.Transport;
                _pimaster.VesselFlightNo = "-"; //_pimodel.VesselFlightNo;
                _pimaster.Terms = "-"; //_pimodel.Terms; 
                _pimaster.ExporterRefrence = "-"; //_pimodel.ExporterRefrence;
                _pimaster.BLAWB = "-"; //_pimodel.BLAWB;
                _pimaster.PIRemark = "-"; //_pimodel.PIRemark;
                _pimaster.CustomPIDate = DateTime.Now.Date; //_pimodel.CustomPIDate;
                _pimaster.AccountNo = "-"; //_pimodel.AccountNo;
                _pimaster.CustomPITerm = "-"; //_pimodel.CustomPITerm;
                _pimaster.CustomPIPayment = "-"; //_pimodel.CustomPIPayment;
                _pimaster.BeneficiaryBankDetails = "-";
                _pimaster.IntermediaryBankDetails = "-";

                PIChild _PIChild;
                List<PIChild> icollection = new List<PIChild>();
                long PIChildID = _ipi.GetNewPIChildID().Result;
                int sno = 1;
                for (int i = 0; i < _pimodel.PIChildModel.Count; i++)
                {
                    _PIChild = new PIChild();
                    _PIChild.PIChildId = PIChildID;
                    _PIChild.PIMasterId = _pimaster.PIMasterId;
                    _PIChild.FitemID = _pimodel.PIChildModel[i].FitemID;
                    _PIChild.Qty = _pimodel.PIChildModel[i].Qty;
                    _PIChild.Price = _pimodel.PIChildModel[i].Price;
                    _PIChild.Amount = _pimodel.PIChildModel[i].Amount;
                    _PIChild.SNo = sno;
                    _PIChild.OrderChildID = _pimodel.PIChildModel[i].OrderChildID;
                    _PIChild.SizeId = _pimodel.PIChildModel[i].SizeId;

                    lock (icollection)
                    {
                        icollection.Add(_PIChild);
                    }
                    PIChildID++;
                    sno++;
                }
                _pimaster.PIChild = icollection;

                string result;
                if (_pimodel.EditMode == 1)
                {
                    result = _ipi.Put(_pimaster).Result;
                }
                else
                {
                    result = _ipi.Post(_pimaster).Result;
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SavePI " + ex.Message);
            }
        }

        public ActionResult PIPrint(long piid)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewPIPrint> data = _ipi.GetPIPrint(piid).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewPIPrint";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewPIPrint.xml"), XmlWriteMode.WriteSchema);

                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/PIReport.rpt");  //InvoicePrint.rpt
                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
                //return Ok();
            }
            catch (Exception ex)
            {
                return Json("PIPrint " + ex.Message);
            }
        }
        public JsonResult RefreshConsignee()
        {
            try
            {
                return Json(_ipi.GetConsigneeNameList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshConsignee " + ex.Message);
            }
        }
        public JsonResult refreshmode()
        {
            try
            {
                return Json(_ipi.FOBCIFList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshConsignee " + ex.Message);
            }
        }
        public ActionResult Delete(long id)
        {
            try
            {
                string result = _ipi.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete " + ex.Message);
            }
        }
        [HttpGet]
        public ActionResult PIReport()
        {
            try
            {
                _pimodel = new PIModel();
                _pimodel.DateFrom = DateTime.Now.Date;
                _pimodel.DateTo = DateTime.Now.Date;
                _pimodel.BuyerList = Helper.ConvertObjectToSelectList(_ipi.GetBuyerCodeList().Result);
                return View(_pimodel);
            }
            catch (Exception ex)
            {
                return Json("PIReport " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadDataForReport(PISearch _obj)
        {
            try
            {
                _obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _ipi.LoadPIReport(_obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("PIList " + ex.Message);
            }

        }
    }
}
