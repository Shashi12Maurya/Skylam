
using ERP.DataAccess;
using ERP.Domain.Entities;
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
    public class ImportProductCategoryController : Controller
    {

        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportProductCategoryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostCategoryExcel")]
        public IActionResult PostCategoryExcel([FromBody] List<ProductCategoryExcelModel> _ProductCategoryExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                long CategoryId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();

                if (_ProductCategoryExcelModelList == null || _ProductCategoryExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Product Category";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<ProductCategoryDetails> _ProductCategoryList = new List<ProductCategoryDetails>();
                CategoryId = GetNewCategoryId();
                if (_ProductCategoryExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }
                foreach (var categorydetails in _ProductCategoryExcelModelList)
                {
                    row++;
                    ProductCategoryDetails _oProductCategoryDetails = new ProductCategoryDetails();
                    var CatDetailsObject = _context.ProductCategoryDetails.FirstOrDefault(x => x.ProductCategoryName == categorydetails.ProductCategoryName || x.ProductShortCode == categorydetails.ProductShortCode);
                    if (CatDetailsObject != null && CatDetailsObject.ProductCategoryName != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Category Name {categorydetails.ProductCategoryName} already exist.");
                        IsAllValid = false;
                    }
                    if (CatDetailsObject != null && CatDetailsObject.ProductShortCode != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Short code {categorydetails.ProductShortCode} already exist.");
                        IsAllValid = false;
                    }
                    _oProductCategoryDetails.ProductCategoryID = CategoryId;
                    _oProductCategoryDetails.ProductCategoryName = categorydetails.ProductCategoryName;
                    _oProductCategoryDetails.ProductShortCode = categorydetails.ProductShortCode;
                    _oProductCategoryDetails.ProductStartWith = categorydetails.ProductStartWith;
                    _oProductCategoryDetails.ShowInMenu = categorydetails.ShowInMenu;
                    _oProductCategoryDetails.PDFCatelogPath = categorydetails.PDFCatelogPath;
                    _oProductCategoryDetails.Active = categorydetails.Active;
                    _oProductCategoryDetails.BackgroundImagePath = categorydetails.BackgroundImagePath;
                    _oProductCategoryDetails.BuyerId = categorydetails.BuyerId;
                    _oProductCategoryDetails.CategoryImagePath = categorydetails.CategoryImagePath;
                    _oProductCategoryDetails.Description = categorydetails.Description;
                    _oProductCategoryDetails.Online_Transfer = categorydetails.Online_Transfer;
                    _oProductCategoryDetails.UserID = categorydetails.UserID;
                    _oProductCategoryDetails.SessionYear = categorydetails.SessionYear;
                    _ProductCategoryList.Add(_oProductCategoryDetails);
                    CategoryId++;
                }
                if (IsAllValid)
                {
                    _context.ProductCategoryDetails.AddRange(_ProductCategoryList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Product Category";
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
        private long GetNewCategoryId()
        {
            var lastCategory = _context.ProductCategoryDetails.OrderByDescending(x => x.ProductCategoryID).FirstOrDefault();
            return (lastCategory?.ProductCategoryID ?? 0) + 1;
        }
    }
}
