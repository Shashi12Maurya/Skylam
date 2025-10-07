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
    public class ImportTaxController :Controller
    {
        IHostingEnvironment _env;
        IImportTaxContract _iTax;
        public ImportTaxController(IHostingEnvironment env, IImportTaxContract tax)
        {
            _env = env;
            _iTax = tax;
        }
        public ActionResult UploadTaxExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportTaxExcel");
        }

        [HttpPost]
        public async Task<IActionResult> PostUploadTaxExcel(IFormFile file)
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
                        List<TaxExcelModel> _lstTaxExcelModel = new List<TaxExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            TaxExcelModel _oTaxExcelModel = new TaxExcelModel();
                            //excel entry
                            _oTaxExcelModel.TaxName = dtRow["TaxName"].ToString();
                            _oTaxExcelModel.TaxPer =Convert.ToDouble(dtRow["TaxPer"]);
                            _oTaxExcelModel.TaxFullName =dtRow["TaxFullName"].ToString();

                            _oTaxExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oTaxExcelModel.SessionYear = Helper.Create_Session();
                            _oTaxExcelModel.EntryDate = DateTime.Now.Date;
                            _lstTaxExcelModel.Add(_oTaxExcelModel);
                        }

                        if (_lstTaxExcelModel.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadTaxExcel");
                        }

                        APIPostResponse fileResult = _iTax.PostTaxExcel(_lstTaxExcelModel).Result;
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
                return RedirectToAction("UploadTaxExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }
    }
}
