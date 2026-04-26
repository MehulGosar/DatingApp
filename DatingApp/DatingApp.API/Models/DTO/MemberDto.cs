namespace DatingApp.API.Models.DTO
{
    public class MemberDto
    {
        public Guid Id { get; set; }
        public required string UserName { get; set; }
        public required string UserEmail { get; set; }
    }
}
