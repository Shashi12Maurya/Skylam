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
    public class ImportSupplierController : Controller
    {
        IHostingEnvironment _env;
        IImportSupplierContract _importExcel;
        public ImportSupplierController(IHostingEnvironment env, IImportSupplierContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadSupplierExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["successMsg"] = TempData["successMsg"];
            return View("ImportSupplierExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadSupplierExcel(IFormFile file)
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
                        List<SupplierExcelModel> _SupplierExcelModelList = new List<SupplierExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            SupplierExcelModel _oSupplierExcelModel = new SupplierExcelModel();
                            //excel entry
                            _oSupplierExcelModel.SupplierName = dtRow["Supplier Name"].ToString();
                            _oSupplierExcelModel.StateName = dtRow["State"].ToString();
                            _oSupplierExcelModel.CityName = dtRow["City"].ToString();
                            _oSupplierExcelModel.CountryName = dtRow["Country"].ToString();
                            _oSupplierExcelModel.SupplierAddress = dtRow["Address"].ToString();
                            _oSupplierExcelModel.Pincode = dtRow["Pincode"].ToString();
                            _oSupplierExcelModel.SupplierPhoneNo = dtRow["Phone"].ToString();
                            _oSupplierExcelModel.ContactPerson = dtRow["Contact Person"].ToString();
                            _oSupplierExcelModel.SupplierPANNo = dtRow["PAN No"].ToString();
                            _oSupplierExcelModel.SupplierCSTNo = "-";// dtRow["CST No"].ToString();
                            _oSupplierExcelModel.SupplierUPTTNo = "-";// dtRow["UPTT No"].ToString();
                            _oSupplierExcelModel.SupplierTINNo = "-";// dtRow["TIN No"].ToString();
                            _oSupplierExcelModel.GSTN = dtRow["GSTNo"].ToString();
                            _oSupplierExcelModel.Currency = dtRow["Currency"].ToString();
                            _oSupplierExcelModel.SupplierLocalTAX = "-";// dtRow["Local Tax"].ToString();
                            _oSupplierExcelModel.SupplierTerms = dtRow["Terms"].ToString();
                            _oSupplierExcelModel.SupplierDesc = dtRow["Description"].ToString();
                            _oSupplierExcelModel.SupplierFaxNo = dtRow["Fax No"].ToString();
                            _oSupplierExcelModel.SupplierEmail = dtRow["Email"].ToString();
                            _oSupplierExcelModel.PType = 0;
                            _oSupplierExcelModel.BlackListed = 0;
                            _oSupplierExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _oSupplierExcelModel.SessionYear = Helper.Create_Session();
                            _oSupplierExcelModel.EntryDate = DateTime.Now.Date;
                            _oSupplierExcelModel.SupplierMobileNo = dtRow["Mobile"].ToString();
                            _SupplierExcelModelList.Add(_oSupplierExcelModel);
                        }

                        if (_SupplierExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadSupplierExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostSupplierExcel(_SupplierExcelModelList).Result;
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
                return RedirectToAction("UploadSupplierExcel");
            }
            catch (Exception ex)
            {
                return Json("ProductList " + ex.Message);
            }
        }

    }
}
