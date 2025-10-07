using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Employee.Models;
using ERP.Web.Areas.Product.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ERP.Web.Areas.Employee.Controllers
{
    [AuthLogin]
    [Area("Employee")]
    public class EmployeeController : Controller
    {
        EmployeeModel _employeesmodel = new EmployeeModel();
        IHostingEnvironment _env;
        IEmployeeContract _iemployee;

        public EmployeeController(IHostingEnvironment env, IEmployeeContract employee)
        {
            _env = env;
            _iemployee = employee;
        }

        public ActionResult EmployeeList()
        {
            try
            {
                _employeesmodel = new EmployeeModel();
                _employeesmodel.RoleList = Helper.ConvertObjectToSelectList(_iemployee.GetRoleList().Result);
                _employeesmodel.EmployeList = Helper.ConvertObjectToSelectList(_iemployee.GetEmployeesList().Result);

                return View(_employeesmodel);
            }
            catch (Exception ex)
            {
                return Json("EmployeesList " + ex.Message);
            }
        }

        public ActionResult EmployeeList_Partial(String search)
        {
            try
            {
                return PartialView("_EmployeeList", _iemployee.GetEmployeeList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("EmployeesList_Partial " + ex.Message);
            }
        }

        //[HttpGet]
        //public JsonResult GetStateList(int id)
        //{
        //    try
        //    {
        //        return Json(_iemployees.GetStateList(id).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetStateList " + ex.Message);
        //    }
        //}

        public ActionResult CreateEmployee()
        {
            try
            {
                _employeesmodel = new EmployeeModel();
                _employeesmodel.RoleList = Helper.ConvertObjectToSelectList(_iemployee.GetRoleList().Result);
                _employeesmodel.EmployeList = Helper.ConvertObjectToSelectList(_iemployee.GetEmployeesList().Result);

                return View(_employeesmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateCity " + ex.Message);
            }
        }

        public ActionResult EditEmployee(int id)
        {
            try
            {
                ViewEmployeeList _vemployee = new ViewEmployeeList();
                _vemployee = _iemployee.Get(id).Result;

                _employeesmodel = new EmployeeModel();
                _employeesmodel.RoleList = Helper.ConvertObjectToSelectList(_iemployee.GetRoleList().Result);
                _employeesmodel.EmployeList = Helper.ConvertObjectToSelectList(_iemployee.GetEmployeesList().Result);

                _employeesmodel.EmployeeId = _vemployee.EmployeeId;
                _employeesmodel.EmployeeName = _vemployee.EmployeeName;
                _employeesmodel.RoleId = _vemployee.RoleId;
                // _employeesmodel.ReportsTo = _vemployee.ReportsTo;
                if (_vemployee.ReportsTo == 0)
                {
                    _employeesmodel.ReportsTo = null;
                }
                else
                {
                    _employeesmodel.ReportsTo = _vemployee.ReportsTo;
                }

                _employeesmodel.Mobile = _vemployee.Mobile;
                _employeesmodel.Email = _vemployee.Email;
                _employeesmodel.Remark = _vemployee.Remark;

                return View(_employeesmodel);
            }
            catch (Exception ex)
            {
                return Json("EditCity " + ex.Message);
            }
        }

        public ActionResult DeleteEmpolyee(int id)
        {
            try
            {
                _iemployee.Delete(id);
                return RedirectToAction("EmployeeList");
            }
            catch (Exception ex)
            {
                return Json("DeleteCity " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeModel employee)
        {
            try
            {
                int duplicate = 0;
                duplicate = _iemployee.CheckDuplicate(employee.EmployeeName).Result;

                if (duplicate == 0)
                {
                    Employees _employes = new Employees();
                    _employes.EmployeeId = 0;
                    _employes.EmployeeName = employee.EmployeeName;
                    _employes.Mobile = employee.Mobile;
                    _employes.Email = employee.Email;
                    _employes.Remark = employee.Remark;
                    if(employee.ReportsTo == 0)
                    {
                        _employes.ReportsTo = null;
                            }
                    else
                    {
                        _employes.ReportsTo = employee.ReportsTo;
                    }
                  
                    _employes.RoleId = employee.RoleId;

                    // Save the employee record
                    string result = _iemployee.Post(_employes).Result;

                    ModelState.Clear();
                    return Ok(result);
                }
                else
                {
                    return BadRequest("1");
                }
            }
            catch (Exception ex)
            {
                return Json("CreateEmployee error: " + ex.Message);
            }
        }

        [HttpPut, ActionName("EditEmployee")]
        public IActionResult EditEmployee(EmployeeModel employee)
        {
            try
            {
               
                    Employees _employes = new Employees();
                    _employes.EmployeeId = employee.EmployeeId;
                    _employes.EmployeeName = employee.EmployeeName;
                    _employes.Mobile = employee.Mobile;
                    _employes.Email = employee.Email;
                    _employes.RoleId = employee.RoleId;
                    _employes.Remark = employee.Remark;
                    if (employee.ReportsTo == 0)
                    {
                        _employes.ReportsTo = null;
                    }
                    else
                    {
                        _employes.ReportsTo = employee.ReportsTo;
                    }
                    string result = _iemployee.Put(_employes).Result;
                    ModelState.Clear();
                    return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("EditCity " + ex.Message);
            }
        }

        //public JsonResult RefreshCountry()
        //{
        //    try
        //    {
        //        return Json(_icity.GetCountryList().Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("RefreshCountry " + ex.Message);
        //    }
        //}

    }
}
