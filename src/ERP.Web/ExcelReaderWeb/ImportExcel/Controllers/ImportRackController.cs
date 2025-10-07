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
    public class ImportRackController : Controller
    {
        IHostingEnvironment _env;
        IImportRackContract _importExcel;
        public ImportRackController(IHostingEnvironment env, IImportRackContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadRackExcel()
        {
            ViewData["excelWarning"] = TempData["excelWarning"];
            ViewData["successMsg"] = TempData["successMsg"];
            return View("ImportRackExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadRackExcel(IFormFile file)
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
                        List<RackExcelModel> _RackExcelModellList = new List<RackExcelModel>();
                        DataTable dt = result.Tables[0];
                        //List<ProductDetails> _oNewProductDetailsList = new List<ProductDetails>();
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            RackExcelModel _oRackExcelModel = new RackExcelModel();
                            //excel entry
                            _oRackExcelModel.StoreName = dtRow["StoreName"].ToString();
                            _oRackExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oRackExcelModel.SessionYear = Helper.Create_Session();
                            _oRackExcelModel.EntryDate = DateTime.Now.Date;
                            _oRackExcelModel.RackNo = dtRow["RackNumber"].ToString();
                            _oRackExcelModel.Remark = dtRow["LocationRemark"].ToString();
                            _oRackExcelModel.RackSNo = 1;
                            _oRackExcelModel.LineCode = "-";
                            _oRackExcelModel.LineNo = "-";
                            _oRackExcelModel.RackSNo = 1;
                            _RackExcelModellList.Add(_oRackExcelModel);
                        }
                        if (_RackExcelModellList.Count() <= 0)
                        {
                            TempData["excelWarning"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadRackExcel");
                        }
                        APIPostResponse fileResult = _importExcel.PostRackExcelData(_RackExcelModellList).Result;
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
                return RedirectToAction("UploadRackExcel");
            }
            catch (Exception ex)
            {
                return Json("RackExcel " + ex.Message);
            }
        }
    }
}
