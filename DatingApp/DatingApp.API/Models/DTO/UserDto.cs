namespace DatingApp.API.Models.DTO
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public required string UserName { get; set; }
        public required string UserEmail { get; set; }
        public string? ImageUrl { get; set; }
    }
}
