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
    public class ImportCityController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportCityController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostCityExcel")]
        public IActionResult PostCityExcel([FromBody] List<CityExcelModel> _CityExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                int CityId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                if (_CityExcelModelList == null || _CityExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "City";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }
                List<CityDetails> _CityDetailsList = new List<CityDetails>();

                CityId = GetNewCityId();
                if (_CityExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }

                foreach (var citydetails in _CityExcelModelList)
                {
                    row++;
                    CityDetails _oCityDetails = new CityDetails();
                    var StateDetailsObject = _context.StateDetails.FirstOrDefault(x => x.StateName == citydetails.StateName);
                    if (StateDetailsObject == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: State {citydetails.StateName} does not exist.");
                        IsAllValid = false;
                    }
                    else
                    {
                        _oCityDetails.StateId = StateDetailsObject.StateId;
                    }
                    var CityDetailsObject = _context.CityDetails.FirstOrDefault(x => x.CityName == citydetails.CityName);
                    if (CityDetailsObject != null && CityDetailsObject.CityName != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: City Name {citydetails.StateName} already exist.");
                        IsAllValid = false;
                    }
                    _oCityDetails.CityId = CityId;
                    _oCityDetails.CityName = citydetails.CityName;
                    _oCityDetails.UserID = citydetails.UserID;
                    _oCityDetails.EntryDate = citydetails.EntryDate;
                    _oCityDetails.SessionYear = citydetails.SessionYear;
                    _CityDetailsList.Add(_oCityDetails);
                    CityId++;
                }
                if (IsAllValid)
                {
                    _context.CityDetails.AddRange(_CityDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "City";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    //_OAPIPostResponse.DocId = _oCityDetails.CityId;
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
        private int GetNewCityId()
        {
            var lastCity = _context.CityDetails.OrderByDescending(x => x.CityId).FirstOrDefault();
            return (lastCity?.CityId ?? 0) + 1;
        }
    }
}
