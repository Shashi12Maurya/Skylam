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
    public class ImportProductCategoryController : Controller
    {
        IHostingEnvironment _env;
        IImportProductCategoryContract _importExcel;
        public ImportProductCategoryController(IHostingEnvironment env, IImportProductCategoryContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadCategoryExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportProductCategoryExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadCategoryExcel(IFormFile file)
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
                        List<ProductCategoryExcelModel> _ProductCategoryExcelModelList = new List<ProductCategoryExcelModel>();
                        DataTable dt = result.Tables[0];
                        //List<ProductDetails> _oNewProductDetailsList = new List<ProductDetails>();
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            ProductCategoryExcelModel _oProductCategoryExcelModel = new ProductCategoryExcelModel();
                            //excel entry
                            _oProductCategoryExcelModel.ProductCategoryName = dtRow["Category"].ToString();
                            _oProductCategoryExcelModel.UserID = HttpContext.Session.GetInt32("userid").Value;
                            _oProductCategoryExcelModel.SessionYear = Helper.Create_Session();
                            _oProductCategoryExcelModel.ProductShortCode = dtRow["Short Code"].ToString();
                            _oProductCategoryExcelModel.Description = dtRow["Remark"].ToString();
                            //default entry
                            _oProductCategoryExcelModel.BackgroundImagePath = "uploads/productphotos/productphoto.jpg";
                            _oProductCategoryExcelModel.CategoryImagePath = "uploads/productphotos/productphoto.jpg";
                            _oProductCategoryExcelModel.BuyerId = 0;
                            _oProductCategoryExcelModel.PDFCatelogPath = "-";
                            _oProductCategoryExcelModel.Position = 0;
                            _oProductCategoryExcelModel.ShowInMenu = 0;
                            _oProductCategoryExcelModel.Active = 0;
                            _oProductCategoryExcelModel.Online_Transfer = 0;

                            _ProductCategoryExcelModelList.Add(_oProductCategoryExcelModel);
                        }
                        if (_ProductCategoryExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadCategoryExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostCategoryExcel(_ProductCategoryExcelModelList).Result;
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


                return RedirectToAction("UploadCategoryExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }
    }
}
