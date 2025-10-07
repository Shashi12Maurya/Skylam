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
    public class ImportStateController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportStateController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostStateExcel")]
        public IActionResult PostStateExcel([FromBody] List<StateExcelModel> _StateExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                int StateId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();

                if (_StateExcelModelList == null || _StateExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "State";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<StateDetails> _StateDetailsList = new List<StateDetails>();
                StateId = GetNewStateId();
                if (_StateExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }

                foreach (var statedetails in _StateExcelModelList)
                {
                    row++;
                    StateDetails _oStateDetails = new StateDetails();

                    var CountryDetailsObject = _context.CountryDetails.FirstOrDefault(x => x.CountryName == statedetails.CountryName);
                    if (CountryDetailsObject == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Country {statedetails.CountryName} does not exist.");
                        IsAllValid = false;
                    }
                    else
                    {
                        _oStateDetails.CountryId = CountryDetailsObject.CountryId;
                    }
                    var StateDetailsObject = _context.StateDetails.FirstOrDefault(x => x.StateName == statedetails.StateName);
                    if (StateDetailsObject != null && StateDetailsObject.StateName != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: State Name {statedetails.StateName} already exist.");
                        IsAllValid = false;
                    }
                    var StateCodeDetailsObject = _context.StateDetails.FirstOrDefault(x => x.StateCode == statedetails.StateCode);
                    if (StateCodeDetailsObject != null && StateCodeDetailsObject.StateCode != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: State Code {statedetails.StateCode} already exist.");
                        IsAllValid = false;
                    }
                    _oStateDetails.StateId = StateId;
                    _oStateDetails.StateCode = statedetails.StateCode;
                    _oStateDetails.StateName = statedetails.StateName;
                    _oStateDetails.UserID = statedetails.UserID;
                    _oStateDetails.EntryDate = statedetails.EntryDate;
                    _oStateDetails.SessionYear = statedetails.SessionYear;
                    _StateDetailsList.Add(_oStateDetails);
                    StateId++;
                }
                if (IsAllValid)
                {
                    _context.StateDetails.AddRange(_StateDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "State";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    //_OAPIPostResponse.DocId = _ostatedetails.Clid;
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
        private int GetNewStateId()
        {
            var lastState = _context.StateDetails.OrderBy(x => x.StateId).LastOrDefault();
            return (lastState?.StateId ?? 0) + 1;
        }
    }
}
