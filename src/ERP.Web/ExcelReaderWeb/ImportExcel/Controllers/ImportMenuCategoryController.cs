using Microsoft.AspNetCore.Mvc;
using ERP.Business;
using ERP.Domain.Entities;
using ExcelDataReader;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Web
{
    [AuthLogin]
    [Area("ImportExcel")]
    public class ImportMenuCategoryController : Controller
    {
        IHostingEnvironment _env;
        IImportMenuCategoryContract _importExcel;
        public ImportMenuCategoryController(IHostingEnvironment env, IImportMenuCategoryContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadMenuCategoryExcel()
        {
            ViewData["excelWarning"] = TempData["excelWarning"];
            ViewData["successMsg"] = TempData["successMsg"];
            return View("ImportMenuCategoryExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadMenuCategoryExcel(IFormFile file)
        {
            try
            {
                #region Variable Declaration
                StringBuilder excelWarning = new StringBuilder();
                StringBuilder successMsg = new StringBuilder();
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                DataSet dsexcelRecords = new DataSet();
                IExcelDataReader excelReader = null;
                string filename = file.FileName;
                string fileLocation = Path.Combine(_env.WebRootPath, "uploads/excelfile/" + filename);
                //create file in specified location
                using (var fileStream = new FileStream(fileLocation, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
                //open excel data from specified location
                using (FileStream fs = System.IO.File.Open(fileLocation, FileMode.Open))
                {
                    excelReader = ExcelReaderFactory.CreateReader(fs);
                    if (excelReader != null)
                    {
                        DataSet result = excelReader.AsDataSet(new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                            {
                                UseHeaderRow = true
                            }
                        });
                        List<MenuCategoryExcelModel> _MenuCategoryExcelModelList = new List<MenuCategoryExcelModel>();
                        DataTable dt = result.Tables[0];
                        //List<ProductDetails> _oNewProductDetailsList = new List<ProductDetails>();
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            MenuCategoryExcelModel _oMenuCategoryExcelModel = new MenuCategoryExcelModel();
                            //excel entry
                            _oMenuCategoryExcelModel.MenuCategoryName = dtRow["Name"].ToString();
                            _oMenuCategoryExcelModel.DisplayOrder = 0;
                            _oMenuCategoryExcelModel.TextColorCode = dtRow["TextColor"].ToString();
                            _oMenuCategoryExcelModel.BgColorCode = dtRow["BgColor"].ToString(); 
                            _MenuCategoryExcelModelList.Add(_oMenuCategoryExcelModel);
                        }
                        if (_MenuCategoryExcelModelList.Count() <= 0)
                        {
                            TempData["excelWarning"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadMenuCategoryExcel");
                        }
                        APIPostResponse fileResult = _importExcel.PostMenuCategoryExcel(_MenuCategoryExcelModelList).Result;
                        string msg = fileResult.Message;
                        int statuscode = fileResult.Status;
                        if (statuscode == 200)
                        {
                            TempData["successMsg"] = msg;
                        }
                        else if (statuscode == 400)
                        {
                            TempData["excelWarning"] = msg;
                        }
                    }
                }
                #endregion
                return RedirectToAction("UploadMenuCategoryExcel");
            }
            catch (Exception ex)
            {
                return Json("MenuCategoryExcel " + ex.Message);
            }
        }
    }
}
