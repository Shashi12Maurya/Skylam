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
    public class ImportStateController : Controller
    {
        IHostingEnvironment _env;
        IImportStateContract _importExcel;
        public ImportStateController(IHostingEnvironment env, IImportStateContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadStateExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["successMsg"] = TempData["successMsg"];
            return View("ImportStateExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadStateExcel(IFormFile file)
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
                        List<StateExcelModel> _StateExcelModelList = new List<StateExcelModel>();
                        DataTable dt = result.Tables[0];
                        //List<ProductDetails> _oNewProductDetailsList = new List<ProductDetails>();
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            StateExcelModel _oStateExcelModel = new StateExcelModel();
                            //excel entry
                            _oStateExcelModel.StateName = dtRow["State Name"].ToString();
                            _oStateExcelModel.StateCode = dtRow["Code"].ToString();
                            _oStateExcelModel.CountryName = dtRow["Country Name"].ToString();
                            _oStateExcelModel.UserID = HttpContext.Session.GetInt32("userid").Value;
                            _oStateExcelModel.SessionYear = Helper.Create_Session();
                            _oStateExcelModel.EntryDate = DateTime.Now.Date;
                            _StateExcelModelList.Add(_oStateExcelModel);
                        }

                        if (_StateExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadStateExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostStateExcel(_StateExcelModelList).Result;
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
                return RedirectToAction("UploadStateExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }
    }
}
