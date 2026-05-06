using DatingApp.API.Data;
using DatingApp.API.Extensions;
using DatingApp.API.Models.Domain;
using DatingApp.API.Models.DTO;
using DatingApp.API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace DatingApp.API.Controllers
{
    public class AccountsController : BaseApiController
    {
        private readonly AppDbContext appDbContext;
        private readonly ITokenService tokenService;

        public AccountsController(AppDbContext appDbContext, ITokenService tokenService)
        {
            this.appDbContext = appDbContext;
            this.tokenService = tokenService;
        }

        [HttpPost("Register")]

        //public async Task<ActionResult<RegisterResponseDto>> Register([FromBody] RegisterRequestDto addUserDto) //Commenting this out and using UserDto instead of RegisterResponseDto because they have the same properties and I want to avoid redundancy.
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequestDto addUserDto)
        {
            if (await EmailExists(addUserDto.UserEmail))
            {
                return BadRequest("Email is already in use.");
            }

            using var hmac512 = new HMACSHA512();

            var user = new AppUser
            {
                Id = Guid.NewGuid(),
                UserName = addUserDto.UserName,
                UserEmail = addUserDto.UserEmail,
                PasswordHash =hmac512.ComputeHash(Encoding.UTF8.GetBytes(addUserDto.Password)),
                PasswordSalt = hmac512.Key
            };

            appDbContext.Add(user);
            await appDbContext.SaveChangesAsync();

            AuthResponseDto userDto = new AuthResponseDto
            {
                Id = user.Id,
                UserName = user.UserName,
                UserEmail = user.UserEmail,
                Token = tokenService.CreateToken(user)
            };
            //return Ok(userDto);

            return Ok(user.ToUserDto(tokenService));
        }

        private async Task<bool> EmailExists(string email) {
            
                return await appDbContext.Users.AnyAsync(u => u.UserEmail.ToLower() == email.ToLower());
            
        }

        [HttpPost("Login")]
        //public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto loginRequestDto)//Commenting this out and using UserDto instead of LoginResponseDto because they have the same properties and I want to avoid redundancy.
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            var user = await appDbContext.Users.SingleOrDefaultAsync(u => u.UserEmail.ToLower() == loginRequestDto.UserEmail.ToLower());
            if (user == null)
            {
                return Unauthorized("Invalid email or password.");
            }
            using var hmac512 = new HMACSHA512(user.PasswordSalt);
            var computedHash = hmac512.ComputeHash(Encoding.UTF8.GetBytes(loginRequestDto.Password));

            for(var i = 0; i < computedHash.Length; i++) {
                if (computedHash[i] != user.PasswordHash[i])
                {
                    return Unauthorized("Invalid email or password.");
                }
            }

            //AuthResponseDto loginResponseDto = new AuthResponseDto
            //{
            //    Id = user.Id,
            //    UserName = user.UserName,
            //    UserEmail = user.UserEmail,
            //    Token = tokenService.CreateToken(user)
            //};
            //return Ok(loginResponseDto);

            return Ok(user.ToUserDto(tokenService));
        }
    }


}
