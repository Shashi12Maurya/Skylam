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
    public class ImportProductSizeController : Controller
    {
        IHostingEnvironment _env;
        IImportProductSizeContract _importExcel;
        public ImportProductSizeController(IHostingEnvironment env, IImportProductSizeContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadSizeExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["successMsg"] = TempData["successMsg"];
            return View("ImportProductSizeExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadSizeExcel(IFormFile file)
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
                        List<SizeExcelModel> _SizeExcelModelList = new List<SizeExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            SizeExcelModel _oSizeExcelModel = new SizeExcelModel();
                            //excel entry
                            _oSizeExcelModel.SizeName = dtRow["SizeName"].ToString();
                            _oSizeExcelModel.SizeDesc = dtRow["Description"].ToString();
                            //default entry
                            _oSizeExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oSizeExcelModel.SessionYear = Helper.Create_Session();          
                            _oSizeExcelModel.EntryDate = DateTime.Now.Date;
                            _SizeExcelModelList.Add(_oSizeExcelModel);
                        }

                        if (_SizeExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadSizeExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostSizeExcel(_SizeExcelModelList).Result;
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


                return RedirectToAction("UploadSizeExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }
    }
}
