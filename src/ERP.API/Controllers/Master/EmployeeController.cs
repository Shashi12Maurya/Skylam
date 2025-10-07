using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public EmployeeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<ViewEmployeeList> Get()
        {
            return _context.ViewEmployeeList.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.ViewEmployeeList.Where(x => x.EmployeeId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRoleList")]
        public IActionResult GetRoleList()
        {
            try
            {
                object countries;
                countries = _context.Roles
                                        .OrderBy(c => c.RoleName)
                                        .Select(x => new { Id = x.RoleId, Value = x.RoleName }).ToList();
                return Ok(countries);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetEmployeesList")]
        public IActionResult GetEmployeesList()
        {
            try
            {
                object countries;
                countries = _context.Employees
                                        .OrderBy(c => c.EmployeeName)
                                        .Select(x => new { Id = x.EmployeeId, Value = x.EmployeeName }).ToList();
                return Ok(countries);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetEmployeeList")]
        public IActionResult GetEmployeeList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewEmployeeList.OrderByDescending(x => x.EmployeeId));
                else
                    return Ok(_context.ViewEmployeeList
                        .Where(x => x.EmployeeName.Contains(search) || x.Mobile.Contains(search) || x.Email.Contains(search)|| x.Remark.Contains(search))
                        .OrderByDescending(x => x.EmployeeId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpGet]
        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingCity = _context.Employees.Where(x => x.EmployeeName == value).FirstOrDefault<Employees>();
                if (existingCity != null)
                {
                    return Ok(1);
                }
                else
                {
                    return Ok(0);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] Employees value)
        {
            try
            {
                _context.Employees.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] Employees value)
        {
            try
            {
                var existingCity = _context.Employees.Where(x => x.EmployeeId == value.EmployeeId).FirstOrDefault<Employees>();
                if (existingCity == null)
                {
                    return Ok("Not Found");
                }
                existingCity.EmployeeName = value.EmployeeName;
                existingCity.Mobile = value.Mobile;
                existingCity.Remark = value.Remark;
                existingCity.Email = value.Email;
                existingCity.RoleId = value.RoleId;
                existingCity.ReportsTo = value.ReportsTo;
                _context.Employees.Update(existingCity);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingCity = _context.Employees.Where(x => x.EmployeeId == id).FirstOrDefault<Employees>();
                if (existingCity != null)
                {
                    _context.Employees.Remove(existingCity);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        

    }
}
