using Microsoft.AspNetCore.Mvc;
using ERP.Business;
using ERP.Business.Contracts;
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
    public class ImportProductSubCategoryController : Controller
    {
        IHostingEnvironment _env;
        IImportProductSubCategoryContract _importExcel;
        public ImportProductSubCategoryController(IHostingEnvironment env, IImportProductSubCategoryContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadSubCategoryExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["successMsg"] = TempData["successMsg"];
            return View("ImportProductSubCategoryExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadSubCategoryExcel(IFormFile file)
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
                        List<ProductSubCategoryExcelModel> _ProductSubCategoryExcelModelList = new List<ProductSubCategoryExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            ProductSubCategoryExcelModel _ProductSubCategoryExcelModel = new ProductSubCategoryExcelModel();
                            //excel entry
                            _ProductSubCategoryExcelModel.ProductSubCategoryName = dtRow["Subcategory"].ToString();
                            _ProductSubCategoryExcelModel.ProductCategoryName = dtRow["Category"].ToString();
                            _ProductSubCategoryExcelModel.SessionYear = Helper.Create_Session();
                            _ProductSubCategoryExcelModel.ProductShortCode = dtRow["Short Code"].ToString();
                            _ProductSubCategoryExcelModel.Description = dtRow["Remark"].ToString();
                            _ProductSubCategoryExcelModel.UserID = HttpContext.Session.GetInt32("userid").Value;
                            //default entry
                            _ProductSubCategoryExcelModel.SubCatImagePath = "uploads/productphotos/productphoto.jpg";
                            _ProductSubCategoryExcelModel.CatLevel = 0;
                            _ProductSubCategoryExcelModel.Online_Transfer = 0;
                            _ProductSubCategoryExcelModel.ProductStartWith = 0;
                            _ProductSubCategoryExcelModelList.Add(_ProductSubCategoryExcelModel);
                        }

                        if (_ProductSubCategoryExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadSubCategoryExcel");
                        }


                        APIPostResponse fileResult = _importExcel.PostSubCategoryExcel(_ProductSubCategoryExcelModelList).Result;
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


                return RedirectToAction("UploadSubCategoryExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }
    }
}
