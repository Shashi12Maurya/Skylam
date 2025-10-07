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
    public class ImportMenuController : Controller
    {
        IHostingEnvironment _env;
        IImportMenuContract _importExcel;
        public ImportMenuController(IHostingEnvironment env, IImportMenuContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadMenuExcel()
        {
            ViewData["excelWarning"] = TempData["excelWarning"];
            ViewData["successMsg"] = TempData["successMsg"];
            return View("ImportMenuExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadMenuExcel(IFormFile file)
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
                        List<MenuExcelModel> _MenuExcelModelList = new List<MenuExcelModel>();
                        DataTable dt = result.Tables[0];
                        //List<ProductDetails> _oNewProductDetailsList = new List<ProductDetails>();
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            MenuExcelModel _oMenuExcelModel = new MenuExcelModel();
                            //excel entry
                            _oMenuExcelModel.MenuName = dtRow["Name"].ToString();
                            _oMenuExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oMenuExcelModel.SessionYear = Helper.Create_Session();
                            _oMenuExcelModel.EntryDate = DateTime.Now.Date;
                            _oMenuExcelModel.MenuCategoryName = dtRow["Category"].ToString();
                            _oMenuExcelModel.MenuArea = dtRow["Area"].ToString();
                            _oMenuExcelModel.MenuController = dtRow["Controller"].ToString();
                            _oMenuExcelModel.MenuAction = dtRow["Action"].ToString();
                            _oMenuExcelModel.MenuURL = "-";
                            _MenuExcelModelList.Add(_oMenuExcelModel);
                        }
                        if (_MenuExcelModelList.Count() <= 0)
                        {
                            TempData["excelWarning"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadMenuExcel");
                        }
                        APIPostResponse fileResult = _importExcel.PostMenuExcelData(_MenuExcelModelList).Result;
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
                return RedirectToAction("UploadMenuExcel");
            }
            catch (Exception ex)
            {
                return Json("MenuExcel " + ex.Message);
            }
        }
    }
}
