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
    public class ImportProductOPStockController : Controller
    {
        IHostingEnvironment _env;
        IImportProductOpStockContract _importExcel;
        public ImportProductOPStockController(IHostingEnvironment env, IImportProductOpStockContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult DailyQCExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("DailyQCExcel");
        }

        [HttpPost]
        public async Task<IActionResult> PostDailyQCExcel(IFormFile file)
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
                        List<ProductOpStockExcelModel> _lstProductOpStockExcelModel = new List<ProductOpStockExcelModel>();
                        DataTable dt = result.Tables[0];
                        int count = 0;
                        int Sno = 0;
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            if(count< 2) { count++; continue; }
                            Sno++;
                            var GradeCode = "A";
                            //excel entry
                            if (!string.IsNullOrEmpty(dtRow[2].ToString()) && !string.IsNullOrEmpty(dtRow[5].ToString()))
                            {
                                ProductOpStockExcelModel _oProductOpStockExcelModel = new ProductOpStockExcelModel();   
                                _oProductOpStockExcelModel.Presss = "-"; //dtRow["Press"].ToString();
                                _oProductOpStockExcelModel.LoadId = "-"; //dtRow["Load ID"].ToString();
                                _oProductOpStockExcelModel.Dlite = 0; //Convert.ToInt16(dtRow["Dlite"]);
                                _oProductOpStockExcelModel.Reason = "-"; //dtRow["Reason"].ToString();
                                _oProductOpStockExcelModel.PRDQR = "-"; //dtRow["Barcode"].ToString();

                                _oProductOpStockExcelModel.LoadId = dtRow[1].ToString(); // Voucher No
                                                                                         //_oProductOpStockExcelModel.Code = dtRow[2].ToString().Replace("HIGH GLOSS", "SHG").Trim().Replace(" 8X4","");
                                _oProductOpStockExcelModel.Code = dtRow[2].ToString();
                                _oProductOpStockExcelModel.Quantity = Convert.ToInt16(dtRow[5]);
                                _oProductOpStockExcelModel.SNo = Sno;
                                //int A = Convert.ToInt16(dtRow["A Grade"]);
                                //int B = Convert.ToInt16(dtRow["B Grade"]);
                                //int C = Convert.ToInt16(dtRow["C Grade"]);
                                int A = Convert.ToInt16(dtRow[6]);
                                int B = Convert.ToInt16(dtRow[7]);
                                int C = Convert.ToInt16(dtRow[8]);
                                if (A > 0) { GradeCode= "A"; }
                                else if (B > 0) { GradeCode = "B"; }
                                else { GradeCode = "C"; }
                                _oProductOpStockExcelModel.GradeCode = GradeCode;

                                _oProductOpStockExcelModel.ProductOpStockEntryDate = DateTime.Now.Date;
                                _oProductOpStockExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                                _oProductOpStockExcelModel.SessionYear = Helper.Create_Session();
                                _lstProductOpStockExcelModel.Add(_oProductOpStockExcelModel);
                            }
                        }
                        if (_lstProductOpStockExcelModel.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("DailyQCExcel");
                        }

                        APIPostResponse response  = _importExcel.PostDailyQCExcel(_lstProductOpStockExcelModel).Result;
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


                return RedirectToAction("DailyQCExcel");
            }
            catch (Exception ex)
            {
                return Json("DailyQCExcel " + ex.Message);
            }
        }

        public ActionResult ProductOPStockExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ProductOPStockExcel");
        }

        [HttpPost]
        public async Task<IActionResult> PostProductOPStockExcel(IFormFile file)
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
                        List<ProductOpStockExcelModel> _lstProductOpStockExcelModel = new List<ProductOpStockExcelModel>();
                        DataTable dt = result.Tables[0];
                        int count = 0;
                        int Sno = 0;
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            //if (count < 2) { count++; continue; }
                            Sno++;
                            var GradeCode = "A";
                            //excel entry
                            if (!string.IsNullOrEmpty(dtRow[1].ToString()) && !string.IsNullOrEmpty(dtRow[1].ToString()))
                            {
                                ProductOpStockExcelModel _oProductOpStockExcelModel = new ProductOpStockExcelModel();
                                _oProductOpStockExcelModel.Presss = "-"; //dtRow["Press"].ToString();
                                _oProductOpStockExcelModel.LoadId = "-"; //dtRow["Load ID"].ToString();
                                _oProductOpStockExcelModel.Dlite = 0; //Convert.ToInt16(dtRow["Dlite"]);
                                _oProductOpStockExcelModel.Reason = "-"; //dtRow["Reason"].ToString();
                                _oProductOpStockExcelModel.PRDQR = "-"; //dtRow["Barcode"].ToString();
                                _oProductOpStockExcelModel.LoadId = "-"; // Voucher No

                                _oProductOpStockExcelModel.Code = dtRow[0].ToString();
                                _oProductOpStockExcelModel.Quantity = Convert.ToInt16(dtRow[1]);
                                _oProductOpStockExcelModel.GradeCode = dtRow[2].ToString();
                                _oProductOpStockExcelModel.SNo = Sno;
                               

                                _oProductOpStockExcelModel.ProductOpStockEntryDate = DateTime.Now.Date;
                                _oProductOpStockExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                                _oProductOpStockExcelModel.SessionYear = Helper.Create_Session();
                                _lstProductOpStockExcelModel.Add(_oProductOpStockExcelModel);
                            }
                        }
                        if (_lstProductOpStockExcelModel.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("ProductOPStockExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostProductOPStockExcel(_lstProductOpStockExcelModel).Result;
                        string msg = fileResult.Message;
                        int statuscode = fileResult.Status;
                        if (statuscode == 200)
                        {
                            TempData["SuccessMsg"] = msg;
                        }
                        else if (statuscode == 400)
                        {
                            //TempData["ExcelWarningMsg"] = msg;
                            return PartialView("_ExcelReaderMessage", fileResult);
                        }
                    }
                }
                #endregion


                return RedirectToAction("ProductOPStockExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductOPStockExcel " + ex.Message);
            }
        }
    }
}
