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
    public class ImportMenuController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportMenuController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        //[HttpPost]
        //[Route("PostMenuExcelData")]
        //public IActionResult PostMenuExcelData([FromBody] List<MenuExcelModel> _MenuExcelModelList)
        //{
        //    int row = 0;
        //    StringBuilder ExcelWarningMsg = new StringBuilder(); 
        //    APIPostResponse _OAPIPostResponse = new APIPostResponse();
        //    bool IsAllValid = true;
        //    try
        //    {
        //        if (_MenuExcelModelList == null || _MenuExcelModelList.Count() <= 0)
        //        {
        //            ExcelWarningMsg.Append("No record in excel to upload. Please check file");
        //            _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
        //            _OAPIPostResponse.Status = 400;
        //            _OAPIPostResponse.DocType = "Menu";
        //            _OAPIPostResponse.DocDate = DateTime.Now.Date;
        //            return BadRequest(_OAPIPostResponse);
        //        }
        //        foreach (var onerow in _MenuExcelModelList)
        //        {
        //            row++;
        //            var MenuDetailsObj = _context.MenuDetails.FirstOrDefault(x => x.MenuName == onerow.MenuName);
        //            if (MenuDetailsObj != null)
        //            {
        //                ExcelWarningMsg.AppendLine($"Row {row}: Menu name {onerow.MenuName} already  exist.");
        //                IsAllValid = false;
        //            }
        //        }

        //        if (IsAllValid)
        //        {
        //            List<MenuDetails> _listMenuDetails = new List<MenuDetails>();
        //            int MenuId = GetNewMenuId();
        //            foreach (var onerow in _MenuExcelModelList)
        //            {
        //                var MenuCategoryObj = _context.MenuCategoryDetails.FirstOrDefault(x => x.MenuCategoryName == onerow.MenuCategoryName);
        //                MenuDetails _oMenuDetails = new MenuDetails
        //                {
        //                    MenuID = MenuId++,
        //                    MenuName = onerow.MenuName,
        //                    EntryDate = onerow.EntryDate,
        //                    SessionYear = onerow.SessionYear,
        //                    UserId = onerow.UserId,
        //                    MenuCategoryID = MenuCategoryObj.MenuCategoryID,
        //                    MenuAction = onerow.MenuAction,
        //                    MenuController = onerow.MenuController,
        //                    MenuArea = onerow.MenuArea,
        //                    MenuURL = onerow.MenuURL
        //                };
        //                _listMenuDetails.Add(_oMenuDetails);
        //            }
        //            _context.MenuDetails.AddRange(_listMenuDetails);
        //            _context.SaveChanges();
        //            _OAPIPostResponse.Message = $"File Uploaded successfully!!";
        //            _OAPIPostResponse.Status = 200;
        //        }
        //        else
        //        {
        //            _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
        //            _OAPIPostResponse.Status = 400;
        //            _OAPIPostResponse.DocType = "Menu";
        //            _OAPIPostResponse.DocDate = DateTime.Now.Date;
        //            return BadRequest(_OAPIPostResponse);
        //        }

        //        return Ok(_OAPIPostResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        private int GetNewMenuId()
        {
            var lastMenu = _context.MenuDetails.OrderByDescending(x => x.MenuID).FirstOrDefault();
            return (lastMenu?.MenuID ?? 0) + 1;
        }
    }
}
