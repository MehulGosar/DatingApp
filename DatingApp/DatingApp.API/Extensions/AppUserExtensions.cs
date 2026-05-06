using DatingApp.API.Models.Domain;
using DatingApp.API.Models.DTO;
using DatingApp.API.Services;

namespace DatingApp.API.Extensions
{
    public static class AppUserExtensions
    {
        public static AuthResponseDto ToUserDto(this AppUser user, ITokenService tokenService)
        {
            return new AuthResponseDto
            {
                Id = user.Id,
                UserName = user.UserName,
                UserEmail = user.UserEmail,
                Token = tokenService.CreateToken(user)
            };
        }
    }
}
