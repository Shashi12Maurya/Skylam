using ERP.Business;
using ERP.Domain.Entities;
using ExcelDataReader;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
    public class ImportCityController : Controller
    {
        IHostingEnvironment _env;
        IImportCityContract _importExcel;
        public ImportCityController(IHostingEnvironment env, IImportCityContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadCityExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["successMsg"] = TempData["successMsg"];
            return View("ImportCityExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadCityExcel(IFormFile file)
        {
            try
            {
                #region Variable Declaration
                StringBuilder ExcelWarningMsg = new StringBuilder();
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
                        List<CityExcelModel> _CityExcelModelList = new List<CityExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            CityExcelModel _oCityExcelModel = new CityExcelModel();
                            //excel entry
                            _oCityExcelModel.CityName = dtRow["City Name"].ToString();
                            _oCityExcelModel.StateName = dtRow["State Name"].ToString();
                            _oCityExcelModel.UserID = HttpContext.Session.GetInt32("userid").Value;
                            _oCityExcelModel.SessionYear = Helper.Create_Session();
                            _oCityExcelModel.EntryDate = DateTime.Now.Date;
                            _CityExcelModelList.Add(_oCityExcelModel);
                        }

                        if (_CityExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadCityExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostCityExcel(_CityExcelModelList).Result;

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
                return RedirectToAction("UploadCityExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }

    }
}
