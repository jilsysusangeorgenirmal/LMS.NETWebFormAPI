
using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace LMS.NETWebFormAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginsController : ControllerBase
    {
        //Fields
        private readonly ILoginService _loginService;
        private readonly IConfiguration _config;

        //DI
        public LoginsController(ILoginService loginService, IConfiguration config)
        {
            _loginService = loginService;
            _config = config;
        }

        #region 1-Validate Credentials
        [AllowAnonymous]
        [HttpGet("{username}/{password}")] //https://localhost:6777/api/Logins/Sanjay/san@123
        public IActionResult Login(string username, string password)
        {
            //401 --Unautorised
            IActionResult response = Unauthorized();
            TblLogin dbUser = null;

            //Authenticate the user by passing username and password
            dbUser = _loginService.AuthenticateUser(username, password);

            if(dbUser !=null)
            {
                //Generate JWT Token
                var tokenString = GenerateJWTToken(dbUser);
                response=Ok(new{
                    uName = dbUser.UserName,
                    roleId = dbUser.RoleId,
                    token = tokenString
                });
            }
            return response;
        }
        #endregion

        #region 2-Generate JWT Token
        private string GenerateJWTToken(TblLogin dbUser)
        {
            //1-Security key --appSetting
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));

            //Define Algorithm
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            
            //3 JWT Token
            var token = new JwtSecurityToken(_config["Jwt:Issuer"], _config["Jwt:Issuer"], null,
                expires: DateTime.Now.AddMinutes(20), signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);

        }
        #endregion
    }
}
