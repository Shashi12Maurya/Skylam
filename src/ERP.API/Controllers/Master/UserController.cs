using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly IConfiguration _configuration;
        public UserController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
        }

        // GET api/values
        [HttpGet]
        public IQueryable<UserDetails> Get()
        {
            return _context.UserDetails.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.UserDetails.Where(x => x.UserId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetUserList")]
        public IActionResult GetUserList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewUserDetails.OrderBy(x => x.UserName));
                else
                    return Ok(_context.ViewUserDetails
                        .Where(x => x.UserName.Contains(search) || x.DepartmentName.Contains(search) || x.LoginName.Contains(search) || x.Address.Contains(search) || x.Email.Contains(search) || x.PhoneNo.Contains(search) || x.MobileNo.Contains(search))
                        .OrderByDescending(x => x.DepartmentName));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetNewUserId")]
        public IActionResult GetNewUserId()
        {
            try
            {
                long UserId = 0;
                var lastUser = _context.UserDetails.OrderBy(x => x.UserId).LastOrDefault();
                UserId = (lastUser == null ? 0 : lastUser.UserId) + 1;
                return Ok(UserId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingUser = _context.UserDetails.Where(x => x.LoginName == value).FirstOrDefault<UserDetails>();
                if (existingUser != null)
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
        public IActionResult Post([FromBody] UserDetails value)
        {
            try
            {
                int UserId = 0;
                UserDetails _oUserDetails = new UserDetails();
                _oUserDetails = _context.UserDetails.OrderBy(x => x.UserId).LastOrDefault();
                UserId = (_oUserDetails == null ? 0 : _oUserDetails.UserId) + 1;
                value.UserId = UserId;

                long UserBranchID;
                UserBranch _oUserBranch = new UserBranch();
                _oUserBranch = _context.UserBranch.OrderBy(x => x.UserBranchID).LastOrDefault();
                UserBranchID = (_oUserBranch == null ? 0 : _oUserBranch.UserBranchID) + 1;
                foreach (var onerow in value.UserBranch)
                {
                    onerow.UserBranchID = UserBranchID;
                    onerow.UserId = UserId;
                    UserBranchID++;
                }
                _context.UserDetails.Add(value);
                if (value.SameAsUserId > 0)
                {
                    long id = 0;
                    var UserRightsrecord = _context.UserRights.OrderBy(x => x.UserRightsId).LastOrDefault();
                    id = (UserRightsrecord == null ? 0 : UserRightsrecord.UserRightsId) + 1;

                    var record = _context.UserRights.Where(x => x.UserId == value.SameAsUserId).ToList();

                    foreach (var recordM in record.ToList())
                    {
                        recordM.UserRightsId = id;
                        recordM.UserId = UserId;
                        _context.UserRights.Add(recordM);
                        id++;
                    }
                }
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        public IActionResult Put([FromBody] UserDetails value)
        {
            try
            {
                var existingUser = _context.UserDetails.Where(x => x.UserId == value.UserId).Include(x => x.UserBranch).SingleOrDefault(); ;
                if (existingUser == null)
                {
                    return Ok("Not Found");
                }
                existingUser.UserName = value.UserName;
                existingUser.LoginName = value.LoginName;
                existingUser.Password = value.Password;
                existingUser.ConfirmPassword = value.ConfirmPassword;
                existingUser.Address = value.Address;
                existingUser.Email = value.Email;
                existingUser.PhoneNo = value.PhoneNo;
                existingUser.MobileNo = value.MobileNo;
                existingUser.DepartmentId = value.DepartmentId;
                existingUser.DepartmentHead = value.DepartmentHead;
                existingUser.UserTypeId = value.UserTypeId;
                existingUser.IsActive = value.IsActive;
                foreach (var ExistingUserBranch in existingUser.UserBranch.ToList())
                {
                    existingUser.UserBranch.Remove(ExistingUserBranch);
                }
                if (value.UserBranch != null)
                {
                    long UserBranchID;
                    UserBranch _oUserBranch = new UserBranch();
                    _oUserBranch = _context.UserBranch.OrderBy(x => x.UserBranchID).LastOrDefault();
                    UserBranchID = (_oUserBranch == null ? 0 : _oUserBranch.UserBranchID) + 1;
                    foreach (UserBranch userBranch in value.UserBranch)
                    {
                        UserBranch _oBranch = new UserBranch();
                        _oBranch.UserBranchID = UserBranchID;
                        _oBranch.BranchID = userBranch.BranchID;
                        _oBranch.UserId = userBranch.UserId;
                        _oBranch.EntryDate = userBranch.EntryDate;
                        existingUser.UserBranch.Add(_oBranch);
                        UserBranchID++;
                    }
                }
                _context.UserDetails.Update(existingUser);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingUser = _context.UserDetails.Where(x => x.UserId == id).Include(x => x.UserBranch).SingleOrDefault();
                if (existingUser != null)
                {
                    _context.UserDetails.Remove(existingUser);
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
        [Route("GetUserTypeList")]
        public IActionResult GetUserTypeList()
        {
            try
            {
                object usertype;
                usertype = _context.UserType
                                        .OrderBy(c => c.DisplayOrder)
                                        .Select(x => new { Id = x.UserTypeId, Value = x.UserTypeName }).ToList();
                return Ok(usertype);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [Route("GetUserDetails/{userid}")]
        public IActionResult GetUserDetails(int userid)
        {
            try
            {
                var result = _context.ViewUserDetails.Where(x => x.UserId == userid).FirstOrDefault();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetCheckPassword/{userid}")]
        public IActionResult GetCheckPassword(int userid)
        {
            try
            {
                var record = _context.UserDetails.Where(x => x.UserId == userid).FirstOrDefault<UserDetails>();
                return Ok(record.Password);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("ChangePassword")]
        public IActionResult ChangePassword([FromBody] UserDetails value)
        {
            try
            {
                var existingUser = _context.UserDetails.Where(x => x.UserId == value.UserId).FirstOrDefault<UserDetails>();
                if (existingUser == null)
                {
                    return Ok("Not Found");
                }
                existingUser.Password = value.Password;
                existingUser.ConfirmPassword = value.ConfirmPassword;
                _context.UserDetails.Update(existingUser);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [Route("GetUserBranchDetails/{userid}")]
        public IActionResult GetUserBranchDetails(int userid)
        {
            try
            {
                List<UserBranch> result = new List<UserBranch>();
                result = _context.UserBranch.Where(x => x.UserId == userid).OrderBy(x => x.BranchID).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        private string CreateToken(UserDetails user)
        {
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim("UserID", user.UserId.ToString()),
                new Claim("UserFirstName", user.UserName)
            };

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8
                .GetBytes(_configuration.GetSection("AppSettings:Token").Value));

            SigningCredentials creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials = creds
            };

            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        [Route("Login")]
        [HttpPost]
        public ActionResult Login([FromBody] UserDetails _USR)
        {
            UserDetails oUserDetails = new UserDetails();
            oUserDetails = _context.UserDetails.Where(x => x.LoginName == _USR.LoginName && x.Password == _USR.Password).FirstOrDefault();
            if (oUserDetails == null)
            {
                return Ok(new { statuscode = 401, message = "Invalid User" });
            }
            else
            {
                if (oUserDetails.IsActive == 0)
                {
                    return Ok(new { statuscode = 401, message = "User id is disabled , please contcat your admin." });
                }

                int loginKeyId = 0;
                var lastLoginLogDeatils = _context.LoginLogDetails.OrderBy(x => x.LoginKeyId).LastOrDefault();
                loginKeyId = (lastLoginLogDeatils == null ? 0 : lastLoginLogDeatils.LoginKeyId) + 1;
                LoginLogDetails _oLoginLogDetails = new LoginLogDetails();
                _oLoginLogDetails.UserId = oUserDetails.UserId;
                _oLoginLogDetails.LoginDate = DateTime.Now;
                _oLoginLogDetails.LogOutDate = DateTime.Now;
                _oLoginLogDetails.LogOutStatus = 0;
                _oLoginLogDetails.LoginKeyId = loginKeyId;
                _context.LoginLogDetails.Add(_oLoginLogDetails);
                _context.SaveChanges();

                string auth = CreateToken(oUserDetails);
                oUserDetails.Password = "";
                oUserDetails.ConfirmPassword = "";

                // action of user allowedit, allowdel etc
                ViewUserDetails oViewUserDetails = new ViewUserDetails();
                oViewUserDetails = _context.ViewUserDetails.Where(x => x.UserId == oUserDetails.UserId).FirstOrDefault();
                if (oViewUserDetails != null)
                {
                    oViewUserDetails.Password = "";
                    oViewUserDetails.ConfirmPassword = "";
                }
                int RequireIPValidation = _context.TblUserIPSettings
                   .Where(u => u.UserId == oUserDetails.UserId)
                   .Select(u => (int?)u.RequireIPValidation) // Convert to nullable int
                   .FirstOrDefault() ?? 0; // Default to 0 if null

                return Ok(new { statuscode = 200, message = "Success", auth, oUserDetails, oViewUserDetails, RequireIPValidation });
            }
        }

        [HttpPut]
        [Route("Logout")]
        public IActionResult Logout([FromBody] LoginLogDetails value)
        {
            try
            {
                var FirstLoginLogDeatils = _context.LoginLogDetails.Where(x => x.UserId == value.UserId).OrderBy(x => x.LoginKeyId).LastOrDefault();
                if (FirstLoginLogDeatils == null)
                {
                    return Ok("Not Found");
                }
                FirstLoginLogDeatils.LogOutDate = value.LogOutDate;
                FirstLoginLogDeatils.LogOutStatus = value.LogOutStatus;
                _context.LoginLogDetails.Update(FirstLoginLogDeatils);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetUserLoginLogList/{UserId}")]
        public IActionResult GetUserLoginLogList(int UserId)
        {
            try
            {

                var UserLoginLogTypeIdList = _context.ViewLoginLogDetails.OrderBy(x => x.LoginKeyId).LastOrDefault();
                object LoginUserDetails;
                if (UserLoginLogTypeIdList.UserTypeId == 1)
                {
                    LoginUserDetails = _context.ViewLoginLogDetails
                                                 .OrderByDescending(c => c.LoginDate);
                    return Ok(LoginUserDetails);
                }
                else
                {
                    LoginUserDetails = _context.ViewLoginLogDetails.Where(x => x.UserId == UserId).OrderBy(x => x.LoginKeyId).ToList();
                    return Ok(LoginUserDetails);


                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetUser")]
        public IActionResult GetUser()
        {
            try
            {
                object userList;
                userList = _context.UserDetails.OrderBy(x => x.UserName)
                                         .Select(x => new { Id = x.UserId, Value = x.UserName }).ToList();
                return Ok(userList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        //pragya
        [Route("GetId")]
        public IActionResult GetId(string name, string psd)
        {
            try
            {
                var record = _context.UserDetails.Where(x => x.LoginName == name && x.Password == psd).FirstOrDefault();
                if (record != null)
                {
                    return Ok(record.UserId);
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
    }
}
