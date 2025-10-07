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
using ERP.Domain.Entities.ExcelReaderModels;

namespace ERP.Web
{
    [AuthLogin]
    [Area("ImportExcel")]
    public class ImportComponentController : Controller
    {
        IHostingEnvironment _env;
        IImportComponentContract _importExcel;
        public ImportComponentController(IHostingEnvironment env, IImportComponentContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadComponentExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportComponentExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadComponentExcel(IFormFile file)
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
                // open excel data from specified location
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
                        List<ComponentExcelModel> _ComponentExcelModelList = new List<ComponentExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            ComponentExcelModel _oComponentExcelModel = new ComponentExcelModel();
                            //excel entry
                            _oComponentExcelModel.CompGroupName= dtRow["CompGroupName"].ToString();
                            _oComponentExcelModel.CompName = dtRow["Comp_Name"].ToString();
                            _oComponentExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oComponentExcelModel.SessionYear = Helper.Create_Session();
                            _oComponentExcelModel.EntryDate = DateTime.Now.Date;
                            _oComponentExcelModel.CompDescr = dtRow["Comp_Descr"].ToString();
                            _oComponentExcelModel.Weight = Convert.ToDouble(dtRow["Weight"]);
                            _oComponentExcelModel.ForPCS = Convert.ToInt32(dtRow["ForPCS"]);
                            _oComponentExcelModel.ShortCode = dtRow["ShortCode"].ToString();
                            _ComponentExcelModelList.Add(_oComponentExcelModel);
                        }

                        if (_ComponentExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadComponentExcel");
                        }
                      
                        APIPostResponse fileResult = _importExcel.PostComponentExcel(_ComponentExcelModelList).Result;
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


                return RedirectToAction("UploadComponentExcel");
            }
            catch (Exception ex)
            {
                return Json("ComponentList " + ex.Message);
            }
        }

    }
}
