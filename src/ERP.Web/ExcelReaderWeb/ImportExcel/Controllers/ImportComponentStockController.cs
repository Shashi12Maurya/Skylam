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
using ERP.Domain.Entities.ExcelReaderModels;
using ERP.Web.Areas.Models;

namespace ERP.Web
{
    [AuthLogin]
    [Area("ImportExcel")]
    public class ImportComponentStockController : Controller
    {
        IHostingEnvironment _env;
        IImportComponentStockContract _importExcel;
        public ImportComponentStockController(IHostingEnvironment env, IImportComponentStockContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadComponentStockExcel()
        {
            ComponentStockModel _ocomponentStockModel = new ComponentStockModel();
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            _ocomponentStockModel.StoreNameList = Helper.ConvertObjectToSelectList(_importExcel.GetStoreList().Result);
            return View("ImportComponentStockExcel", _ocomponentStockModel);
        }

        [HttpPost]
        public async Task<IActionResult> PostUploadComponentStockExcel(ComponentStockModel data, IFormFile file)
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

                // open excel data from specified location
                using (FileStream fs = System.IO.File.Open(fileLocation, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    Console.WriteLine("File stream created successfully.");
                    excelReader = ExcelReaderFactory.CreateReader(fs);
                    Console.WriteLine("Excel reader created successfully.");
                    
                    if (excelReader != null)
                    {
                        DataSet result = excelReader.AsDataSet(new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                            {
                                UseHeaderRow = true
                            }
                        });
                        List<ComponentStockExcelModel> _ComponentStockExcelModelList = new List<ComponentStockExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            ComponentStockExcelModel _oComponentStockExcelModel = new ComponentStockExcelModel();
                            _oComponentStockExcelModel.CompName = dtRow["Comp_Name"].ToString();
                            _oComponentStockExcelModel.Stock = Convert.ToDouble(dtRow["OpeningStock"]);
                            _oComponentStockExcelModel.StoreId = data.StoreId;
                            _oComponentStockExcelModel.FitemId = Convert.ToInt64(dtRow["FitemId"]);
                            _oComponentStockExcelModel.EntryDate = DateTime.Now.Date;
                            _oComponentStockExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oComponentStockExcelModel.SessionYear = Helper.Create_Session();

                            _ComponentStockExcelModelList.Add(_oComponentStockExcelModel);
                        }
                        if (_ComponentStockExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadComponentStockExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostComponentStockExcel(_ComponentStockExcelModelList).Result;
                        string msg = fileResult.Message;
                        int statuscode = fileResult.Status;
                        if (statuscode == 200)
                        {
                            TempData["SuccessMsg"] = msg;
                        }
                        else if (statuscode == 400)
                        {
                            TempData["ExcelWarningMsg"] = msg;
                        }
                    }
                }
                #endregion

                return RedirectToAction("UploadComponentStockExcel");
            }
            catch (Exception ex)
            {
                return Json("ComponentStockList " + ex.Message);
            }
        }
    }
}
