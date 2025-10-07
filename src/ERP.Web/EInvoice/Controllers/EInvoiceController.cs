using System;
using System.IO;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Invoice.Models;
using CrystalDecisions.CrystalReports.Engine;
using System.Data;
using FastMember;
using CrystalDecisions.Shared;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Newtonsoft.Json;
using System.Net;

namespace ERP.Web
{
    [AuthLogin]
    [Area("EInvoice")]
    public class EInvoiceController : Controller
    {
        InvoiceModel _invoicemodel = new InvoiceModel();
        IHostingEnvironment _env;
        IEInvoiceContract _ieinvoice;

        public EInvoiceController(IHostingEnvironment env, IEInvoiceContract ieinv)
        {
            _env = env;
            _ieinvoice = ieinv;
        }

        public ActionResult PostEInvoice(long invoiceid)
        {
            string message = "PostEInvoice Call";
            GSTZENResponse result = new GSTZENResponse();
            var webRoot = _env.WebRootPath;
                       
            var folderpath = Path.Combine(_env.WebRootPath, "uploads/einvoice");

            var qrfilename = Path.Combine(folderpath, invoiceid + "_qr.jpg");
            var pdffilename = Path.Combine(folderpath, invoiceid + ".pdf");
            var jsonfilename = Path.Combine(folderpath, invoiceid + "_payload_" + DateTime.Now.ToString("_ddMMMyyyy_hhmmss") + ".json");
            var responsefilename = Path.Combine(folderpath, invoiceid + "_response_" + DateTime.Now.ToString("_ddMMMyyyy_hhmmss") + ".json");

            try
            {
                IEnumerable<ViewForEInvoicePost> data = _ieinvoice.GetInvoiceForGSTZEN(invoiceid).Result;
                InvoiceModelForGSTZEN _oInvoiceModelForGSTZEN = new InvoiceModelForGSTZEN();
                List<ItemDtls> _lstItemDtls = new List<ItemDtls>();
                ItemDtls _oItemDtls = new ItemDtls();
                if (data.Count()>0)
                {
                    _oInvoiceModelForGSTZEN.Version = "1.1";

                    TranDtls _oTranDtls = new TranDtls();
                    _oTranDtls.TaxSch = "GST";
                    _oTranDtls.SupTyp = "B2B";
                    _oTranDtls.RegRev = "N";
                    _oTranDtls.IgstOnIntra = "N";
                    _oInvoiceModelForGSTZEN.TranDtls = _oTranDtls;

                    DocDtls _oDocDtls = new DocDtls();
                    _oDocDtls.Typ = "INV";
                    _oDocDtls.No = data.FirstOrDefault().InvoiceNo;
                    DateTime docdate = Convert.ToDateTime(data.FirstOrDefault().InvoiceDate.Date.ToString());
                    _oDocDtls.Dt = docdate.Day.ToString("00") + "/" + docdate.Month.ToString("00") + "/" + docdate.Year.ToString("0000");
                    _oInvoiceModelForGSTZEN.DocDtls = _oDocDtls;

                    SellerDtls _oSellerDtls = new SellerDtls();
                    _oSellerDtls.Gstin = data.FirstOrDefault().SellerDtls_Gstin;
                    _oSellerDtls.LglNm = data.FirstOrDefault().SellerDtls_LglNm;
                    _oSellerDtls.TrdNm = data.FirstOrDefault().SellerDtls_TrdNm;
                    _oSellerDtls.Addr1 = data.FirstOrDefault().SellerDtls_Addr1;
                    _oSellerDtls.Addr2 = data.FirstOrDefault().SellerDtls_Addr2;
                    _oSellerDtls.Loc = data.FirstOrDefault().SellerDtls_Loc;
                    _oSellerDtls.Pin = data.FirstOrDefault().SellerDtls_Pin;
                    _oSellerDtls.Stcd = data.FirstOrDefault().SellerDtls_Stcd;
                    _oSellerDtls.Ph = data.FirstOrDefault().SellerDtls_Ph;
                    _oSellerDtls.Em = data.FirstOrDefault().SellerDtls_Em;
                    _oInvoiceModelForGSTZEN.SellerDtls = _oSellerDtls;

                    BuyerDtls _oBuyerDtls = new BuyerDtls();
                    _oBuyerDtls.Gstin = data.FirstOrDefault().BuyerDtls_Gstin;
                    _oBuyerDtls.LglNm = data.FirstOrDefault().BuyerDtls_LglNm;
                    _oBuyerDtls.TrdNm = data.FirstOrDefault().BuyerDtls_TrdNm;
                    _oBuyerDtls.Addr1 = data.FirstOrDefault().BuyerDtls_Addr1;
                    _oBuyerDtls.Loc = data.FirstOrDefault().BuyerDtls_Loc;
                    _oBuyerDtls.Pin = data.FirstOrDefault().BuyerDtls_Pin;
                    _oBuyerDtls.Stcd = data.FirstOrDefault().BuyerDtls_Stcd;
                    _oInvoiceModelForGSTZEN.BuyerDtls = _oBuyerDtls;

                    foreach (var v in data)
                    {
                        _oItemDtls = new ItemDtls();
                        _oItemDtls.ItemNo = v.ItemNo;
                        _oItemDtls.SlNo = (int)v.SlNo;
                        _oItemDtls.IsServc = v.IsServc;
                        _oItemDtls.PrdDesc = v.PrdDesc;
                        _oItemDtls.HsnCd = v.HsnCd;
                        _oItemDtls.Qty = v.Qty;
                        _oItemDtls.FreeQty = v.FreeQty;
                        _oItemDtls.Unit = v.Unit;
                        _oItemDtls.UnitPrice = v.UnitPrice;
                        _oItemDtls.TotAmt = v.TotAmt;
                        _oItemDtls.Discount = v.Discount;
                        _oItemDtls.PreTaxVal = v.PreTaxVal;
                        _oItemDtls.AssAmt = v.AssAmt;
                        _oItemDtls.GstRt = v.GstRt;
                        _oItemDtls.IgstAmt = v.IgstAmt;
                        _oItemDtls.CgstAmt = v.CgstAmt;
                        _oItemDtls.SgstAmt = v.SgstAmt;
                        _oItemDtls.CesRt = v.CesRt;
                        _oItemDtls.CesAmt = v.CesAmt;
                        _oItemDtls.CesNonAdvlAmt = v.CesNonAdvlAmt;
                        _oItemDtls.StateCesRt = v.StateCesRt;
                        _oItemDtls.StateCesAmt = v.StateCesAmt;
                        _oItemDtls.StateCesNonAdvlAmt = v.StateCesNonAdvlAmt;
                        _oItemDtls.OthChrg = v.OthChrg;
                        _oItemDtls.TotItemVal = v.TotItemVal;

                        _lstItemDtls.Add(_oItemDtls);
                    }
                    _oInvoiceModelForGSTZEN.ItemList = _lstItemDtls;

                    ValDtls _oValDtls = new ValDtls();
                    _oValDtls.AssVal = data.FirstOrDefault().ValDtls_AssVal;
                    _oValDtls.CgstVal = data.FirstOrDefault().ValDtls_CgstVal;
                    _oValDtls.SgstVal = data.FirstOrDefault().ValDtls_SgstVal;
                    _oValDtls.IgstVal = data.FirstOrDefault().ValDtls_IgstVal;
                    _oValDtls.CesVal = data.FirstOrDefault().ValDtls_CesVal;
                    _oValDtls.StCesVal = data.FirstOrDefault().ValDtls_StCesVal;
                    _oValDtls.Discount = data.FirstOrDefault().ValDtls_Discount;
                    _oValDtls.OthChrg = data.FirstOrDefault().ValDtls_OthChrg;
                    _oValDtls.RndOffAmt = data.FirstOrDefault().ValDtls_RndOffAmt;
                    _oValDtls.TotInvVal = data.FirstOrDefault().ValDtls_TotInvVal;
                    _oInvoiceModelForGSTZEN.ValDtls = _oValDtls;

                    //save invoice json payload
                  
                    
                    //var uploads = Path.Combine("uploads/einvoice", jsonfilename);
                    //var path = Path.Combine(_env.WebRootPath, uploads);
                    JsonSerializer serializer = new JsonSerializer();
                    using (StreamWriter file = System.IO.File.CreateText(jsonfilename))
                    {
                        serializer = new JsonSerializer();
                        //serialize object directly into file stream
                        serializer.Serialize(file, _oInvoiceModelForGSTZEN);
                    }
                    //end here save invoice json payload

                    
                    result = _ieinvoice.PostInvoice(_oInvoiceModelForGSTZEN).Result;
                    message = result.message;

                    //save invoice response
                    serializer = new JsonSerializer();
                    using (StreamWriter file = System.IO.File.CreateText(responsefilename))
                    {
                        serializer = new JsonSerializer();
                        //serialize object directly into file stream
                        serializer.Serialize(file, result);
                    }
                    //end here save response

                    if (result.message == "IRN generated. " || result.message == "IRN already generated. ")
                    {
                        using (var client = new WebClient())
                        {
                            client.DownloadFile("https://my.gstzen.in" + result.SignedQrCodeImgUrl, qrfilename);
                            client.DownloadFile("https://my.gstzen.in" + result.InvoicePdfUrl, pdffilename);
                        }
                        result.invoiceid = invoiceid;
                        var res = _ieinvoice.PostGSTZENResponse(result).Result;
                    }                 

                }
                else
                {
                    message = "No Record found against this invoice.";
                }



                return Json(new { result = message });
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

    }
}
