using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Costing.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.Costing.Controllers
{
    [AuthLogin]
    [Area("Costing")]
    public class CostingController : Controller
    {
        CostingModel _costingmodel = new CostingModel();
        IHostingEnvironment _env;
        ICostingContract _icosting;

        public CostingController(IHostingEnvironment env, ICostingContract costing)
        {
            _env = env;
            _icosting = costing;
        }

        public JsonResult GetComponentList(long id)
        {
            try
            {
                return Json(_icosting.GetComponentList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetComponentList " + ex.Message);
            }
        }

        #region Material Analysis
        public ActionResult MaterialList()
        {
            try
            {
                _costingmodel.BuyerList = Helper.ConvertObjectToSelectList(_icosting.GetBuyerList().Result);
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("MaterialList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(CostingSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _icosting.LoadData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("WorkPlanList_Partial " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult MaterialAnalysis()
        {
            try
            {
                _costingmodel = new CostingModel();
                //_costingmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetProCategoryList().Result);
                //_costingmodel.ProductSubCategoryList = Helper.FillDropDownList_Empty();
                // _costingmodel.ProductCodeList = Helper.FillDropDownList_Empty();
                _costingmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_icosting.GetProductList(0).Result);

                _costingmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetRMCategoryList().Result);
                _costingmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _costingmodel.RMList = Helper.FillDropDownList_Empty();
                _costingmodel.SizeList = Helper.FillDropDownList_Empty();
                _costingmodel.EditMode = 0;
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("MaterialAnalysis " + ex.Message);
            }
        }


        public ActionResult MatPrint(int id)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                //string photopath = "";
                IEnumerable<ViewCostingRMPrint> data = _icosting.GetCostForPrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewCostingRMPrint";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                //Image im;
                string photopath = "";
                table.Columns.Add("productphoto", Type.GetType("System.Byte[]"));
                photopath = table.Rows[0]["ProductPhotoPath"].ToString();
                var webRootInfo = _env.WebRootPath;
                var file = Path.Combine(webRootInfo, photopath);
                if (System.IO.File.Exists(file))
                {
                    FileInfo fInfo = new FileInfo(file);
                    long numBytes = fInfo.Length;
                    FileStream fStream = new FileStream(file, FileMode.Open, FileAccess.Read);
                    BinaryReader br = new BinaryReader(fStream);
                    table.Rows[0]["productphoto"] = br.ReadBytes((int)numBytes);
                }
                else
                {
                    table.Rows[0]["productphoto"] = null;
                }

                //RM Photo
                table.Columns.Add("photo", Type.GetType("System.Byte[]"));
                string path = "";
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    path = table.Rows[i]["CompPhotoPath"].ToString();
                    var rmwebRootInfo = _env.WebRootPath;
                    var rmfile = Path.Combine(rmwebRootInfo, path);
                    if (System.IO.File.Exists(rmfile))
                    {
                        FileInfo fInfo = new FileInfo(rmfile);
                        long numBytes = fInfo.Length;
                        FileStream fStream = new FileStream(rmfile, FileMode.Open, FileAccess.Read);
                        BinaryReader br = new BinaryReader(fStream);
                        table.Rows[i]["photo"] = br.ReadBytes((int)numBytes);
                    }
                    else
                    {
                        table.Rows[i]["photo"] = null;
                    }
                }

                DataTable table_sizerm = new DataTable();
                IEnumerable<ViewCostingSizeRM> _ienumViewCostingSizeRM = _icosting.GetViewCostingSizeRM(id).Result;
                table_sizerm.TableName = "ViewCostingSizeRM";
                using (var reader = ObjectReader.Create(_ienumViewCostingSizeRM))
                {
                    table_sizerm.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingRMPrint.xml"), XmlWriteMode.WriteSchema);
                table_sizerm.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingSizeRM.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/SpecificationSheet.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                rptH.Subreports[0].SetDataSource(table_sizerm);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("MatPrint " + ex.Message);
            }
        }

        //public ActionResult MatPrint(int id)
        //{
        //    try
        //    {
        //        ReportClass rptH = new ReportClass();

        //        IEnumerable<ViewCostingRMPrint> data = _icosting.GetCostForPrint(id).Result;
        //        DataTable table = new DataTable();
        //        table.TableName = "ViewCostingRMPrint";
        //        using (var reader = ObjectReader.Create(data))
        //        {
        //            table.Load(reader);
        //        }
        //        table.Columns.Add("photo", Type.GetType("System.Byte[]"));
        //        string path = "";
        //        for (int i = 0; i < table.Rows.Count; i++)
        //        {                   
        //            path = table.Rows[i]["CompPhotoPath"].ToString();
        //            var webRootInfo = _env.WebRootPath;
        //            var file = Path.Combine(webRootInfo, path);
        //            if (System.IO.File.Exists(file))
        //            {
        //                FileInfo fInfo = new FileInfo(file);
        //                long numBytes = fInfo.Length;
        //                FileStream fStream = new FileStream(file, FileMode.Open, FileAccess.Read);
        //                BinaryReader br = new BinaryReader(fStream);
        //                table.Rows[i]["photo"] = br.ReadBytes((int)numBytes);
        //            }
        //            else
        //            {
        //                table.Rows[i]["photo"] = null;
        //            }
        //        }

        //        DataTable table_sizerm = new DataTable();
        //        IEnumerable<ViewCostingSizeRM> _ienumViewCostingSizeRM = _icosting.GetViewCostingSizeRM(id).Result;
        //        table_sizerm.TableName = "ViewCostingSizeRM";
        //        using (var reader = ObjectReader.Create(_ienumViewCostingSizeRM))
        //        {
        //            table_sizerm.Load(reader);
        //        }

        //        table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingRMPrint.xml"), XmlWriteMode.WriteSchema);
        //        table_sizerm.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingSizeRM.xml"), XmlWriteMode.WriteSchema);
        //        rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/SpecificationSheet.rpt");

        //        rptH.Load();
        //        rptH.SetDataSource(table);
        //        rptH.Subreports[0].SetDataSource(table_sizerm);
        //        Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
        //        return File(stream, "application/pdf");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("MatPrint " + ex.Message);
        //    }
        //}

        //public ActionResult EditMaterialAnalysis(long id)
        //{
        //    try
        //    {
        //        ViewShowCosting _cost = new ViewShowCosting();
        //        _cost = _icosting.Get(id).Result;
        //        _costingmodel = new CostingModel();
        //        _costingmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetProCategoryList().Result);
        //        _costingmodel.ProductSubCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetProSubCategoryList(_cost.ProductCategoryID).Result);
        //        _costingmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetRMCategoryList().Result);
        //        _costingmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
        //        _costingmodel.RMList = Helper.FillDropDownList_Empty();
        //        _costingmodel.SizeId = _cost.SizeId;
        //        _costingmodel.ProductCategoryID = _cost.ProductCategoryID;
        //        _costingmodel.ProductSubCategoryID = _cost.ProductSubCategoryID;
        //        _costingmodel.FitemID = _cost.FitemID;
        //        _costingmodel.CostingID = _cost.CostingID;
        //        _costingmodel.RMCAmountTotal = _cost.RMTotal;
        //        _costingmodel.ElementTotal = _cost.ElementTotal;
        //        _costingmodel.Forwording = _cost.Forwording;
        //        _costingmodel.Freight = _cost.Freight;
        //        _costingmodel.Packing = _cost.Packing;
        //        _costingmodel.Labour = _cost.Labour;
        //        _costingmodel.GrandTotal = _cost.GrandTotal;
        //        _costingmodel.OHPer = _cost.OHPer;
        //        _costingmodel.OHPerAmt = _cost.OHPerAmt;
        //        _costingmodel.OHAmt = _cost.OHAmt;
        //        _costingmodel.ProfitPer = _cost.ProfitPer;
        //        _costingmodel.ProfitPerAmt = _cost.ProfitPerAmt;
        //        _costingmodel.ProfitAmt = _cost.ProfitAmt;
        //        _costingmodel.ComPer = _cost.ComPer;
        //        _costingmodel.ComPerAmt = _cost.ComPerAmt;
        //        _costingmodel.ComAmt = _cost.ComAmt;
        //        _costingmodel.CostingPrice = _cost.CostingPrice;
        //        _costingmodel.SEAFreight = _cost.SEAFreight;
        //        _costingmodel.AIRFreight = _cost.AIRFreight;
        //        _costingmodel.CostingAfterLabour = _cost.CostingAfterLabour;
        //        _costingmodel.CostingAfterTaxes = _cost.CostingAfterTaxes;
        //        _costingmodel.ManDays = _cost.ManDays;
        //        _costingmodel.Sessionyear = _cost.Sessionyear;
        //        _costingmodel.UserId = _cost.UserID;
        //        _costingmodel.Remark = _cost.Remark;
        //        _costingmodel.FormType = _cost.FormType;
        //        _costingmodel.CreationDate = _cost.CreationDate;
        //        _costingmodel.IdentifiedBy = _cost.IdentifiedBy;
        //        _costingmodel.RMBAmountTotal = _cost.BomRMTotal;
        //        _costingmodel.BOMGrandTotal = _cost.BOMGrandTotal;
        //        _costingmodel.BOMOHPerAmt = _cost.BOMOHPerAmt;
        //        _costingmodel.BomOHAmt = _cost.BomOHAmt;
        //        _costingmodel.BOMProfitPerAmt = _cost.BOMProfitPerAmt;
        //        _costingmodel.BomProfitAmt = _cost.BomProfitAmt;
        //        _costingmodel.BomcomPerAmt = _cost.BOMComPerAmt;
        //        _costingmodel.BomComAmt = _cost.BomComAmt;
        //        _costingmodel.BOMPrice = _cost.BomCostingPrice;
        //        _costingmodel.BomAfterLabour = _cost.BomAfterLabour;
        //        _costingmodel.BomAfterTax = _cost.BomAfterTax;
        //        _costingmodel.HighPer = _cost.HighPer;
        //        _costingmodel.MedPer = _cost.MedPer;
        //        _costingmodel.Lowper = _cost.Lowper;
        //        _costingmodel.Increaseper = _cost.Increaseper;
        //        _costingmodel.FinishInHouse = _cost.FinishInHouse;
        //        _costingmodel.Coments = _cost.Coments;

        //        _costingmodel.PhotoPath = _icosting.GetProductDetails(_cost.FitemID).Result;
        //        _costingmodel.EditMode = true;

        //        CostingRMModel _costRMmodel;
        //        List<CostingRMModel> _costRMmodelList = new List<CostingRMModel>();
        //        List<ViewCostingRM> _icollection = new List<ViewCostingRM>();
        //        _icollection = _icosting.GetCostingRM(id).Result;

        //        for (int i = 0; i < _icollection.Count; i++)
        //        {
        //            _costRMmodel = new CostingRMModel();
        //            _costRMmodel.CostingRMID = _icollection[i].CostingRMID;
        //            _costRMmodel.CostingID = _icollection[i].CostingID;
        //            _costRMmodel.RItemID = _icollection[i].RItemID;
        //            _costRMmodel.RMQty = _icollection[i].RMQty;
        //            _costRMmodel.CWAS = _icollection[i].CWAS;
        //            _costRMmodel.CAfterWAS = _icollection[i].CAfterWAS;
        //            _costRMmodel.RMPrice = _icollection[i].RMPrice;
        //            _costRMmodel.RMCAmount = _icollection[i].RMCAmount;
        //            _costRMmodel.BOMWAS = _icollection[i].BOMWAS;
        //            _costRMmodel.BOMAfterWas = _icollection[i].BOMAfterWas;
        //            _costRMmodel.RMBAmount = _icollection[i].RMBAmount;
        //            _costRMmodel.SerialNo = _icollection[i].SerialNo;
        //            _costRMmodel.RMSubCategory = _icollection[i].SubCategoryName;
        //            _costRMmodel.RMCode = _icollection[i].Code;
        //            _costRMmodel.Unit = _icollection[i].CostUnitSName;
        //            _costRMmodel.Full_Name = _icollection[i].Full_Name;
        //            _costRMmodel.Name = _icollection[i].Name;

        //            lock (_costRMmodelList)
        //            {
        //                _costRMmodelList.Add(_costRMmodel);
        //            }
        //        }
        //        _costingmodel.CostingRMModel = _costRMmodelList;

        //        return View("MaterialAnalysis", _costingmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("EditMaterialAnalysis " + ex.Message);
        //    }
        //}

        public ActionResult DeleteMaterial(long costingid)
        {
            try
            {
                string result = _icosting.DeleteMaterial(costingid).Result;
                return Json(result);
                //return RedirectToAction("MaterialList");
            }
            catch (Exception ex)
            {
                return Json("DeleteMaterial " + ex.Message);
            }
        }

        public JsonResult PutMatReviewedStatus(long costingid, int status)
        {
            try
            {
                CostingMaster _costingmaster = new CostingMaster();
                _costingmaster.CostingID = costingid;
                _costingmaster.MatReviewedStatus = status;
                _costingmaster.MatReviewedDate = DateTime.Now.Date;
                _costingmaster.MatReviewedUserId = HttpContext.Session.GetInt32("userid").Value;
                return Json(_icosting.PutMatReviewedStatus(_costingmaster).Result);
            }
            catch (Exception ex)
            {
                return Json("PutMatReviewedStatus " + ex.Message);
            }
        }
        #endregion

        #region Costing Analysis        

        public ActionResult CostingList()
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.BuyerList = Helper.ConvertObjectToSelectList(_icosting.GetBuyerList().Result);
                _costingmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetProCategoryList().Result);
                _costingmodel.ProductSubCategoryList = Helper.FillDropDownList_Empty();
                _costingmodel.CreationDate = DateTime.Now.Date;
                _costingmodel.UpdationDateFrom = DateTime.Now.Date;
                _costingmodel.UpdationDateTo = DateTime.Now.Date;
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("CostingList " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadDataCosting(CostingSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _icosting.LoadDataCosting(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("WorkPlanList_Partial " + ex.Message);
            }
        }
        //public ActionResult CostingList_Partial(CostingSearch CS)
        //{
        //    try
        //    {
        //        var data = _icosting.CostingList(CS).Result;
        //        return PartialView("_CostingList", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("CostingList_Partial " + ex.Message);
        //    }
        //}

        public ActionResult CostingListForPrd()
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.BuyerList = Helper.ConvertObjectToSelectList(_icosting.GetBuyerList().Result);
                _costingmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetProCategoryList().Result);
                _costingmodel.ProductSubCategoryList = Helper.FillDropDownList_Empty();
                _costingmodel.CreationDate = DateTime.Now.Date;
                _costingmodel.UpdationDateFrom = DateTime.Now.Date;
                _costingmodel.UpdationDateTo = DateTime.Now.Date;
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("CostingList " + ex.Message);
            }
        }

        public ActionResult CostingListForPrd_Partial(CostingSearch CS)
        {
            try
            {
                var data = _icosting.CostingList(CS).Result;
                return PartialView("_CostingListForPrd", data);
            }
            catch (Exception ex)
            {
                return Json("CostingListForPrd_Partial " + ex.Message);
            }
        }
        public ActionResult CostingAnalysis()
        {
            try
            {
                _costingmodel = new CostingModel();
                //_costingmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetProCategoryList().Result);
                //_costingmodel.ProductSubCategoryList = Helper.FillDropDownList_Empty();
                //_costingmodel.PartyList = Helper.ConvertObjectToSelectList(_icosting.GetBuyerCodeList().Result);
                _costingmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_icosting.GetProductList(0).Result);
                _costingmodel.SizeList = Helper.FillDropDownList_Empty();
                _costingmodel.ColorList = Helper.FillDropDownList_Empty(); //Helper.ConvertObjectToSelectList(_icosting.GetColorList().Result);
                //_costingmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_icosting.GetProductList(0).Result);
                //_costingmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetRMCategoryList().Result);
                //_costingmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                //_costingmodel.RMList = Helper.FillDropDownList_Empty();
                //_costingmodel.CElementCategoryList = Helper.ConvertObjectToSelectList(_icosting.CostingElementCat().Result);

                //copy costing
                _costingmodel.CopyProductCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetProCategoryList().Result);
                _costingmodel.CopyProductSubCategoryList = Helper.FillDropDownList_Empty();
                _costingmodel.CopyProductCodeList = Helper.ConvertObjectToSelectList(_icosting.GetProductList(0).Result);
                _costingmodel.CopyColorList = Helper.ConvertObjectToSelectList(_icosting.GetColorList().Result);
                _costingmodel.CopySizeList = Helper.FillDropDownList_Empty();
                _costingmodel.MultipleProductList = Helper.FillDropDownList_Empty();
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("CostingAnalysis " + ex.Message);
            }
        }

        public ActionResult EditCostingAnalysis(long FitemId, int sizeid, int FormType, int colorid)
        {
            try
            {
                long id = _icosting.GetCostingId(FitemId, sizeid, colorid).Result;
                _costingmodel = new CostingModel();

                ViewShowCosting _cost = new ViewShowCosting();
                _cost = _icosting.Get(id).Result;
                if (_cost != null)
                {
                    _costingmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                    _costingmodel.RMList = Helper.FillDropDownList_Empty();
                    _costingmodel.CElementCategoryList = Helper.ConvertObjectToSelectList(_icosting.CostingElementCat().Result);
                    _costingmodel.CostingID = _cost.CostingID;
                    _costingmodel.RMCAmountTotal = _cost.RMTotal;
                    _costingmodel.ElementTotal = _cost.ElementTotal;
                    _costingmodel.Forwording = _cost.Forwording;
                    _costingmodel.Freight = _cost.Freight;
                    _costingmodel.Packing = _cost.Packing;
                    _costingmodel.Labour = _cost.Labour;
                    _costingmodel.GrandTotal = _cost.GrandTotal;
                    _costingmodel.OHPer = _cost.OHPer;
                    _costingmodel.OHPerAmt = _cost.OHPerAmt;
                    _costingmodel.OHAmt = _cost.OHAmt;
                    _costingmodel.ProfitPer = _cost.ProfitPer;
                    _costingmodel.ProfitPerAmt = _cost.ProfitPerAmt;
                    _costingmodel.ProfitAmt = _cost.ProfitAmt;
                    _costingmodel.ComPer = _cost.ComPer;
                    _costingmodel.ComPerAmt = _cost.ComPerAmt;
                    _costingmodel.ComAmt = _cost.ComAmt;
                    _costingmodel.CostingPrice = _cost.CostingPrice;
                    _costingmodel.Freight = _cost.Freight;
                    _costingmodel.SEAFreight = _cost.SEAFreight;
                    _costingmodel.AIRFreight = _cost.AIRFreight;
                    _costingmodel.CostingAfterLabour = _cost.CostingAfterLabour;
                    _costingmodel.CostingAfterTaxes = _cost.CostingAfterTaxes;
                    _costingmodel.ManDays = _cost.ManDays;
                    _costingmodel.SessionYear = _cost.SessionYear;
                    _costingmodel.UserId = _cost.UserID;
                    _costingmodel.Remark = _cost.Remark;
                    _costingmodel.FormType = _cost.FormType;
                    _costingmodel.CreationDate = _cost.CreationDate;
                    _costingmodel.IdentifiedBy = _cost.IdentifiedBy;
                    _costingmodel.RMBAmountTotal = _cost.BomRMTotal;
                    _costingmodel.BOMGrandTotal = _cost.BOMGrandTotal;
                    _costingmodel.BOMOHPerAmt = _cost.BOMOHPerAmt;
                    _costingmodel.BomOHAmt = _cost.BomOHAmt;
                    _costingmodel.BOMProfitPerAmt = _cost.BOMProfitPerAmt;
                    _costingmodel.BomProfitAmt = _cost.BomProfitAmt;
                    _costingmodel.BomcomPerAmt = _cost.BOMComPerAmt;
                    _costingmodel.BomComAmt = _cost.BomComAmt;
                    _costingmodel.BOMPrice = _cost.BomCostingPrice;
                    _costingmodel.BomAfterLabour = _cost.BomAfterLabour;
                    _costingmodel.BomAfterTax = _cost.BomAfterTax;
                    _costingmodel.HighPer = _cost.HighPer;
                    _costingmodel.MedPer = _cost.MedPer;
                    _costingmodel.Lowper = _cost.Lowper;
                    _costingmodel.Increaseper = _cost.Increaseper;
                    _costingmodel.FinishInHouse = _cost.FinishInHouse;
                    _costingmodel.Coments = _cost.Coments;
                    _costingmodel.PhotoPath = _cost.PhotoPath;

                    _costingmodel.PriceInUSD = _cost.PriceInUSD;
                    _costingmodel.USDConversionRate = _cost.USDConversionRate;

                    _costingmodel.CurrentUSDRate = _cost.CurrentUSDRate;
                    _costingmodel.CurrentUSDValue = _cost.CurrentUSDValue;

                    CostingRMModel _costRMmodel;
                    List<CostingRMModel> _costRMmodelList = new List<CostingRMModel>();
                    List<ViewCostingRM> icollection = new List<ViewCostingRM>();
                    icollection = _icosting.GetCostingRM(id).Result;

                    for (int i = 0; i < icollection.Count; i++)
                    {
                        _costRMmodel = new CostingRMModel();
                        _costRMmodel.CostingRMID = icollection[i].CostingRMID;
                        _costRMmodel.CostingID = icollection[i].CostingID;
                        _costRMmodel.RItemID = icollection[i].RItemID;
                        _costRMmodel.RMQty = icollection[i].RMQty;
                        _costRMmodel.CWAS = icollection[i].CWAS;
                        _costRMmodel.CAfterWAS = icollection[i].CAfterWAS;
                        _costRMmodel.RMPrice = icollection[i].RMPrice;
                        _costRMmodel.CurrentPrice = icollection[i].CurrentPrice;

                        _costRMmodel.RMCAmount = icollection[i].RMCAmount;
                        _costRMmodel.BOMWAS = icollection[i].BOMWAS;
                        _costRMmodel.BOMAfterWas = icollection[i].BOMAfterWas;
                        _costRMmodel.RMBAmount = icollection[i].RMBAmount;
                        _costRMmodel.SerialNo = icollection[i].SerialNo;
                        _costRMmodel.RMCategory = icollection[i].CategoryName;
                        _costRMmodel.RMSubCategory = icollection[i].SubCategoryName;
                        _costRMmodel.RMCode = icollection[i].Code;
                        _costRMmodel.Unit = icollection[i].CostUnitSName;
                        _costRMmodel.Full_Name = icollection[i].Full_Name;
                        _costRMmodel.Name = icollection[i].Name;
                        _costRMmodel.IsComponent = icollection[i].IsComponent;
                        _costRMmodel.SupplierId = icollection[i].SupplierId;
                        if (icollection[i].IsComponent == 1)
                        {
                            _costRMmodel.Component = "Comp";
                            _costRMmodel.ChkIsComponent = true;
                        }
                        else
                        {
                            _costRMmodel.Component = "";
                            _costRMmodel.ChkIsComponent = false;
                        }

                        // use for size related rm
                        _costRMmodel.CostingSizeRMId = 0;
                        _costRMmodel.IsSizeRM = 0;

                        lock (_costRMmodelList)
                        {
                            _costRMmodelList.Add(_costRMmodel);
                        }
                    }

                    List<ViewCostingSizeRM> _listCostingSizeRM = new List<ViewCostingSizeRM>();
                    _listCostingSizeRM = _icosting.GetViewCostingSizeRM(_cost.CostingID).Result;
                    if (_listCostingSizeRM != null)
                    {
                        for (int i = 0; i < _listCostingSizeRM.Count; i++)
                        {
                            if (_listCostingSizeRM[i].SizeId != sizeid)
                            { continue; }
                            _costRMmodel = new CostingRMModel();
                            _costRMmodel.CostingRMID = 0;
                            _costRMmodel.IsSizeRM = 1;
                            _costRMmodel.CostingSizeRMId = _listCostingSizeRM[i].CostingSizeRMId;

                            _costRMmodel.CostingID = _listCostingSizeRM[i].CostingID;
                            _costRMmodel.RItemID = _listCostingSizeRM[i].RItemID;
                            _costRMmodel.RMQty = _listCostingSizeRM[i].RMQty;
                            _costRMmodel.CWAS = _listCostingSizeRM[i].CWAS;
                            _costRMmodel.CAfterWAS = _listCostingSizeRM[i].CAfterWAS;
                            _costRMmodel.RMPrice = _listCostingSizeRM[i].RMPrice;
                            _costRMmodel.CurrentPrice = _listCostingSizeRM[i].CurrentPrice;

                            _costRMmodel.RMCAmount = _listCostingSizeRM[i].RMCAmount;
                            _costRMmodel.BOMWAS = _listCostingSizeRM[i].BOMWAS;
                            _costRMmodel.BOMAfterWas = _listCostingSizeRM[i].BOMAfterWas;
                            _costRMmodel.RMBAmount = _listCostingSizeRM[i].RMBAmount;
                            _costRMmodel.SerialNo = _listCostingSizeRM[i].SerialNo;
                            _costRMmodel.RMSubCategory = _listCostingSizeRM[i].SubCategoryName;
                            _costRMmodel.RMCode = _listCostingSizeRM[i].Code;
                            _costRMmodel.Unit = _listCostingSizeRM[i].USName;
                            _costRMmodel.Full_Name = _listCostingSizeRM[i].Full_Name;
                            _costRMmodel.Name = _listCostingSizeRM[i].Name;
                            _costRMmodel.IsComponent = _listCostingSizeRM[i].IsComponent;
                            _costRMmodel.SupplierId = _listCostingSizeRM[i].SupplierId;
                            _costRMmodel.Component = "";
                            _costRMmodel.ChkIsComponent = false;
                            lock (_costRMmodelList)
                            {
                                _costRMmodelList.Add(_costRMmodel);
                            }
                        }
                    }

                    _costingmodel.CostingRMModel = _costRMmodelList;


                    CostingElModel _costELmodel;
                    List<CostingElModel> _costELmodelList = new List<Models.CostingElModel>();
                    List<ViewCostingEL> icollection_el = new List<ViewCostingEL>();
                    icollection_el = _icosting.GetCostingEL(id).Result;

                    for (int i = 0; i < icollection_el.Count; i++)
                    {
                        _costELmodel = new Models.CostingElModel();
                        _costELmodel.CostingElID = icollection_el[i].CostingElID;
                        _costELmodel.CostingID = icollection_el[i].CostingID;
                        _costELmodel.CostingElementID = icollection_el[i].CostingElementID;
                        _costELmodel.Percent = icollection_el[i].Percent;
                        _costELmodel.ElementAmount = icollection_el[i].ElementAmount;
                        _costELmodel.SerialNo = icollection_el[i].SerialNo;
                        _costELmodel.CostingElementName = icollection_el[i].CostingElementName;

                        lock (_costELmodelList)
                        {
                            _costELmodelList.Add(_costELmodel);
                        }
                    }
                    _costingmodel.CostingElModel = _costELmodelList;

                    //List<ViewCostingCurrencyEdit> _listvcostcurrEdit = new List<ViewCostingCurrencyEdit>();
                    //_listvcostcurrEdit = _icosting.GetCostCurrEdit(id).Result;

                    //List<CostingCurrencyModel> _listcostcurrmodel = new List<CostingCurrencyModel>();
                    //CostingCurrencyModel _costcurrmodel;

                    //if (_listvcostcurrEdit.Count == 0)
                    //{
                    //    List<ViewCostingCurrencyDetails> _listvcostcurrdetails = new List<ViewCostingCurrencyDetails>();
                    //    _listvcostcurrdetails = _icosting.GetCostCurrDetails().Result;

                    //    for (int i = 0; i < _listvcostcurrdetails.Count; i++)
                    //    {
                    //        _costcurrmodel = new CostingCurrencyModel();
                    //        _costcurrmodel.RowID = _listvcostcurrdetails[i].RowID;
                    //        _costcurrmodel.CID = _listvcostcurrdetails[i].CID;
                    //        _costcurrmodel.CName = _listvcostcurrdetails[i].CName;
                    //        _costcurrmodel.CRate = _listvcostcurrdetails[i].CRate;
                    //        _costcurrmodel.FOBCIF = _listvcostcurrdetails[i].TranportName;

                    //        if (_costcurrmodel.FOBCIF == "FOB")
                    //        {
                    //            _costcurrmodel.CAmount = _costingmodel.ComAmt / Convert.ToDouble(_listvcostcurrdetails[i].CRate);
                    //            _costcurrmodel.CAmount = Convert.ToDouble(string.Format("{0:0.00}", _costcurrmodel.CAmount));
                    //            _costcurrmodel.BAmount = _costingmodel.BomComAmt / Convert.ToDouble(_listvcostcurrdetails[i].CRate);
                    //            _costcurrmodel.BAmount = Convert.ToDouble(string.Format("{0:0.00}", _costcurrmodel.BAmount));
                    //        }
                    //        else
                    //        {
                    //            _costcurrmodel.CAmount = _costingmodel.CostingPrice / Convert.ToDouble(_listvcostcurrdetails[i].CRate);
                    //            _costcurrmodel.CAmount = Convert.ToDouble(string.Format("{0:0.00}", _costcurrmodel.CAmount));
                    //            _costcurrmodel.BAmount = _costingmodel.BOMPrice / Convert.ToDouble(_listvcostcurrdetails[i].CRate);
                    //            _costcurrmodel.BAmount = Convert.ToDouble(string.Format("{0:0.00}", _costcurrmodel.BAmount));
                    //        }

                    //        lock (_listcostcurrmodel)
                    //        {
                    //            _listcostcurrmodel.Add(_costcurrmodel);
                    //        }
                    //    }
                    //    _costingmodel.CostingCurrencyModel = _listcostcurrmodel;
                    //}
                    //else
                    //{
                    //    for (int i = 0; i < _listvcostcurrEdit.Count; i++)
                    //    {
                    //        _costcurrmodel = new CostingCurrencyModel();
                    //        _costcurrmodel.RowID = _listvcostcurrEdit[i].SerialNo;
                    //        _costcurrmodel.CID = _listvcostcurrEdit[i].CID;
                    //        _costcurrmodel.CName = _listvcostcurrEdit[i].CName;
                    //        _costcurrmodel.CRate = Convert.ToDecimal(_listvcostcurrEdit[i].CRate);
                    //        _costcurrmodel.FOBCIF = _listvcostcurrEdit[i].FOBCIF;
                    //        _costcurrmodel.CAmount = _listvcostcurrEdit[i].CAmount;
                    //        _costcurrmodel.BAmount = _listvcostcurrEdit[i].BAmount;
                    //        lock (_listcostcurrmodel)
                    //        {
                    //            _listcostcurrmodel.Add(_costcurrmodel);
                    //        }
                    //    }
                    //    _costingmodel.CostingCurrencyModel = _listcostcurrmodel;
                    //}

                    return PartialView("_Costing", _costingmodel);
                    //if (FormType == 1) { return PartialView("_Material", _costingmodel); }   //MaterialAnalysis
                    //else { return PartialView("_Costing", _costingmodel); }                 //CostingAnalysis
                }
                else
                {
                    return Json("Costing Not found");
                    //if (FormType == 1) { return PartialView("_Material", _costingmodel); }   //MaterialAnalysis
                    //else { return PartialView("_Costing", _costingmodel); }                 //CostingAnalysis
                }
            }
            catch (Exception ex)
            {
                return Json("EditCostingAnalysis " + ex.Message);
            }
        }
        #endregion

        #region Product
        public JsonResult GetProSubCategory(int id)
        {
            try
            {
                return Json(_icosting.GetProSubCategoryList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProSubCategory " + ex.Message);
            }
        }

        public JsonResult GetProductList(int belongto)
        {
            try
            {
                return Json(_icosting.GetProductList(belongto).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductList " + ex.Message);
            }
        }

        public JsonResult GetProductDetails(int fitemid)
        {
            try
            {
                return Json(_icosting.GetProductDetails(fitemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductDetails " + ex.Message);
            }
        }
        #endregion

        #region RawMaterial
        public JsonResult GetSubCategory(int id)
        {
            try
            {
                return Json(_icosting.GetRMSubCategoryList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSubCategory " + ex.Message);
            }
        }

        public JsonResult GetRMList(int subcatId)
        {
            try
            {
                return Json(_icosting.GetRMList(subcatId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMList " + ex.Message);
            }
        }

        public JsonResult GetCostingRMList(long ritemid)
        {
            try
            {
                return Json(_icosting.GetCostingRMList(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetCostingRMList " + ex.Message);
            }
        }

        public JsonResult GetRMDetails(int ritemid)
        {
            try
            {
                return Json(_icosting.GetRMDetails(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMDetails " + ex.Message);
            }
        }
        #endregion

        [HttpPost]
        public JsonResult Save([FromBody] CostingModel CostingOBJ)
        {
            try
            {
                string result;
                if (ModelState.IsValid)
                {
                    CostingMaster _costingmaster = new CostingMaster();
                    bool status = false;
                    long id = Convert.ToInt64(_icosting.GetCostingId(CostingOBJ.FitemId, CostingOBJ.SizeId, CostingOBJ.ColorId).Result);
                    if (id > 0) { CostingOBJ.EditMode = 1; } else { CostingOBJ.EditMode = 0; }
                    if (CostingOBJ.EditMode == 1)
                    {
                        _costingmaster.CostingID = id;
                    }
                    else
                    {
                        _costingmaster.CostingID = _icosting.GetNewCostingID().Result;
                    }

                    _costingmaster.FitemID = CostingOBJ.FitemId;
                    _costingmaster.RMTotal = CostingOBJ.RMTotal;
                    _costingmaster.ElementTotal = CostingOBJ.ElementTotal;
                    _costingmaster.Forwording = 0;
                    _costingmaster.Freight = 0;
                    _costingmaster.Packing = 0;
                    _costingmaster.Labour = 0;
                    _costingmaster.GrandTotal = CostingOBJ.GrandTotal;
                    _costingmaster.OHPer = CostingOBJ.OHPer;
                    _costingmaster.OHPerAmt = CostingOBJ.OHPerAmt;
                    _costingmaster.OHAmt = CostingOBJ.OHAmt;
                    _costingmaster.ProfitPer = CostingOBJ.ProfitPer;
                    _costingmaster.ProfitPerAmt = CostingOBJ.ProfitPerAmt;
                    _costingmaster.ProfitAmt = CostingOBJ.ProfitAmt;
                    _costingmaster.ComPer = CostingOBJ.ComPer;
                    _costingmaster.ComPerAmt = CostingOBJ.ComPerAmt;
                    _costingmaster.ComAmt = CostingOBJ.ComAmt;
                    _costingmaster.CostingPrice = CostingOBJ.CostingPrice;
                    _costingmaster.Freight = CostingOBJ.Freight;
                    _costingmaster.SEAFreight = 0;
                    _costingmaster.AIRFreight = 0;
                    _costingmaster.CostingAfterLabour = 0;
                    _costingmaster.CostingAfterTaxes = 0;
                    _costingmaster.ManDays = 0;
                    _costingmaster.Sessionyear = Helper.Create_Session();
                    _costingmaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _costingmaster.Remark = "-";

                    _costingmaster.FormType = CostingOBJ.FormType;
                    if (CostingOBJ.FormType == 1)
                    {
                        _costingmaster.CreationDate = DateTime.Now.Date;
                        _costingmaster.UpdationDate = _costingmaster.CreationDate;
                    }
                    else { _costingmaster.UpdationDate = DateTime.Now.Date; }

                    _costingmaster.IdentifiedBy = 0;
                    _costingmaster.BomRMTotal = CostingOBJ.BomRMTotal;
                    _costingmaster.BomGrandTotal = CostingOBJ.BOMGrandTotal;
                    _costingmaster.BOMOHPerAmt = 0;
                    _costingmaster.BomOHAmt = CostingOBJ.BomOHAmt;
                    _costingmaster.BOMProfitPerAmt = 0;
                    _costingmaster.BomProfitAmt = CostingOBJ.BomProfitAmt;
                    _costingmaster.BOMComPerAmt = 0;
                    _costingmaster.BomComAmt = CostingOBJ.BomComAmt;
                    _costingmaster.BomCostingPrice = CostingOBJ.BomCostingPrice;
                    _costingmaster.BomAfterLabour = 0;
                    _costingmaster.BomAfterTax = 0;
                    _costingmaster.HighPer = 0;
                    _costingmaster.MedPer = 0;
                    _costingmaster.Lowper = 0;
                    _costingmaster.Increaseper = 0;
                    _costingmaster.FinishInHouse = "-";
                    _costingmaster.Coments = "-";
                    _costingmaster.SizeId = CostingOBJ.SizeId;
                    _costingmaster.CLID = CostingOBJ.ColorId;

                    _costingmaster.MatReviewedStatus = 0;
                    _costingmaster.MatReviewedDate = DateTime.Now.Date;
                    _costingmaster.MatReviewedUserId = 0;

                    _costingmaster.PriceInUSD = CostingOBJ.PriceInUSD;
                    _costingmaster.USDConversionRate = CostingOBJ.USDConversionRate;

                    CostingRM _costingrm;
                    List<CostingRM> icollection = new List<CostingRM>();
                    long CostingRMID = _icosting.GetNewCostingRMID().Result;
                    for (int i = 0; i < CostingOBJ.CostingRMModel.Count; i++)
                    {
                        if (CostingOBJ.CostingRMModel[i].IsSizeRM == 1)
                        { continue; }
                        _costingrm = new CostingRM();
                        _costingrm.CostingRMID = CostingRMID;
                        _costingrm.CostingID = _costingmaster.CostingID;
                        _costingrm.RItemID = CostingOBJ.CostingRMModel[i].RItemID;
                        _costingrm.RMQty = CostingOBJ.CostingRMModel[i].RMQty;
                        _costingrm.CWAS = CostingOBJ.CostingRMModel[i].CWAS;
                        _costingrm.CAfterWAS = CostingOBJ.CostingRMModel[i].CAfterWAS;
                        _costingrm.RMPrice = CostingOBJ.CostingRMModel[i].RMPrice;
                        _costingrm.RMCAmount = CostingOBJ.CostingRMModel[i].RMCAmount;
                        _costingrm.BOMWAS = CostingOBJ.CostingRMModel[i].BOMWAS;
                        _costingrm.BOMAfterWas = CostingOBJ.CostingRMModel[i].BOMAfterWas;
                        _costingrm.RMBAmount = CostingOBJ.CostingRMModel[i].RMBAmount;
                        _costingrm.SerialNo = i + 1;
                        _costingrm.IsComponent = CostingOBJ.CostingRMModel[i].IsComponent;
                        _costingrm.SupplierId = CostingOBJ.CostingRMModel[i].SupplierId;
                        lock (icollection)
                        {
                            icollection.Add(_costingrm);
                        }
                        CostingRMID++;
                    }
                    _costingmaster.CostingRM = icollection;

                    List<CostingSizeRM> _listCostingSizeRM = new List<CostingSizeRM>();
                    CostingSizeRM _CostingSizeRM;
                    for (int i = 0; i < CostingOBJ.CostingRMModel.Count; i++)
                    {
                        if (CostingOBJ.CostingRMModel[i].IsSizeRM == 1)
                        {
                            _CostingSizeRM = new CostingSizeRM();
                            _CostingSizeRM.CostingSizeRMId = CostingOBJ.CostingRMModel[i].CostingSizeRMId;
                            _CostingSizeRM.CostingID = _costingmaster.CostingID;
                            _CostingSizeRM.RItemID = CostingOBJ.CostingRMModel[i].RItemID;
                            _CostingSizeRM.RMQty = CostingOBJ.CostingRMModel[i].RMQty;
                            _CostingSizeRM.CWAS = CostingOBJ.CostingRMModel[i].CWAS;
                            _CostingSizeRM.CAfterWAS = CostingOBJ.CostingRMModel[i].CAfterWAS;
                            _CostingSizeRM.RMPrice = CostingOBJ.CostingRMModel[i].RMPrice;
                            _CostingSizeRM.RMCAmount = CostingOBJ.CostingRMModel[i].RMCAmount;
                            _CostingSizeRM.BOMWAS = CostingOBJ.CostingRMModel[i].BOMWAS;
                            _CostingSizeRM.BOMAfterWas = CostingOBJ.CostingRMModel[i].BOMAfterWas;
                            _CostingSizeRM.RMBAmount = CostingOBJ.CostingRMModel[i].RMBAmount;
                            lock (icollection)
                            {
                                _listCostingSizeRM.Add(_CostingSizeRM);
                            }
                        }
                    }
                    _costingmaster.CostingSizeRM = _listCostingSizeRM;

                    CostingEl _costingel;
                    List<CostingEl> icollectionEl = new List<CostingEl>();
                    long CostingElID = _icosting.GetNewCostingElID().Result;
                    for (int i = 0; i < CostingOBJ.CostingElModel.Count; i++)
                    {
                        _costingel = new CostingEl();
                        _costingel.CostingElID = CostingElID;
                        _costingel.CostingID = _costingmaster.CostingID;
                        _costingel.CostingElementID = CostingOBJ.CostingElModel[i].CostingElementID;
                        _costingel.Percent = CostingOBJ.CostingElModel[i].Percent;
                        _costingel.ElementAmount = CostingOBJ.CostingElModel[i].ElementAmount;
                        _costingel.SerialNo = i + 1;
                        lock (icollectionEl)
                        {
                            icollectionEl.Add(_costingel);
                        }
                        CostingElID++;
                    }
                    _costingmaster.CostingEl = icollectionEl;


                    //List<CostingCurrencyDetails> _listcostcurrdetails = new List<CostingCurrencyDetails>();
                    //if (_costingmaster.FormType != 1)
                    //{
                    //    CostingCurrencyDetails _costcurrdetails;
                    //    long costcurrid = _icosting.GetNewCostingCurrencyId().Result;
                    //    for (int i = 0; i < CostingOBJ.CostingCurrencyModel.Count; i++)
                    //    {
                    //        _costcurrdetails = new CostingCurrencyDetails();
                    //        _costcurrdetails.CostingCurrencyId = costcurrid;
                    //        _costcurrdetails.CostingId = _costingmaster.CostingID;
                    //        _costcurrdetails.CID = CostingOBJ.CostingCurrencyModel[i].CID;
                    //        _costcurrdetails.CRate = Convert.ToDouble(CostingOBJ.CostingCurrencyModel[i].CRate);
                    //        _costcurrdetails.FOBCIF = CostingOBJ.CostingCurrencyModel[i].FOBCIF;
                    //        _costcurrdetails.FreightBy = "-";  //CostingOBJ.CostingCurrencyModel[i].FreightBy;
                    //        _costcurrdetails.CAmount = CostingOBJ.CostingCurrencyModel[i].CAmount;
                    //        _costcurrdetails.HighCAmount = 0.00;
                    //        _costcurrdetails.MediumCAmount = 0.00;
                    //        _costcurrdetails.LowCAmount = 0.00;
                    //        _costcurrdetails.BAmount = CostingOBJ.CostingCurrencyModel[i].BAmount;
                    //        _costcurrdetails.HighCAmount = 0.00;
                    //        _costcurrdetails.MediumCAmount = 0.00;
                    //        _costcurrdetails.LowCAmount = 0.00;
                    //        _costcurrdetails.SerialNo = i + 1;
                    //        _costcurrdetails.SessionYear = Helper.Create_Session();
                    //        _costcurrdetails.UserId = HttpContext.Session.GetInt32("userid").Value;
                    //        lock (_listcostcurrdetails)
                    //        {
                    //            _listcostcurrdetails.Add(_costcurrdetails);
                    //        }
                    //        costcurrid++;
                    //    }
                    //}

                    //_costingmaster.CostingCurrencyDetails = _listcostcurrdetails;

                    if (CostingOBJ.EditMode == 1)
                    {
                        result = _icosting.Put(_costingmaster).Result;
                    }
                    else
                    {
                        result = _icosting.Post(_costingmaster).Result;
                    }
                    return Json(result);
                }
                else
                {
                    result = "ModelState Invalid";
                    return Json(result);
                }
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult PutCostingWithCurrentRMPrice([FromBody] CostingModel CostingOBJ)
        {
            try
            {
                string result;
                if (ModelState.IsValid)
                {
                    CostingMaster _costingmaster = new CostingMaster();
                    _costingmaster.FitemID = CostingOBJ.FitemId;
                    _costingmaster.SizeId = CostingOBJ.SizeId;
                    result = _icosting.PutCostingWithCurrentRMPrice(_costingmaster).Result;
                    return Json(result);
                }
                else
                {
                    result = "ModelState Invalid";
                    return Json(result);
                }
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        //// BOM
        //[HttpGet]
        //public ActionResult BOM()
        //{
        //    try
        //    {
        //        //_costingmodel = new CostingModel();
        //        //_costingmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetProCategoryList().Result);
        //        //_costingmodel.ProductSubCategoryList = Helper.FillDropDownList_Empty();
        //        //_costingmodel.ProductCodeList = Helper.FillDropDownList_Empty();
        //        //_costingmodel.SizeList = Helper.FillDropDownList_Empty();
        //        //_costingmodel.Qty = 1;
        //        //return View(_costingmodel);
        //        _costingmodel = new CostingModel();
        //        _costingmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_icosting.GetProductList(0).Result);
        //        _costingmodel.SizeList = Helper.FillDropDownList_Empty();
        //        _costingmodel.Qty = 1;
        //        return View(_costingmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("BOM " + ex.Message);
        //    }
        //}

        //public ActionResult BOM_Partial(long FitemId, int sizeid, int qty)
        //{
        //    try
        //    {
        //        long costingid = _icosting.GetCostingId(FitemId, sizeid).Result;
        //        ViewShowCosting _cost = new ViewShowCosting();
        //        _cost = _icosting.Get(costingid).Result;
        //        _costingmodel = new CostingModel();
        //        CostingRMModel _costRMmodel;
        //        List<CostingRMModel> _costRMmodelList = new List<CostingRMModel>();
        //        List<ViewCostingRM> icollection = new List<ViewCostingRM>();
        //        icollection = _icosting.GetCostingRM(costingid).Result;
        //        for (int i = 0; i < icollection.Count; i++)
        //        {
        //            _costRMmodel = new CostingRMModel();
        //            _costRMmodel.CAfterWAS = (icollection[i].CAfterWAS * qty);
        //            _costRMmodel.RMCode = icollection[i].Code;
        //            _costRMmodel.Full_Name = icollection[i].Full_Name;
        //            _costRMmodel.Title = icollection[i].Title;
        //            _costRMmodel.Unit = icollection[i].CostUnitSName;
        //            lock (_costRMmodelList)
        //            {
        //                _costRMmodelList.Add(_costRMmodel);
        //            }
        //        }
        //        _costingmodel.CostingRMModel = _costRMmodelList;
        //        return View("_BOM", _costingmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("BOM_Partial " + ex.Message);
        //    }
        //}

        //public ActionResult BOMPrint(long FitemId, int sizeid, int qty)
        //{
        //    try
        //    {
        //        long costingid = _icosting.GetCostingId(FitemId, sizeid).Result;
        //        ReportClass rptH = new ReportClass();
        //        IEnumerable<ViewItemBOM> data = _icosting.GetItemBOMDetails(costingid).Result;
        //        DataTable table = new DataTable();
        //        table.TableName = "ViewItemBOM";
        //        using (var reader = ObjectReader.Create(data))
        //        {
        //            table.Load(reader);
        //        }
        //        for (int i = 0; i < table.Rows.Count; i++)
        //        {
        //            table.Rows[i]["CAfterWAS"] = Convert.ToDouble(table.Rows[i]["CAfterWAS"]) * qty;
        //        }
        //        table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewItemBOM.xml"), XmlWriteMode.WriteSchema);
        //        rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTBOM.rpt");
        //        rptH.Load();
        //        rptH.SetDataSource(table);
        //        Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
        //        return File(stream, "application/pdf");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("BOMPrint " + ex.Message);
        //    }
        //}

        //[HttpGet]
        //public ActionResult OrderBOM()
        //{
        //    try
        //    {
        //        //_costingmodel = new CostingModel();
        //        //_costingmodel.OrderNoList = Helper.ConvertObjectToSelectList(_icosting.GetOrderNoList().Result);
        //        //return View(_costingmodel);
        //        _costingmodel = new CostingModel();
        //        _costingmodel.BuyerList = Helper.ConvertObjectToSelectList(_icosting.GetBuyerList().Result);
        //        _costingmodel.OrderNoList = Helper.FillDropDownList_Empty();
        //        return View(_costingmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("OrderBOM " + ex.Message);
        //    }
        //}

        //public JsonResult GetOrderNoList(long buyerid)
        //{
        //    try
        //    {
        //        return Json(_icosting.GetOrderNoList(buyerid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetOrderNoList " + ex.Message);
        //    }
        //}

        //public ActionResult OrderBOM_Partial(long id)
        //{
        //    try
        //    {
        //        CostingModel _costmodel;
        //        List<ViewOrderBOMSUM> _orderBomsum = new List<ViewOrderBOMSUM>();
        //        _orderBomsum = _icosting.GetOrderBOMSum(id).Result;

        //        List<OrderBOMSUM> listorderbomsum = new List<OrderBOMSUM>();
        //        OrderBOMSUM orderbomsum;

        //        for (int i = 0; i < _orderBomsum.Count; i++)
        //        {
        //            orderbomsum = new OrderBOMSUM();
        //            orderbomsum.RMCode = _orderBomsum[i].RMCode;
        //            orderbomsum.CategoryName = _orderBomsum[i].CategoryName;
        //            orderbomsum.SubCategoryName = _orderBomsum[i].SubCategoryName;
        //            orderbomsum.Full_Name = _orderBomsum[i].Full_Name;
        //            orderbomsum.RequiredQty = _orderBomsum[i].Required;
        //            orderbomsum.CostUnitSName = _orderBomsum[i].CostUnitSName;
        //            orderbomsum.RItemID = _orderBomsum[i].RItemID;
        //            orderbomsum.Title = _orderBomsum[i].Title;
        //            orderbomsum.ReserveQty = _orderBomsum[i].ReserveStock;
        //            orderbomsum.CurrentQty = _orderBomsum[i].CurrentStock - _orderBomsum[i].ReserveStock;
        //            lock (listorderbomsum)
        //            {
        //                listorderbomsum.Add(orderbomsum);
        //            }
        //        }
        //        _costmodel = new CostingModel();
        //        _costmodel.OrderMasterId = id;
        //        _costmodel.OrderBOMSUM = listorderbomsum;
        //        return View("_OrderBOM", _costmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("OrderBOM_Partial " + ex.Message);
        //    }
        //}

        //public ActionResult OrderItemInBOM(CostingSearch obj)
        //{
        //    try
        //    {
        //         List< ViewOrderBOM> _lstViewOrderBOM = _icosting.OrderItemInBOM(obj).Result;
        //        return PartialView("_OrderItemInBOM", _lstViewOrderBOM);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("OrderItemInBOM " + ex.Message);
        //    }
        //}

        //public ActionResult OrderBOMSUMPrint(long id)
        //{
        //    try
        //    {
        //        ReportClass rptH = new ReportClass();
        //        IEnumerable<ViewOrderBOMSUM> data = _icosting.GetOrderBOMSum(id).Result;
        //        DataTable table = new DataTable();
        //        table.TableName = "ViewOrderBOMSUM";
        //        using (var reader = ObjectReader.Create(data))
        //        {
        //            table.Load(reader);
        //        }

        //        table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewOrderBOMSUM.xml"), XmlWriteMode.WriteSchema);
        //        rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTOrderBOMSum.rpt");

        //        rptH.Load();
        //        rptH.SetDataSource(table);
        //        Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
        //        return File(stream, "application/pdf");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("OrderBOMSUMPrint " + ex.Message);
        //    }
        //}

        //public ActionResult GetSupplierRecord(long rmid, double qty, string unit)
        //{
        //    try
        //    {
        //        CostingModel _costmodel;
        //        List<CostingModel> _listcostM = new List<CostingModel>();
        //        List<ViewRMSupplier> listVrmsupp = new List<ViewRMSupplier>();
        //        listVrmsupp = _icosting.GetSupplierRecord(rmid).Result;
        //        for (int i = 0; i < listVrmsupp.Count; i++)
        //        {
        //            _costmodel = new CostingModel();
        //            _costmodel.SupplierName = listVrmsupp[i].SupplierName;
        //            _costmodel.MinDays = listVrmsupp[i].MinDays;
        //            _costmodel.Rate = listVrmsupp[i].Price;
        //            _costmodel.SupplierID = listVrmsupp[i].SupplierId;
        //            _costmodel.RItem_ID = listVrmsupp[i].RItem_Id;
        //            _costmodel.RawMaterial = listVrmsupp[i].Full_Name;
        //            _costmodel.RequiredQty = qty;
        //            _costmodel.Unit = unit;
        //            lock (_listcostM)
        //            {
        //                _listcostM.Add(_costmodel);
        //            }
        //        }
        //        return View("_OrderBOMSuppRec", _listcostM);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetSupplierRecord " + ex.Message);
        //    }
        //}

        //public JsonResult GetPOFromOrderBOM([FromBody]POModel pomodel)
        //{
        //    try
        //    {
        //        List<TempPOChild> listtempPochild = new List<TempPOChild>();
        //        TempPOChild tpochild;
        //        for (int i = 0; i < pomodel.POChildModel.Count; i++)
        //        {
        //            tpochild = new TempPOChild();
        //            tpochild.SNo = pomodel.POChildModel[i].SNo;
        //            tpochild.RItem_Id = pomodel.POChildModel[i].RItem_Id;
        //            tpochild.Qty = pomodel.POChildModel[i].Qty;
        //            tpochild.Rate = pomodel.POChildModel[i].Rate;
        //            tpochild.Amount = pomodel.POChildModel[i].Amount;
        //            tpochild.Unit = pomodel.POChildModel[i].Unit;
        //            tpochild.RDesc = pomodel.POChildModel[i].RDesc;
        //            tpochild.SupplierID = pomodel.POChildModel[i].SupplierId;
        //            lock (listtempPochild)
        //            {
        //                listtempPochild.Add(tpochild);
        //            }
        //        }
        //        string del = _icosting.DeleteTempPOChild().Result;
        //        string result = _icosting.SaveTempPOChild(listtempPochild).Result;
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetPOFromOrderBOM " + ex.Message);
        //    }
        //}

        ////workplan bom
        //public ActionResult WorkPlanBOM()
        //{
        //    try
        //    {
        //        CostingModel _costmodel = new CostingModel();
        //        _costmodel.PlanNoList = Helper.ConvertObjectToSelectList(_icosting.GetPlanNoList().Result);
        //        return View(_costmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("WorkPlanBOM " + ex.Message);
        //    }
        //}

        //public ActionResult GetWorkPlanRMDetails(long planid)
        //{
        //    try
        //    {
        //        List<ViewWorkPlanBOM> listVworkplan = new List<ViewWorkPlanBOM>();
        //        listVworkplan = _icosting.GetWorkPlanRMDetails(planid).Result;
        //        List<OrderBOMSUM> listorderbomsum = new List<OrderBOMSUM>();
        //        OrderBOMSUM orderbomsum;
        //        for (int i = 0; i < listVworkplan.Count; i++)
        //        {
        //            orderbomsum = new OrderBOMSUM();
        //            orderbomsum.RMCode = listVworkplan[i].Code;
        //            orderbomsum.Full_Name = listVworkplan[i].Full_Name;
        //            orderbomsum.RequiredQty = listVworkplan[i].Required;
        //            orderbomsum.CostUnitSName = listVworkplan[i].CostUnitSName;
        //            orderbomsum.RItemID = listVworkplan[i].RItemID;
        //            orderbomsum.Title = listVworkplan[i].Title;
        //            lock (listorderbomsum)
        //            {
        //                listorderbomsum.Add(orderbomsum);
        //            }
        //        }
        //        CostingModel _costmodel = new CostingModel();
        //        _costmodel.OrderBOMSUM = listorderbomsum;
        //        return PartialView("_WorkPlanBOM", _costmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetWorkPlanRMDetails " + ex.Message);
        //    }
        //}

        //public JsonResult RefreshWorkplan() 
        //{
        //    try
        //    {
        //        return Json(_icosting.GetPlanNoList().Result); 
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("RefreshWorkplan " + ex.Message); 
        //    }
        //}

        //Reserve Stock
        //[HttpGet]
        //public ActionResult GetReserveStock(double RequiredQty, double StockQty, long RitemId, long OrderId)
        //{
        //    try
        //    {
        //        CostingModel _costingmodel = new CostingModel();
        //        _costingmodel.RequiredQty = RequiredQty;
        //        _costingmodel.StockQty = StockQty;
        //        _costingmodel.RitemId = RitemId;
        //        _costingmodel.OrderId = OrderId;
        //        return PartialView("_ReserveStock", _costingmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetReserveStock " + ex.Message);
        //    }
        //}

        //[HttpPost]
        //public JsonResult SaveReserveStock([FromBody]CostingModel _costingmodel)
        //{
        //    try
        //    {
        //        ReserveStockMaster _reserveMaster = new ReserveStockMaster();
        //        _reserveMaster.ReserveId = _icosting.GetNewReserveStockId().Result;
        //        _reserveMaster.ReserveNo = "-";
        //        _reserveMaster.ReserveDate = DateTime.Now.Date;
        //        _reserveMaster.ReserveQty = _costingmodel.ReserveQty;
        //        _reserveMaster.SupplierId = _costingmodel.SupplierId;
        //        _reserveMaster.RitemId = _costingmodel.RitemId;
        //        _reserveMaster.FitemId = _costingmodel.FitemId;
        //        _reserveMaster.OrderId = _costingmodel.OrderId;
        //        _reserveMaster.ReserveStatus = _costingmodel.ReserveStatus;
        //        _reserveMaster.SessionYear = Helper.Create_Session();
        //        _reserveMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
        //        string result = _icosting.PostReserveStock(_reserveMaster).Result;
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("SaveReserveStock " + ex.Message);
        //    }
        //}

        //public ActionResult ReserveReportList()
        //{
        //    try
        //    {
        //        return View();
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("ReserveReportList " + ex.Message);
        //    }
        //}

        //public ActionResult ReserveReportList_Partial(string search)
        //{
        //    try
        //    {
        //        return PartialView("_ReserveReportList", _icosting.GetReserveReportList(search).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("ReserveReportList_Partial " + ex.Message);
        //    }
        //}

        //public JsonResult PutReserveStatus(long reserveid)
        //{
        //    try
        //    {
        //        return Json(_icosting.PutReserveStatus(reserveid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("PutReserveStatus " + ex.Message);
        //    }
        //}

        public ActionResult CostPrint(int id)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                List<ViewCostingRMPrint> data = _icosting.GetCostForPrint(id).Result;
                //IEnumerable<ViewCostingRMPrint> data = _icosting.GetCostForPrint(id).Result;
                IEnumerable<ViewCostingEL> data_element = _icosting.GetCostingEL(id).Result;
                IEnumerable<ViewCostingCurrencyEdit> data_child = _icosting.GetCostCurrEdit(id).Result;
                IEnumerable<ViewCostingSizeRM> data_sizerm = _icosting.GetViewCostingSizeRM(id, data.FirstOrDefault().SizeId).Result;

                ViewCostingRMPrint _obj = new ViewCostingRMPrint();
                foreach (var child in data_sizerm)
                {
                    _obj = new ViewCostingRMPrint();
                    _obj.CompGroupName = "Size Wise RM";
                    _obj.SubCategoryID = child.SubCategoryID;
                    _obj.SubCategoryName = child.SubCategoryName;
                    _obj.RItemID = child.RItemID;
                    _obj.CostingRMID = child.RItemID;
                    _obj.Code = child.Code;
                    _obj.Full_Name = child.Full_Name;
                    _obj.Name = child.Name;
                    _obj.RMQty = child.RMQty;
                    _obj.CostUnitSName = child.USName;
                    _obj.RMPrice = child.RMPrice;
                    _obj.CWAS = child.CWAS;
                    _obj.CAfterWAS = child.CAfterWAS;
                    _obj.RMCAmount = child.RMCAmount;

                    _obj.ProductCode = data.FirstOrDefault().ProductCode;
                    _obj.ProductName = data.FirstOrDefault().ProductName;
                    _obj.CLName = data.FirstOrDefault().CLName;
                    _obj.SizeName = data.FirstOrDefault().SizeName;

                    _obj.RMTotal = data.FirstOrDefault().RMTotal;
                    _obj.ElementTotal = data.FirstOrDefault().ElementTotal;
                    _obj.Forwording = data.FirstOrDefault().Forwording;
                    _obj.Freight = data.FirstOrDefault().Freight;
                    _obj.GrandTotal = data.FirstOrDefault().GrandTotal;

                    _obj.OHPer = data.FirstOrDefault().OHPer;
                    _obj.OHPerAmt = data.FirstOrDefault().OHPerAmt;
                    _obj.OHAmt = data.FirstOrDefault().OHAmt;

                    _obj.ProfitPer = data.FirstOrDefault().ProfitPer;
                    _obj.ProfitPerAmt = data.FirstOrDefault().ProfitPerAmt;
                    _obj.ProfitAmt = data.FirstOrDefault().ProfitAmt;

                    _obj.ComPer = data.FirstOrDefault().ComPer;
                    _obj.ComPerAmt = data.FirstOrDefault().ComPerAmt;
                    _obj.ComAmt = data.FirstOrDefault().ComAmt;

                    _obj.SEAFreight = data.FirstOrDefault().SEAFreight;
                    _obj.AIRFreight = data.FirstOrDefault().AIRFreight;

                    _obj.CostingPrice = data.FirstOrDefault().CostingPrice;
                    _obj.Coments = data.FirstOrDefault().Coments;

                    _obj.PriceInUSD = data.FirstOrDefault().PriceInUSD;
                    _obj.USDConversionRate = data.FirstOrDefault().USDConversionRate;

                    data.Add(_obj);
                    //data.ToList().Add(_obj);
                }

                DataTable table = new DataTable();
                DataTable table_element = new DataTable();
                DataTable table_child = new DataTable();
                //DataTable table_sizerm = new DataTable();

                table.TableName = "ViewCostingRMPrint";
                table_element.TableName = "ViewCostingEL";
                table_child.TableName = "ViewCostingCurrencyEdit";
                /*                table_sizerm.TableName = "ViewCostingSizeRM"*/
                ;

                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                using (var readerelement = ObjectReader.Create(data_element))
                {
                    table_element.Load(readerelement);
                }
                using (var readerchild = ObjectReader.Create(data_child))
                {
                    table_child.Load(readerchild);
                }

                //using (var sizerm = ObjectReader.Create(data_sizerm))
                //{
                //    table_sizerm.Load(sizerm);
                //}

                //Product Photo;
                //Image im;
                string photopath = "";
                table.Columns.Add("ProductPhoto", Type.GetType("System.Byte[]"));
                photopath = table.Rows[0]["ProductPhotoPath"].ToString();
                var webRootInfo = _env.WebRootPath;
                var file = Path.Combine(webRootInfo, photopath);
                if (System.IO.File.Exists(file))
                {
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        FileInfo fInfo = new FileInfo(file);
                        long numBytes = fInfo.Length;
                        FileStream fStream = new FileStream(file, FileMode.Open, FileAccess.Read);
                        BinaryReader br = new BinaryReader(fStream);
                        table.Rows[i]["ProductPhoto"] = br.ReadBytes((int)numBytes);
                    }
                }
                else
                {
                    table.Rows[0]["ProductPhoto"] = null;
                }
                //

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingRMPrint.xml"), XmlWriteMode.WriteSchema);
                table_element.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingEL.xml"), XmlWriteMode.WriteSchema);
                table_child.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingCurrencyEdit.xml"), XmlWriteMode.WriteSchema);
                //table_sizerm.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingSizeRM.xml"), XmlWriteMode.WriteSchema);

                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/CostSheet.rpt");
                rptH.Load();
                rptH.SetDataSource(table);
                //rptH.Subreports["CostingSizeRM"].SetDataSource(table_sizerm);
                rptH.Subreports["CostingElement"].SetDataSource(table_element);
                rptH.Subreports["CurrencyReport"].SetDataSource(table_child);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("CostPrint " + ex.Message);
            }
        }

        public ActionResult CostSheetRM(int id)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                List<ViewCostingRMPrint> data = _icosting.GetCostForPrint(id).Result;
                //IEnumerable<ViewCostingRMPrint> data = _icosting.GetCostForPrint(id).Result;
                IEnumerable<ViewCostingEL> data_element = _icosting.GetCostingEL(id).Result;
                IEnumerable<ViewCostingCurrencyEdit> data_child = _icosting.GetCostCurrEdit(id).Result;
                IEnumerable<ViewCostingSizeRM> data_sizerm = _icosting.GetViewCostingSizeRM(id, data.FirstOrDefault().SizeId).Result;

                ViewCostingRMPrint _obj = new ViewCostingRMPrint();
                foreach (var child in data_sizerm)
                {
                    _obj = new ViewCostingRMPrint();
                    _obj.CompGroupName = "Size Wise RM";
                    _obj.SubCategoryID = child.SubCategoryID;
                    _obj.SubCategoryName = child.SubCategoryName;
                    _obj.RItemID = child.RItemID;
                    _obj.CostingRMID = child.RItemID;
                    _obj.Code = child.Code;
                    _obj.Full_Name = child.Full_Name;
                    _obj.Name = child.Name;
                    _obj.RMQty = child.RMQty;
                    _obj.CostUnitSName = child.USName;
                    _obj.RMPrice = child.RMPrice;
                    _obj.CWAS = child.CWAS;
                    _obj.CAfterWAS = child.CAfterWAS;
                    _obj.RMCAmount = child.RMCAmount;

                    _obj.ProductCode = data.FirstOrDefault().ProductCode;
                    _obj.ProductName = data.FirstOrDefault().ProductName;
                    _obj.CLName = data.FirstOrDefault().CLName;
                    _obj.SizeName = data.FirstOrDefault().SizeName;

                    _obj.RMTotal = data.FirstOrDefault().RMTotal;
                    _obj.ElementTotal = data.FirstOrDefault().ElementTotal;
                    _obj.Forwording = data.FirstOrDefault().Forwording;
                    _obj.Freight = data.FirstOrDefault().Freight;
                    _obj.GrandTotal = data.FirstOrDefault().GrandTotal;

                    _obj.OHPer = data.FirstOrDefault().OHPer;
                    _obj.OHPerAmt = data.FirstOrDefault().OHPerAmt;
                    _obj.OHAmt = data.FirstOrDefault().OHAmt;

                    _obj.ProfitPer = data.FirstOrDefault().ProfitPer;
                    _obj.ProfitPerAmt = data.FirstOrDefault().ProfitPerAmt;
                    _obj.ProfitAmt = data.FirstOrDefault().ProfitAmt;

                    _obj.ComPer = data.FirstOrDefault().ComPer;
                    _obj.ComPerAmt = data.FirstOrDefault().ComPerAmt;
                    _obj.ComAmt = data.FirstOrDefault().ComAmt;

                    _obj.SEAFreight = data.FirstOrDefault().SEAFreight;
                    _obj.AIRFreight = data.FirstOrDefault().AIRFreight;

                    _obj.CostingPrice = data.FirstOrDefault().CostingPrice;
                    _obj.Coments = data.FirstOrDefault().Coments;

                    _obj.PriceInUSD = data.FirstOrDefault().PriceInUSD;
                    _obj.USDConversionRate = data.FirstOrDefault().USDConversionRate;

                    data.Add(_obj);
                    //data.ToList().Add(_obj);
                }

                DataTable table = new DataTable();
                DataTable table_element = new DataTable();
                DataTable table_child = new DataTable();
                //DataTable table_sizerm = new DataTable();

                table.TableName = "ViewCostingRMPrint";
                table_element.TableName = "ViewCostingEL";
                table_child.TableName = "ViewCostingCurrencyEdit";
                /*                table_sizerm.TableName = "ViewCostingSizeRM"*/
                ;

                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                using (var readerelement = ObjectReader.Create(data_element))
                {
                    table_element.Load(readerelement);
                }
                using (var readerchild = ObjectReader.Create(data_child))
                {
                    table_child.Load(readerchild);
                }

                //using (var sizerm = ObjectReader.Create(data_sizerm))
                //{
                //    table_sizerm.Load(sizerm);
                //}

                //Product Photo;
                //Image im;
                string photopath = "";
                table.Columns.Add("ProductPhoto", Type.GetType("System.Byte[]"));
                photopath = table.Rows[0]["ProductPhotoPath"].ToString();
                var webRootInfo = _env.WebRootPath;
                var file = Path.Combine(webRootInfo, photopath);
                if (System.IO.File.Exists(file))
                {
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        FileInfo fInfo = new FileInfo(file);
                        long numBytes = fInfo.Length;
                        FileStream fStream = new FileStream(file, FileMode.Open, FileAccess.Read);
                        BinaryReader br = new BinaryReader(fStream);
                        table.Rows[i]["ProductPhoto"] = br.ReadBytes((int)numBytes);
                    }
                }
                else
                {
                    table.Rows[0]["ProductPhoto"] = null;
                }
                //

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingRMPrint.xml"), XmlWriteMode.WriteSchema);
                table_element.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingEL.xml"), XmlWriteMode.WriteSchema);
                table_child.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingCurrencyEdit.xml"), XmlWriteMode.WriteSchema);
                //table_sizerm.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewCostingSizeRM.xml"), XmlWriteMode.WriteSchema);

                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/CostSheetRM.rpt");
                rptH.Load();
                rptH.SetDataSource(table);
                //rptH.Subreports["CostingSizeRM"].SetDataSource(table_sizerm);
                rptH.Subreports["CostingElement"].SetDataSource(table_element);
                rptH.Subreports["CurrencyReport"].SetDataSource(table_child);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("CostPrint " + ex.Message);
            }
        }
        public ActionResult CostingPandingReport()
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.BuyerList = Helper.ConvertObjectToSelectList(_icosting.GetBuyerList().Result);
                _costingmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetProCategoryList().Result);
                _costingmodel.ProductSubCategoryList = Helper.FillDropDownList_Empty();
                _costingmodel.CreationDate = DateTime.Now.Date;
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("CostingPandingReport " + ex.Message);
            }
        }

        //public ActionResult CostingPandingReport_Partial(CostingSearch CS)
        //{
        //    try
        //    {
        //        try
        //        {
        //            var data = _icosting.CostingPendingReport(CS).Result;
        //            return PartialView("_CostingPandingReport", data);
        //        }
        //        catch (Exception ex)
        //        {
        //            return Json("CostingPandingReport_Partial " + ex.Message);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(" " + ex.Message);
        //    }
        //}
        [HttpPost]
        public ActionResult LoadDataCostingPanding(CostingSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _icosting.LoadDataCostingPanding(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("WorkPlanList_Partial " + ex.Message);
            }
        }

        public ActionResult CostingPanding_Report(long id)
        {
            try
            {
                ViewCostingPendingReport CostingPanding = new ViewCostingPendingReport();
                CostingPanding = _icosting.GetCostingPending(id).Result;
                CostingModel _CModel = new CostingModel();
                _CModel.PhotoPath = CostingPanding.PhotoPath;
                _CModel.ProductCategoryName = CostingPanding.ProductCategoryName;
                _CModel.ProductSubCategoryName = CostingPanding.ProductSubCategoryName;
                _CModel.Code = CostingPanding.Code;
                return View(_CModel);
            }
            catch (Exception ex)
            {
                return Json("CostingPanding_Report " + ex.Message);
            }
        }

        public JsonResult GetSizeForCasting(long fitemid)
        {
            try
            {
                return Json(_icosting.GetSizeForCasting(fitemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSizeForCasting " + ex.Message);
            }
        }

        public JsonResult GetSizeForCopy(long fitemid)
        {
            try
            {
                return Json(_icosting.GetSizeForCopy(fitemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSizeForCopy " + ex.Message);
            }
        }

        public JsonResult GetSizeForAnlysis(long fitemid)
        {
            try
            {
                return Json(_icosting.GetSizeForAnlysis(fitemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSizeForAnlysis " + ex.Message);
            }
        }

        [HttpPost, ActionName("CostingCopy")]
        public JsonResult CostingCopy([FromBody] CostingModel CM)
        {
            try
            {               
                CostingMaster _costingmaster = new CostingMaster();
                long CostingID = _icosting.GetCostingId(CM.FitemId, CM.SizeId, CM.ColorId).Result;

                ViewShowCosting vshowCosting = new ViewShowCosting();
                vshowCosting = _icosting.Get(CostingID).Result;

                _costingmaster.CostingID = _icosting.GetNewCostingID().Result;

                _costingmaster.FitemID = CM.CopyFitemID;
                _costingmaster.SizeId = CM.CopySizeId;
                _costingmaster.CLID = 0;

                _costingmaster.RMTotal = vshowCosting.RMTotal;
                _costingmaster.ElementTotal = vshowCosting.ElementTotal;
                _costingmaster.Forwording = 0;
                _costingmaster.Freight = 0;
                _costingmaster.Packing = 0;
                _costingmaster.Labour = 0;
                _costingmaster.GrandTotal = vshowCosting.GrandTotal;
                _costingmaster.OHPer = vshowCosting.OHPer;
                _costingmaster.OHPerAmt = vshowCosting.OHPerAmt;
                _costingmaster.OHAmt = vshowCosting.OHAmt;
                _costingmaster.ProfitPer = vshowCosting.ProfitPer;
                _costingmaster.ProfitPerAmt = vshowCosting.ProfitPerAmt;
                _costingmaster.ProfitAmt = vshowCosting.ProfitAmt;
                _costingmaster.ComPer = vshowCosting.ComPer;
                _costingmaster.ComPerAmt = vshowCosting.ComPerAmt;
                _costingmaster.ComAmt = vshowCosting.ComAmt;
                _costingmaster.CostingPrice = vshowCosting.CostingPrice;
                _costingmaster.Freight = vshowCosting.Freight;
                _costingmaster.SEAFreight = 0;
                _costingmaster.AIRFreight = 0;
                _costingmaster.CostingAfterLabour = 0;
                _costingmaster.CostingAfterTaxes = 0;
                _costingmaster.ManDays = 0;
                _costingmaster.Sessionyear = Helper.Create_Session();
                _costingmaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _costingmaster.Remark = "-";

                _costingmaster.FormType = vshowCosting.FormType;
                _costingmaster.CreationDate = DateTime.Now.Date;
                _costingmaster.IdentifiedBy = 0;
                _costingmaster.BomRMTotal = 0;//CostingOBJ.BomRMTotal;
                _costingmaster.BomGrandTotal = 0;//CostingOBJ.BOMGrandTotal;
                _costingmaster.BOMOHPerAmt = 0;
                _costingmaster.BomOHAmt = 0;//CostingOBJ.BomOHAmt;
                _costingmaster.BOMProfitPerAmt = 0;
                _costingmaster.BomProfitAmt = 0;// CostingOBJ.BomProfitAmt;
                _costingmaster.BOMComPerAmt = 0;
                _costingmaster.BomComAmt = 0;// CostingOBJ.BomComAmt;
                _costingmaster.BomCostingPrice = 0;// CostingOBJ.BomCostingPrice;
                _costingmaster.BomAfterLabour = 0;
                _costingmaster.BomAfterTax = 0;
                _costingmaster.HighPer = 0;
                _costingmaster.MedPer = 0;
                _costingmaster.Lowper = 0;
                _costingmaster.Increaseper = 0;
                _costingmaster.FinishInHouse = "-";
                _costingmaster.Coments = "-";
                _costingmaster.UpdationDate = vshowCosting.UpdationDate;

                _costingmaster.MatReviewedStatus = 0;
                _costingmaster.MatReviewedDate = DateTime.Now.Date;
                _costingmaster.MatReviewedUserId = 0;

                CostingRMComponent _costingrmcomponent;
                List<CostingRMComponent> icollectionRMcomponent = new List<CostingRMComponent>();
                long CostingRMComponentID = _icosting.GetNewCostingRMComponentID().Result;

                List<ViewCostingRMComponent> ivcollectionRMC = new List<ViewCostingRMComponent>();
                ivcollectionRMC = _icosting.GetCostingRMComponent(CostingID).Result;

                for (int i = 0; i < ivcollectionRMC.Count; i++)
                {
                    _costingrmcomponent = new CostingRMComponent();
                    _costingrmcomponent.CostingRMComponentID = CostingRMComponentID;
                    _costingrmcomponent.CostingID = _costingmaster.CostingID;
                    //_costingrmcomponent.CostingRMID = CostingOBJ.CostingRMComponentModel[i].CostingRMID;
                    _costingrmcomponent.RitemId = ivcollectionRMC[i].RitemId;
                    _costingrmcomponent.CompID = ivcollectionRMC[i].CompID;
                    _costingrmcomponent.CompGroupId = ivcollectionRMC[i].CompGroupId;
                    _costingrmcomponent.Length = ivcollectionRMC[i].Length;
                    _costingrmcomponent.Breadth = ivcollectionRMC[i].Breadth;
                    _costingrmcomponent.Height = ivcollectionRMC[i].Height;
                    _costingrmcomponent.CompQty = ivcollectionRMC[i].CompQty;
                    _costingrmcomponent.Area = ivcollectionRMC[i].Area;
                    _costingrmcomponent.SerialNo = ivcollectionRMC[i].SerialNo;
                    _costingrmcomponent.Remark = ivcollectionRMC[i].Remark;
                    _costingrmcomponent.Photo = ivcollectionRMC[i].Photo;
                    _costingrmcomponent.CompGroupId = ivcollectionRMC[i].CompGroupId;
                    _costingrmcomponent.RMQty = ivcollectionRMC[i].RMQty;

                    _costingrmcomponent.SupplierId = ivcollectionRMC[i].SupplierId;

                    lock (icollectionRMcomponent)
                    {
                        icollectionRMcomponent.Add(_costingrmcomponent);
                    }
                    CostingRMComponentID++;
                }
                _costingmaster.CostingRMComponent = icollectionRMcomponent;

                CostingRM _costingrm;
                List<CostingRM> icollection = new List<CostingRM>();
                List<ViewCostingRM> ivcollection = new List<ViewCostingRM>();
                ivcollection = _icosting.GetCostingRM(CostingID).Result;

                long CostingRMID = _icosting.GetNewCostingRMID().Result;
                for (int i = 0; i < ivcollection.Count; i++)
                {
                    _costingrm = new CostingRM();
                    _costingrm.CostingRMID = CostingRMID;
                    _costingrm.CostingID = _costingmaster.CostingID;
                    _costingrm.RItemID = ivcollection[i].RItemID;
                    _costingrm.RMQty = ivcollection[i].RMQty;

                    _costingrm.Remark = ivcollection[i].Remark;
                    _costingrm.CWAS = ivcollection[i].CWAS;
                    _costingrm.CAfterWAS = ivcollection[i].CAfterWAS;
                    _costingrm.RMPrice = ivcollection[i].RMPrice;
                    _costingrm.RMCAmount = ivcollection[i].RMCAmount;
                    _costingrm.BOMWAS = ivcollection[i].BOMWAS;
                    _costingrm.BOMAfterWas = ivcollection[i].BOMAfterWas;
                    _costingrm.RMBAmount = ivcollection[i].RMBAmount;
                    _costingrm.SerialNo = i + 1;
                    _costingrm.IsComponent = ivcollection[i].IsComponent;
                    _costingrm.SupplierId = ivcollection[i].SupplierId;
                    lock (icollection)
                    {
                        icollection.Add(_costingrm);
                    }
                    CostingRMID++;
                }
                _costingmaster.CostingRM = icollection;


                CostingEl _costingel;
                List<CostingEl> icollectionEl = new List<CostingEl>();

                List<ViewCostingEL> ivcollection_el = new List<ViewCostingEL>();
                ivcollection_el = _icosting.GetCostingEL(CostingID).Result;

                if (ivcollection_el.Count > 0)
                {
                    long CostingElID = _icosting.GetNewCostingElID().Result;
                    for (int i = 0; i < ivcollection_el.Count; i++)
                    {
                        _costingel = new CostingEl();
                        _costingel.CostingElID = CostingElID;
                        _costingel.CostingID = _costingmaster.CostingID;
                        _costingel.CostingElementID = ivcollection_el[i].CostingElementID;
                        _costingel.Percent = ivcollection_el[i].Percent;
                        _costingel.ElementAmount = ivcollection_el[i].ElementAmount;
                        _costingel.SerialNo = i + 1;
                        lock (icollectionEl)
                        {
                            icollectionEl.Add(_costingel);
                        }
                        CostingElID++;
                    }
                    _costingmaster.CostingEl = icollectionEl;
                }


                #region CostingSizeRM
                CostingSizeRM _oCostingSizeRM;
                List<CostingSizeRM> _listCostingSizeRM = new List<CostingSizeRM>();

                List<ViewCostingSizeRM> _ViewlistCostingSizeRM = new List<ViewCostingSizeRM>();
                _ViewlistCostingSizeRM = _icosting.GetViewCostingSizeRM(CostingID).Result;

                List<ProductMultipleSize> _listProductMultipleSize = new List<ProductMultipleSize>();
                _listProductMultipleSize = _icosting.GetProductMultipleSize(_costingmaster.FitemID).Result;
                long CostingSizeRMId = 0;
                for (int i = 0; i < _ViewlistCostingSizeRM.Count; i++)
                {
                    foreach (var onesize in _listProductMultipleSize)
                    {
                        if (onesize.SizeId == _ViewlistCostingSizeRM[i].SizeId)
                        {
                            _oCostingSizeRM = new CostingSizeRM();
                            _oCostingSizeRM.CostingSizeRMId = CostingSizeRMId;
                            _oCostingSizeRM.CostingID = CostingID;
                            _oCostingSizeRM.FitemId = _costingmaster.FitemID;
                            _oCostingSizeRM.SizeId = _ViewlistCostingSizeRM[i].SizeId;
                            _oCostingSizeRM.RItemID = _ViewlistCostingSizeRM[i].RItemID;
                            _oCostingSizeRM.RMQty = _ViewlistCostingSizeRM[i].RMQty;

                            _oCostingSizeRM.CompGroupId = _ViewlistCostingSizeRM[i].CompGroupId;
                            _oCostingSizeRM.CompID = _ViewlistCostingSizeRM[i].CompID;
                            _oCostingSizeRM.CompQty = _ViewlistCostingSizeRM[i].CompQty;

                            _oCostingSizeRM.Remark = _ViewlistCostingSizeRM[i].Remark;
                            _oCostingSizeRM.SupplierId = _ViewlistCostingSizeRM[i].SupplierId;
                            _oCostingSizeRM.SerialNo = i + 1;

                            _oCostingSizeRM.CWAS = 0;
                            _oCostingSizeRM.CAfterWAS = 0;
                            _oCostingSizeRM.RMPrice = 0;
                            _oCostingSizeRM.RMCAmount = 0;
                            _oCostingSizeRM.BOMWAS = 0;
                            _oCostingSizeRM.BOMAfterWas = 0;
                            _oCostingSizeRM.RMBAmount = 0;
                            _oCostingSizeRM.IsComponent = 0;

                            _oCostingSizeRM.ProcessID = _ViewlistCostingSizeRM[i].ProcessID;

                            lock (_listCostingSizeRM)
                            {
                                _listCostingSizeRM.Add(_oCostingSizeRM);
                            }
                        }
                    }
                }
                _costingmaster.CostingSizeRM = _listCostingSizeRM;
                #endregion

                string result = _icosting.Post(_costingmaster).Result;
                ModelState.Clear();
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("CostingCopy " + ex.Message);
            }
        }



        public JsonResult GetSupplier(long ritemid)
        {
            try
            {
                return Json(_icosting.GetSupplier(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSupplier " + ex.Message);
            }
        }

        public ActionResult UploadCompPhoto(long id)
        {
            try
            {
                List<ViewCostingRMPrint> data = _icosting.GetCostForPrint(id).Result;
                return View(data);
            }
            catch (Exception ex)
            {
                return Json("MatPrint " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadCompPhoto(CostingRMComponent obj, IFormFile file)
        {
            string filename = file.FileName;

            var Directory = Path.Combine(_env.WebRootPath, "uploads/componentphotos/" + obj.CostingID);
            if (!System.IO.Directory.Exists(Directory))
            {
                System.IO.Directory.CreateDirectory(Directory);
            }

            var FileLocation = Path.Combine("uploads/componentphotos/" + obj.CostingID, filename);
            var UploadPath = Path.Combine(Directory, filename);
            using (var fileStream = new FileStream(UploadPath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            obj.Photo = FileLocation;
            string result = _icosting.PutCompPhoto(obj).Result;
            return Json("Upload");

            //return RedirectToAction("UploadCompPhoto", "Costing", new RouteValueDictionary(new { id = obj.CostingID }));
        }

        //public JsonResult GetProductListOfCategory(int masterbelongto)
        //{
        //    try
        //    {
        //        return Json(_icosting.GetProductListOfCategory(masterbelongto).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetProductList " + ex.Message);
        //    }
        //}

        #region New Costing  

        [HttpGet]
        public ActionResult NewMaterial()
        {
            try
            {
                _costingmodel = new CostingModel();
                //_costingmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetProCategoryList().Result);
                // _costingmodel.PartyList = Helper.ConvertObjectToSelectList(_icosting.GetBuyerCodeList().Result);
                //_costingmodel.ProductSubCategoryList = Helper.FillDropDownList_Empty();
                _costingmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_icosting.GetProductList(0).Result);
                _costingmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetRMCategoryList().Result);
                _costingmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                //_costingmodel.RMList = Helper.FillDropDownList_Empty();
                _costingmodel.RMList = Helper.ConvertObjectToSelectList(_icosting.GetRMList().Result);

                _costingmodel.SizeList = Helper.FillDropDownList_Empty();
                _costingmodel.ColorList = Helper.FillDropDownList_Empty();
                //  _costingmodel.CompGroupList = Helper.ConvertObjectToSelectList(_icosting.GetCompGroupList().Result);
                //_costingmodel.ComponentList = Helper.ConvertObjectToSelectList(_icosting.GetComponentList().Result);
                // _costingmodel.ComponentList = Helper.FillDropDownList_Empty();

                // _costingmodel.SupplierList = Helper.FillDropDownList_Empty();

                _costingmodel.EditMode = 0;
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("NewMaterial " + ex.Message);
            }
        }

        public ActionResult EditNewMaterial(long FitemId, int sizeid, int FormType, int colorid)
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetRMCategoryList().Result);
                _costingmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _costingmodel.RMList = Helper.FillDropDownList_Empty();
                //_costingmodel.RMList = Helper.ConvertObjectToSelectList(_icosting.GetRMList().Result);

                _costingmodel.ColorList = Helper.ConvertObjectToSelectList(_icosting.GetColorList().Result);
                _costingmodel.RMListForChild = Helper.FillDropDownList_Empty();

                _costingmodel.SizeList = Helper.FillDropDownList_Empty();
                // _costingmodel.CompGroupList = Helper.ConvertObjectToSelectList(_icosting.GetCompGroupList().Result);
                //_costingmodel.ComponentList = Helper.ConvertObjectToSelectList(_icosting.GetComponentList().Result);
                // _costingmodel.ComponentList = Helper.FillDropDownList_Empty();
                //_costingmodel.SupplierList = Helper.FillDropDownList_Empty();

                //_costingmodel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);

                long id = _icosting.GetCostingId(FitemId, sizeid, colorid).Result;
                if (id > 0) { _costingmodel.EditMode = 1; }
                else { _costingmodel.EditMode = 0; }

                ViewShowCosting _cost = new ViewShowCosting();
                _cost = _icosting.Get(id).Result;
                if (_cost != null)
                {
                    _costingmodel.CostingID = _cost.CostingID;
                    _costingmodel.RMTotal = _cost.RMTotal; //rmcamounttotal;  //CostingOBJ.RMTotal;
                    _costingmodel.FormType = _cost.FormType;
                    _costingmodel.BomRMTotal = _cost.BomRMTotal; // rmbamounttotal; //CostingOBJ.BomRMTotal;
                                                                 //_costingmodel.SizeId = _cost.SizeId;
                    _costingmodel.PriceInUSD = _cost.PriceInUSD;
                    _costingmodel.USDConversionRate = _cost.USDConversionRate;
                }

                CostingRMComponentModel _costRMCompmodel;
                List<CostingRMComponentModel> _costRMCompmodelList = new List<CostingRMComponentModel>();

                List<ViewCostingRMComponent> icollection = new List<ViewCostingRMComponent>();
                icollection = _icosting.GetCostingRMComponent(id).Result;
                List<ViewCostingRM> ivcollection = new List<ViewCostingRM>();
                ivcollection = _icosting.GetCostingRM(id).Result;
                for (int i = 0; i < ivcollection.Count; i++)
                {
                    _costRMCompmodel = new CostingRMComponentModel();
                    //_costRMCompmodel.CostingRMComponentID = ivcollection[i].CostingRMComponentID;
                    _costRMCompmodel.CostingID = id;

                    _costRMCompmodel.CategoryID = ivcollection[i].CategoryID;
                    //_costRMCompmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetRMCategoryList().Result);

                    _costRMCompmodel.SubCategoryID = ivcollection[i].SubCategoryID;
                    _costRMCompmodel.RMSubCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetRMSubCategoryList(ivcollection[i].CategoryID).Result);

                    _costRMCompmodel.RitemId = ivcollection[i].RItemID;
                    _costRMCompmodel.RMList = Helper.ConvertObjectToSelectList(_icosting.GetRMList(ivcollection[i].SubCategoryID).Result);

                    //_costRMCompmodel.CompQty = icollection[i].CompQty;
                    //_costRMCompmodel.SerialNo = ivcollection[i].SerialNo;

                    //_costRMCompmodel.Remark = ivcollection[i].Remark;
                    //_costRMCompmodel.Photo = icollection[i].Photo;
                    _costRMCompmodel.RMQty = ivcollection[i].RMQty;

                    _costRMCompmodel.Remark = ivcollection[i].Remark;
                    //_costRMCompmodel.RMSubCategory = icollection[i].SubCategoryName;
                    _costRMCompmodel.Name = ivcollection[i].Name;
                    _costRMCompmodel.CostUnitSName = ivcollection[i].CostUnitSName;

                    // _costRMCompmodel.CompGroupId = icollection[i].CompGroupId;

                    //   _costRMCompmodel.CompID = icollection[i].CompID;
                    //  _costRMCompmodel.ComponentList = Helper.ConvertObjectToSelectList(_icosting.GetComponentList(icollection[i].CompGroupId).Result);

                    // _costRMCompmodel.SupplierId = icollection[i].SupplierId;
                    // _costRMCompmodel.SupplierList = Helper.ConvertObjectToSelectList(_icosting.GetSupplier(icollection[i].RitemId).Result);

                    // _costRMCompmodel.ProcessID = icollection[i].ProcessID;
                    // _costRMCompmodel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);

                    _costRMCompmodel.CWAS = ivcollection[i].CWAS;
                    _costRMCompmodel.BOMWAS = ivcollection[i].BOMWAS;
                    _costRMCompmodel.RMPrice = ivcollection[i].RMPrice;
                    _costRMCompmodel.IsComponent = 0;

                    _costRMCompmodel.RMCategory = ivcollection[i].CategoryName;
                    _costRMCompmodel.RMSubCategory = ivcollection[i].SubCategoryName;
                    //_costRMCompmodel.CAfterWAS = icollection[i].CAfterWAS;
                    lock (_costRMCompmodelList)
                    {
                        _costRMCompmodelList.Add(_costRMCompmodel);
                    }
                }
                _costingmodel.CostingRMComponentModel = _costRMCompmodelList;

                return PartialView("_NewMaterial", _costingmodel);
            }
            catch (Exception ex)
            {
                return Json("EditNewMaterial " + ex.Message);
            }
        }

        public ActionResult EditNewMaterialSizeRM(long FitemId, int sizeid, int FormType, int colorid)
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.RMList = Helper.ConvertObjectToSelectList(_icosting.GetRMList().Result);
                _costingmodel.SizeListOfProduct = Helper.ConvertObjectToSelectList(_icosting.GetSizeForAnlysis(FitemId).Result);
                // _costingmodel.CompGroupList = Helper.ConvertObjectToSelectList(_icosting.GetCompGroupList().Result);
                //  _costingmodel.SupplierList = Helper.FillDropDownList_Empty();
                //  _costingmodel.ComponentList = Helper.FillDropDownList_Empty();

                //  _costingmodel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);

                long id = _icosting.GetCostingId(FitemId, sizeid, colorid).Result;

                CostingSizeRMModel _oCostingSizeRMModel;
                List<CostingSizeRMModel> _listCostingSizeRMModel = new List<CostingSizeRMModel>();

                List<ViewCostingSizeRM> _listCostingSizeRM = new List<ViewCostingSizeRM>();
                _listCostingSizeRM = _icosting.GetViewCostingSizeRM(id).Result;

                for (int i = 0; i < _listCostingSizeRM.Count; i++)
                {
                    _oCostingSizeRMModel = new CostingSizeRMModel();
                    _oCostingSizeRMModel.SizeId = _listCostingSizeRM[i].SizeId;
                    _oCostingSizeRMModel.RItemID = _listCostingSizeRM[i].RItemID;
                    _oCostingSizeRMModel.RMQty = _listCostingSizeRM[i].RMQty;
                    // _oCostingSizeRMModel.SupplierId = _listCostingSizeRM[i].SupplierId;
                    _oCostingSizeRMModel.Remark = _listCostingSizeRM[i].Remark;
                    _oCostingSizeRMModel.USName = _listCostingSizeRM[i].USName;

                    //_oCostingSizeRMModel.CompGroupId = _listCostingSizeRM[i].CompGroupId;

                    // _oCostingSizeRMModel.CompID = _listCostingSizeRM[i].CompID;
                    //_oCostingSizeRMModel.CompQty = _listCostingSizeRM[i].CompQty;
                    // _oCostingSizeRMModel.ComponentList = Helper.ConvertObjectToSelectList(_icosting.GetComponentList(_listCostingSizeRM[i].CompGroupId).Result);

                    //  _oCostingSizeRMModel.SupplierId = _listCostingSizeRM[i].SupplierId;
                    // _oCostingSizeRMModel.SupplierList = Helper.ConvertObjectToSelectList(_icosting.GetSupplier(_listCostingSizeRM[i].RItemID).Result);

                    // _oCostingSizeRMModel.ProcessID = _listCostingSizeRM[i].ProcessID;
                    // _oCostingSizeRMModel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);

                    _oCostingSizeRMModel.RMPrice = _listCostingSizeRM[i].RMPrice;
                    _oCostingSizeRMModel.CWAS = _listCostingSizeRM[i].CWAS;
                    _oCostingSizeRMModel.CAfterWAS = _listCostingSizeRM[i].CAfterWAS;
                    _oCostingSizeRMModel.RMCAmount = _listCostingSizeRM[i].RMCAmount;
                    _oCostingSizeRMModel.BOMWAS = _listCostingSizeRM[i].BOMWAS;
                    _oCostingSizeRMModel.BOMAfterWas = _listCostingSizeRM[i].BOMAfterWas;
                    _oCostingSizeRMModel.RMBAmount = _listCostingSizeRM[i].RMBAmount;

                    lock (_listCostingSizeRMModel)
                    {
                        _listCostingSizeRMModel.Add(_oCostingSizeRMModel);
                    }
                }
                _costingmodel.CostingSizeRMModel = _listCostingSizeRMModel;

                return PartialView("_NewMaterialSizeRM", _costingmodel);
            }
            catch (Exception ex)
            {
                return Json("_NewMaterial " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveNewMaterial([FromBody] CostingModel CostingOBJ)
        {
            try
            {
                string result;
                if (ModelState.IsValid)
                {
                    CostingMaster _costingmaster = new CostingMaster();

                    //long id = Convert.ToInt64(_icosting.GetCostingId(CostingOBJ.FitemID, CostingOBJ.SizeId).Result);
                    //if (id > 0) { CostingOBJ.EditMode = true; } else { CostingOBJ.EditMode = false; }

                    if (CostingOBJ.EditMode == 1) { _costingmaster.CostingID = CostingOBJ.CostingID; }
                    else { _costingmaster.CostingID = _icosting.GetNewCostingID().Result; }

                    _costingmaster.FitemID = CostingOBJ.FitemId;

                    #region CostingRMComponent
                    CostingRMComponent _costingrmcomponent;
                    List<CostingRMComponent> icollectionRMcomponent = new List<CostingRMComponent>();
                    long CostingRMComponentID = _icosting.GetNewCostingRMComponentID().Result;
                    for (int i = 0; i < CostingOBJ.CostingRMComponentModel.Count; i++)
                    {
                        _costingrmcomponent = new CostingRMComponent();
                        _costingrmcomponent.CostingRMComponentID = CostingRMComponentID;
                        _costingrmcomponent.CostingID = _costingmaster.CostingID;
                        _costingrmcomponent.RitemId = CostingOBJ.CostingRMComponentModel[i].RitemId;
                        _costingrmcomponent.CompID = 1;// CostingOBJ.CostingRMComponentModel[i].CompID;
                        _costingrmcomponent.Length = 0;
                        _costingrmcomponent.Breadth = 0;
                        _costingrmcomponent.Height = 0;
                        _costingrmcomponent.CompQty = 0;// CostingOBJ.CostingRMComponentModel[i].CompQty;
                        _costingrmcomponent.Area = 0;
                        _costingrmcomponent.SerialNo = i + 1;

                        _costingrmcomponent.CompGroupId = 1;// CostingOBJ.CostingRMComponentModel[i].CompGroupId;

                        _costingrmcomponent.ProcessID = 0;// CostingOBJ.CostingRMComponentModel[i].ProcessID;

                        if (CostingOBJ.CostingRMComponentModel[i].Remark == "") { _costingrmcomponent.Remark = "-"; }
                        else { _costingrmcomponent.Remark = CostingOBJ.CostingRMComponentModel[i].Remark; }
                        _costingrmcomponent.Photo = CostingOBJ.CostingRMComponentModel[i].Photo;
                        _costingrmcomponent.RMQty = CostingOBJ.CostingRMComponentModel[i].RMQty;
                        _costingrmcomponent.SupplierId = 0;// CostingOBJ.CostingRMComponentModel[i].SupplierId;

                        lock (icollectionRMcomponent)
                        {
                            icollectionRMcomponent.Add(_costingrmcomponent);
                        }
                        CostingRMComponentID++;
                    }
                    _costingmaster.CostingRMComponent = icollectionRMcomponent;
                    #endregion

                    var costingrmlist = CostingOBJ.CostingRMComponentModel.GroupBy(g => new { g.RitemId, g.CWAS, g.BOMWAS, g.RMPrice, g.IsComponent, g.SupplierId ,g.Remark})
                               .Select(group => new
                               {
                                   ritemid = group.Key.RitemId,
                                   cwas = group.Key.CWAS,
                                   bomwas = group.Key.BOMWAS,
                                   rmprice = group.Key.RMPrice,
                                   iscomponent = group.Key.IsComponent,
                                   supplierid = 0,// group.Key.SupplierId,
                                   remark = group.Key.Remark,
                                   totalrmqty = group.Sum(a => a.RMQty),
                               });

                    double rmcamounttotal = 0.00;
                    double rmbamounttotal = 0.00;
                    //double element_total_amount = 0.00;

                    #region CostingRM
                    CostingRM _costingrm;
                    List<CostingRM> icollection = new List<CostingRM>();
                    long CostingRMID = _icosting.GetNewCostingRMID().Result;
                    int srno = 0;
                    foreach (var item in costingrmlist)
                    {
                        srno++;
                        _costingrm = new CostingRM();
                        _costingrm.CostingRMID = CostingRMID;
                        _costingrm.CostingID = _costingmaster.CostingID;
                        _costingrm.RItemID = item.ritemid;
                        _costingrm.RMQty = item.totalrmqty;
                        _costingrm.Remark = item.remark;
                        _costingrm.RMPrice = item.rmprice;
                        _costingrm.CWAS = item.cwas;
                        _costingrm.CAfterWAS = ((item.totalrmqty * item.cwas) / 100) + item.totalrmqty;
                        _costingrm.RMCAmount = _costingrm.CAfterWAS * _costingrm.RMPrice;
                        rmcamounttotal += _costingrm.RMCAmount;
                        _costingrm.BOMWAS = item.bomwas;
                        _costingrm.BOMAfterWas = ((item.totalrmqty * item.bomwas) / 100) + item.totalrmqty;
                        _costingrm.RMBAmount = _costingrm.BOMAfterWas * _costingrm.RMPrice;
                        rmbamounttotal += _costingrm.RMBAmount;
                        _costingrm.SerialNo = srno;
                        _costingrm.IsComponent = item.iscomponent;
                        _costingrm.SupplierId = item.supplierid;

                        lock (icollection)
                        {
                            icollection.Add(_costingrm);
                        }
                        CostingRMID++;
                    }
                    _costingmaster.CostingRM = icollection;
                    #endregion

                    _costingmaster.RMTotal = rmcamounttotal;
                    _costingmaster.ElementTotal = 0.00;

                    _costingmaster.Forwording = 0;
                    _costingmaster.Freight = 0;
                    _costingmaster.Packing = 0;
                    _costingmaster.Labour = 0;
                    _costingmaster.GrandTotal = 0; //CostingOBJ.GrandTotal;
                    _costingmaster.OHPer = 0; //CostingOBJ.OHPer;
                    _costingmaster.OHPerAmt = 0; //CostingOBJ.OHPerAmt;
                    _costingmaster.OHAmt = 0; //CostingOBJ.OHAmt;
                    _costingmaster.ProfitPer = 0; //CostingOBJ.ProfitPer;
                    _costingmaster.ProfitPerAmt = 0; //CostingOBJ.ProfitPerAmt;
                    _costingmaster.ProfitAmt = 0; //CostingOBJ.ProfitAmt;
                    _costingmaster.ComPer = 0; //CostingOBJ.ComPer;
                    _costingmaster.ComPerAmt = 0; //CostingOBJ.ComPerAmt;
                    _costingmaster.ComAmt = 0; //CostingOBJ.ComAmt;
                    _costingmaster.CostingPrice = 0; //CostingOBJ.CostingPrice;
                    _costingmaster.Freight = 0; //CostingOBJ.Freight;
                    _costingmaster.SEAFreight = 0;
                    _costingmaster.AIRFreight = 0;
                    _costingmaster.CostingAfterLabour = 0;
                    _costingmaster.CostingAfterTaxes = 0;
                    _costingmaster.ManDays = 0;
                    _costingmaster.Sessionyear = Helper.Create_Session();
                    _costingmaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                    //_costingmaster.Remark = "-";

                    _costingmaster.FormType = CostingOBJ.FormType;
                    if (CostingOBJ.FormType == 1)
                    {
                        _costingmaster.CreationDate = DateTime.Now.Date;
                        _costingmaster.UpdationDate = _costingmaster.CreationDate;
                    }
                    else { _costingmaster.UpdationDate = DateTime.Now.Date; }

                    _costingmaster.IdentifiedBy = 0;
                    _costingmaster.BomRMTotal = rmbamounttotal; //CostingOBJ.BomRMTotal;
                    _costingmaster.BomGrandTotal = 0; //CostingOBJ.BOMGrandTotal;
                    _costingmaster.BOMOHPerAmt = 0;
                    _costingmaster.BomOHAmt = 0; //CostingOBJ.BomOHAmt;
                    _costingmaster.BOMProfitPerAmt = 0;
                    _costingmaster.BomProfitAmt = 0; //CostingOBJ.BomProfitAmt;
                    _costingmaster.BOMComPerAmt = 0;
                    _costingmaster.BomComAmt = 0; //CostingOBJ.BomComAmt;
                    _costingmaster.BomCostingPrice = 0; //CostingOBJ.BomCostingPrice;
                    _costingmaster.BomAfterLabour = 0;
                    _costingmaster.BomAfterTax = 0;
                    _costingmaster.HighPer = 0;
                    _costingmaster.MedPer = 0;
                    _costingmaster.Lowper = 0;
                    _costingmaster.Increaseper = 0;
                    _costingmaster.FinishInHouse = "-";
                    _costingmaster.Coments = "-";
                    _costingmaster.SizeId = CostingOBJ.SizeId;
                    _costingmaster.CLID = CostingOBJ.ColorId;

                    _costingmaster.MatReviewedStatus = 0;
                    _costingmaster.MatReviewedDate = DateTime.Now.Date;
                    _costingmaster.MatReviewedUserId = 0;

                    //_costingmaster.PriceInUSD = CostingOBJ.PriceInUSD;
                    //_costingmaster.USDConversionRate = CostingOBJ.USDConversionRate;
                    _costingmaster.PriceInUSD = 0;
                    _costingmaster.USDConversionRate = 0;

                    #region CostingEl
                    CostingEl _costingel;
                    List<CostingEl> icollectionEl = new List<CostingEl>();
                    long CostingElID = _icosting.GetNewCostingElID().Result;
                    for (int i = 0; i < CostingOBJ.CostingElModel.Count; i++)
                    {
                        _costingel = new CostingEl();
                        _costingel.CostingElID = CostingElID;
                        _costingel.CostingID = _costingmaster.CostingID;
                        _costingel.CostingElementID = CostingOBJ.CostingElModel[i].CostingElementID;
                        _costingel.Percent = CostingOBJ.CostingElModel[i].Percent;
                        _costingel.ElementAmount = CostingOBJ.CostingElModel[i].ElementAmount;
                        _costingel.SerialNo = i + 1;
                        lock (icollectionEl)
                        {
                            icollectionEl.Add(_costingel);
                        }
                        CostingElID++;
                    }
                    _costingmaster.CostingEl = icollectionEl;
                    #endregion

                    #region CostingCurrency
                    List<CostingCurrencyDetails> _listcostcurrdetails = new List<CostingCurrencyDetails>();
                    if (_costingmaster.FormType != 1)
                    {
                        CostingCurrencyDetails _costcurrdetails;
                        long costcurrid = _icosting.GetNewCostingCurrencyId().Result;
                        for (int i = 0; i < CostingOBJ.CostingCurrencyModel.Count; i++)
                        {
                            _costcurrdetails = new CostingCurrencyDetails();
                            _costcurrdetails.CostingCurrencyId = costcurrid;
                            _costcurrdetails.CostingId = _costingmaster.CostingID;
                            _costcurrdetails.CID = CostingOBJ.CostingCurrencyModel[i].CID;
                            _costcurrdetails.CRate = Convert.ToDouble(CostingOBJ.CostingCurrencyModel[i].CRate);
                            _costcurrdetails.FOBCIF = CostingOBJ.CostingCurrencyModel[i].FOBCIF;
                            _costcurrdetails.FreightBy = "-";  //CostingOBJ.CostingCurrencyModel[i].FreightBy;
                            _costcurrdetails.CAmount = CostingOBJ.CostingCurrencyModel[i].CAmount;
                            _costcurrdetails.HighCAmount = 0.00;
                            _costcurrdetails.MediumCAmount = 0.00;
                            _costcurrdetails.LowCAmount = 0.00;
                            _costcurrdetails.BAmount = CostingOBJ.CostingCurrencyModel[i].BAmount;
                            _costcurrdetails.HighCAmount = 0.00;
                            _costcurrdetails.MediumCAmount = 0.00;
                            _costcurrdetails.LowCAmount = 0.00;
                            _costcurrdetails.SerialNo = i + 1;
                            _costcurrdetails.SessionYear = Helper.Create_Session();
                            _costcurrdetails.UserId = HttpContext.Session.GetInt32("userid").Value;
                            lock (_listcostcurrdetails)
                            {
                                _listcostcurrdetails.Add(_costcurrdetails);
                            }
                            costcurrid++;
                        }
                    }
                    _costingmaster.CostingCurrencyDetails = _listcostcurrdetails;
                    #endregion

                    #region CostingSizeRM
                    CostingSizeRM _oCostingSizeRM;
                    List<CostingSizeRM> _listCostingSizeRM = new List<CostingSizeRM>();
                    long CostingSizeRMId = 0;
                    for (int i = 0; i < CostingOBJ.CostingSizeRMModel.Count; i++)
                    {
                        _oCostingSizeRM = new CostingSizeRM();
                        _oCostingSizeRM.CostingSizeRMId = CostingSizeRMId;
                        _oCostingSizeRM.CostingID = _costingmaster.CostingID;
                        _oCostingSizeRM.FitemId = _costingmaster.FitemID;
                        _oCostingSizeRM.SizeId = CostingOBJ.CostingSizeRMModel[i].SizeId;
                        _oCostingSizeRM.RItemID = CostingOBJ.CostingSizeRMModel[i].RItemID;
                        _oCostingSizeRM.RMQty = CostingOBJ.CostingSizeRMModel[i].RMQty;

                        _oCostingSizeRM.CompGroupId = 1;// CostingOBJ.CostingSizeRMModel[i].CompGroupId;
                        _oCostingSizeRM.CompID = 1;// CostingOBJ.CostingSizeRMModel[i].CompID;
                        _oCostingSizeRM.CompQty = 0;// CostingOBJ.CostingSizeRMModel[i].CompQty;

                        _oCostingSizeRM.Remark = CostingOBJ.CostingSizeRMModel[i].Remark;
                        _oCostingSizeRM.SupplierId = 0;// CostingOBJ.CostingSizeRMModel[i].SupplierId;
                        _oCostingSizeRM.SerialNo = i + 1;

                        _oCostingSizeRM.CWAS = 0;
                        _oCostingSizeRM.CAfterWAS = CostingOBJ.CostingSizeRMModel[i].RMQty;
                        _oCostingSizeRM.RMPrice = CostingOBJ.CostingSizeRMModel[i].RMPrice;
                        _oCostingSizeRM.RMCAmount = CostingOBJ.CostingSizeRMModel[i].RMQty * CostingOBJ.CostingSizeRMModel[i].RMPrice;
                        _oCostingSizeRM.BOMWAS = 0;
                        _oCostingSizeRM.BOMAfterWas = CostingOBJ.CostingSizeRMModel[i].RMQty;
                        _oCostingSizeRM.RMBAmount = CostingOBJ.CostingSizeRMModel[i].RMQty * CostingOBJ.CostingSizeRMModel[i].RMPrice;
                        _oCostingSizeRM.IsComponent = 0;

                        _oCostingSizeRM.ProcessID = 0;// CostingOBJ.CostingSizeRMModel[i].ProcessID;

                        lock (_listCostingSizeRM)
                        {
                            _listCostingSizeRM.Add(_oCostingSizeRM);
                        }
                        CostingElID++;
                    }
                    _costingmaster.CostingSizeRM = _listCostingSizeRM;
                    #endregion

                    if (CostingOBJ.EditMode == 1)
                    {
                        result = _icosting.PutNewMaterial(_costingmaster).Result;
                    }
                    else
                    {
                        result = _icosting.PostNewMaterial(_costingmaster).Result;
                    }

                    return Json(result);
                }
                else
                {
                    result = "ModelState Invalid";
                    return Json(result);
                }
            }
            catch (Exception ex)
            {
                return Json("Save something went wrong.");
            }
        }


        #endregion

        #region RMCombo
        public ActionResult RMCombo(CostingSearch CS)
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.ComboTypeList = Helper.FillDropDownList_ComboType();
                _costingmodel.ComboList = Helper.ConvertObjectToSelectList(_icosting.GetComboList().Result);
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("RMCombo " + ex.Message);
            }
        }


        public ActionResult RMCombo_Partial(long ComboID, int FormType)
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.RMList = Helper.ConvertObjectToSelectList(_icosting.GetRMList().Result);
                _costingmodel.CompGroupList = Helper.ConvertObjectToSelectList(_icosting.GetCompGroupList().Result);
                _costingmodel.ComponentList = Helper.FillDropDownList_Empty();
                _costingmodel.SupplierList = Helper.FillDropDownList_Empty();
                _costingmodel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);
                _costingmodel.CompQty = 1;
                _costingmodel.Qty = 1;
                return PartialView("_RMCombo", _costingmodel);
                //return View();
            }
            catch (Exception ex)
            {
                return Json("RMCombo_Partial " + ex.Message);
            }
        }

        public ActionResult EditRMCombo(long ComboID, int FormType)
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.ComboTypeList = Helper.FillDropDownList_ComboType();
                _costingmodel.ComboList = Helper.ConvertObjectToSelectList(_icosting.GetComboList().Result);
                // _costingmodel.ComboList = Helper.FillDropDownList_Empty();
                _costingmodel.RMList = Helper.ConvertObjectToSelectList(_icosting.GetRMList().Result);
                _costingmodel.CompGroupList = Helper.ConvertObjectToSelectList(_icosting.GetCompGroupList().Result);
                _costingmodel.ComponentList = Helper.FillDropDownList_Empty();
                _costingmodel.SupplierList = Helper.FillDropDownList_Empty();
                _costingmodel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);

                long id = _icosting.GetRMComboId(ComboID).Result;
                if (id > 0) { _costingmodel.EditMode = 1; }
                else { _costingmodel.EditMode = 0; }

                CostingRMComponentModel _costRMCompmodel;
                List<CostingRMComponentModel> _costRMCompmodelList = new List<CostingRMComponentModel>();

                List<ViewRMCombo> icollection = new List<ViewRMCombo>();
                icollection = _icosting.GetRMCombo(id).Result;

                for (int i = 0; i < icollection.Count; i++)
                {
                    _costRMCompmodel = new CostingRMComponentModel();
                    _costRMCompmodel.RMComboChildID = icollection[i].RMComboChildID;
                    _costRMCompmodel.RMComboID = icollection[i].RMComboID;
                    _costRMCompmodel.RitemId = icollection[i].RitemId;
                    _costRMCompmodel.CompQty = icollection[i].CompQty;
                    _costRMCompmodel.SerialNo = icollection[i].SerialNo;

                    _costRMCompmodel.Remark = icollection[i].Remark;
                    //_costRMCompmodel.Photo = icollection[i].Photo;
                    _costRMCompmodel.RMQty = icollection[i].RMQty == 0 ? 1 : icollection[i].RMQty;
                    //_costRMCompmodel.RMSubCategory = icollection[i].SubCategoryName;
                    _costRMCompmodel.Name = icollection[i].Name;
                    _costRMCompmodel.CostUnitSName = icollection[i].USName;

                    _costRMCompmodel.CompGroupId = icollection[i].CompGroupId;

                    _costRMCompmodel.CompID = icollection[i].CompID;
                    _costRMCompmodel.ComponentList = Helper.ConvertObjectToSelectList(_icosting.GetComponentList(icollection[i].CompGroupId).Result);

                    _costRMCompmodel.SupplierId = icollection[i].SupplierId;
                    _costRMCompmodel.SupplierList = Helper.ConvertObjectToSelectList(_icosting.GetSupplier(icollection[i].RitemId).Result);

                    _costRMCompmodel.ProcessID = icollection[i].ProcessID;
                    _costRMCompmodel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);

                    _costRMCompmodel.CWAS = icollection[i].CWAS;
                    _costRMCompmodel.BOMWAS = icollection[i].BOMWAS;
                    _costRMCompmodel.RMPrice = icollection[i].CostPrice;
                    _costRMCompmodel.IsComponent = 0;
                    lock (_costRMCompmodelList)
                    {
                        _costRMCompmodelList.Add(_costRMCompmodel);
                    }
                }
                _costingmodel.CostingRMComponentModel = _costRMCompmodelList;

                return PartialView("_RMCombo", _costingmodel);
                //return View();
            }
            catch (Exception ex)
            {
                return Json("EditRMCombo " + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult SaveRMCombo([FromBody] CostingModel CModel)
        {
            try
            {
                CModel.ComboDate = DateTime.Now.Date;
                CModel.EntryDate = DateTime.Now.Date;
                string result = "";
                RMComboMaster RMCM = new RMComboMaster();
                if (CModel.EditMode == 1)
                {
                    RMCM.RMComboID = CModel.RMComboID;
                }
                else
                {

                    RMCM.RMComboID = _icosting.GetRMComboID().Result;
                    CModel.RMComboID = RMCM.RMComboID;
                }
                RMCM.ComboName = CModel.ComboName;
                RMCM.ComboDate = CModel.ComboDate;
                RMCM.EntryDate = CModel.EntryDate;
                RMCM.UserId = HttpContext.Session.GetInt32("userid").Value;

                RMComboChild _rmcchild;
                List<RMComboChild> icollection = new List<RMComboChild>();
                long RMComboChildID = _icosting.GetNewRMComboChildID().Result;
                for (int i = 0; i < CModel.CostingRMComponentModel.Count; i++)
                {
                    _rmcchild = new RMComboChild();
                    _rmcchild.RMComboChildID = RMComboChildID;
                    _rmcchild.RMComboID = CModel.RMComboID;
                    _rmcchild.RitemId = CModel.CostingRMComponentModel[i].RitemId;
                    _rmcchild.CompID = CModel.CostingRMComponentModel[i].CompID;
                    _rmcchild.CompQty = CModel.CostingRMComponentModel[i].CompQty;
                    _rmcchild.SerialNo = i + 1;
                    _rmcchild.CompGroupId = CModel.CostingRMComponentModel[i].CompGroupId;
                    _rmcchild.Remark = CModel.CostingRMComponentModel[i].Remark;
                    _rmcchild.Photo = "-";
                    _rmcchild.RMQty = CModel.CostingRMComponentModel[i].RMQty;
                    _rmcchild.SupplierId = CModel.CostingRMComponentModel[i].SupplierId;
                    _rmcchild.ProcessID = CModel.CostingRMComponentModel[i].ProcessID;

                    icollection.Add(_rmcchild);
                    RMComboChildID++;
                }
                RMCM.RMComboChild = icollection;


                if (CModel.EditMode == 1)
                {
                    result = _icosting.PutRMCombo(RMCM).Result;
                }
                else
                {
                    result = _icosting.PostRMCombo(RMCM).Result;
                }

                return Json(result);

            }
            catch (Exception ex)
            {
                return Json("SaveRMCombo " + ex.Message);
            }
        }
        #endregion

        #region UseCombo
        public ActionResult UseCombo()
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.ComboList = Helper.ConvertObjectToSelectList(_icosting.GetComboList().Result);
                _costingmodel.ProductCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetProCategoryList().Result);
                _costingmodel.ProductSubCategoryList = Helper.FillDropDownList_Empty();
                _costingmodel.ProductCodeList = Helper.FillDropDownList_Empty();
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("UseCombo " + ex.Message);
            }
        }


        public ActionResult UseCombo_Partial()
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.RMList = Helper.ConvertObjectToSelectList(_icosting.GetRMList().Result);
                _costingmodel.CompGroupList = Helper.ConvertObjectToSelectList(_icosting.GetCompGroupList().Result);
                _costingmodel.ComponentList = Helper.FillDropDownList_Empty();
                _costingmodel.SupplierList = Helper.FillDropDownList_Empty();
                _costingmodel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);
                return PartialView("_UseCombo", _costingmodel);
                //return View();
            }
            catch (Exception ex)
            {
                return Json("UseCombo_Partial " + ex.Message);
            }
        }

        public ActionResult _UseComboCostingProduct(long BelongTo)
        {
            try
            {
                List<ViewCostingProductForRMCombo> _list = new List<ViewCostingProductForRMCombo>();
                _list = _icosting.GetViewCostingProductForRMCombo(BelongTo).Result;
                return PartialView("_UseComboCostingProduct", _list);
            }
            catch (Exception ex)
            {
                return Json("_UseComboCostingProduct " + ex.Message);
            }
        }

        public ActionResult EditUseCombo(long ComboID, int FormType)
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.ComboTypeList = Helper.FillDropDownList_ComboType();
                _costingmodel.ComboList = Helper.ConvertObjectToSelectList(_icosting.GetComboList().Result);
                _costingmodel.RMList = Helper.ConvertObjectToSelectList(_icosting.GetRMList().Result);
                _costingmodel.CompGroupList = Helper.ConvertObjectToSelectList(_icosting.GetCompGroupList().Result);
                _costingmodel.ComponentList = Helper.FillDropDownList_Empty();
                _costingmodel.SupplierList = Helper.FillDropDownList_Empty();
                _costingmodel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);

                long id = _icosting.GetRMComboId(ComboID).Result;
                if (id > 0) { _costingmodel.EditMode = 1; }
                else { _costingmodel.EditMode = 0; }

                CostingRMComponentModel _costRMCompmodel;
                List<CostingRMComponentModel> _costRMCompmodelList = new List<CostingRMComponentModel>();

                List<ViewRMCombo> icollection = new List<ViewRMCombo>();
                icollection = _icosting.GetRMCombo(id).Result;

                for (int i = 0; i < icollection.Count; i++)
                {
                    _costRMCompmodel = new CostingRMComponentModel();
                    _costRMCompmodel.RMComboChildID = icollection[i].RMComboChildID;
                    _costRMCompmodel.RMComboID = icollection[i].RMComboID;
                    _costRMCompmodel.RitemId = icollection[i].RitemId;
                    _costRMCompmodel.CompQty = icollection[i].CompQty;
                    _costRMCompmodel.SerialNo = icollection[i].SerialNo;

                    _costRMCompmodel.Remark = icollection[i].Remark;
                    //_costRMCompmodel.Photo = icollection[i].Photo;
                    _costRMCompmodel.RMQty = icollection[i].RMQty == 0 ? 1 : icollection[i].RMQty;
                    //_costRMCompmodel.RMSubCategory = icollection[i].SubCategoryName;
                    _costRMCompmodel.Name = icollection[i].Name;
                    _costRMCompmodel.CostUnitSName = icollection[i].USName;

                    _costRMCompmodel.CompGroupId = icollection[i].CompGroupId;

                    _costRMCompmodel.CompID = icollection[i].CompID;
                    _costRMCompmodel.ComponentList = Helper.ConvertObjectToSelectList(_icosting.GetComponentList(icollection[i].CompGroupId).Result);

                    _costRMCompmodel.SupplierId = icollection[i].SupplierId;
                    _costRMCompmodel.SupplierList = Helper.ConvertObjectToSelectList(_icosting.GetSupplier(icollection[i].RitemId).Result);

                    _costRMCompmodel.ProcessID = icollection[i].ProcessID;
                    _costRMCompmodel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);

                    _costRMCompmodel.CWAS = icollection[i].CWAS;
                    _costRMCompmodel.BOMWAS = icollection[i].BOMWAS;
                    _costRMCompmodel.RMPrice = icollection[i].CostPrice;
                    _costRMCompmodel.IsComponent = 0;

                    lock (_costRMCompmodelList)
                    {
                        _costRMCompmodelList.Add(_costRMCompmodel);
                    }
                }
                _costingmodel.CostingRMComponentModel = _costRMCompmodelList;

                return PartialView("_UseCombo", _costingmodel);
                //return View();
            }
            catch (Exception ex)
            {
                return Json("EditUseCombo " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveUseCombo([FromBody] List<CostingMaster> obj)
        {
            try
            {
                string result;
                if (ModelState.IsValid)
                {
                    result = _icosting.SaveUseCombo(obj).Result;
                    return Json(result);
                }
                else
                {
                    result = "ModelState Invalid";
                    return Json(result);
                }
            }
            catch (Exception ex)
            {
                return Json("Save Use Combo" + ex.Message);
            }
        }
        #endregion

        //Material Anlysis comes from sample RM History
        [HttpPost]
        public JsonResult SaveSampleMaterial([FromBody] CostingModel CostingOBJ)
        {
            try
            {
                string result;
                if (ModelState.IsValid)
                {
                    CostingMaster _costingmaster = new CostingMaster();

                    //long id = Convert.ToInt64(_icosting.GetCostingId(CostingOBJ.FitemID, CostingOBJ.SizeId).Result);
                    //if (id > 0) { CostingOBJ.EditMode = true; } else { CostingOBJ.EditMode = false; }

                    if (CostingOBJ.EditMode == 1) { _costingmaster.CostingID = CostingOBJ.CostingID; }
                    else { _costingmaster.CostingID = _icosting.GetNewCostingID().Result; }

                    _costingmaster.FitemID = CostingOBJ.FitemId;

                    #region CostingRMComponent
                    CostingRMComponent _costingrmcomponent;
                    List<CostingRMComponent> icollectionRMcomponent = new List<CostingRMComponent>();
                    long CostingRMComponentID = _icosting.GetNewCostingRMComponentID().Result;
                    for (int i = 0; i < CostingOBJ.CostingRMComponentModel.Count; i++)
                    {
                        _costingrmcomponent = new CostingRMComponent();
                        _costingrmcomponent.CostingRMComponentID = CostingRMComponentID;
                        _costingrmcomponent.CostingID = _costingmaster.CostingID;
                        _costingrmcomponent.RitemId = CostingOBJ.CostingRMComponentModel[i].RitemId;
                        _costingrmcomponent.CompID = 1;
                        _costingrmcomponent.Length = 0;
                        _costingrmcomponent.Breadth = 0;
                        _costingrmcomponent.Height = 0;
                        _costingrmcomponent.CompQty = 1;
                        _costingrmcomponent.Area = CostingOBJ.CostingRMComponentModel[i].RMQty;
                        _costingrmcomponent.SerialNo = i + 1;

                        _costingrmcomponent.CompGroupId = 1;

                        _costingrmcomponent.ProcessID = 40;

                        if (CostingOBJ.CostingRMComponentModel[i].Remark == "") { _costingrmcomponent.Remark = "-"; }
                        else { _costingrmcomponent.Remark = CostingOBJ.CostingRMComponentModel[i].Remark; }
                        _costingrmcomponent.Photo = "-";
                        _costingrmcomponent.RMQty = CostingOBJ.CostingRMComponentModel[i].RMQty;
                        _costingrmcomponent.SupplierId = 0;

                        lock (icollectionRMcomponent)
                        {
                            icollectionRMcomponent.Add(_costingrmcomponent);
                        }
                        CostingRMComponentID++;
                    }
                    _costingmaster.CostingRMComponent = icollectionRMcomponent;
                    #endregion



                    double rmcamounttotal = 0.00;
                    double rmbamounttotal = 0.00;
                    //double element_total_amount = 0.00;

                    #region CostingRM
                    CostingRM _costingrm;
                    List<CostingRM> icollection = new List<CostingRM>();
                    long CostingRMID = _icosting.GetNewCostingRMID().Result;
                    int srno = 0;
                    foreach (var onecomponent in CostingOBJ.CostingRMComponentModel)
                    {
                        srno++;
                        _costingrm = new CostingRM();
                        _costingrm.CostingRMID = CostingRMID;
                        _costingrm.CostingID = _costingmaster.CostingID;
                        _costingrm.RItemID = onecomponent.RitemId;
                        _costingrm.RMQty = onecomponent.RMQty;
                        _costingrm.RMPrice = onecomponent.RMPrice;
                        _costingrm.CWAS = 0;
                        _costingrm.CAfterWAS = onecomponent.RMQty;
                        _costingrm.RMCAmount = onecomponent.Amount;
                        rmcamounttotal += 0;
                        _costingrm.BOMWAS = 0;
                        _costingrm.BOMAfterWas = onecomponent.RMQty;
                        _costingrm.RMBAmount = 0;
                        rmbamounttotal += 0;
                        _costingrm.SerialNo = srno;
                        _costingrm.IsComponent = '-';
                        _costingrm.SupplierId = 0;

                        lock (icollection)
                        {
                            icollection.Add(_costingrm);
                        }
                        CostingRMID++;
                    }
                    _costingmaster.CostingRM = icollection;
                    #endregion

                    _costingmaster.RMTotal = 0;
                    _costingmaster.ElementTotal = 0.00;

                    _costingmaster.Forwording = 0;
                    _costingmaster.Freight = 0;
                    _costingmaster.Packing = 0;
                    _costingmaster.Labour = 0;
                    _costingmaster.GrandTotal = 0; //CostingOBJ.GrandTotal;
                    _costingmaster.OHPer = 0; //CostingOBJ.OHPer;
                    _costingmaster.OHPerAmt = 0; //CostingOBJ.OHPerAmt;
                    _costingmaster.OHAmt = 0; //CostingOBJ.OHAmt;
                    _costingmaster.ProfitPer = 0; //CostingOBJ.ProfitPer;
                    _costingmaster.ProfitPerAmt = 0; //CostingOBJ.ProfitPerAmt;
                    _costingmaster.ProfitAmt = 0; //CostingOBJ.ProfitAmt;
                    _costingmaster.ComPer = 0; //CostingOBJ.ComPer;
                    _costingmaster.ComPerAmt = 0; //CostingOBJ.ComPerAmt;
                    _costingmaster.ComAmt = 0; //CostingOBJ.ComAmt;
                    _costingmaster.CostingPrice = 0; //CostingOBJ.CostingPrice;
                    _costingmaster.Freight = 0; //CostingOBJ.Freight;
                    _costingmaster.SEAFreight = 0;
                    _costingmaster.AIRFreight = 0;
                    _costingmaster.CostingAfterLabour = 0;
                    _costingmaster.CostingAfterTaxes = 0;
                    _costingmaster.ManDays = 0;
                    _costingmaster.Sessionyear = Helper.Create_Session();
                    _costingmaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _costingmaster.Remark = "-";

                    _costingmaster.FormType = CostingOBJ.FormType;
                    if (CostingOBJ.FormType == 1)
                    {
                        _costingmaster.CreationDate = DateTime.Now.Date;
                        _costingmaster.UpdationDate = _costingmaster.CreationDate;
                    }
                    else
                    {

                        _costingmaster.UpdationDate = DateTime.Now.Date;
                    }

                    _costingmaster.IdentifiedBy = 0;
                    _costingmaster.BomRMTotal = 0; //CostingOBJ.BomRMTotal;
                    _costingmaster.BomGrandTotal = 0; //CostingOBJ.BOMGrandTotal;
                    _costingmaster.BOMOHPerAmt = 0;
                    _costingmaster.BomOHAmt = 0; //CostingOBJ.BomOHAmt;
                    _costingmaster.BOMProfitPerAmt = 0;
                    _costingmaster.BomProfitAmt = 0; //CostingOBJ.BomProfitAmt;
                    _costingmaster.BOMComPerAmt = 0;
                    _costingmaster.BomComAmt = 0; //CostingOBJ.BomComAmt;
                    _costingmaster.BomCostingPrice = 0; //CostingOBJ.BomCostingPrice;
                    _costingmaster.BomAfterLabour = 0;
                    _costingmaster.BomAfterTax = 0;
                    _costingmaster.HighPer = 0;
                    _costingmaster.MedPer = 0;
                    _costingmaster.Lowper = 0;
                    _costingmaster.Increaseper = 0;
                    _costingmaster.FinishInHouse = "-";
                    _costingmaster.Coments = "-";
                    _costingmaster.SizeId = CostingOBJ.SizeId;
                    _costingmaster.CLID = 0;
                    _costingmaster.MatReviewedStatus = 0;
                    _costingmaster.MatReviewedDate = DateTime.Now.Date;
                    _costingmaster.MatReviewedUserId = 0;

                    _costingmaster.PriceInUSD = 0;
                    _costingmaster.ActualPriceInUSD = 0;
                    _costingmaster.USDConversionRate = 0;
                    //CostingSizeRM _oCostingSizeRM;
                    List<CostingSizeRM> _listCostingSizeRM = new List<CostingSizeRM>();
                    _costingmaster.CostingSizeRM = _listCostingSizeRM;
                    //CostingCurrencyDetails _oCostingCurrencyDetails;
                    List<CostingCurrencyDetails> _listcostcurrdetails = new List<CostingCurrencyDetails>();
                    _costingmaster.CostingCurrencyDetails = _listcostcurrdetails;
                    //CostingEl _costingel;
                    List<CostingEl> icollectionEl = new List<CostingEl>();
                    _costingmaster.CostingEl = icollectionEl;

                    if (CostingOBJ.EditMode == 1)
                    {
                        result = _icosting.PutNewMaterial(_costingmaster).Result;
                    }
                    else
                    {
                        result = _icosting.PostNewMaterial(_costingmaster).Result;
                    }

                    return Json(result);
                }
                else
                {
                    result = "ModelState Invalid";
                    return Json(result);
                }
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }
        public JsonResult GetProductMultipleSizeList(long belongto)
        {
            try
            {
                return Json(_icosting.GetProductMultipleSizeList(belongto).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductList " + ex.Message);
            }
        }

        public JsonResult MultipleCostingCopy(long[] MultipleProductId, long ProductId)
        {
            try
            {
                CopyCostingModel obj = new CopyCostingModel();
                obj.FitemId = ProductId;
                //obj.SizeId = SizeId;
                //obj.ColorIdFrom = ColorIdFrom;

                //obj.ColorIdTo = ColorIdTo;    
                obj.MultipleProductId = MultipleProductId;
                var result = _icosting.MultipleCostingCopy(obj).Result;
                return Json(result);

            }
            catch (Exception ex)
            {
                return Json("MultipleCostingCopy" + ex.Message);
            }
        }
        public ActionResult GetMaterialItemList(long id)
        {
            try
            {
                List<ViewCostingRMPrint> data = _icosting.GetCostForPrint(id).Result;
                return PartialView("_MaterialItemList", data);
            }
            catch (Exception ex)
            {
                return Json("GetMaterialItemList " + ex.Message);
            }
        }

        public ActionResult ReviewMaterialList()
        {
            try
            {
                _costingmodel.BuyerList = Helper.ConvertObjectToSelectList(_icosting.GetBuyerList().Result);
                _costingmodel.ReviewList = Helper.FillDropDownList_Material_Review();
                _costingmodel.ReviewID = 2;//For Pending Review
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("ReviewMaterialList " + ex.Message);
            }
        }

        public ActionResult ReviewMaterialList_Partial(CostingSearch CS)
        {
            try
            {

                var data = _icosting.ViewShowMaterialSearch(CS).Result;
                return PartialView("_ReviewMaterialList", data);
            }
            catch (Exception ex)
            {
                return Json("MaterialList_Partial " + ex.Message);
            }
        }
        public JsonResult GetProductListAgainstBuyer(long buyerid)
        {
            try
            {
                return Json(_icosting.GetProductListAgainstBuyer(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductList " + ex.Message);
            }
        }
        //[HttpGet]
        //public ActionResult MultipleOrderIndent()
        //{
        //    try
        //    {
        //        _costingmodel = new CostingModel();
        //        _costingmodel.OrderNoList = Helper.ConvertObjectToSelectList(_icosting.GetOrderNoListWithBuyer().Result);
        //        return View(_costingmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("OrderBOM " + ex.Message);
        //    }
        //}

        //public ActionResult MultipleOrderIndent_Partial(long[] OrderMasterId)
        //{
        //    try
        //    {
        //        CostingModel _costmodel;
        //        List<ViewOrderBOMSUM> _orderBomsum = new List<ViewOrderBOMSUM>();
        //        _orderBomsum = _icosting.MultipleOrderIndent_Partial(OrderMasterId).Result;

        //        List<OrderBOMSUM> listorderbomsum = new List<OrderBOMSUM>();
        //        OrderBOMSUM orderbomsum;

        //        foreach ( var order in _orderBomsum)
        //        {
        //            orderbomsum = new OrderBOMSUM();
        //            orderbomsum.RMCode = order.RMCode;
        //            orderbomsum.CategoryName = order.CategoryName;
        //            orderbomsum.SubCategoryName = order.SubCategoryName;
        //            orderbomsum.Full_Name = order.Full_Name;
        //            orderbomsum.RequiredQty = order.Required;
        //            orderbomsum.CostUnitSName = order.CostUnitSName;
        //            orderbomsum.RItemID = order.RItemID;
        //            orderbomsum.Title = order.Title;
        //            orderbomsum.CurrentQty = order.CurrentStock - order.ReserveStock;
        //            lock (listorderbomsum)
        //            {
        //                listorderbomsum.Add(orderbomsum);
        //            }
        //        }
        //        _costmodel = new CostingModel();
        //        _costmodel.OrderBOMSUM = listorderbomsum;
        //        return View("_MultipleOrderIndent", _costmodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("MultipleOrderIndent_Partial " + ex.Message);
        //    }
        //}
        [HttpGet]
        public ActionResult CopyCostingAnalysis()
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_icosting.GetProductList(0).Result);
                //copy costing
                _costingmodel.CopyProductCodeList = Helper.ConvertObjectToSelectList(_icosting.GetProductList(0).Result);
                _costingmodel.MultipleProductList = Helper.ConvertObjectToSelectList(_icosting.GetProductForCopyCosting().Result);
                return View("CopyCostingAnalysis", _costingmodel);
            }
            catch (Exception ex)
            {
                return Json("CostingAnalysis " + ex.Message);
            }
        }
        public ActionResult EditNewMaterialForCopyCosting(long FitemId, int sizeid, int FormType, int colorid)
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetRMCategoryList().Result);
                _costingmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _costingmodel.RMList = Helper.FillDropDownList_Empty();
                //_costingmodel.RMList = Helper.ConvertObjectToSelectList(_icosting.GetRMList().Result);

                _costingmodel.ColorList = Helper.ConvertObjectToSelectList(_icosting.GetColorList().Result);
                _costingmodel.RMListForChild = Helper.FillDropDownList_Empty();

                _costingmodel.SizeList = Helper.FillDropDownList_Empty();
                // _costingmodel.CompGroupList = Helper.ConvertObjectToSelectList(_icosting.GetCompGroupList().Result);
                //_costingmodel.ComponentList = Helper.ConvertObjectToSelectList(_icosting.GetComponentList().Result);
                // _costingmodel.ComponentList = Helper.FillDropDownList_Empty();
                //_costingmodel.SupplierList = Helper.FillDropDownList_Empty();

                //_costingmodel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);

                long id = _icosting.GetCostingId(FitemId, sizeid, colorid).Result;
                if (id > 0) { _costingmodel.EditMode = 1; }
                else { _costingmodel.EditMode = 0; }

                ViewShowCosting _cost = new ViewShowCosting();
                _cost = _icosting.Get(id).Result;
                if (_cost != null)
                {
                    _costingmodel.CostingID = _cost.CostingID;
                    _costingmodel.RMTotal = _cost.RMTotal; //rmcamounttotal;  //CostingOBJ.RMTotal;
                    _costingmodel.FormType = _cost.FormType;
                    _costingmodel.BomRMTotal = _cost.BomRMTotal; // rmbamounttotal; //CostingOBJ.BomRMTotal;
                                                                 //_costingmodel.SizeId = _cost.SizeId;
                    _costingmodel.PriceInUSD = _cost.PriceInUSD;
                    _costingmodel.USDConversionRate = _cost.USDConversionRate;
                }

                CostingRMComponentModel _costRMCompmodel;
                List<CostingRMComponentModel> _costRMCompmodelList = new List<CostingRMComponentModel>();

                List<ViewCostingRMComponent> icollection = new List<ViewCostingRMComponent>();
                icollection = _icosting.GetCostingRMComponent(id).Result;
                List<ViewCostingRM> ivcollection = new List<ViewCostingRM>();
                ivcollection = _icosting.GetCostingRM(id).Result;
                for (int i = 0; i < ivcollection.Count; i++)
                {
                    _costRMCompmodel = new CostingRMComponentModel();
                    //_costRMCompmodel.CostingRMComponentID = ivcollection[i].CostingRMComponentID;
                    _costRMCompmodel.CostingID = id;

                    _costRMCompmodel.CategoryID = ivcollection[i].CategoryID;
                    //_costRMCompmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetRMCategoryList().Result);

                    _costRMCompmodel.SubCategoryID = ivcollection[i].SubCategoryID;
                    _costRMCompmodel.RMSubCategoryList = Helper.ConvertObjectToSelectList(_icosting.GetRMSubCategoryList(ivcollection[i].CategoryID).Result);

                    _costRMCompmodel.RitemId = ivcollection[i].RItemID;
                    _costRMCompmodel.RMList = Helper.ConvertObjectToSelectList(_icosting.GetRMList(ivcollection[i].SubCategoryID).Result);

                    //_costRMCompmodel.CompQty = icollection[i].CompQty;
                    //_costRMCompmodel.SerialNo = ivcollection[i].SerialNo;

                    //_costRMCompmodel.Remark = ivcollection[i].Remark;
                    //_costRMCompmodel.Photo = icollection[i].Photo;
                    _costRMCompmodel.RMQty = ivcollection[i].RMQty;

                    _costRMCompmodel.Remark = ivcollection[i].Remark;
                    //_costRMCompmodel.RMSubCategory = icollection[i].SubCategoryName;
                    _costRMCompmodel.Name = ivcollection[i].Name;
                    _costRMCompmodel.CostUnitSName = ivcollection[i].CostUnitSName;

                    // _costRMCompmodel.CompGroupId = icollection[i].CompGroupId;

                    //   _costRMCompmodel.CompID = icollection[i].CompID;
                    //  _costRMCompmodel.ComponentList = Helper.ConvertObjectToSelectList(_icosting.GetComponentList(icollection[i].CompGroupId).Result);

                    // _costRMCompmodel.SupplierId = icollection[i].SupplierId;
                    // _costRMCompmodel.SupplierList = Helper.ConvertObjectToSelectList(_icosting.GetSupplier(icollection[i].RitemId).Result);

                    // _costRMCompmodel.ProcessID = icollection[i].ProcessID;
                    // _costRMCompmodel.ProcessList = Helper.ConvertObjectToSelectList(_icosting.ProcessListForAnlysis().Result);

                    _costRMCompmodel.CWAS = ivcollection[i].CWAS;
                    _costRMCompmodel.BOMWAS = ivcollection[i].BOMWAS;
                    _costRMCompmodel.RMPrice = ivcollection[i].RMPrice;
                    _costRMCompmodel.IsComponent = 0;

                    _costRMCompmodel.RMCategory = ivcollection[i].CategoryName;
                    _costRMCompmodel.RMSubCategory = ivcollection[i].SubCategoryName;
                    //_costRMCompmodel.CAfterWAS = icollection[i].CAfterWAS;
                    lock (_costRMCompmodelList)
                    {
                        _costRMCompmodelList.Add(_costRMCompmodel);
                    }
                }
                _costingmodel.CostingRMComponentModel = _costRMCompmodelList;

                return PartialView("_NewMaterialForCopyCosting", _costingmodel);
            }
            catch (Exception ex)
            {
                return Json("EditNewMaterialForCopyCosting " + ex.Message);
            }
        }

    }
}