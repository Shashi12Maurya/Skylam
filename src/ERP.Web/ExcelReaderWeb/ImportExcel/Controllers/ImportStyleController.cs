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
    public class ImportStyleController :Controller
    {
        IHostingEnvironment _env;
        IImportStyleContract _importExcel;
        public ImportStyleController(IHostingEnvironment env, IImportStyleContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadStyleExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportStyleExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadStyleExcel(IFormFile file)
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
                        List<StyleExcelModel> _lstStyleExcelModel = new List<StyleExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            StyleExcelModel _oStyleExcelModel = new StyleExcelModel();
                            //excel entry
                            _oStyleExcelModel.UserID = HttpContext.Session.GetInt32("userid").Value;
                            _oStyleExcelModel.SessionYear = Helper.Create_Session();
                            _oStyleExcelModel.EntryDate = DateTime.Now.Date;
                            _oStyleExcelModel.StyleName = dtRow["StyleName"].ToString();
                            _oStyleExcelModel.Description = dtRow["Description"].ToString();
                            _lstStyleExcelModel.Add(_oStyleExcelModel);
                        }

                        if (_lstStyleExcelModel.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadStyleExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostStyleExcel(_lstStyleExcelModel).Result;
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
                return RedirectToAction("UploadStyleExcel");
            }
            catch (Exception ex)
            {
                return Json("" + ex.Message);
            }
        }
    }
}
