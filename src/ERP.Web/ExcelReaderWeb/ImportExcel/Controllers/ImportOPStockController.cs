using Microsoft.AspNetCore.Mvc;
using ERP.Business;
using ERP.Business.Contracts;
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
    public class ImportOPStockController : Controller
    {
        IHostingEnvironment _env;
        IImportOPStockContract _importExcel;
        public ImportOPStockController(IHostingEnvironment env, IImportOPStockContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadOPStockExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportOPStockExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadOPStockExcel(IFormFile file)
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
                        List<OPStockExcelModel> _lstOPStockExcelModel = new List<OPStockExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            OPStockExcelModel _oOPStockExcelModel = new OPStockExcelModel();
                            //excel entry
                            _oOPStockExcelModel.RM = dtRow["RM"].ToString();
                            _oOPStockExcelModel.Supplier = dtRow["Supplier"].ToString();
                            _oOPStockExcelModel.Store = dtRow["Store"].ToString();
                            _oOPStockExcelModel.Rack = dtRow["Rack"].ToString();
                            _oOPStockExcelModel.OPStock =Convert.ToDouble(dtRow["OPStock"]);
                            _oOPStockExcelModel.Rate = Convert.ToDouble(dtRow["Rate"]);
                            _oOPStockExcelModel.BatchLOT = dtRow["BatchLOT"].ToString();
                            _oOPStockExcelModel.UserID = HttpContext.Session.GetInt32("userid").Value;
                            _oOPStockExcelModel.SessionYear = Helper.Create_Session();
                            _lstOPStockExcelModel.Add(_oOPStockExcelModel);
                        }
                        if (_lstOPStockExcelModel.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("ImportOPStockExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostOPStockExcel(_lstOPStockExcelModel).Result;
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


                return RedirectToAction("UploadOPStockExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }
    }
}
