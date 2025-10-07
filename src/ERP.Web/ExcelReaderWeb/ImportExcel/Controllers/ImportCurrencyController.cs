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
    public class ImportCurrencyController : Controller
    {
        IHostingEnvironment _env;
        IImportCurrencyContract _importExcel;
        public ImportCurrencyController(IHostingEnvironment env, IImportCurrencyContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;
        }
        public ActionResult UploadCurrencyExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportCurrencyExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadCurrencyExcel(IFormFile file)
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
                        List<CurrencyExcelModel> _CurrencyExcelModelList = new List<CurrencyExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            CurrencyExcelModel _oCurrencyExcelModel = new CurrencyExcelModel();
                            //excel entry
                            _oCurrencyExcelModel.Cname = dtRow["Currency Name"].ToString();
                            _oCurrencyExcelModel.Csname = dtRow["Short Name"].ToString();
                            //default entry
                            _oCurrencyExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oCurrencyExcelModel.SessionYear = Helper.Create_Session();
                            _oCurrencyExcelModel.EntryDate = DateTime.Now.Date;
                            _CurrencyExcelModelList.Add(_oCurrencyExcelModel);
                        }

                        if (_CurrencyExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadCurrencyExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostCurrencyExcel(_CurrencyExcelModelList).Result;
                        string msg = fileResult.Message;
                        int statuscode = fileResult.Status;
                        if (statuscode == 200)
                        {
                            TempData["successMsg"] = msg;
                        }
                        else if (statuscode == 400)
                        {
                            TempData["ExcelWarningMsg"] = msg;
                        }
                    }
                }
                #endregion

                return RedirectToAction("UploadCurrencyExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }
    }
}
