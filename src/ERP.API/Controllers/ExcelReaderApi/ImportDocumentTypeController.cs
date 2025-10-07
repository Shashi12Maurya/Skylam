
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
    public class ImportDocumentTypeController : Controller
    {

        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportDocumentTypeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostDocumentTypeExcel")]
        public IActionResult PostDocumentTypeExcel([FromBody] List<DocumentTypeExcelModel> _DocumentTypeExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                int DocumentTypeId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                if (_DocumentTypeExcelModelList == null || _DocumentTypeExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Country";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<DocumentTypeDetails> _DocumentTypeDetailsList = new List<DocumentTypeDetails>();
                DocumentTypeId = GetNewDocumentTypeId();
                if (_DocumentTypeExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }

                foreach (var documenttypedetails in _DocumentTypeExcelModelList)
                {
                    row++;
                    DocumentTypeDetails _oDocumentTypeDetails = new DocumentTypeDetails();
                    var DocumentTypeDetailsObject = _context.DocumentTypeDetails.FirstOrDefault(x => x.DocumentTypeName == documenttypedetails.DocumentTypeName);
                    if (DocumentTypeDetailsObject != null && DocumentTypeDetailsObject.DocumentTypeName != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: DocumentTypeName {documenttypedetails.DocumentTypeName} already exist.");
                        IsAllValid = false;
                    }

                    _oDocumentTypeDetails.DocumentTypeId = DocumentTypeId;
                    _oDocumentTypeDetails.DocumentTypeName = documenttypedetails.DocumentTypeName;
                    _oDocumentTypeDetails.Remark = documenttypedetails.Remark;
                    _oDocumentTypeDetails.SessionYear = documenttypedetails.SessionYear;
                    _oDocumentTypeDetails.UserId = documenttypedetails.UserId;
                    _oDocumentTypeDetails.EntryDate = documenttypedetails.EntryDate;
                    _DocumentTypeDetailsList.Add(_oDocumentTypeDetails);
                    DocumentTypeId++;
                }
                if (IsAllValid)
                {
                    _context.DocumentTypeDetails.AddRange(_DocumentTypeDetailsList);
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
        private int GetNewDocumentTypeId()
        {
            var lastDocumentTypeId = _context.DocumentTypeDetails.OrderBy(x => x.DocumentTypeId).LastOrDefault();
            return (lastDocumentTypeId?.DocumentTypeId ?? 0) + 1;
        }
    }
}
