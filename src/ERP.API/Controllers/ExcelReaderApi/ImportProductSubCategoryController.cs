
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
    public class ImportProductSubCategoryController : Controller
    {

        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportProductSubCategoryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostSubCategoryExcel")]
        public IActionResult PostSubCategoryExcel([FromBody] List<ProductSubCategoryExcelModel> _ProductSubCategoryExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                long SubCategoryId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();

                if (_ProductSubCategoryExcelModelList == null || _ProductSubCategoryExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Product Sub Category";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<ProductSubCategoryDetails> _ProductSubCategoryDetailsList = new List<ProductSubCategoryDetails>();
                SubCategoryId = GetNewSubCategoryId();

                if (_ProductSubCategoryExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }
                foreach (var subcategorydetails in _ProductSubCategoryExcelModelList)
                {
                    
                    ProductSubCategoryDetails _oProductSubCategoryDetails = new ProductSubCategoryDetails();
                    _oProductSubCategoryDetails.ProductSubCategoryID = SubCategoryId;
                    row++;

                    var CatDetailsObject = _context.ProductCategoryDetails.FirstOrDefault(x => x.ProductCategoryName == subcategorydetails.ProductCategoryName);
                    if (CatDetailsObject == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Category {subcategorydetails.ProductCategoryName} does not exist.");
                        IsAllValid = false;
                    }
                    else
                    {
                        _oProductSubCategoryDetails.ProductCategoryID = CatDetailsObject.ProductCategoryID;
                    }

                    var SubCatDetailsObject = _context.ProductSubCategoryDetails.FirstOrDefault(x => x.ProductSubCategoryName == subcategorydetails.ProductSubCategoryName);
                    if (SubCatDetailsObject != null && SubCatDetailsObject.ProductSubCategoryName != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: SubCategory Name {subcategorydetails.ProductSubCategoryName} already exist.");
                        IsAllValid = false;
                    }

                    var SubCatShortCodeDetails = _context.ProductSubCategoryDetails.FirstOrDefault(x => x.ProductShortCode == subcategorydetails.ProductShortCode);
                    if (SubCatShortCodeDetails != null && SubCatShortCodeDetails.ProductShortCode != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Short code {SubCatShortCodeDetails.ProductShortCode} already exist.");
                        IsAllValid = false;
                    }

                    _oProductSubCategoryDetails.ProductShortCode = subcategorydetails.ProductShortCode;
                    _oProductSubCategoryDetails.ProductSubCategoryName = subcategorydetails.ProductSubCategoryName;
                    _oProductSubCategoryDetails.SubCatImagePath = subcategorydetails.SubCatImagePath;
                    _oProductSubCategoryDetails.CatLevel = subcategorydetails.CatLevel;
                    _oProductSubCategoryDetails.Description = subcategorydetails.Description;
                    _oProductSubCategoryDetails.Online_Transfer = subcategorydetails.Online_Transfer;
                    _oProductSubCategoryDetails.ProductStartWith = subcategorydetails.ProductStartWith;
                    _oProductSubCategoryDetails.UserID = subcategorydetails.UserID;
                    _oProductSubCategoryDetails.SessionYear = subcategorydetails.SessionYear;
                    _ProductSubCategoryDetailsList.Add(_oProductSubCategoryDetails);
                    SubCategoryId++;
                }
                if (IsAllValid)
                {
                    _context.ProductSubCategoryDetails.AddRange(_ProductSubCategoryDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Product Sub Category";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    //_OAPIPostResponse.DocId = _oProductSubCategoryDetails.ProductSubCategoryID;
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
        private long GetNewSubCategoryId()
        {
            var lastCategory = _context.ProductSubCategoryDetails.OrderByDescending(x => x.ProductSubCategoryID).FirstOrDefault();
            return (lastCategory?.ProductSubCategoryID ?? 0) + 1;
        }
    }
}
