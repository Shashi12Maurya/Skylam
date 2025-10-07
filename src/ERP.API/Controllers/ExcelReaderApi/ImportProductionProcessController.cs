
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
    public class ImportProductionProcessController : Controller
    {

        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportProductionProcessController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostProductionProcessExcel")]
        public IActionResult PostProductionProcessExcel([FromBody] List<ProductionProcessExcelModel> _ProductionProcessExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                int ProcessID = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                if (_ProductionProcessExcelModelList == null || _ProductionProcessExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Production Process";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<ProductionProcessDetails> _ProductionProcessDetailsList = new List<ProductionProcessDetails>();
                ProcessID = GetNewProcessId();
                if (_ProductionProcessExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }

                foreach (var ProductionProcessdetails in _ProductionProcessExcelModelList)
                {
                    row++;
                    ProductionProcessDetails _oProductionProcessDetails = new ProductionProcessDetails();
                    var ProductionProcessDetailsObject = _context.ProductionProcessDetails.FirstOrDefault(x => x.ProcessName == ProductionProcessdetails.ProcessName);
                    if (ProductionProcessDetailsObject != null && ProductionProcessDetailsObject.ProcessName != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: ProcessName {ProductionProcessdetails.ProcessName} already exist.");
                        IsAllValid = false;
                    }

                    _oProductionProcessDetails.ProcessID = ProcessID;
                    _oProductionProcessDetails.ProcessName= ProductionProcessdetails.ProcessName;
                    _oProductionProcessDetails.Description = ProductionProcessdetails.Description;
                    _oProductionProcessDetails.IsRMRequired = ProductionProcessdetails.IsRMRequired;
                    _oProductionProcessDetails.IsDieRequired = ProductionProcessdetails.IsDieRequired;
                    _oProductionProcessDetails.Charge_on_Item_Component = ProductionProcessdetails.Charge_on_Item_Component;
                    _oProductionProcessDetails.IsChargeable = ProductionProcessdetails.IsChargeable;
                    _oProductionProcessDetails.SessionYear = ProductionProcessdetails.SessionYear;
                    _oProductionProcessDetails.UserId = ProductionProcessdetails.UserId;
                    _oProductionProcessDetails.EntryDate = ProductionProcessdetails.EntryDate;
                    _ProductionProcessDetailsList.Add(_oProductionProcessDetails);
                    ProcessID++;
                }
                if (IsAllValid)
                {
                    _context.ProductionProcessDetails.AddRange(_ProductionProcessDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Production Process";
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
        private int GetNewProcessId()
        {
            var lastProcessid= _context.ProductionProcessDetails.OrderBy(x => x.ProcessID).LastOrDefault();
            return (lastProcessid?.ProcessID ?? 0) + 1;
        }
    }
}
