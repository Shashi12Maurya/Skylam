
using ERP.DataAccess;
using ERP.Domain.Entities;
using ERP.Domain.Entities.ExcelReaderModels;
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
    public class ImportComponentController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportComponentController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostComponentExcel")]
        public IActionResult PostComponentExcel([FromBody] List<ComponentExcelModel> _ComponentExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                int CompId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                if (_ComponentExcelModelList == null || _ComponentExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Component";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }
                ComponentDetails component = new ComponentDetails();
               
                List<ComponentDetails> _ComponentDetailsList = new List<ComponentDetails>();
                CompId = GetNewComponentId();
                if (_ComponentExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }
                foreach (var componentdetails in _ComponentExcelModelList)
                {
                    row++;
                    ComponentDetails _oComponentDetails = new ComponentDetails();
                    _oComponentDetails.CompId = CompId;

                    var ComponentDetailsObject = _context.ComponentDetails.FirstOrDefault(x => x.CompName == componentdetails.CompName);
                    var componentgroup = _context.ComponentGroupDetails.Where(x => x.CompGroupName == componentdetails.CompGroupName).FirstOrDefault<ComponentGroupDetails>(); 
                    if (componentgroup != null)
                    {
                        _oComponentDetails.CompGroupId = componentgroup.CompGroupId;
                    }
                    else
                    {
                        ExcelWarningMsg.AppendLine($"Row {row} CompGroupName {componentdetails.CompGroupName} not exist.");
                        IsAllValid = false;
                    }
                    if (ComponentDetailsObject != null && ComponentDetailsObject.CompName != null)
                
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Comp_Name {componentdetails.CompName} already exist.");
                        IsAllValid = false;
                    }
                    _oComponentDetails.CompId = CompId;
                    _oComponentDetails.CompName = componentdetails.CompName;
                    _oComponentDetails.SessionYear = componentdetails.SessionYear;
                    _oComponentDetails.UserId = componentdetails.UserId;
                    _oComponentDetails.EntryDate = componentdetails.EntryDate;
                    _oComponentDetails.CompDescr = componentdetails.CompDescr;
                    _oComponentDetails.Weight = componentdetails.Weight;
                    _oComponentDetails.ForPCS = componentdetails.ForPCS;
                    _oComponentDetails.ShortCode= componentdetails.ShortCode;
                    _ComponentDetailsList.Add(_oComponentDetails);
                    CompId++;
                }
                  
                if (IsAllValid)
                {
                    _context.ComponentDetails.AddRange(_ComponentDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Component";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    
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
        private int GetNewComponentId()
        {
            var lastComponent= _context.ComponentDetails.OrderByDescending(x => x.CompId).FirstOrDefault();
            return (lastComponent?.CompId ?? 0) + 1;
        }
    }
}
