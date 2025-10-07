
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
    public class ImportCountryController : Controller
    {

        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportCountryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostCountryExcel")]
        public IActionResult PostCountryExcel([FromBody] List<CountryExcelModel> _CountryExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                int CountryId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                if (_CountryExcelModelList == null || _CountryExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Country";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<CountryDetails> _CountryDetailsList = new List<CountryDetails>();
                CountryId = GetNewCountryId();
                if (_CountryExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }

                foreach (var countrydetails in _CountryExcelModelList)
                {
                    row++;
                    CountryDetails _oCountryDetails = new CountryDetails();
                    var CountryDetailsObject = _context.CountryDetails.FirstOrDefault(x => x.CountryName == countrydetails.CountryName);
                    if (CountryDetailsObject != null && CountryDetailsObject.CountryName != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Country Name {countrydetails.CountryName} already exist.");
                        IsAllValid = false;
                    }

                    _oCountryDetails.CountryId = CountryId;
                    _oCountryDetails.CountryName = countrydetails.CountryName;
                    _oCountryDetails.SessionYear = countrydetails.SessionYear;
                    _oCountryDetails.UserID = countrydetails.UserID;
                    _oCountryDetails.EntryDate = countrydetails.EntryDate;
                     _CountryDetailsList.Add(_oCountryDetails);
                    CountryId++;
                }
                if (IsAllValid)
                {
                    _context.CountryDetails.AddRange(_CountryDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Country";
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
        private int GetNewCountryId()
        {
            var lastCountry= _context.CountryDetails.OrderByDescending(x => x.CountryId).FirstOrDefault();
            return (lastCountry?.CountryId ?? 0) + 1;
        }
    }
}
