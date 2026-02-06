using Login_Registion.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace Login_Registion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly MyDbContext dbContext;
        private readonly IConfiguration _configuration;
        public UserController(MyDbContext dbContext , IConfiguration configuration)
        {
            this.dbContext = dbContext;
            _configuration = configuration;

        }

        [HttpPost]
        [Route("Registration")]

        public IActionResult Registration(UserDTO userDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(userDTO);
            }


            var objUser = dbContext.Users.FirstOrDefault(x => x.Email == userDTO.Email);

            if (objUser == null)
            {



                dbContext.Users.Add(new User
                {
                    FristName = userDTO.FristName,
                    LastName = userDTO.LastName,
                    Email = userDTO.Email,
                    Password = userDTO.Password,

                   

                });

                dbContext.SaveChanges();
                return Ok("User Succesfully Registration");


            }
            else
            {
                return BadRequest("Email alrady exit ");
            }
        }

        [HttpPost]
        [Route("Login")]

        public IActionResult Login(LoginDTO loginDTO)
        {
            var user = dbContext.Users.FirstOrDefault(x => x.Email == loginDTO.Email && x.Password == loginDTO.Password);

            if (user != null)
            {
                var Claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim("UserId", user.UserId.ToString()),
                    new Claim("Email", user.Email.ToString())
                };
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var token = new   JwtSecurityToken(
                    _configuration["Jwt:Issuer"],
                    _configuration["Jwt:Audience"],
                    Claims,
                    expires: DateTime.Now.AddDays(1),
                    signingCredentials: signIn
                    );

                string tokenValue = new JwtSecurityTokenHandler().WriteToken(token);

                return Ok(new {Token = tokenValue, User=user});
            }
            return NoContent();
        }

        [HttpGet]
        [Route("GetUsers")]

        public IActionResult GetUsers()
        {
            return Ok(dbContext.Users.ToList());
        }

        [HttpGet]
        [Route("GetUserId")]
        [Authorize]

        public IActionResult GetUserId(int id)
        {
           var userid =dbContext.Users.FirstOrDefault(x => x.UserId == id);

            if( userid != null)
            {
                return Ok(userid);
            }
            return NoContent();
        }
    }
}
