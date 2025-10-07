using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace ERP.API
{
    [Route("api/[controller]")]
    public class ImportCurrencyController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportCurrencyController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostCurrencyExcel")]
        public IActionResult PostCurrencyExcel([FromBody] List<CurrencyExcelModel> _CurrencyExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                int Cid = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                if (_CurrencyExcelModelList == null || _CurrencyExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Currency";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }
                List<CurrencyDetails> _CurrencyDetailsList = new List<CurrencyDetails>();
                Cid = NewCurrencyId();
                if (_CurrencyExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }

                foreach (var currencydetails in _CurrencyExcelModelList)
                {
                    row++;
                    CurrencyDetails _oCurrencyDetails = new CurrencyDetails();
                    var CurrencyDetailsObject = _context.CurrencyDetails.FirstOrDefault(x => x.Cname == currencydetails.Cname);
                    if (CurrencyDetailsObject != null && CurrencyDetailsObject.Cname != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Currency Name {currencydetails.Cname} already exist.");
                        IsAllValid = false;
                    }
                    var CurrencyShortCodeDetailsObj = _context.CurrencyDetails.FirstOrDefault(x => x.Csname == currencydetails.Csname);
                    if (CurrencyShortCodeDetailsObj != null && CurrencyShortCodeDetailsObj.Csname != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Currency short Name {currencydetails.Csname} already exist.");
                        IsAllValid = false;
                    }
                    _oCurrencyDetails.Cid = Cid;
                    _oCurrencyDetails.Cname = currencydetails.Cname;
                    _oCurrencyDetails.Csname = currencydetails.Csname;
                    _oCurrencyDetails.Crate = currencydetails.Crate;
                    _oCurrencyDetails.UserId = currencydetails.UserId;
                    _oCurrencyDetails.EntryDate = currencydetails.EntryDate;
                    _oCurrencyDetails.SessionYear = currencydetails.SessionYear;
                    _CurrencyDetailsList.Add(_oCurrencyDetails);
                    Cid++;
                }
                if (IsAllValid)
                {
                    _context.CurrencyDetails.AddRange(_CurrencyDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Currency";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    //_OAPIPostResponse.DocId = _oColorDetails.Clid;
                    return Ok(_OAPIPostResponse);
                }
                else
                {
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    return BadRequest(_OAPIPostResponse);
                }

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        private int NewCurrencyId()
        {
            var lastCurrency = _context.CurrencyDetails.OrderByDescending(x => x.Cid).FirstOrDefault();
            return (lastCurrency?.Cid ?? 0) + 1;
        }
    }
}
