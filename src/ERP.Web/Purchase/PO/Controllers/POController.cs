using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Business.Store;
using ERP.Domain.Entities;
using ERP.Web.Areas.PO.Models;
using ERP.Web.Areas.RMStock.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;

namespace ERP.Web.Areas.PO.Controllers
{
    [AuthLogin]
    [Area("PO")]
    public class POController : Controller
    {
        POModel PO = new POModel();
        IWebHostEnvironment _env;
        IPOContract _ipo;

        public POController(IWebHostEnvironment env, IPOContract po)
        {
            _env = env;
            _ipo = po;
        }

        public ActionResult POList()
        {
            try
            {
                PO.SupplierList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierList().Result);
                PO.ShipToList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                PO.SessionList = Helper.ConvertObjectToSelectList(_ipo.GetSessionYearList().Result);
                PO.RMCategoryList = Helper.ConvertObjectToSelectList(_ipo.GetCategoryList().Result);
                PO.RMList = Helper.ConvertObjectToSelectList(_ipo.GetRMList().Result);
                PO.RMSubCategoryList = Helper.FillDropDownList_Empty();
                PO.CancelStatusList = Helper.FillDropDownList_CancelActive();
                PO.MonthList = Helper.ConvertObjectToSelectList(_ipo.GetMonthList().Result);
                PO.YearList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetYearList().Result);
                PO.PODateFrom = DateTime.Now.Date;
                PO.PODateTo = DateTime.Now.Date;
                PO.DeliveryDateFrom = DateTime.Now.Date;
                PO.DeliveryDateTo = DateTime.Now.Date;
                PO.POTypeList = Helper.ConvertObjectToSelectList(_ipo.GetPOTypeList().Result);
                PO.BranchList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                PO.CreationDateFrom = DateTime.Now.Date;
                PO.CreationDateTo = DateTime.Now.Date;
                PO.ApprovedStatusList = Helper.FillDropDownList_ApprovedStatusList();
                return View(PO);
            }
            catch (Exception ex)
            {
                return Json("POList " + ex.Message);
            }
        }
        public ActionResult POListForApproval()
        {
            try
            {
                POSearch _Obj = new POSearch();
                _Obj.draw = 0;
                _Obj.start = 0;
                _Obj.length = 100;
                _Obj.sortColumn = "-";
                _Obj.sortColumnDirection = "-";
                _Obj.searchValue = "";
                _Obj.ApprovedStatus = 0;
                _Obj.CancelStatus = 0;
                _Obj.Session_Year ="-- Select --";
                var result = _ipo.PoApproval(_Obj).Result;
                List<ViewPOApprovalList> _lstViewPOPrint = result.data;
                return View(_lstViewPOPrint);
            }
            catch (Exception ex)
            {
                return Json("POListForApproval " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(POSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _ipo.LoadPo(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }

        public ActionResult CancelPOList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("CancelPOList " + ex.Message);
            }
        }

        public ActionResult CancelPOList_Partial(string search)
        {
            try
            {
                return PartialView("_CancelPOList", _ipo.GetListCancel(search).Result);   //GetViewPOMasterCancel
            }
            catch (Exception ex)
            {
                return Json("CancelPOList_Partial " + ex.Message);
            }
        }

        public ActionResult POPrintNew(int id, int isphotoprint)
        {
            try
            {
                IEnumerable<ViewPOPrint> data = _ipo.GetPOForPrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewPOPrint";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                //Image im;
                string path = "";
                table.Columns.Add("photo", Type.GetType("System.Byte[]"));
                table.Columns.Add("isphotoprint", typeof(System.Int16));
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    table.Rows[i]["isphotoprint"] = isphotoprint;
                    path = table.Rows[i]["Title"].ToString();
                    var webRootInfo = _env.WebRootPath;
                    var file = Path.Combine(webRootInfo, path);
                    if (System.IO.File.Exists(file))
                    {
                        FileInfo fInfo = new FileInfo(file);
                        long numBytes = fInfo.Length;
                        FileStream fStream = new FileStream(file, FileMode.Open, FileAccess.Read);
                        BinaryReader br = new BinaryReader(fStream);
                        table.Rows[i]["photo"] = br.ReadBytes((int)numBytes);
                    }
                    else
                    {
                        table.Rows[i]["photo"] = null;
                    }
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewPOPrint.xml"), XmlWriteMode.WriteSchema);

                ReportClass rptH = new ReportClass();
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTPONew.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("POPrintNew " + ex.Message);
            }
        }

        public JsonResult EmailSend(long poid)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewPOPrint> data = _ipo.GetPOForPrint(poid).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewPOPrint";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewPOPrint.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/CrystalReport1.rpt");
                //table.WriteXml(@"C:\Print\ViewPOPrint.xml", XmlWriteMode.WriteSchema);
                //rptH.FileName = Path.Combine(_env.WebRootPath.Replace("wwwroot", ""), "Areas/PO/Views/PO/CrystalReport1.rpt");// Server.MapPath("/Views/PO/CrystalReport1.rpt");rptH.FileName = Path.Combine(_env.ContentRootPath, "Areas/PO/Views/PO/CrystalReport1.rpt");// Server.MapPath("/Views/PO/CrystalReport1.rpt");
                rptH.Load();
                rptH.SetDataSource(table);

                string pdfname = table.Rows[0]["PONO"].ToString().Replace("/", "_") + ".pdf";
                var uploads = Path.Combine("uploads/popdf", pdfname);
                uploads = Path.Combine(_env.WebRootPath, uploads);
                rptH.ExportToDisk(ExportFormatType.PortableDocFormat, uploads);

                //List<ViewPOPrint> data = new List<ViewPOPrint>();
                //data = _ipo.GetPOForPrint(id).Result;

                EmailSendDetails EmailSend = new EmailSendDetails();
                EmailSend.EmailSendID = _ipo.GetNewEmailSendID().Result;
                EmailSend.EmailTypeId = 1;
                EmailSend.RecordID = poid;
                EmailSend.EmailAddress = table.Rows[0]["SupplierEmail"].ToString();
                EmailSend.AttachmentPath = uploads;
                EmailSend.SendDate = DateTime.Now.Date;
                EmailSend.SendStatus = 1;
                EmailSend.CCEmail = "-";

                string result = _ipo.PostEmailSend(EmailSend).Result;

                ViewSendEmail _viewsendemail = new ViewSendEmail();
                _viewsendemail = _ipo.GetViewSendEmail(EmailSend.EmailSendID).Result;

                SmtpClient client = new SmtpClient(_viewsendemail.OutGoingServer);

                client.Port = _viewsendemail.Port;// 587;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                System.Net.NetworkCredential credentials = new System.Net.NetworkCredential(_viewsendemail.EmailAddress, _viewsendemail.EmailPassword);
                client.EnableSsl = true;
                client.Credentials = credentials;
                try
                {
                    Attachment attachdata = new Attachment(_viewsendemail.AttachmentPath, MediaTypeNames.Application.Octet);
                    //var mail = new MailMessage(_viewsendemail.EmailAddress.Trim(), _viewsendemail.SendToEmailAddress.Trim());
                    var mail = new MailMessage();
                    mail.From = new MailAddress(_viewsendemail.EmailAddress.Trim());
                    if (_viewsendemail.SendToEmailAddress.Contains(","))
                    {
                        string[] oneemail = _viewsendemail.SendToEmailAddress.ToString().Split(',');
                        for (int i = 0; i < oneemail.Length; i++)
                        {
                            mail.To.Add(oneemail[i].ToString());
                        }
                    }
                    else
                    {
                        mail.To.Add(_viewsendemail.SendToEmailAddress.ToString());
                    }

                    if (!string.IsNullOrEmpty(_viewsendemail.CC) && _viewsendemail.CC != "-")
                    {
                        if (_viewsendemail.CC.Contains(","))
                        {
                            string[] onecc = _viewsendemail.CC.ToString().Split(',');
                            for (int i = 0; i < onecc.Length; i++)
                            {
                                mail.CC.Add(onecc[i].ToString());
                            }
                        }
                        else
                        {
                            mail.CC.Add(_viewsendemail.CC);
                        }
                    }

                    if (!string.IsNullOrEmpty(_viewsendemail.BCC) && _viewsendemail.BCC != "-")
                    {
                        if (_viewsendemail.BCC.Contains(","))
                        {
                            string[] onebcc = _viewsendemail.BCC.ToString().Split(',');
                            for (int i = 0; i < onebcc.Length; i++)
                            {
                                mail.Bcc.Add(onebcc[i].ToString());
                            }
                        }
                        else
                        {
                            mail.Bcc.Add(_viewsendemail.BCC);
                        }
                    }

                    mail.Subject = _viewsendemail.EmailSubject;
                    mail.IsBodyHtml = true;
                    mail.Body = _viewsendemail.EmailHeader.Replace(System.Environment.NewLine, "<br>") + "<br> <br> <br> <p>" + _viewsendemail.EmailFooter.Replace(System.Environment.NewLine, "<br>") + "</p>";
                    mail.Attachments.Add(attachdata);
                    client.Send(mail);

                    string result2 = _ipo.PutPOEmailStatus(poid).Result;

                    return Json(result2);
                    //RedirectToAction("POList");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                return Json("EmailSend " + ex.Message);
            }
        }

        public JsonResult GetRMCategory(long suppid)
        {
            try
            {
                return Json(_ipo.GetRMCategoryList(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMCategory " + ex.Message);
            }
        }

        public JsonResult GetRMSubCategory(long suppid, long catid)
        {
            try
            {
                return Json(_ipo.GetRMSubCategoryList(suppid, catid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMSubCategory " + ex.Message);
            }
        }

        public JsonResult GetRMList(long suppid, long scatid)
        {
            try
            {
                return Json(_ipo.GetRMList(suppid, scatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMList " + ex.Message);
            }
        }

        public JsonResult GetRMDetails(int ritemid)
        {
            try
            {
                return Json(_ipo.GetRMDetails(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMDetails " + ex.Message);
            }
        }

        public JsonResult GetRMSuppRate(long ritemid, long suppid)
        {
            try
            {
                return Json(_ipo.RMSuppRate(ritemid, suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMSuppRate " + ex.Message);
            }
        }

        public JsonResult GetTaxRate(int taxid)
        {
            try
            {
                return Json(_ipo.GetTaxRate(taxid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetTaxRate " + ex.Message);
            }
        }

        public JsonResult GetCurrencyofSupplier(long suppid)
        {
            try
            {
                return Json(_ipo.GetCurrencyofSupplier(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetCurrencyofSupplier " + ex.Message);
            }
        }

        public JsonResult PutPOStatus(long poid)
        {
            try
            {
                return Json(_ipo.PutPOStatus(poid).Result);
            }
            catch (Exception ex)
            {
                return Json("PutPOStatus " + ex.Message);
            }
        }

        public JsonResult GetBranchDetails(long branchid)
        {
            try
            {
                return Json(_ipo.GetBranchDetails(branchid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBranchDetails " + ex.Message);
            }
        }

        public JsonResult GetSupplierDetails(int suppid)
        {
            try
            {
                return Json(_ipo.GetSupplierDetails(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSupplierDetails " + ex.Message);
            }
        }

        public JsonResult GetPONO_Session(DateTime podate)
        {
            try
            {
                POMaster _oPOMaster = new POMaster();
                _oPOMaster.Podate = podate;
                _oPOMaster = _ipo.GetPONO_Session(_oPOMaster).Result;
                return Json(_oPOMaster);
            }
            catch (Exception ex)
            {
                return Json("GetPONO_Session " + ex.Message);
            }
        }

        public ActionResult CreatePO()
        {
            try
            {
                PO = new POModel();
                PO.EditMode = 0;
                PO.BranchList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                PO.ShipToList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                PO.SupplierList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierList().Result);
                PO.RMList = Helper.FillDropDownList_Empty();
                PO.TaxList = Helper.ConvertObjectToSelectList(_ipo.FillTax().Result);
                PO.PODate = DateTime.Now.Date;
                PO.Dldate = DateTime.Now.Date;

                //PO.PONO = _ipo.GetNewPONO().Result;
                POMaster _oPOMaster = new POMaster();
                _oPOMaster.Podate = DateTime.Now.Date;
                _oPOMaster = _ipo.GetPONO_Session(_oPOMaster).Result;
                PO.PONO = _oPOMaster.Pono;
                PO.NewDate = _oPOMaster.NewDate;

                PO.POTypeId = 1;
                PO.IsPOFromBOM = false;
                PO.PoAgainstOrder = 0;

                PO.PaymentTermList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetListPOPT().Result);
                PO.DeliveryTermList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetListPODT().Result);
                PO.TransportList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetListPOT().Result);

                PO.GetBuyerCodeList = Helper.ConvertObjectToSelectList(_ipo.GetBuyerCodeList().Result);
                PO.GetSaleOrderList = Helper.FillDropDownList_Empty();
                PO.POTypeList = Helper.ConvertObjectToSelectList(_ipo.GetPOTypeList().Result);

                POSettingsDetails _opos = new POSettingsDetails();
                _opos = _ipo.GetPOSettingsDetails().Result;
                PO.PORemark = _opos.Remark;
                PO.DeclarationHide = _opos.Declaration;
                PO.ForAnyQuery = _opos.ForAnyQuery;

                PO.MultipleOrders = "-";
                PO.SupplierCurrencyList = Helper.FillDropDownList_Empty();
                return View(PO);
            }
            catch (Exception ex)
            {
                return Json("CreatePO " + ex.Message);
            }
        }

        public JsonResult GetSaleOrderList(long BuyerId)
        {
            try
            {
                return Json(_ipo.GetSaleOrderList(BuyerId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSaleOrderList " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] POModel PO)
        {
            try
            {
                bool status = false;
                POMaster POM = new POMaster();
                if (PO.EditMode == 1)
                {
                    POM.Poid = PO.POID;
                    POM.Pono = PO.PONO;
                    POM.POSerial = PO.POSerial;
                    POM.SessionYear = PO.SessionYear;
                }
                else
                {
                    // POMaster _oPOMaster = new POMaster();
                    //_oPOMaster.Podate = PO.PODate;
                    //_oPOMaster = _ipo.GetPONO_Session(_oPOMaster).Result;
                    POM.Poid = 0;//_oPOMaster.Poid;
                    POM.Pono = "-"; //_oPOMaster.Pono;
                    POM.POSerial = 0;// _oPOMaster.POSerial;
                    POM.SessionYear = "-";// _oPOMaster.SessionYear;
                }
                POM.POTypeId = PO.POTypeId;
                POM.Podate = PO.PODate;
                POM.Dldate = PO.Dldate;
                POM.Sid = PO.SupplierId;
                POM.Mode = "-";
                POM.Sref = "-";
                POM.Orf = "-";
                POM.Dispatch = "-";
                POM.Destination = "-";
                POM.Terms = PO.Terms;
                if (PO.PORemark == "") { POM.Remark = "-"; }
                else { POM.Remark = PO.PORemark; }
                POM.Amount = PO.TotalAmount;
                POM.Amtwords = PO.Amtwords;
                POM.UserId = HttpContext.Session.GetInt32("userid").Value;
                //POM.PoAgainstOrder = 0;
                POM.PoAgainstOrder = PO.PoAgainstOrder;
                POM.IssuedBy = 0;
                POM.OrderId = 0;
                POM.ItemId = 0;
                POM.ItemCode = "-";
                POM.ChangeDilervery = 0;
                POM.NewDate = DateTime.Now;
                POM.ReasonForChange = "-";
                POM.CancelStatus = 0;
                POM.ReasonForModify = "-";
                //POM.MultipleOrders = PO.MultipleOrders;
                //if (PO.MultipleOrders == "") { POM.MultipleOrders = "-"; }
                //else { POM.MultipleOrders = PO.MultipleOrders; }

                POM.MultipleOrders = PO.MultipleOrders;

                //POM.POSerial = _ipo.GetNewPOSerial().Result;
                POM.EmailDate = DateTime.Now.Date;
                POM.Complete = 0;
                POM.TaxId = PO.TaxId;

                POM.BranchId = PO.BranchId;

                POM.TotalIGST = PO.TotalIGST;
                POM.TotalCGST = PO.TotalCGST;
                POM.TotalSGST = PO.TotalSGST;
                POM.RMTotal = PO.RMTotal;
                POM.TaxAmount = PO.TaxAmount;
                POM.TotalAmtAfterTax = PO.TotalAmtAfterTax;
                POM.SH = PO.SH;
                POM.Freight = PO.Freight;
                POM.Other = PO.Other;
                POM.RoundOff = PO.RoundOff;
                POM.NetAmount = PO.NetAmount;

                POM.PaymentTerm = PO.PT;
                //if (PO.PT == "-- Select --") { POM.PaymentTerm = "-"; }
                //else { POM.PaymentTerm = PO.PT; }
                POM.DeliveryTerm = PO.DT;
                //if (PO.DT == "-- Select --") { POM.DeliveryTerm = "-"; }
                //else { POM.DeliveryTerm = PO.DT; }
                POM.Transport = PO.POTransport;
                //if (PO.POTransport == "-- Select --") { POM.Transport = "-"; }
                //else { POM.Transport = PO.POTransport; }
                if (PO.Declaration == "") { POM.Declaration = "-"; }
                else { POM.Declaration = PO.Declaration; }
                if (PO.ForAnyQuery == "") { POM.ForAnyQuery = "-"; }
                else { POM.ForAnyQuery = PO.ForAnyQuery; }

                POM.BuyerId = PO.BuyerId;
                POM.CID = PO.SupplierCurrencyId;
                POM.CurrencyName = PO.SupplierCurrency;
                POM.IsApproved = PO.IsApproved;
                POM.ApprovedBy = PO.ApprovedBy;
                POM.ApprovedDate = DateTime.Now.Date;

                POM.ShipToId = PO.ShipToId;
                POM.ShipToAddress = PO.ShipToAddress;
                POM.FreightTaxId = PO.FreightTaxId;
                POM.FreightTaxPer = PO.FreightTaxPer;
                POM.AfterTaxFreightAmt = PO.AfterTaxFreightAmt;

                POChild _pochild;
                List<POChild> icollection = new List<POChild>();
                // long POChildID = _ipo.GetNewPOChildID().Result;
                for (int i = 0; i < PO.POChildModel.Count; i++)
                {
                    _pochild = new POChild();
                    if (PO.POChildModel[i].POChildID > 0)
                    {
                        _pochild.POChildID = PO.POChildModel[i].POChildID;
                    }
                    else
                    {
                        _pochild.POChildID = 0;// POChildID;
                                               // POChildID++;
                    }
                    _pochild.POID = POM.Poid;
                    _pochild.SNo = i + 1;
                    _pochild.RItem_Id = PO.POChildModel[i].RItem_Id;
                    _pochild.Qty = PO.POChildModel[i].Qty;
                    _pochild.Unit = PO.POChildModel[i].Unit;

                    _pochild.FactoryQty = PO.POChildModel[i].FactoryQty;
                    _pochild.FactoryUnit = PO.POChildModel[i].FactoryUnit;
                    _pochild.ConversionFactor = PO.POChildModel[i].ConversionFactor;

                    _pochild.Rate = PO.POChildModel[i].Rate;
                    _pochild.Amount = PO.POChildModel[i].Amount;
                    _pochild.RDesc = PO.POChildModel[i].RDesc;

                    _pochild.HSNCode = PO.POChildModel[i].HSNCode;
                    _pochild.TaxId = PO.POChildModel[i].TaxId;
                    _pochild.IGSTPer = PO.POChildModel[i].IGSTPer;
                    _pochild.IGSTAmt = PO.POChildModel[i].IGSTAmt;
                    _pochild.CGSTPer = PO.POChildModel[i].CGSTPer;
                    _pochild.CGSTAmt = PO.POChildModel[i].CGSTAmt;
                    _pochild.SGSTPer = PO.POChildModel[i].SGSTPer;
                    _pochild.SGSTAmt = PO.POChildModel[i].SGSTAmt;
                    _pochild.AmtAfterTax = PO.POChildModel[i].AmtAfterTax;
                    _pochild.ActualRate = PO.POChildModel[i].ActualRate;
                    _pochild.LineDiscountPer = PO.POChildModel[i].LineDiscountPer;
                    _pochild.LineDiscountAmount = PO.POChildModel[i].LineDiscountAmount;
                    icollection.Add(_pochild);

                }
                POM.POChild = icollection;


                List<POForSaleOrderDetails> _POForSaleOrderDetails = new List<POForSaleOrderDetails>();
                POForSaleOrderDetails _objPOForSaleOrderDetails;
                if (PO.POForSaleOrderModel.Count() > 0)
                {
                    POM.MultipleOrders = "-";
                    for (int i = 0; i < PO.POForSaleOrderModel.Count; i++)
                    {
                        _objPOForSaleOrderDetails = new POForSaleOrderDetails();
                        _objPOForSaleOrderDetails.POForSaleOrderId = 0;
                        _objPOForSaleOrderDetails.Poid = POM.Poid;
                        _objPOForSaleOrderDetails.OrderMasterId = PO.POForSaleOrderModel[i].OrderMasterId;
                        _POForSaleOrderDetails.Add(_objPOForSaleOrderDetails);
                    }
                }
                POM.POForSaleOrderDetails = _POForSaleOrderDetails;
                APIPostResponse aPIPostResponse = new APIPostResponse();
                if (PO.EditMode == 1)
                {
                    aPIPostResponse = _ipo.Put(POM).Result;
                }
                else
                {
                    aPIPostResponse = _ipo.Post(POM).Result;
                }

                return Json(aPIPostResponse);

                //ModelState.Clear();
                //return RedirectToAction("CreatePO");
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public JsonResult GetAmtinWords(string value, string? currency)
        {
            try
            {
                return Json(Helper.ConvertDoubleCurrencytoWords(value, currency));
            }
            catch (Exception ex)
            {
                return Json("GetAmtinWords " + ex.Message);
            }
        }

        public ActionResult EditPO(long id)
        {
            try
            {
                POMaster _pom = new POMaster();
                _pom = _ipo.Get(id).Result;

                POModel _pomodel = new POModel();
                _pomodel.SupplierCurrencyList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierCurrencyList(_pom.Sid).Result);
                _pomodel.BranchList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                _pomodel.SupplierList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierList().Result);
                //_pomodel.RMCategoryList = Helper.ConvertObjectToSelectList(_ipo.GetRMCategoryList(_pom.Sid).Result);
                //_pomodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _pomodel.RMList = Helper.ConvertObjectToSelectList(_ipo.GetRMListFromSupplier(_pom.Sid).Result);// Helper.FillDropDownList_Empty();
                _pomodel.TaxList = Helper.ConvertObjectToSelectList(_ipo.FillTax().Result);
                //  _pomodel.Currency = _ipo.GetCurrencyofSupplier(_pom.Sid).Result;

                _pomodel.PaymentTermList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetListPOPT().Result);
                _pomodel.DeliveryTermList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetListPODT().Result);
                _pomodel.TransportList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetListPOT().Result);

                _pomodel.ShipToList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);

                _pomodel.BuyerId = _pom.BuyerId;
                _pomodel.GetBuyerCodeList = Helper.ConvertObjectToSelectList(_ipo.GetBuyerCodeList().Result);
                _pomodel.GetSaleOrderList = Helper.ConvertObjectToSelectList(_ipo.GetSaleOrderList(_pom.BuyerId).Result);
                _pomodel.POTypeList = Helper.ConvertObjectToSelectList(_ipo.GetPOTypeList().Result);
                _pomodel.POTypeId = _pom.POTypeId;

                _pomodel.POID = _pom.Poid;
                _pomodel.PONO = _pom.Pono;
                _pomodel.PODate = _pom.Podate;
                _pomodel.Dldate = _pom.Dldate;
                _pomodel.SupplierId = _pom.Sid;
                _pomodel.Mode = "-";
                _pomodel.Sref = "-";
                _pomodel.Orf = "-";
                _pomodel.Dispatch = "-";
                _pomodel.Destination = "-";
                _pomodel.Terms = _pom.Terms;
                _pomodel.PORemark = _pom.Remark;
                _pomodel.TotalAmount = _pom.Amount;
                _pomodel.Amtwords = "-";
                _pomodel.SessionYear = _pom.SessionYear;
                _pomodel.UserId = _pom.UserId;
                /*_pomodel.PoAgainstOrder = 0; */
                _pomodel.PoAgainstOrder = _pom.PoAgainstOrder;
                _pomodel.IssuedBy = 0;
                _pomodel.OrderId = 0;
                _pomodel.ItemId = 0;
                _pomodel.ItemCode = "-";
                _pomodel.ChangeDilervery = 0;
                _pomodel.NewDate = DateTime.Now.Date;
                _pomodel.ReasonForChange = "-";
                _pomodel.CancelStatus = 0;
                _pomodel.ReasonForModify = "-";
                _pomodel.POSerial = _pom.POSerial;
                _pomodel.TaxId = _pom.TaxId;

                _pomodel.BranchId = _pom.BranchId;
                _pomodel.TotalIGST = _pom.TotalIGST;
                _pomodel.TotalCGST = _pom.TotalCGST;
                _pomodel.TotalSGST = _pom.TotalSGST;
                _pomodel.RMTotal = _pom.RMTotal;
                _pomodel.TaxAmount = _pom.TaxAmount;
                _pomodel.TotalAmtAfterTax = _pom.TotalAmtAfterTax;
                _pomodel.SH = _pom.SH;
                _pomodel.Freight = _pom.Freight;
                _pomodel.Other = _pom.Other;
                _pomodel.RoundOff = _pom.RoundOff;
                _pomodel.NetAmount = _pom.NetAmount;
                _pomodel.Amtwords = _pom.Amtwords;

                _pomodel.PT = _pom.PaymentTerm;
                _pomodel.DT = _pom.DeliveryTerm;
                _pomodel.POTransport = _pom.Transport;
                _pomodel.Declaration = _pom.Declaration;
                _pomodel.ForAnyQuery = _pom.ForAnyQuery;
                _pomodel.MultipleOrders = _pom.MultipleOrders;
                _pomodel.EditMode = 1;
                _pomodel.IsApproved = _pom.IsApproved;
                _pomodel.ApprovedBy = _pom.ApprovedBy;
                _pomodel.IsPOFromBOM = false;
                _pomodel.SupplierCurrencyId = _pom.CID;
                _pomodel.ShipToId = _pom.ShipToId;
                _pomodel.ShipToAddress = _pom.ShipToAddress;

                _pomodel.FreightTaxId = _pom.FreightTaxId;
                _pomodel.AfterTaxFreightAmt = _pom.AfterTaxFreightAmt;
                _pomodel.FreightTaxPer = _pom.FreightTaxPer;
                POChildModel _pochildmodel;
                List<POChildModel> _pochildmoledlist = new List<POChildModel>();

                List<ViewPOChild> icollection = new List<ViewPOChild>();
                icollection = _ipo.GetPOChild(id).Result;

                for (int i = 0; i < icollection.Count; i++)
                {
                    _pochildmodel = new POChildModel();
                    _pochildmodel.POChildID = icollection[i].POChildID;
                    _pochildmodel.POID = icollection[i].POID;
                    _pochildmodel.SNo = icollection[i].SNo;
                    _pochildmodel.RItem_Id = icollection[i].RItem_Id;
                    _pochildmodel.RMCode = icollection[i].RMCode;
                    _pochildmodel.Full_Name = icollection[i].RMCode + " @ " + icollection[i].Full_Name;
                    _pochildmodel.RMSubCategory = icollection[i].SubCategoryName;
                    _pochildmodel.Qty = icollection[i].Qty;
                    _pochildmodel.Unit = icollection[i].Unit;
                    _pochildmodel.FactoryQty = icollection[i].FactoryQty;
                    _pochildmodel.FactoryUnit = icollection[i].FactoryUnit;
                    _pochildmodel.ConversionFactor = icollection[i].ConversionFactor;
                    _pochildmodel.Rate = icollection[i].ActualRate;
                    _pochildmodel.ActualRate = icollection[i].Rate;//For Discount rate we swap rate 
                    _pochildmodel.Amount = icollection[i].Amount;
                   _pochildmodel.RDesc = icollection[i].RDesc;
                    _pochildmodel.RMList = Helper.ConvertObjectToSelectList(_ipo.GetRMList(_pom.Sid, 145).Result);

                    _pochildmodel.HSNCode = icollection[i].HSNCode;
                    _pochildmodel.TaxId = icollection[i].TaxId;
                    _pochildmodel.TaxPer = icollection[i].TaxPer;
                    _pochildmodel.TaxFullName = icollection[i].TaxFullName;
                    _pochildmodel.IGSTPer = icollection[i].IGSTPer;
                    _pochildmodel.IGSTAmt = icollection[i].IGSTAmt;
                    _pochildmodel.CGSTPer = icollection[i].CGSTPer;
                    _pochildmodel.CGSTAmt = icollection[i].CGSTAmt;
                    _pochildmodel.SGSTPer = icollection[i].SGSTPer;
                    _pochildmodel.SGSTAmt = icollection[i].SGSTAmt;
                    _pochildmodel.AmtAfterTax = icollection[i].AmtAfterTax;
                    _pochildmodel.LineDiscountPer = icollection[i].LineDiscountPer;
                    _pochildmodel.LineDiscountAmount = icollection[i].LineDiscountAmount;
                    _pochildmodel.IsPOChildGRNExist = icollection[i].IsPOChildGRNExist;
                    _pochildmoledlist.Add(_pochildmodel);
                }
                _pomodel.POChildModel = _pochildmoledlist;

                return View("CreatePO", _pomodel);
            }
            catch (Exception ex)
            {
                return Json("EditPO " + ex.Message);
            }
        }

        public ActionResult ShowPOfromOrderBom()
        {
            try
            {

                List<TempPOChild> listtpochild = new List<TempPOChild>();
                listtpochild = _ipo.GetTempPOChild().Result;

                POModel PO = new POModel();
                PO.EditMode = 0;
                PO.ByOrderBOM = 1;
                PO.POTypeList = Helper.ConvertObjectToSelectList(_ipo.GetPOTypeList().Result);
                PO.POTypeId = 1;
                PO.BranchId = 1;
                PO.BranchList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                PO.PaymentTermList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetListPOPT().Result);
                PO.DeliveryTermList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetListPODT().Result);
                PO.TransportList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetListPOT().Result);

                PO.SupplierList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierList().Result);
                PO.RMCategoryList = Helper.ConvertObjectToSelectList(_ipo.GetRMCategoryList(listtpochild[0].SupplierID).Result);
                PO.SupplierCurrencyList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierCurrencyList(listtpochild[0].SupplierID).Result);
                PO.RMSubCategoryList = Helper.FillDropDownList_Empty();
                PO.RMList = Helper.FillDropDownList_Empty();
                PO.TaxList = Helper.ConvertObjectToSelectList(_ipo.FillTax().Result);
                PO.Currency = _ipo.GetCurrencyofSupplier(listtpochild[0].SupplierID).Result;

                PO.GetBuyerCodeList = Helper.ConvertObjectToSelectList(_ipo.GetBuyerCodeList().Result);
                PO.GetSaleOrderList = Helper.FillDropDownList_Empty();

                PO.SupplierId = listtpochild[0].SupplierID;
                PO.PODate = DateTime.Now.Date;
                PO.Dldate = DateTime.Now.Date;

                //PO.PONO = _ipo.GetNewPONO().Result;
                POMaster _oPOMaster = new POMaster();
                _oPOMaster.Podate = DateTime.Now.Date;
                _oPOMaster = _ipo.GetPONO_Session(_oPOMaster).Result;
                PO.PONO = _oPOMaster.Pono;
                PO.NewDate = _oPOMaster.NewDate;

                PO.PORemark = "-";
                PO.RMTotal = 0;
                PO.EditMode = 0;
                PO.IsPOFromBOM = true;
                PO.PoAgainstOrder = 2;

                POChildModel _pochildmodel;
                List<POChildModel> _pochildmoledlist = new List<POChildModel>();

                ViewRItemShow vritemshow = new ViewRItemShow();

                for (int i = 0; i < listtpochild.Count; i++)
                {
                    _pochildmodel = new POChildModel();
                    //_pochildmodel.POChildID = icollection[i].POChildID;
                    //_pochildmodel.POID = icollection[i].POID;
                    //_pochildmodel.RMCode = listtpochild[i].RMCode;

                    _pochildmodel.SNo = listtpochild[i].SNo;
                    _pochildmodel.RItem_Id = listtpochild[i].RItem_Id;

                    vritemshow = _ipo.RItemShow(listtpochild[i].RItem_Id).Result;
                    _pochildmodel.Full_Name = vritemshow.Full_Name;
                    _pochildmodel.RMSubCategory = vritemshow.SubCategoryName;
                    _pochildmodel.Qty = listtpochild[i].Qty;
                    _pochildmodel.Rate = listtpochild[i].Rate;
                    _pochildmodel.Amount = listtpochild[i].Amount;
                    _pochildmodel.Unit = listtpochild[i].Unit;
                    _pochildmodel.FactoryQty = listtpochild[i].Qty;
                    _pochildmodel.FactoryUnit = listtpochild[i].Unit;
                    _pochildmodel.RDesc = listtpochild[i].RDesc;
                   // _pochildmodel.RDesc = "-";

                    _pochildmodel.HSNCode = vritemshow.HSNCode;
                    _pochildmodel.TaxId = vritemshow.TaxId;
                    _pochildmodel.TaxPer = vritemshow.TaxPer;
                    _pochildmodel.TaxFullName = vritemshow.TaxFullName;
                    _pochildmodel.IGSTPer = 0;
                    _pochildmodel.IGSTAmt = 0;
                    _pochildmodel.CGSTPer = 0;
                    _pochildmodel.CGSTAmt = 0;
                    _pochildmodel.SGSTPer = 0;
                    _pochildmodel.SGSTAmt = 0;
                    _pochildmodel.AmtAfterTax = listtpochild[i].Amount; ;
                    _pochildmodel.ConversionFactor = vritemshow.ConversionFactor;

                    PO.RMTotal += listtpochild[i].Amount;
                    _pochildmoledlist.Add(_pochildmodel);
                }
                PO.POChildModel = _pochildmoledlist;
                return View("CreatePO", PO);
            }
            catch (Exception ex)
            {
                return Json("ShowPOfromOrderBom " + ex.Message);
            }
        }

        public ActionResult POBalanceList(long id)
        {
            try
            {
                //PO.SupplierList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierList().Result);
                //PO.RMCategoryList = Helper.ConvertObjectToSelectList(_ipo.GetCategoryList().Result);
                //PO.RMSubCategoryList = Helper.FillDropDownList_Empty();
                //PO.POBalaceTypeList = Helper.FillDropDownList_POBalaceType();
                //PO.POBalaceTypeId = 1;
                //PO.PODateFrom = DateTime.Now.Date;
                //PO.PODateTo = DateTime.Now.Date;
                //PO.DeliveryDateFrom = DateTime.Now.Date;
                //PO.DeliveryDateTo = DateTime.Now.Date;
                PO.RItem_ID = id;
                PO.POBalaceTypeId = 1;
                PO.POBalaceTypeList = Helper.FillDropDownList_POBalaceType();
                PO.RMList = Helper.ConvertObjectToSelectList(_ipo.GetRMList().Result);

                PO.SupplierList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierList().Result);
                PO.SessionList = Helper.ConvertObjectToSelectList(_ipo.GetSessionYearList().Result);
                PO.RMCategoryList = Helper.ConvertObjectToSelectList(_ipo.GetCategoryList().Result);
                PO.RMSubCategoryList = Helper.FillDropDownList_Empty();
                PO.CancelStatusList = Helper.FillDropDownList_CancelActive();
                PO.MonthList = Helper.ConvertObjectToSelectList(_ipo.GetMonthList().Result);
                PO.YearList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetYearList().Result);
                PO.PODateFrom = DateTime.Now.Date;
                PO.PODateTo = DateTime.Now.Date;
                PO.DeliveryDateFrom = DateTime.Now.Date;
                PO.DeliveryDateTo = DateTime.Now.Date;
                PO.BranchList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                PO.CreationDateFrom = DateTime.Now.Date;
                PO.CreationDateTo = DateTime.Now.Date;

                return View(PO);
            }
            catch (Exception ex)
            {
                return Json("POBalanceList " + ex.Message);
            }
        }

        public ActionResult POBalanceList_Partial(POSearch po)
        {
            try
            {
                List<ViewPOBalance> _lViewPOBalancePartial = _ipo.GetPOBalanceList(po).Result;
                return PartialView("_POBalanceList", _lViewPOBalancePartial);
            }
            catch (Exception ex)
            {
                return Json("POBalanceList_Partial " + ex.Message);
            }
        }


        public ActionResult SupplierAverageDelayList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("SupplierAverageDelayList " + ex.Message);
            }
        }

        public ActionResult SupplierAverageDelayList_Partial(string search)
        {
            try
            {
                return PartialView("_SupplierAverageDelayList", _ipo.GetSupplierAverageDelayList(search).Result);

            }
            catch (Exception ex)
            {
                return Json("SupplierAverageDelayList_Partial " + ex.Message);
            }
        }

        public ActionResult SupplierPerformanceList_Partial(long supplierid)
        {
            try
            {
                return PartialView("_SupplierPerformanceList", _ipo.GetSupplierPerformanceList(supplierid).Result);

            }
            catch (Exception ex)
            {
                return Json("SupplierPerformanceList_Partial " + ex.Message);
            }
        }


        public JsonResult GetSubCategory(long catid)
        {
            try
            {
                return Json(_ipo.GetSubCategoryList(catid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSubCategory " + ex.Message);
            }
        }

        public JsonResult GetRMListFromSupplier(long supplierid)
        {
            try
            {
                return Json(_ipo.GetRMListFromSupplier(supplierid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMListFromSupplier " + ex.Message);
            }
        }

        public JsonResult RefreshBranch()
        {
            try
            {
                return Json(_ipo.GetListBranch().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshBranch " + ex.Message);
            }
        }
        public JsonResult RefreshSupplier()
        {
            try
            {
                return Json(_ipo.GetSupplierList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshSupplier " + ex.Message);
            }
        }


        public JsonResult RefreshPayment_Term()
        {
            try
            {
                return Json(_ipo.GetListPOPT().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshPayment_Term " + ex.Message);
            }
        }

        public JsonResult RefreshDeliveryTerm()
        {
            try
            {
                return Json(_ipo.GetListPODT().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshDeliveryTerm " + ex.Message);
            }
        }

        public JsonResult RefreshTransportTerm()
        {
            try
            {
                return Json(_ipo.GetListPOT().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshTransportTerm " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataForPOBal(POSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _ipo.LoadDataForPOBal(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("ProductList_Partial " + ex.Message);
            }
        }

        #region POPrintWithoutPrice
        public ActionResult POPrintWithoutPrice(int id, int isphotoprint)
        {
            try
            {
                IEnumerable<ViewPOPrint> data = _ipo.GetPOForPrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewPOPrint";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                //Image im;
                string path = "";
                table.Columns.Add("photo", Type.GetType("System.Byte[]"));
                table.Columns.Add("isphotoprint", typeof(System.Int16));
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    table.Rows[i]["isphotoprint"] = isphotoprint;

                    path = table.Rows[i]["Title"].ToString();
                    var webRootInfo = _env.WebRootPath;
                    var file = Path.Combine(webRootInfo, path);
                    if (System.IO.File.Exists(file))
                    {
                        FileInfo fInfo = new FileInfo(file);
                        long numBytes = fInfo.Length;
                        FileStream fStream = new FileStream(file, FileMode.Open, FileAccess.Read);
                        BinaryReader br = new BinaryReader(fStream);
                        table.Rows[i]["photo"] = br.ReadBytes((int)numBytes);
                    }
                    else
                    {
                        table.Rows[i]["photo"] = null;
                    }
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewPOPrint.xml"), XmlWriteMode.WriteSchema);

                ReportClass rptH = new ReportClass();
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTPOWithoutPrice.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("POPrintWithoutPrice " + ex.Message);
            }
        }
        #endregion

        #region Runnin&CompletedPOList
        public ActionResult RunningPOList()
        {
            try
            {
                PO.BranchList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                PO.SupplierList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierList().Result);
                // PO.CancelStatusList = Helper.FillDropDownList_CancelActive();
                PO.PODateFrom = DateTime.Now.Date;
                PO.PODateTo = DateTime.Now.Date;
                return View(PO);
                // return View();
            }
            catch (Exception ex)
            {
                return Json("RunningPOList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataForRunningPO(POSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _ipo.LoadDataForRunningPO(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }

        //public ActionResult RunningPOList_Partial(POSearch po)
        //{
        //    try
        //    {
        //        List<ViewRunningPOList> _lstViewRunningPOList = _ipo.GetRunningPOList(po).Result;
        //        return PartialView("_RunningPOList", _lstViewRunningPOList);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("RunningPOList_Partial " + ex.Message);
        //    }
        //}

        public JsonResult RunningPOListComplete(long poid)
        {
            try
            {
                POModel PO = new POModel();
                return Json(_ipo.RunningPOListComplete(poid).Result);
            }
            catch (Exception ex)
            {
                return Json("RunningPOListComplete " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveRunningPOList([FromBody] POModel POM)
        {
            try
            {
                POMaster _POMaster = new POMaster();

                List<POMaster> collection = new List<POMaster>();

                for (int i = 0; i < POM.POChildModel.Count; i++)
                {
                    _POMaster = new POMaster();
                    _POMaster.Poid = POM.POChildModel[i].POID;

                    lock (collection)
                    {
                        collection.Add(_POMaster);
                    }
                }

                string result = _ipo.PutPOCompleteStatus(collection).Result;
                return Json("Record Saved");
            }
            catch (Exception ex)
            {
                return Json("SaveRunningPOList " + ex.Message);
            }
        }

        public ActionResult CompletedPOList()
        {
            try
            {
                PO.BranchList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                PO.SupplierList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierList().Result);
                PO.SessionList = Helper.ConvertObjectToSelectList(_ipo.GetSessionYearList().Result);
                PO.RMCategoryList = Helper.ConvertObjectToSelectList(_ipo.GetCategoryList().Result);
                PO.RMSubCategoryList = Helper.FillDropDownList_Empty();
                PO.CancelStatusList = Helper.FillDropDownList_CancelActive();
                PO.MonthList = Helper.ConvertObjectToSelectList(_ipo.GetMonthList().Result);
                PO.YearList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetYearList().Result);
                PO.PODateFrom = DateTime.Now.Date;
                PO.PODateTo = DateTime.Now.Date;
                PO.DeliveryDateFrom = DateTime.Now.Date;
                PO.DeliveryDateTo = DateTime.Now.Date;
                return View(PO);
            }
            catch (Exception ex)
            {
                return Json("CompletedPOList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataForCompletePO(POSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _ipo.LoadDataForCompletePO(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }

        //public ActionResult CompletedPOList_Partial(POSearch po)
        //{
        //    try
        //    {
        //        List<ViewPOPrint> _lstCompletedPOList = _ipo.GetCompletedPOList(po).Result;
        //        return PartialView("_CompletedPOList", _lstCompletedPOList);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("RunningPOList_Partial " + ex.Message);
        //    }
        //}

        public JsonResult UndoCompletedPOList(long poid)
        {
            try
            {
                return Json(_ipo.UndoCompletedPOList(poid).Result);
            }
            catch (Exception ex)
            {
                return Json("UndoCompletedPOList " + ex.Message);
            }
        }
        #endregion

        #region DelayedMaterialList
        public ActionResult DelayedMaterialList()
        {
            try
            {
                PO.SupplierList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierList().Result);
                PO.PODateFrom = DateTime.Now.Date;
                PO.PODateTo = DateTime.Now.Date;
                return View(PO);
                // return View();
            }
            catch (Exception ex)
            {
                return Json("DelayedMaterialList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataForDelayedMaterial(POSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _ipo.LoadDataForDelayedMaterial(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        //public ActionResult DelayedMaterialList_Partial(POSearch po)
        //{
        //    try
        //    {
        //        List<ViewDelayedMaterial> _lstViewDelayedMaterialList = _ipo.GetDelayedMaterialList(po).Result;
        //        return PartialView("_DelayedMaterialList", _lstViewDelayedMaterialList);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("DelayedMaterialList_Partial " + ex.Message);
        //    }
        //}
        #endregion

        public JsonResult PutApprovedStatus(long poid)
        {
            try
            {
                POMaster pOMaster = new POMaster();
                pOMaster.Poid = poid;
                pOMaster.IsApproved = 1;
                pOMaster.ApprovedBy = HttpContext.Session.GetInt32("userid").Value;
                pOMaster.ApprovedDate = DateTime.Now;
                return Json(_ipo.PutApprovedStatus(pOMaster).Result);
            }
            catch (Exception ex)
            {
                return Json("PutPOStatus " + ex.Message);
            }
        }
        public JsonResult GetSupplierCurrencyList(long suppid)
        {
            try
            {
                return Json(_ipo.GetSupplierCurrencyList(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSupplierCurrencyList " + ex.Message);
            }
        }

        public ActionResult PORMHistory_Partial(long ritemid)
        {
            try
            {
                List<ViewPOPrint> icollection = new List<ViewPOPrint>();
                icollection = _ipo.GetPORMHistoryList(ritemid).Result;
                return View("_PORMHistory", icollection);
            }
            catch (Exception ex)
            {
                return Json("CreateStoreKeeping_Partial " + ex.Message);
            }
        }

        public ActionResult ImportForm()
        {
            try
            {
                PO = new POModel();
                PO.EditMode = 0;
                PO.CurrencyNameList = Helper.ConvertObjectToSelectList(_ipo.GetCurrencyNameList().Result);
                PO.BranchList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                PO.SupplierList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierList().Result);
                PO.PONoList = Helper.FillDropDownList_Empty();
                PO.InvoiceDate = DateTime.Now.Date;
                PO.BillOfEntryDate = DateTime.Now.Date;
                return View(PO);
            }
            catch (Exception ex)
            {
                return Json("ImportForm " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveImportForm([FromBody] POModel POM)
        {
            try
            {
                bool status = false;
                ImportFormMaster _oImportFormMaster = new ImportFormMaster();
                if (POM.EditMode == 1)
                {
                    _oImportFormMaster.ImportFormMasterID = POM.ImportFormMasterID;
                }
                else
                {
                    _oImportFormMaster.ImportFormMasterID = 0;
                }
                _oImportFormMaster.BranchId = POM.BranchId;
                _oImportFormMaster.SupplierId = POM.SupplierId;
                _oImportFormMaster.InvoiceNo = POM.InvoiceNo;
                _oImportFormMaster.InvoiceDate = POM.InvoiceDate;
                _oImportFormMaster.BillOfEntryNo = POM.BillOfEntryNo;
                _oImportFormMaster.BillOfEntryDate = POM.BillOfEntryDate;
                _oImportFormMaster.CurrencyId = POM.CurrencyId;
                _oImportFormMaster.Conversion = POM.Conversion;
                _oImportFormMaster.TotalFreight = POM.TotalFreight;
                _oImportFormMaster.TotalInsurance = POM.TotalInsurance;
                _oImportFormMaster.TotalQty = POM.TotalQty;
                _oImportFormMaster.TotalAmountRs = POM.TotalAmountRs;
                _oImportFormMaster.ClearingCharges = POM.ClearingCharges;
                _oImportFormMaster.SessionYear = Helper.Create_Sort_Session();
                _oImportFormMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oImportFormMaster.EntryDate = DateTime.Now;
                _oImportFormMaster.FooterCurrencyId = POM.FooterCurrencyId;
                _oImportFormMaster.FooterConversion = POM.FooterConversion;
                _oImportFormMaster.FooterAmount = POM.FooterAmount;
                ImportFormChild _oImportFormChild;
                List<ImportFormChild> icollection = new List<ImportFormChild>();
                for (int i = 0; i < POM.POChildModel.Count; i++)
                {
                    _oImportFormChild = new ImportFormChild();
                    _oImportFormChild.ImportFormChildID = 0;
                    _oImportFormChild.POChildId = POM.POChildModel[i].POChildID;
                    _oImportFormChild.ImportFormMasterID = _oImportFormMaster.ImportFormMasterID;
                    _oImportFormChild.RitemID = POM.POChildModel[i].RItemId;
                    _oImportFormChild.Size = POM.POChildModel[i].Size;
                    _oImportFormChild.Colour = POM.POChildModel[i].Colour;
                    _oImportFormChild.Qty = POM.POChildModel[i].Qty;
                    _oImportFormChild.CostUnitSName = POM.POChildModel[i].CostUnitSName;
                    _oImportFormChild.Rate = POM.POChildModel[i].Rate;
                    _oImportFormChild.AmountIn = POM.POChildModel[i].AmountIn;
                    _oImportFormChild.AmountInRs = POM.POChildModel[i].AmountInRs;
                    _oImportFormChild.Freight = POM.POChildModel[i].Freight;
                    _oImportFormChild.Insurance = POM.POChildModel[i].Insurance;
                    _oImportFormChild.CustomDutyPer = POM.POChildModel[i].CustomDutyPer;
                    _oImportFormChild.CustomDuty = POM.POChildModel[i].CustomDuty;
                    _oImportFormChild.CessPer = POM.POChildModel[i].CessPer;
                    _oImportFormChild.CessAmt = POM.POChildModel[i].CessAmt;
                    _oImportFormChild.IGSTAssesibleValue = POM.POChildModel[i].IGSTAssesible;
                    _oImportFormChild.IGSTRate = POM.POChildModel[i].IGSTRate;
                    _oImportFormChild.IGSTAmt = POM.POChildModel[i].IGSTAmt;
                    _oImportFormChild.ClearingDeliveryChrgs = POM.POChildModel[i].ClearingDeliveryChrgs;
                    _oImportFormChild.LandingCost = POM.POChildModel[i].LandingCost;
                    _oImportFormChild.LandingCostPerUOM = POM.POChildModel[i].LandingCostUOM;

                    _oImportFormChild.SNo = i + 1;

                    lock (icollection)
                    {
                        icollection.Add(_oImportFormChild);
                    }
                    //OrderChildID++;
                }
                _oImportFormMaster.ImportFormChild = icollection;
                //string result = "";
                APIPostResponse aPIPostResponse = new APIPostResponse();
                if (POM.EditMode == 1)
                {
                    aPIPostResponse = _ipo.PutImportForm(_oImportFormMaster).Result;
                }
                else
                {
                    aPIPostResponse = _ipo.PostImportForm(_oImportFormMaster).Result;
                }
                //return new JsonResult { Data = new { status = status } };
                //status = true;
                //return Json(new { status = status });
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("SaveImportForm " + ex.Message);
            }
        }

        public JsonResult CheckInvoiceNo(string InvoiceNo)
        {
            try
            {
                return Json(_ipo.CheckInvoiceNo(InvoiceNo).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckInvoiceNo " + ex.Message);
            }
        }

        public JsonResult CheckBillOfEntryNo(string BillOfEntryNo)
        {
            try
            {
                return Json(_ipo.CheckBillOfEntryNo(BillOfEntryNo).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckInvoiceNo " + ex.Message);
            }
        }

        public ActionResult ImportFormList()
        {
            try
            {
                PO.InvoiceDateFrom = DateTime.Now.Date;
                PO.InvoiceDateTo = DateTime.Now.Date;
                PO.BillOfEntryDateTo = DateTime.Now.Date;
                PO.BillOfEntryDateFrom = DateTime.Now.Date;
                return View(PO);
            }
            catch (Exception ex)
            {
                return Json("ImportFormList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataImportForm(POSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _ipo.LoadDataImportForm(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        public ActionResult ImportFormList_Partial(long id)
        {
            try
            {
                var data = _ipo.GetImportFormList(id).Result;
                return PartialView("_ImportFormList", data);
            }
            catch (Exception ex)
            {
                return Json("ImportFormList_Partial " + ex.Message);
            }
        }

        public ActionResult DeleteImportForm(int id)
        {
            try
            {
                _ipo.DeleteImportForm(id);
                return RedirectToAction("ImportFormList");
            }
            catch (Exception ex)
            {
                return Json("DeleteImportForm " + ex.Message);
            }
        }

        public JsonResult GetPONoList(long suppid)
        {
            try
            {

                return Json(_ipo.GetPONoList(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetPONoList " + ex.Message);
            }
        }
        public ActionResult CreateImport_Partial(long[] poids)
        {
            try
            {
                List<ViewPOForImport> _vpochild = new List<ViewPOForImport>();
                _vpochild = _ipo.GetMultiPOChildRecord(poids).Result;
                int count = _vpochild.Select(x => x.CID).Distinct().Count();
                if (count > 1) { return Json("This PO has another Currency"); }
                List<POModel> _ListPoModel = new List<POModel>();
                POModel _pomodel;
                for (int i = 0; i < _vpochild.Count; i++)
                {
                    _pomodel = new POModel();
                    _pomodel.PONO = _vpochild[i].PONO;
                    _pomodel.RMName = _vpochild[i].Full_Name;
                    _pomodel.Code = _vpochild[i].RMCode;
                    _pomodel.Colour = _vpochild[i].ColorName;
                    _pomodel.Size = _vpochild[i].SizeName;
                    _pomodel.POQty = _vpochild[i].Qty;
                    _pomodel.Qty = 0.00;
                    _pomodel.PORate = _vpochild[i].Rate;
                    _pomodel.Unit = _vpochild[i].SuppUnit;
                    _pomodel.Rate = _vpochild[i].Rate;
                    _pomodel.AmountIn = 0.00;
                    _pomodel.POChildID = _vpochild[i].POChildID;
                    _pomodel.RItem_ID = _vpochild[i].RItem_Id;
                    _pomodel.IGSTRate = _vpochild[i].IGSTPer;

                    _pomodel.AmountInRs = 0.00;
                    _pomodel.Freight = 0.00;
                    _pomodel.Insurance = 0.00;
                    _pomodel.CustomDutyPer = 0.00;
                    _pomodel.CustomDuty = 0.00;
                    _pomodel.CessPer = 0.00;
                    _pomodel.CessAmt = 0.00;
                    _pomodel.IGSTAssesible = 0.00;

                    _pomodel.IGSTAmt = 0.00;
                    _pomodel.ClearingDeliveryChrgs = 0.00;
                    _pomodel.LandingCost = 0.00;
                    _pomodel.LandingCostUOM = 0.00;
                    _pomodel.ReceivedImportQty = _vpochild[i].ReceivedImportQty;
                    _pomodel.Balance = _vpochild[i].Qty - _vpochild[i].ReceivedImportQty;
                    lock (_ListPoModel)
                    {
                        _ListPoModel.Add(_pomodel);
                    }
                }
                return View("_CreateImport_MultiPO", _ListPoModel);
                //return View("_CreateGRN", _ListgrnModel);
            }
            catch (Exception ex)
            {
                return Json("CreateImport_Partial " + ex.Message);
            }
        }
        public ActionResult PORMScheduling(int id)
        {
            try
            {
                PODetailsWithPORMSechdulingList listtpochild = _ipo.GetPODetailsWithPORMSechdulingList(id).Result;
                POModel PO = new POModel();
                PO.BranchList = Helper.ConvertObjectToSelectList(_ipo.GetBranchCodeList().Result);
                POChildModel _pochildmodel;
                List<POChildModel> _pochildmoledlist = new List<POChildModel>();
                PO.SupplierName = listtpochild.ViewPOPrint.FirstOrDefault().SupplierName;
                PO.PONO = listtpochild.ViewPOPrint.FirstOrDefault().Pono;
                PO.PODate = listtpochild.ViewPOPrint.FirstOrDefault().Podate;
                List<PORMSechdulingModel> _oPORMSechdulingModel = new List<PORMSechdulingModel>();
                PORMSechdulingModel _PORMSechdulingModel;
                for (int i = 0; i < listtpochild.ViewPOPrint.Count; i++)
                {
                    _pochildmodel = new POChildModel();
                    _pochildmodel.POChildID = listtpochild.ViewPOPrint[i].POChildID;
                    List<ViewPORMSechduling> _viewPORMSechdulings = listtpochild.ViewPORMSechduling.Where(x => x.POChildId == listtpochild.ViewPOPrint[i].POChildID).ToList();
                    if (_viewPORMSechdulings.Count > 0)
                    {
                        foreach (ViewPORMSechduling onerow in _viewPORMSechdulings)
                        {
                            _PORMSechdulingModel = new PORMSechdulingModel();
                            _PORMSechdulingModel.POChildId = onerow.POChildId;
                            _PORMSechdulingModel.RitemId = onerow.RitemId;
                            _PORMSechdulingModel.SupplierId = onerow.SupplierId;
                            _PORMSechdulingModel.BranchId = onerow.BranchId;
                            _PORMSechdulingModel.ScheduleQty = onerow.ScheduleQty;
                            _PORMSechdulingModel.ScheduleDate = onerow.ScheduleDate;
                            _PORMSechdulingModel.BranchCode = onerow.BranchCode;
                            lock (_oPORMSechdulingModel)
                            {
                                _oPORMSechdulingModel.Add(_PORMSechdulingModel);
                            }
                        }
                        _pochildmodel.PORMSechdulingModel = _oPORMSechdulingModel;
                    }
                    _pochildmodel.POID = listtpochild.ViewPOPrint[i].Poid;
                    _pochildmodel.RMCode = listtpochild.ViewPOPrint[i].Code;
                    _pochildmodel.SupplierId = listtpochild.ViewPOPrint[i].Sid;
                    _pochildmodel.RItem_Id = listtpochild.ViewPOPrint[i].RItem_Id;
                    _pochildmodel.Full_Name = listtpochild.ViewPOPrint[i].Full_Name;
                    _pochildmodel.Qty = listtpochild.ViewPOPrint[i].Qty;
                    _pochildmodel.Rate = listtpochild.ViewPOPrint[i].Rate;
                    _pochildmodel.Amount = listtpochild.ViewPOPrint[i].Amount;
                    _pochildmodel.Unit = listtpochild.ViewPOPrint[i].Unit;
                    _pochildmodel.HSNCode = listtpochild.ViewPOPrint[i].HSNCode;
                    _pochildmoledlist.Add(_pochildmodel);
                }
                PO.POChildModel = _pochildmoledlist;
                return View("PORMScheduling", PO);
            }
            catch (Exception ex)
            {
                return Json("PORMScheduling " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveSchedule([FromBody] List<TblPORMSchedulingDetails> POS)
        {
            try
            {
                TblPORMSchedulingDetails _oTblPORMSchedulingDetails;
                List<TblPORMSchedulingDetails> icollection = new List<TblPORMSchedulingDetails>();
                for (int i = 0; i < POS.Count; i++)
                {
                    _oTblPORMSchedulingDetails = new TblPORMSchedulingDetails();
                    _oTblPORMSchedulingDetails.PORMSchedulingId = 0;
                    _oTblPORMSchedulingDetails.POChildId = POS[i].POChildId;
                    _oTblPORMSchedulingDetails.SupplierId = POS[i].SupplierId;
                    _oTblPORMSchedulingDetails.BranchId = POS[i].BranchId;
                    _oTblPORMSchedulingDetails.RitemId = POS[i].RitemId;
                    _oTblPORMSchedulingDetails.ScheduleDate = POS[i].ScheduleDate;
                    _oTblPORMSchedulingDetails.ScheduleQty = POS[i].ScheduleQty;
                    _oTblPORMSchedulingDetails.SessionYear = Helper.Create_Sort_Session();
                    _oTblPORMSchedulingDetails.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _oTblPORMSchedulingDetails.EntryDate = DateTime.Now;
                    _oTblPORMSchedulingDetails.SNo = POS[i].SNo;
                    lock (icollection)
                    {
                        icollection.Add(_oTblPORMSchedulingDetails);
                    }
                }
                APIPostResponse aPIPostResponse = new APIPostResponse();
                aPIPostResponse = _ipo.PostPORMScheduling(icollection).Result;
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("SaveImportForm " + ex.Message);
            }
        }
        public ActionResult UpcomingPOList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("UpcomingPOList " + ex.Message);
            }
        }

        public ActionResult POMasterList()
        {
            try
            {
                PO.SupplierList = Helper.ConvertObjectToSelectList(_ipo.GetSupplierList().Result);
                PO.ShipToList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                PO.SessionList = Helper.ConvertObjectToSelectList(_ipo.GetSessionYearList().Result);
                PO.CancelStatusList = Helper.FillDropDownList_CancelActive();
                PO.MonthList = Helper.ConvertObjectToSelectList(_ipo.GetMonthList().Result);
                PO.YearList = Helper.ConvertObjectToSelectList_WithText(_ipo.GetYearList().Result);
                PO.PODateFrom = DateTime.Now.Date;
                PO.PODateTo = DateTime.Now.Date;
                PO.DeliveryDateFrom = DateTime.Now.Date;
                PO.DeliveryDateTo = DateTime.Now.Date;
                PO.POTypeList = Helper.ConvertObjectToSelectList(_ipo.GetPOTypeList().Result);
                PO.BranchList = Helper.ConvertObjectToSelectList(_ipo.GetListBranch().Result);
                PO.CreationDateFrom = DateTime.Now.Date;
                PO.CreationDateTo = DateTime.Now.Date;
                PO.ApprovedStatusList = Helper.FillDropDownList_ApprovedStatusList();
                return View(PO);
            }
            catch (Exception ex)
            {
                return Json("POMasterList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadMasterData(POSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _ipo.LoadPoMasterData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("LoadMasterData" + ex.Message);
            }
        }
        public ActionResult PODetails(long id)
        {
            try
            {
                List<ViewPOPrint> _listViewPOPrint = new List<ViewPOPrint>();
                _listViewPOPrint = _ipo.PODetails(id).Result;
                return View("PODetails", _listViewPOPrint);
            }
            catch (Exception ex)
            {
                return Json("PODetails" + ex.Message);
            }
        }

        public JsonResult GetSupplierForPaymentTerms(int supplierid)
        {
            try
            {
                return Json(_ipo.GetSupplierForPaymentTerms(supplierid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSupplierForPaymentTerms " + ex.Message);
            }
        }

        public ActionResult POPrintDetails(long id)
        {
            try
            {
                List<ViewPOPrint> _listViewPOPrint = new List<ViewPOPrint>();
                _listViewPOPrint = _ipo.PODetails(id).Result;
                return View("POPrintDetails", _listViewPOPrint);
            }
            catch (Exception ex)
            {
                return Json("PODetails" + ex.Message);
            }
        }
        public JsonResult GetShipToDetails(int shiptoid)
        {
            try
            {
                return Json(_ipo.GetShipToDetails(shiptoid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetShipToDetails " + ex.Message);
            }
        }

        public JsonResult GetGRNTax(int taxid)
        {
            try
            {
                return Json(_ipo.GetGRNTax(taxid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetGRNTax" + ex.Message);
            }
        }
        public JsonResult PutRejectStatus(long poid)
        {
            try
            {
                POMaster pOMaster = new POMaster();
                pOMaster.Poid = poid;
                pOMaster.IsApproved = 2;
                pOMaster.ApprovedBy = HttpContext.Session.GetInt32("userid").Value;
                pOMaster.ApprovedDate = DateTime.Now;
                return Json(_ipo.PutRejectStatus(pOMaster).Result);
            }
            catch (Exception ex)
            {
                return Json("PutPOStatus " + ex.Message);
            }
        }
        public JsonResult GetSubCateRMList(int rmscatid)
        {
            try
            {
                return Json(_ipo.GetRMList(rmscatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMList " + ex.Message);
            }
        }
    }
}

