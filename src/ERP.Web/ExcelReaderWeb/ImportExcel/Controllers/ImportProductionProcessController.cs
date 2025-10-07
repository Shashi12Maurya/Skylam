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
    public class ImportProductionProcessController : Controller
    {
        IHostingEnvironment _env;
        IImportProductionProcessContract _importExcel;

        public ImportProductionProcessController(IHostingEnvironment env, IImportProductionProcessContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadProductionProcessExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportProductionProcessExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadProductionProcessExcel(IFormFile file)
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
                        List<ProductionProcessExcelModel> _ProductionProcessExcelModelList = new List<ProductionProcessExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            ProductionProcessExcelModel _oProductionProcessExcelModel = new ProductionProcessExcelModel();
                            //excel entry
                            _oProductionProcessExcelModel.ProcessName = dtRow["ProcessName"].ToString();
                            _oProductionProcessExcelModel.Description = dtRow["Description"].ToString();
                            _oProductionProcessExcelModel.IsRMRequired = Convert.ToInt32(dtRow["IsRMRequired"]);
                            _oProductionProcessExcelModel.Charge_on_Item_Component = Convert.ToInt32(dtRow["Charge_on_Item_Component"]);
                            _oProductionProcessExcelModel.IsDieRequired = Convert.ToInt32(dtRow["IsDieRequired"]);
                            _oProductionProcessExcelModel.IsChargeable = Convert.ToInt32(dtRow["IsChargeable"]);
                            _oProductionProcessExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oProductionProcessExcelModel.SessionYear = Helper.Create_Session();
                            _oProductionProcessExcelModel.EntryDate = DateTime.Now.Date;
                            _ProductionProcessExcelModelList.Add(_oProductionProcessExcelModel);
                        }

                        if (_ProductionProcessExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadCountryExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostProductionProcessExcel(_ProductionProcessExcelModelList).Result;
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


                return RedirectToAction("UploadProductionProcessExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductionProcess" + ex.Message);
            }
        }

    }
}
