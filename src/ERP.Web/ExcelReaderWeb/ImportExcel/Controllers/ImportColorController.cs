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
    public class ImportColorController : Controller
    {
        IHostingEnvironment _env;
        IImportColorContract _importExcel;
        public ImportColorController(IHostingEnvironment env, IImportColorContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadColorExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["successMsg"] = TempData["successMsg"];
            return View("ImportColorExcel");
        }

        [HttpPost]
        public async Task<IActionResult> PostUploadColorExcel(IFormFile file)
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
                        List<ColorExcelModel> _ColorExcelModelList = new List<ColorExcelModel>();
                        DataTable dt = result.Tables[0];
                        //List<ProductDetails> _oNewProductDetailsList = new List<ProductDetails>();
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            ColorExcelModel _oColorExcelModel = new ColorExcelModel();
                            //excel entry
                            _oColorExcelModel.Clname = dtRow["Color"].ToString();
                            _oColorExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oColorExcelModel.SessionYear = Helper.Create_Session();
                            _oColorExcelModel.Description = dtRow["Description"].ToString();
                            _oColorExcelModel.EntryDate = DateTime.Now.Date;
                            _oColorExcelModel.Online_Transfer = 0;
                            _ColorExcelModelList.Add(_oColorExcelModel);
                        }

                        if (_ColorExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadColorExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostColorExcel(_ColorExcelModelList).Result;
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


                return RedirectToAction("UploadColorExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }
    }
}
