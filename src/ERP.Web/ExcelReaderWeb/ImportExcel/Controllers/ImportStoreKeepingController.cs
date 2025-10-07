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
    public class ImportStoreKeepingController : Controller
    {
        IHostingEnvironment _env;
        IImportStoreKeepingContract _importExcel;
        public ImportStoreKeepingController(IHostingEnvironment env, IImportStoreKeepingContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadStoreKeeping()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportStoreKeeping");
        }
        [HttpPost]
        public async Task<IActionResult> PostStoreKeepingExcel(IFormFile file)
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
                        List<StoreKeepingExcelModel> _lstStoreKeepingExcelModel = new List<StoreKeepingExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            StoreKeepingExcelModel _oStoreKeepingExcelModel = new StoreKeepingExcelModel();
                            _oStoreKeepingExcelModel.RMCode = dtRow["Item Name"].ToString().Trim();
                            _oStoreKeepingExcelModel.StoreKeepingQty = Convert.ToDouble(dtRow["Opening Stock"]);
                            _oStoreKeepingExcelModel.Rate = Convert.ToDouble(dtRow["Rate"]);
                            _oStoreKeepingExcelModel.LotNo = dtRow["Batch No."].ToString().Trim();
                            _oStoreKeepingExcelModel.SupplierName = dtRow["Vendor Name"].ToString().Trim();
                            _oStoreKeepingExcelModel.UserID = HttpContext.Session.GetInt32("userid").Value;
                            _oStoreKeepingExcelModel.SessionYear = Helper.Create_Sort_Session();
                            _lstStoreKeepingExcelModel.Add(_oStoreKeepingExcelModel);
                        }
                        if (_lstStoreKeepingExcelModel.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("ImportStoreKeepingExcel");
                        }

                        APIPostResponse response = _importExcel.PostStoreKeepingExcel(_lstStoreKeepingExcelModel).Result;
                        string msg = response.Message;
                        int statuscode = response.Status;
                        if (statuscode == 200)
                        {
                            TempData["SuccessMsg"] = msg;
                        }
                        else if (statuscode == 400)
                        {
                            return PartialView("_ExcelReaderMessage", response);
                        }

                    }
                }
                #endregion


                return RedirectToAction("UploadStoreKeeping");
            }
            catch (Exception ex)
            {
                return Json("UploadStoreKeeping " + ex.Message);
            }
        }
    }
}
