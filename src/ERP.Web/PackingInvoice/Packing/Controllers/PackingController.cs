using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Packing.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace ERP.Web.Areas.Packing.Controllers
{
    [AuthLogin]
    [Area("Packing")]
    public class PackingController : Controller
    {
        PackingModel _packingmodel = new PackingModel();
        IHostingEnvironment _env;
        IPackingContract _ipacking;

        public PackingController(IHostingEnvironment env, IPackingContract ipack)
        {
            _env = env;
            _ipacking = ipack;
        }

        public ActionResult PackingList()
        {
            try
            {
                _packingmodel = new PackingModel();
                _packingmodel.DateFrom = DateTime.Now.Date;
                _packingmodel.DateTo = DateTime.Now.Date;
                _packingmodel.BuyerList = Helper.ConvertObjectToSelectList(_ipacking.GetBuyerCodeList().Result);
                return View(_packingmodel);
            }
            catch (Exception ex)
            {
                return Json("PackingList " + ex.Message);
            }
        }

        public ActionResult PackingList_Partial(PackingSearch PS)
        {
            try
            {
                var data = _ipacking.Viewpacking(PS).Result;
                return PartialView("_PackingList", data);
            }
            catch (Exception ex)
            {
                return Json("InvoiceList_Partial " + ex.Message);
            }
        }

        public JsonResult GetOrderNoList(long buyerid)
        {
            try
            {
                return Json(_ipacking.GetOrderNoList(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetOrderNoList " + ex.Message);
            }
        }

        public ActionResult CreatePacking()
        {
            try
            {
                _packingmodel = new PackingModel();

                _packingmodel.PackingNo = _ipacking.GetNewPackingNO().Result;
                _packingmodel.PackingSerial = _ipacking.GetNewPackingSerial().Result;
                _packingmodel.PackingDate = DateTime.Now.Date;
                _packingmodel.BuyerList = Helper.ConvertObjectToSelectList(_ipacking.GetBuyerCodeList().Result);
                _packingmodel.OrderNoList = Helper.FillDropDownList_Empty();
                _packingmodel.DimensionList = Helper.ConvertObjectToSelectList(_ipacking.GetDimensionList().Result);
                _packingmodel.EditMode = 0;

                return View(_packingmodel);
            }
            catch (Exception ex)
            {
                return Json("CreatePacking " + ex.Message);
            }
        }

        public ActionResult GetOrderItemsForPacking(long orderid)
        {
            try
            {
                //PackingModel _packingmodel;

                List<ViewOrderItemsForPacking> _orderitemsforpacking = new List<ViewOrderItemsForPacking>();
                _orderitemsforpacking = _ipacking.GetOrderItemsForPacking(orderid).Result;

                //List<OrderItemsForPackingModel> listorderItemforpackingModel = new List<OrderItemsForPackingModel>();
                //OrderItemsForPackingModel orderitemforpackingModel;
                //for (int i = 0; i < _orderitemsforpacking.Count; i++)
                //{
                //    orderitemforpackingModel = new OrderItemsForPackingModel();
                //    orderitemforpackingModel.Code = _orderitemsforpacking[i].Code;
                //    orderitemforpackingModel.Name = _orderitemsforpacking[i].Name;
                //    orderitemforpackingModel.Description = _orderitemsforpacking[i].Description;
                //    orderitemforpackingModel.CLName = _orderitemsforpacking[i].CLName;
                //    orderitemforpackingModel.ReceiveQty = _orderitemsforpacking[i].ReceiveQty;
                //    orderitemforpackingModel.PackingQty = _orderitemsforpacking[i].PackingQty;
                //    orderitemforpackingModel.Qty = _orderitemsforpacking[i].Qty;   //orderqty
                //    orderitemforpackingModel.BalanceQty = _orderitemsforpacking[i].Qty - _orderitemsforpacking[i].PackingQty;   //balanceqty
                //    orderitemforpackingModel.Unit = _orderitemsforpacking[i].Unit;
                //    orderitemforpackingModel.OrderMasterID = _orderitemsforpacking[i].OrderMasterID;
                //    orderitemforpackingModel.OrderChildID = _orderitemsforpacking[i].OrderChildID;
                //    orderitemforpackingModel.FitemId = _orderitemsforpacking[i].FitemId;
                //    //orderitemforpackingModel.LeatherName = _orderitemsforpacking[i].RitemName;
                //    orderitemforpackingModel.PhotoPath = _orderitemsforpacking[i].PhotoPath;
                //    orderitemforpackingModel.OrderNo = _orderitemsforpacking[i].OrderNo;
                //    //orderitem.OrderDate = _orderitems[i].OrderDate;
                //    //orderitem.Code = _orderitems[i].Code;
                //    //orderitem.ProductCode = _orderitems[i].ProductCode;
                //    //orderitem.ProductSizeName = _orderitems[i].ProductSizeName + "/" + _orderitems[i].Strap;
                //    ////orderitem.ProductSizeName = _orderitems[i].ProductSizeName; 
                //    lock (listorderItemforpackingModel)
                //    {
                //        listorderItemforpackingModel.Add(orderitemforpackingModel);
                //    }
                //}

                //_packingmodel = new PackingModel();
                //_packingmodel.OrderItemsForPackingModel = listorderItemforpackingModel;

                return PartialView("_OrderItemsForPacking", _orderitemsforpacking);
            }
            catch (Exception ex)
            {
                return Json("GetOrderItemsForPacking " + ex.Message);
            }
        }
        public ActionResult EditPacking(long id)
        {
            try
            {
                PackingMaster _packingMaster = new PackingMaster();
                _packingMaster = _ipacking.Get(id).Result;

                PackingModel _packingmodel = new PackingModel();

                _packingmodel.BuyerList = Helper.ConvertObjectToSelectList(_ipacking.GetBuyerCodeList().Result);
                _packingmodel.OrderNoList = Helper.ConvertObjectToSelectList(_ipacking.GetOrderNoList(_packingMaster.BuyerID).Result);
                _packingmodel.DimensionList = Helper.ConvertObjectToSelectList(_ipacking.GetDimensionList().Result);

                _packingmodel.PackingID = _packingMaster.PackingID;
                _packingmodel.PackingNo = _packingMaster.PackingNo;
                _packingmodel.PackingSerial = _packingMaster.PackingSerial;
                _packingmodel.PackingDate = _packingMaster.PackingDate;
                _packingmodel.TotalPackingQty = _packingMaster.TotalPackingQty;
                _packingmodel.BuyerId = _packingMaster.BuyerID;
                _packingmodel.TotalCarton = _packingMaster.TotalCarton;

                _packingmodel.EditMode = 1;

                PackingChildModel _packingchildmodel;
                List<PackingChildModel> _packingchildmoledlist = new List<PackingChildModel>();

                List<ViewPackingChild> icollection = new List<ViewPackingChild>();
                icollection = _ipacking.GetPackingChild(id).Result;

                for (int i = 0; i < icollection.Count; i++)
                {
                    _packingchildmodel = new PackingChildModel();
                    _packingchildmodel.PackingChildID = icollection[i].PackingChildID;
                    _packingchildmodel.PackingID = icollection[i].PackingID;
                    _packingchildmodel.OrderChildId = icollection[i].OrderChildID;

                    _packingchildmodel.CartonNo = icollection[i].CartonNo;
                    _packingchildmodel.CartonID = icollection[i].CartonID;
                    _packingchildmodel.PackingQty = icollection[i].PackingQty;
                    _packingchildmodel.Unit = icollection[i].Unit;
                    _packingchildmodel.SNo = icollection[i].SNo;

                    _packingchildmodel.OrderNo = icollection[i].OrderNo;
                    _packingchildmodel.Code = icollection[i].Code;
                    _packingchildmodel.Dimension = icollection[i].Dimension;

                    _packingchildmodel.Barcode = icollection[i].Barcode;
                    _packingchildmodel.FitemId = icollection[i].FitemId;

                    _packingchildmodel.SizeId = icollection[i].ProductSizeId;
                    lock (_packingchildmoledlist)
                    {
                        _packingchildmoledlist.Add(_packingchildmodel);
                    }
                }
                _packingmodel.PackingChildModel = _packingchildmoledlist;

                return View("CreatePacking", _packingmodel);
            }
            catch (Exception ex)
            {
                return Json("EditPacking " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SavePacking([FromBody] PackingModel PackingM)
        {
            try
            {
                PackingMaster _packingMaster = new PackingMaster();

                if (PackingM.EditMode == 1)
                {
                    _packingMaster.PackingID = PackingM.PackingID;
                    _packingMaster.PackingNo = PackingM.PackingNo;
                    _packingMaster.PackingSerial = PackingM.PackingSerial;
                }
                else
                {
                    _packingMaster.PackingID = _ipacking.GetNewPackingID().Result;
                    _packingMaster.PackingNo = _ipacking.GetNewPackingNO().Result;
                    _packingMaster.PackingSerial = _ipacking.GetNewPackingSerial().Result;
                }
                _packingMaster.PackingDate = PackingM.PackingDate;
                _packingMaster.TotalPackingQty = PackingM.TotalPackingQty;
                _packingMaster.IsWeigh = 0;  // PackingM.IsWeigh;
                _packingMaster.BuyerID = PackingM.BuyerId;
                _packingMaster.EntryDate = DateTime.Now.Date;
                _packingMaster.SessionYear = Helper.Create_Session();
                _packingMaster.UserID = HttpContext.Session.GetInt32("userid").Value;
                _packingMaster.TotalCarton = PackingM.TotalCarton;

                PackingChild _packingchild;
                List<PackingChild> icollection = new List<PackingChild>();
                long PackingChildID = _ipacking.GetNewPackingChildID().Result;
                int sno = 1;
                for (int i = 0; i < PackingM.PackingChildModel.Count; i++)
                {
                    _packingchild = new PackingChild();
                    _packingchild.PackingChildID = PackingChildID;
                    _packingchild.PackingID = _packingMaster.PackingID;
                    _packingchild.OrderChildID = PackingM.PackingChildModel[i].OrderChildId;
                    _packingchild.CartonNo = PackingM.PackingChildModel[i].CartonNo;
                    _packingchild.CartonID = PackingM.PackingChildModel[i].CartonID;
                    _packingchild.PackingQty = PackingM.PackingChildModel[i].PackingQty;
                    _packingchild.Barcode = PackingM.PackingChildModel[i].Barcode;
                    _packingchild.SNo = sno;
                    _packingchild.SizeId = PackingM.PackingChildModel[i].SizeId;
                    _packingchild.FitemId = PackingM.PackingChildModel[i].FitemId;
                    _packingchild.ShoesCartonMasterId = 0;

                    lock (icollection)
                    {
                        icollection.Add(_packingchild);
                    }
                    PackingChildID++;
                    sno++;
                }
                _packingMaster.PackingChild = icollection;

                string result;
                if (PackingM.EditMode == 1)
                {
                    result = _ipacking.Put(_packingMaster).Result;
                }
                else
                {
                    result = _ipacking.Post(_packingMaster).Result;
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SavePacking " + ex.Message);
            }
        }

        //public JsonResult DeletePacking(long packingid)
        //{
        //    return Json(_ipacking.Delete(packingid).Result);
        //}

        //public JsonResult CancelPacking(long packingid)
        //{
        //    return Json(_ipacking.Cancel(packingid).Result);
        //}

        public ActionResult ProductionPackingPrint(long id)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewProductionPacking> data = _ipacking.ProductionPackingPrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewProductionPacking";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewProductionPacking.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/ProductionPacking.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");

            }
            catch (Exception ex)
            {
                return Json("ProductionPackingPrint " + ex.Message);
            }
        }

        //public ActionResult PackingSlipPrint(long id)
        //{
        //    try
        //    {
        //        int template_type = 0;

        //        ReportClass rptH = new ReportClass();
        //        IEnumerable<ViewPackingChild> data = _ipacking.PackingSlipPrint(id).Result;

        //        DataTable table = new DataTable();
        //        table.TableName = "ViewPackingChild";
        //        using (var reader = ObjectReader.Create(data))
        //        {
        //            table.Load(reader);
        //        }

        //        ///////////// barcode start ////////////////
        //        BarcodeLib.Barcode b = new BarcodeLib.Barcode();
        //        Image im;
        //        table.Columns.Add("BarcodeImage", Type.GetType("System.Byte[]"));
        //        for (int i = 0; i < table.Rows.Count; i++)
        //        {
        //            template_type = Convert.ToInt16(table.Rows[0]["TemplateID"]);
        //            //BuyerID = Convert.ToInt16(table.Rows[0]["TemplateID"]);
        //            if (table.Rows[i]["Barcode"].ToString().Length > 10)
        //            {
        //                b.IncludeLabel = true;
        //                //im = b.Encode(BarcodeLib.TYPE.EAN13, string.Format("{0:000000000000}", table.Rows[i]["Barcode"]), 113, 40);
        //                //im = b.Encode(BarcodeLib.TYPE.EAN13, string.Format("{0:000000000000}", table.Rows[i]["Barcode"]));
        //                im = b.Encode(BarcodeLib.TYPE.EAN13, string.Format("{0:000000000000}", table.Rows[i]["Barcode"]), 290, 120);
        //                string s = b.RawData;
        //                MemoryStream ms = new MemoryStream();
        //                im.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
        //                table.Rows[i]["BarcodeImage"] = ms.ToArray();
        //                ms.Dispose();
        //            }
        //            else
        //            {
        //                im = null;
        //                table.Rows[i]["BarcodeImage"] = im;
        //            }
        //        }
        //        ///////////// barcode end ////////////////

        //        table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewPackingChild.xml"), XmlWriteMode.WriteSchema);

        //        if (template_type == 1)
        //            rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTPackingSlipType1.rpt");
        //        else if (template_type == 2)
        //            rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTPackingSlipType2.rpt");
        //        else if (template_type == 3)
        //            rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTPackingSlipType3.rpt");

        //        rptH.Load();
        //        rptH.SetDataSource(table);
        //        Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
        //        return File(stream, "application/pdf");

        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("PackingSlipPrint " + ex.Message);
        //    }
        //}

        #region Shoes Packing

        public JsonResult GetProductDetails(string barcode)
        {
            try
            {
                var result = _ipacking.GetProductDetails(barcode).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("GetProductDetails " + ex.Message);
            }
        }

        public JsonResult GetBarcodeDetails(long orderid, string barcode)
        {
            try
            {
                var result = _ipacking.GetBarcodeDetails(orderid, barcode).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("GetBarcodeDetails " + ex.Message);
            }
        }

        public ActionResult ShoesCartonList()
        {
            try
            {
                _packingmodel = new PackingModel();
                _packingmodel.BuyerList = Helper.ConvertObjectToSelectList(_ipacking.GetBuyerCodeList().Result);
                _packingmodel.OrderNoList = Helper.FillDropDownList_Empty();
                _packingmodel.DateFrom = DateTime.Now.Date;
                _packingmodel.DateTo = DateTime.Now.Date;
                return View(_packingmodel);
            }
            catch (Exception ex)
            {
                return Json("ShoesCartonList " + ex.Message);
            }
        }

        public ActionResult ShoesCartonList_Partial(PackingSearch search)
        {
            try
            {
                var result = _ipacking.GetShoesCartonList(search).Result;
                return PartialView("_ShoesCartonList", result);
            }
            catch (Exception ex)
            {
                return Json("ShoesCartonList_Partial " + ex.Message);
            }
        }

        public ActionResult ShoesCarton()
        {
            try
            {
                _packingmodel = new PackingModel();
                _packingmodel.ShoesCartonDate = DateTime.Now.Date;
                _packingmodel.BuyerList = Helper.ConvertObjectToSelectList(_ipacking.GetBuyerCodeList().Result);
                _packingmodel.OrderNoList = Helper.FillDropDownList_Empty();
                //_packingmodel.DimensionList = Helper.ConvertObjectToSelectList(_ipacking.GetDimensionList().Result);
                _packingmodel.EditMode = 0;

                _packingmodel.CartonNo = _ipacking.GetNewCartonNo().Result;  //1;
                _packingmodel.Qty = 1;

                return View(_packingmodel);
            }
            catch (Exception ex)
            {
                return Json("ShoesCarton " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveShoesCarton([FromBody] PackingModel PackingM)
        {
            try
            {
                ShoesCartonMaster _shoescartonmast = new ShoesCartonMaster();

                //if (PackingM.EditMode == true)
                //{
                //    _packingMaster.PackingID = PackingM.PackingID;
                //    _packingMaster.PackingNo = PackingM.PackingNo;
                //    _packingMaster.PackingSerial = PackingM.PackingSerial;
                //}
                //else
                //{
                _shoescartonmast.ShoesCartonMasterId = _ipacking.GetNewShoesCartonMasterId().Result;
                //}
                _shoescartonmast.BuyerId = PackingM.BuyerId;
                _shoescartonmast.OrderId = PackingM.OrderId;
                _shoescartonmast.ShoesCartonDate = PackingM.ShoesCartonDate;
                _shoescartonmast.CartonNo = PackingM.CartonNo;
                _shoescartonmast.BuyerCartonNo = PackingM.BuyerCartonNo;
                _shoescartonmast.ExporterCode = PackingM.ExporterCode;
                _shoescartonmast.CartonId = PackingM.CartonId;
                _shoescartonmast.Dimension = PackingM.Dimension;
                _shoescartonmast.TotalQty = PackingM.TotalQty;

                _shoescartonmast.EntryDate = DateTime.Now.Date;
                _shoescartonmast.SessionYear = Helper.Create_Session();
                _shoescartonmast.UserId = HttpContext.Session.GetInt32("userid").Value;

                ShoesCartonChild _shoescartonchild;
                List<ShoesCartonChild> icollection = new List<ShoesCartonChild>();
                long ShoesCartonChildId = _ipacking.GetNewShoesCartonChildId().Result;
                for (int i = 0; i < PackingM.PackingChildModel.Count; i++)
                {
                    _shoescartonchild = new ShoesCartonChild();
                    _shoescartonchild.ShoesCartonChildId = ShoesCartonChildId;
                    _shoescartonchild.ShoesCartonMasterId = _shoescartonmast.ShoesCartonMasterId;
                    _shoescartonchild.OrderChildId = PackingM.PackingChildModel[i].OrderChildId;
                    _shoescartonchild.FitemId = PackingM.PackingChildModel[i].FitemId;
                    _shoescartonchild.SizeId = PackingM.PackingChildModel[i].SizeId;
                    _shoescartonchild.Barcode = PackingM.PackingChildModel[i].Barcode;
                    _shoescartonchild.Qty = PackingM.PackingChildModel[i].Qty;
                    _shoescartonchild.SNo = PackingM.PackingChildModel[i].SNo;
                    lock (icollection)
                    {
                        icollection.Add(_shoescartonchild);
                    }
                    ShoesCartonChildId++;
                }
                _shoescartonmast.ShoesCartonChild = icollection;

                string result;
                //if (PackingM.EditMode == true)
                //{
                //    result = _ipacking.Put(_shoescartonmast).Result;
                //}
                //else
                //{
                result = _ipacking.PostShoesCarton(_shoescartonmast).Result;
                //}

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SavePacking " + ex.Message);
            }
        }



        public ActionResult ShoesPackingList()
        {
            try
            {
                _packingmodel = new PackingModel();
                _packingmodel.BuyerList = Helper.ConvertObjectToSelectList(_ipacking.GetBuyerCodeList().Result);
                _packingmodel.OrderNoList = Helper.FillDropDownList_Empty();
                _packingmodel.DateFrom = DateTime.Now.Date;
                _packingmodel.DateTo = DateTime.Now.Date;
                return View(_packingmodel);
            }
            catch (Exception ex)
            {
                return Json("ShoesPackingList " + ex.Message);
            }
        }

        public ActionResult ShoesPackingList_Partial(PackingSearch search)
        {
            try
            {
                var result = _ipacking.GetShoesPackingList(search).Result;
                return PartialView("_ShoesPackingList", result);
            }
            catch (Exception ex)
            {
                return Json("ShoesPackingList_Partial " + ex.Message);
            }
        }

        public ActionResult ShoesPacking()
        {
            try
            {
                _packingmodel = new PackingModel();
                _packingmodel.PackingNo = _ipacking.GetNewPackingNO().Result;
                _packingmodel.PackingSerial = _ipacking.GetNewPackingSerial().Result;
                _packingmodel.PackingDate = DateTime.Now.Date;
                _packingmodel.BuyerList = Helper.ConvertObjectToSelectList(_ipacking.GetBuyerCodeList().Result);
                //_packingmodel.OrderNoList = Helper.FillDropDownList_Empty();
                //_packingmodel.DimensionList = Helper.ConvertObjectToSelectList(_ipacking.GetDimensionList().Result);
                _packingmodel.EditMode = 0;

                //_packingmodel.TBNo = _ipacking.GetNewCartonNo_TBNo().Result;
                //_packingmodel.TBNo = 1;
                //_packingmodel.Qty = 1;

                return View(_packingmodel);
            }
            catch (Exception ex)
            {
                return Json("ShoesPacking " + ex.Message);
            }
        }

        public ActionResult ShoesPacking_Partial(PackingSearch search)
        {
            try
            {
                var result = _ipacking.GetShoesCartonListForPacking(search).Result;
                return PartialView("_ShoesCartonListForPacking", result);
            }
            catch (Exception ex)
            {
                return Json("ShoesPacking_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveShoesPacking([FromBody] PackingModel PackingM)
        {
            try
            {
                PackingMaster _packingMaster = new PackingMaster();

                //if (PackingM.EditMode == true)
                //{
                //    _packingMaster.PackingID = PackingM.PackingID;
                //    _packingMaster.PackingNo = PackingM.PackingNo;
                //    _packingMaster.PackingSerial = PackingM.PackingSerial;
                //}
                //else
                //{
                _packingMaster.PackingID = _ipacking.GetNewPackingID().Result;
                _packingMaster.PackingNo = _ipacking.GetNewPackingNO().Result;
                _packingMaster.PackingSerial = _ipacking.GetNewPackingSerial().Result;
                //}
                _packingMaster.PackingDate = PackingM.PackingDate;
                _packingMaster.TotalPackingQty = PackingM.TotalPackingQty;
                _packingMaster.IsWeigh = 0;  // PackingM.IsWeigh;
                _packingMaster.BuyerID = PackingM.BuyerId;
                _packingMaster.EntryDate = DateTime.Now.Date;
                _packingMaster.SessionYear = Helper.Create_Session();
                _packingMaster.UserID = HttpContext.Session.GetInt32("userid").Value;
                _packingMaster.TotalCarton = PackingM.TotalCarton;

                PackingChild _packingchild;
                List<PackingChild> icollection = new List<PackingChild>();
                long PackingChildID = _ipacking.GetNewPackingChildID().Result;
                int sno = 1;
                for (int i = 0; i < PackingM.PackingChildModel.Count; i++)
                {
                    _packingchild = new PackingChild();
                    _packingchild.PackingChildID = PackingChildID;
                    _packingchild.PackingID = _packingMaster.PackingID;
                    _packingchild.OrderChildID = PackingM.PackingChildModel[i].OrderChildId;
                    _packingchild.CartonNo = PackingM.PackingChildModel[i].CartonNo;
                    _packingchild.CartonID = PackingM.PackingChildModel[i].CartonID;
                    _packingchild.PackingQty = PackingM.PackingChildModel[i].PackingQty;
                    _packingchild.Barcode = PackingM.PackingChildModel[i].Barcode;
                    _packingchild.FitemId = PackingM.PackingChildModel[i].FitemId;
                    _packingchild.ShoesCartonMasterId = PackingM.PackingChildModel[i].ShoesCartonMasterId;
                    _packingchild.SNo = PackingM.PackingChildModel[i].SNo; //sno;
                    _packingchild.SizeId = PackingM.PackingChildModel[i].SizeId;
                    lock (icollection)
                    {
                        icollection.Add(_packingchild);
                    }
                    PackingChildID++;
                    sno++;
                }
                _packingMaster.PackingChild = icollection;

                string result;
                //if (PackingM.EditMode == true)
                //{
                //    result = _ipacking.Put(_packingMaster).Result;
                //}
                //else
                //{
                result = _ipacking.Post(_packingMaster).Result;
                //}

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SavePacking " + ex.Message);
            }
        }

        //public ActionResult EditShoesPacking(long id)
        //{
        //    try
        //    {
        //        PackingMaster _packingMaster = new PackingMaster();
        //        _packingMaster = _ipacking.Get(id).Result;

        //        PackingModel _packingmodel = new PackingModel();

        //        _packingmodel.BuyerList = Helper.ConvertObjectToSelectList(_ipacking.GetBuyerNameList().Result);
        //        _packingmodel.OrderNoList = Helper.ConvertObjectToSelectList(_ipacking.GetOrderNoList(_packingMaster.BuyerID).Result);
        //        //_packingmodel.DimensionList = Helper.ConvertObjectToSelectList(_ipacking.GetDimensionList().Result);

        //        _packingmodel.PackingID = _packingMaster.PackingID;
        //        _packingmodel.PackingNo = _packingMaster.PackingNo;
        //        _packingmodel.PackingSerial = _packingMaster.PackingSerial;
        //        _packingmodel.PackingDate = _packingMaster.PackingDate;
        //        _packingmodel.TotalQty = _packingMaster.TotalPackingQty;
        //        _packingmodel.BuyerId = _packingMaster.BuyerID;

        //        _packingmodel.EditMode = true;
        //        long orderid = 0;
        //        int cartonno = 0;
        //        _packingmodel.Qty = 1;

        //        PackingChildModel _packingchildmodel;
        //        List<PackingChildModel> _packingchildmoledlist = new List<PackingChildModel>();

        //        List<ViewShoesPacking> icollection = new List<ViewShoesPacking>();
        //        icollection = _ipacking.GetShoesPackingRecord(id).Result;

        //        //List<PackingChild> _listpackingchild = new List<PackingChild>();
        //        //_listpackingchild = _ipacking.GetPackingChildRecord(id).Result;

        //        for (int i = 0; i < icollection.Count; i++)
        //        {
        //            _packingchildmodel = new PackingChildModel();
        //            _packingchildmodel.PackingChildID = icollection[i].PackingChildID;
        //            _packingchildmodel.PackingID = icollection[i].PackingID;
        //            orderid = icollection[i].OrderChildID;
        //            //_packingchildmodel.OrderChildID = icollection[i].OrderChildID;
        //            _packingchildmodel.CartonNo = icollection[i].CartonNo;
        //            cartonno = icollection[i].CartonNo;
        //            //_packingchildmodel.CartonID = icollection[i].CartonID;
        //            _packingchildmodel.Barcode = icollection[i].SizeBarcode;
        //            _packingchildmodel.PackingQty = icollection[i].PackingQty;
        //            //_packingchildmodel.Unit = icollection[i].Unit;
        //            _packingchildmodel.SNo = icollection[i].SNo;
        //            _packingchildmodel.Code = icollection[i].Code;
        //            _packingchildmodel.FitemId = icollection[i].FitemId;
        //            _packingchildmodel.CLName = icollection[i].CLName;
        //            _packingchildmodel.Size = icollection[i].ProductSizeName;

        //            //_packingchildmodel.OrderNo = icollection[i].OrderNo;
        //            //_packingchildmodel.Dimension = icollection[i].Dimension;

        //            lock (_packingchildmoledlist)
        //            {
        //                _packingchildmoledlist.Add(_packingchildmodel);
        //            }
        //        }
        //        _packingmodel.PackingChildModel = _packingchildmoledlist;

        //        _packingmodel.OrderId = orderid;
        //        _packingmodel.TBNo = cartonno;

        //        return View("ShoesPacking", _packingmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("EditShoesPacking " + ex.Message);
        //    }
        //}
        #endregion


        #region BuyerCartonStickerTemplate

        public ActionResult BuyerCartonStickerTemplate()
        {
            try
            {
                _packingmodel = new PackingModel();
                _packingmodel.BuyerList = Helper.ConvertObjectToSelectList(_ipacking.GetBuyerCodeList().Result);

                List<PackingCartonSticker> _ListPackingCartonSticker = new List<PackingCartonSticker>();
                PackingCartonSticker _oPackingCartonSticker = new PackingCartonSticker();
                _oPackingCartonSticker.TemplateID = 1;
                _oPackingCartonSticker.ImagePath = "~/cartonsticker/Type1.jpg";
                _ListPackingCartonSticker.Add(_oPackingCartonSticker);

                _oPackingCartonSticker = new PackingCartonSticker();
                _oPackingCartonSticker.TemplateID = 2;
                _oPackingCartonSticker.ImagePath = "~/cartonsticker/Type2.jpg";
                _ListPackingCartonSticker.Add(_oPackingCartonSticker);

                _oPackingCartonSticker = new PackingCartonSticker();
                _oPackingCartonSticker.TemplateID = 3;
                _oPackingCartonSticker.ImagePath = "~/cartonsticker/Type3.jpg";
                _ListPackingCartonSticker.Add(_oPackingCartonSticker);

                _packingmodel.ListPackingCartonSticker = _ListPackingCartonSticker;
                //_packingmodel.TemplateID = 1; //default template
                return View("BuyerCartonStickerTemplate", _packingmodel);
            }
            catch (Exception ex)
            {
                return Json("BuyerCartonStickerTemplate " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult BuyerCartonStickerTemplate([FromBody] PackingModel PackingM)
        {
            try
            {

                BuyerCartonStickerTemplate _buyercartonstickertemp = new BuyerCartonStickerTemplate();


                _buyercartonstickertemp.BuyerId = PackingM.BuyerId;
                _buyercartonstickertemp.TemplateID = PackingM.TemplateID;

                string result;
                result = _ipacking.PostBuyerCartonStickerTemplate(_buyercartonstickertemp).Result;


                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveBuyerCartonStickerTemplate " + ex.Message);
            }
        }

        public JsonResult GetBuyerCartonSticker(long buyerid)
        {
            try
            {
                return Json(_ipacking.GetBuyerCartonSticker(buyerid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetBuyerCartonSticker" + ex.Message);
            }
        }

        #endregion

        public JsonResult RefreshDimension()
        {
            try
            {
                return Json(_ipacking.GetDimensionList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshDimension " + ex.Message);
            }
        }


        [HttpPost]
        public JsonResult PutBarcodeFromPacking([FromBody] ProductMultipleSize model)
        {
            try
            {
                var result = _ipacking.PutBarcodeFromPacking(model).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("PutBarcodeFromPacking " + ex.Message);
            }
        }

        public ActionResult PackingDetailsReport()
        {
            try
            {
                _packingmodel = new PackingModel();
                _packingmodel.DateFrom = DateTime.Now.Date;
                _packingmodel.DateTo = DateTime.Now.Date;
                _packingmodel.BuyerList = Helper.ConvertObjectToSelectList(_ipacking.GetBuyerCodeList().Result);
                _packingmodel.PackingNoList = Helper.ConvertObjectToSelectList(_ipacking.GetPackingNoList().Result);
                return View(_packingmodel);
            }
            catch (Exception ex)
            {
                return Json("PackingDetailsReport " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataPackingReport(PackingSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _ipacking.LoadDataPackingReport(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("BalanceOrderForWP_Partial " + ex.Message);
            }
        }
        //public ActionResult PackingDetailsReport_Partial(PackingSearch PS)
        //{
        //    try
        //    {
        //        var data = _ipacking.ViewPackingChild(PS).Result;
        //        return PartialView("_PackingDetailsReport", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("PackingDetailsReport_Partial " + ex.Message);
        //    }
        //}

        [HttpPost]
        public JsonResult PutItemWeightFromPacking([FromBody] ProductDetails model)
        {
            try
            {

                string result = _ipacking.PutItemWeightFromPacking(model).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("PutBarcodeFromPacking " + ex.Message);
            }
        }
        public ActionResult PackingListForExcel(long id)
        {
            try
            {
                var data = _ipacking.GetPackingChild(id).Result;
                return View("PackingListForExcel", data);
            }
            catch (Exception ex)
            {
                return Json("PackingListForExcel " + ex.Message);
            }
        }
    }
}
