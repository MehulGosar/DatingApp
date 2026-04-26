using DatingApp.API.Data;
using DatingApp.API.Models.Domain;
using DatingApp.API.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace DatingApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly AppDbContext appDbContext;

        public MembersController(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<ActionResult<List<MemberDto>>> GetAllMembers()
        {
            var membersDM = await appDbContext.Users.ToListAsync();
            
            ////If one add's this, then be ready to handle the NotFound condition in the front end. 
            //if(!membersDM.Any())
            //{
            //    return NotFound();
            //}

            List<MemberDto> MembersList = new List<MemberDto>();

            foreach (var member in membersDM)
            {
                MemberDto memberDto = new MemberDto()
                {
                    Id = member.Id,
                    UserName = member.UserName,
                    UserEmail = member.UserEmail
                };
                MembersList.Add(memberDto);
            };

            return Ok(MembersList);
        }


        [HttpGet]
        [Route("{Id:Guid}")]
        public async Task<ActionResult<MemberDto>> GetMember([FromRoute] Guid Id)
        {
            var memberDM = await appDbContext.Users.FirstOrDefaultAsync(x => x.Id == Id);
            if (memberDM == null)
            {
                return NotFound();
            }
            MemberDto memberDto = new MemberDto()
            {
                Id = memberDM.Id,
                UserName = memberDM.UserName,
                UserEmail = memberDM.UserEmail
            };
            return Ok(memberDto);
        }
    }
}
