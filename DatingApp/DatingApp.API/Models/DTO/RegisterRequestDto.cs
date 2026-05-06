using System.ComponentModel.DataAnnotations;

namespace DatingApp.API.Models.DTO
{
    public class RegisterRequestDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MinLength(2, ErrorMessage = "The Name should minimum have 2 character.")]
        public required string UserName { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public required string UserEmail { get; set; }

        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
        ErrorMessage = "Password must be at least 8 characters and contain one uppercase, one lowercase, one digit, and one special character.")]
        public required string Password { get; set; }

    }
}
