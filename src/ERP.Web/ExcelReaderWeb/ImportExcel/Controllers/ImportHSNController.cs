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
using ERP.Business.Contracts;

namespace ERP.Web
{
    [AuthLogin]
    [Area("ImportExcel")]
    public class ImportHSNController :Controller
    {
        IHostingEnvironment _env;
        IImportHSNContract _iHSN;
        public ImportHSNController(IHostingEnvironment env, IImportHSNContract hsn)
        {
            _env = env;
            _iHSN = hsn;
        }
        public ActionResult UploadHSNExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportHSNExcel");
        }

        [HttpPost]
        public async Task<IActionResult> PostUploadHSNExcel(IFormFile file)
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
                        List<HSNExcelModel> _lstHSNExcelModel= new List<HSNExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            HSNExcelModel _oHSNExcelModel = new HSNExcelModel();
                            //excel entry
                            _oHSNExcelModel.TaxName = dtRow["TaxName"].ToString();
                            _oHSNExcelModel.HSNCode = dtRow["HSNCode"].ToString();
                            _oHSNExcelModel.Remark = dtRow["Remark"].ToString();
                            _lstHSNExcelModel.Add(_oHSNExcelModel);
                        }

                        if (_lstHSNExcelModel.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadHSNExcel");
                        }

                        APIPostResponse fileResult = _iHSN.PostHSNExcel(_lstHSNExcelModel).Result;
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
                return RedirectToAction("UploadHSNExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }
    }
}
