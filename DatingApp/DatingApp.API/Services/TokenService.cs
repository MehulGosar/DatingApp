using DatingApp.API.Models.Domain;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace DatingApp.API.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration) { 
            _configuration = configuration; 
        }
        
        public string CreateToken(AppUser user)
        {
            //Create a token for the user
            var tokenKey = _configuration["JWT:Key"];
            if(tokenKey == null) throw new NotImplementedException("Token Key not configured or invalid.");

            if (tokenKey.Length < 64) {
                throw new NotImplementedException("Token Key not configured or invalid.");
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));
            //Create claims for the token
            var claim = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier,  user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.UserEmail),
                new Claim(ClaimTypes.Name, user.UserName)
            };

            //Creating Signed credentials for the token
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);


            ////Method 1: Writing the token using JwtSecurityTokenHandler and return the token string
            //var token = new JwtSecurityToken(
            //    claims: claim,
            //    expires: DateTime.Now.AddDays(7),
            //    signingCredentials: credentials
            //    );

            //return new JwtSecurityTokenHandler().WriteToken(token);



            ////Method 2: SecurityTokenDescriptor 
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claim),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = credentials,
                Issuer = _configuration["JWT:Issuer"],
                Audience = _configuration["JWT:Audience"]
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
