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
    public class ImportUnitController :Controller
    {
        IHostingEnvironment _env;
        IImportUnitContract _importExcel;
        public ImportUnitController(IHostingEnvironment env, IImportUnitContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadUnitExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportUnitExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadUnitExcel(IFormFile file)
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
                        List<UnitExcelModel> _UnitExcelModelList = new List<UnitExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            UnitExcelModel _oUnitExcelModel = new UnitExcelModel();
                            //excel entry
                            _oUnitExcelModel.Uname = dtRow["Unit"].ToString();
                            _oUnitExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oUnitExcelModel.SessionYear = Helper.Create_Session();
                            _oUnitExcelModel.Usname = dtRow["Short Code"].ToString();
                            _oUnitExcelModel.EntryDate = DateTime.Now.Date;
                            _oUnitExcelModel.Udesc = dtRow["Remark"].ToString();
                            _UnitExcelModelList.Add(_oUnitExcelModel);
                        }

                        if (_UnitExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadUnitExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostUnitExcel(_UnitExcelModelList).Result;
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


                return RedirectToAction("UploadUnitExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }
    }
}
