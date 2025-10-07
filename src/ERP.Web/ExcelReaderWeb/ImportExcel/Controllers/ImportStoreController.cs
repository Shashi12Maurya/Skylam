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
    public class ImportStoreController : Controller
    {
        IHostingEnvironment _env;
        IImportStoreContract _importExcel;
        public ImportStoreController(IHostingEnvironment env, IImportStoreContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadStoreExcel()
        {
            ViewData["excelWarning"] = TempData["excelWarning"];
            ViewData["successMsg"] = TempData["successMsg"];
            return View("ImportStoreExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadStoreExcel(IFormFile file)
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
                        List<StoreExcelModel> _StoreExcelModellList = new List<StoreExcelModel>();
                        DataTable dt = result.Tables[0];
                        //List<ProductDetails> _oNewProductDetailsList = new List<ProductDetails>();
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            StoreExcelModel _oStoreExcelModel = new StoreExcelModel();
                            //excel entry
                            _oStoreExcelModel.StoreName = dtRow["StoreName"].ToString();
                            _oStoreExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oStoreExcelModel.SessionYear = Helper.Create_Session();
                            _oStoreExcelModel.EntryDate = DateTime.Now.Date;
                            _oStoreExcelModel.BranchId = 1;
                            _StoreExcelModellList.Add(_oStoreExcelModel);
                        }
                        if (_StoreExcelModellList.Count() <= 0)
                        {
                            TempData["excelWarning"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadSaleOrderExcel");
                        }
                        APIPostResponse fileResult = _importExcel.PostStoreExcelData(_StoreExcelModellList).Result;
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
                return RedirectToAction("UploadStoreExcel");
            }
            catch (Exception ex)
            {
                return Json("StoreExcel " + ex.Message);
            }
        }
    }
}
