using DatingApp.API.Models.Domain;

namespace DatingApp.API.Services
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}
