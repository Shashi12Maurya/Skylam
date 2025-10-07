using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Text;

namespace ERP.API
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ImportRMSubCategoryController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ImportRMSubCategoryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("PostSubCategoryExcel")]
        public IActionResult PostSubCategoryExcel([FromBody] List<SubCategoryExcelModel> _lstSubCatExcelModel)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                StringBuilder ExcelWarningMsg = new StringBuilder();

                if (_lstSubCatExcelModel == null || _lstSubCatExcelModel.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    aPIPostResponse.Message = ExcelWarningMsg.ToString();
                    aPIPostResponse.Status = 400;
                    aPIPostResponse.DocType = "RM Sub Category";
                    aPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(aPIPostResponse);
                }

                long SubCatId = 0;
                var lastSubCat = _context.RMSubCategory.OrderBy(x => x.SubCategoryID).LastOrDefault();
                SubCatId = (lastSubCat == null ? 0 : lastSubCat.SubCategoryID) + 1;
                bool IsAllValid = true;
                int row = 0;

                RMSubCategory _oRMSubCategory = new RMSubCategory();
                List<RMSubCategory> _lstRMSubCategory = new List<RMSubCategory>();
                if (_lstSubCatExcelModel != null)
                {
                    foreach (var subcat in _lstSubCatExcelModel)
                    {
                        row++;
                        _oRMSubCategory = new RMSubCategory();
                        _oRMSubCategory.SubCategoryID = SubCatId;
                        var category = _context.RMCategory.Where(x => x.CategoryName == subcat.CategoryName).FirstOrDefault<RMCategory>();
                        var hsncode = _context.HSNDetails.Where(x => x.HSNCode == subcat.HSNCode).FirstOrDefault<HSNDetails>();

                        var existingSubCat = _context.RMSubCategory.Where(x => x.SubCategoryName == subcat.SubCategoryName).FirstOrDefault<RMSubCategory>();
                        if (existingSubCat == null)
                        {
                            _oRMSubCategory.SubCategoryName = subcat.SubCategoryName;
                        }
                        else
                        {
                            ExcelWarningMsg.AppendLine($"Row {row} SubCategory {subcat.SubCategoryName} already exist.");
                            IsAllValid = false;
                        }

                        if (category != null)
                        {
                            _oRMSubCategory.CategoryID = category.CategoryID;
                        }
                        else
                        {

                            ExcelWarningMsg.AppendLine($"Row {row} Category {subcat.CategoryName} not exist.");
                            IsAllValid = false;
                        }

                        if (hsncode != null)
                        {
                            _oRMSubCategory.HSNId = hsncode.HSNId;
                        }
                        else
                        {
                            ExcelWarningMsg.AppendLine($"Row {row} HSNCode {subcat.HSNCode} not exist.");
                            IsAllValid = false;
                        }
                        _oRMSubCategory.Description = subcat.Description;
                        _lstRMSubCategory.Add(_oRMSubCategory);
                        SubCatId++;
                    }
                    if (IsAllValid)
                    {
                        _context.RMSubCategory.AddRange(_lstRMSubCategory);
                        _context.SaveChanges();
                        aPIPostResponse.DocType = "Sub Category";
                        aPIPostResponse.DocId = _oRMSubCategory.SubCategoryID;
                        aPIPostResponse.Status = 200;
                        aPIPostResponse.DocDate = DateTime.Now.Date;
                        aPIPostResponse.Message = "File Import Successfully";
                        return Ok(aPIPostResponse);
                    }
                    else
                    {
                        aPIPostResponse.Status = 400;
                        aPIPostResponse.Message = ExcelWarningMsg.ToString();
                        return BadRequest(aPIPostResponse);
                    }
                }
                return BadRequest(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

    }
}
