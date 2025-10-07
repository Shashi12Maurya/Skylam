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
    public class ImportBuyerController : Controller
    {
        IHostingEnvironment _env;
        IImportBuyerContract _importExcel;
        public ImportBuyerController(IHostingEnvironment env, IImportBuyerContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadBuyerExcel()
        {
            ViewData["excelWarning"] = TempData["excelWarning"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportBuyerExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadBuyerExcel(IFormFile file)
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
                        List<BuyerExcelModel> _BuyerExcelModelList = new List<BuyerExcelModel>();
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            BuyerExcelModel _oBuyerExcelModel = new BuyerExcelModel();
                            //excel entry
                            _oBuyerExcelModel.BuyerName = dtRow["Name"].ToString();
                            _oBuyerExcelModel.UserId = 1;
                            _oBuyerExcelModel.SessionYear = Helper.Create_Session();
                            _oBuyerExcelModel.BuyerCode = dtRow["Code"].ToString();
                            _oBuyerExcelModel.EntryDate = DateTime.Now.Date;
                            _oBuyerExcelModel.BuyerDesc = dtRow["Description"].ToString();
                            _oBuyerExcelModel.BuyerTerms = dtRow["Terms"].ToString();
                            _oBuyerExcelModel.BuyerAddress = dtRow["Address"].ToString();
                            _oBuyerExcelModel.BuyerCSTNo = "-";// dtRow["CST No"].ToString();
                            _oBuyerExcelModel.BuyerEmail = dtRow["Email"].ToString();
                            _oBuyerExcelModel.BuyerUPTTNo = dtRow["GSTNo"].ToString();
                            _oBuyerExcelModel.BuyerWeb = dtRow["Website"].ToString();
                            _oBuyerExcelModel.BuyerPANNo = dtRow["PAN No"].ToString();
                            _oBuyerExcelModel.BuyerFaxNo = dtRow["Fax No"].ToString();
                            _oBuyerExcelModel.BuyerLocalTAX = "-";// dtRow["Local Tax"].ToString();
                            _oBuyerExcelModel.BuyerMobileNo = dtRow["Mobile"].ToString();
                            _oBuyerExcelModel.BuyerPhoneNo = dtRow["Phone"].ToString();
                            _oBuyerExcelModel.BuyerTINNo = "-";// dtRow["TIN No"].ToString();
                            _oBuyerExcelModel.BuyerTerms = "-";// dtRow["Local Tax"].ToString();
                            _oBuyerExcelModel.ContactPerson = dtRow["Contact Person"].ToString();
                            _oBuyerExcelModel.CityName = dtRow["City"].ToString();
                            _oBuyerExcelModel.StateName = dtRow["State"].ToString();
                            _oBuyerExcelModel.CountryName = dtRow["Country"].ToString();
                            _oBuyerExcelModel.BuyerPW = "1";
                            _oBuyerExcelModel.IsActive = 1;
                            _oBuyerExcelModel.IsGeneralBuyer = 1;
                            _oBuyerExcelModel.LogoPath = "-";
                            _oBuyerExcelModel.FOB_CIF = 1;
                            _oBuyerExcelModel.Currency = dtRow["Currency"].ToString();
                            _oBuyerExcelModel.Pincode = dtRow["Pincode"].ToString();
                            _BuyerExcelModelList.Add(_oBuyerExcelModel);
                        }
                        APIPostResponse fileResult = _importExcel.PostBuyerExcelData(_BuyerExcelModelList).Result;
                        string msg = fileResult.Message;
                        int statuscode = fileResult.Status;
                        if (statuscode == 200)
                        {
                            TempData["SuccessMsg"] = msg;
                        }
                        else if (statuscode == 400)
                        {
                            TempData["excelWarning"] = msg;
                        }
                    }
                }
                #endregion


                return RedirectToAction("UploadBuyerExcel");
            }
            catch (Exception ex)
            {
                return Json("BuyerList" + ex.Message);
            }
        }
    }
}
