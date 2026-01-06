using FCILibararyManagementSystemReactApp.Server.Dtos.Member;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FCILibararyManagementSystemReactApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateMember([FromBody] CreateMemberDto member)
        {

            // Check model validation
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .Select(ms => new {
                        Field = ms.Key,
                        Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    });

                return BadRequest(new { Message = "Validation failed!.", Errors = errors });
            }

            // Insert into database
            await _memberService.CreateMemberAsync(member);

            return Ok(new { Message = "Member created successfully" });
        }

        [HttpGet]
        [Route("CheckMemberUserNameUniqueForCreate")]
        public async Task<ActionResult<bool>> CheckMemberUserNameUniqueForCreate([FromQuery] string adminToken, [FromQuery] string member_username)
        {
            if (await _memberService.CheckMemberUserNameUniqueForCreate(adminToken, member_username))
                return Ok(true);
            return BadRequest(false);
        }

        [HttpGet]
        [Route("CheckMemberUserNameUniqueForUpdate/{memberId}")]
        public async Task<ActionResult<bool>> CheckMemberUserNameUniqueForUpdate([FromRoute] string memberId, [FromQuery] string adminToken, [FromQuery] string member_username)
        {
            return Ok(await _memberService.CheckMemberUserNameUniqueForUpdate(adminToken, memberId, member_username));
        }

        [HttpGet]
        [Route("CheckMemberEmailUniqueForCreate")]
        public async Task<ActionResult<bool>> CheckMemberEmailUniqueForCreate([FromQuery] string adminToken, [FromQuery] string email)
        {
            if (await _memberService.CheckMemberEmailUniqueForCreate(adminToken, email))
                return Ok(true);
            return BadRequest(false);
        }

        [HttpGet]
        [Route("CheckMemberEmailUniqueForUpdate/{memberId}")]
        public async Task<ActionResult<bool>> CheckMemberEmailUniqueForUpdate([FromRoute] string memberId, [FromQuery] string adminToken, [FromQuery] string email)
        {
            return Ok(await _memberService.CheckMemberEmailUniqueForUpdate(adminToken, memberId, email));
        }

        [HttpGet]
        [Route("members")]
        public async Task<ActionResult<IEnumerable<GetMemberDto>>> GetAll([FromQuery] string adminToken)
        {
            return Ok(await _memberService.GetAllMembersAsync(adminToken));
        }

        // Route -> Getting the count of all members
        [HttpGet]
        [Route("members/count")]
        public async Task<ActionResult<int>> GetMembersCount([FromQuery] string adminToken)
        {
            return Ok(await _memberService.GetNumberOfMembersAsync(adminToken));
        }

        [HttpGet]
        [Route("members/email")]
        public async Task<ActionResult<IEnumerable<GetMemberDto>>> SearchOverAllMembersUsingEmailAsync([FromQuery] string adminToken, [FromQuery] string? email)
        {
            return Ok(await _memberService.SearchOverAllMembersUsingMemberEmailAsync(adminToken, email) );
        }

        [HttpGet]
        [Route("members/{id}")]
        public async Task<ActionResult<GetMemberDto>?> GetMemberDetailsByIdAsync([FromQuery] string adminToken, string id)
        {
            return Ok(await _memberService.GetMemberByIdAsync(adminToken, id));
        }

        [HttpPut]
        [Route("delete/{id}")]
        public async Task<ActionResult> DeleteMember([FromQuery] string adminToken, [FromRoute] string id)
        {

            string deletionMessage = await _memberService.DeleteMemberAsync(adminToken, id);

            if (deletionMessage == string.Empty)
                return BadRequest(new
                {
                    Message = "Unable to delete the member. You may try again after refreshing the page.",
                    StatusCode = StatusCodes.Status409Conflict
                });

            else if (deletionMessage.Equals("Member has been successfully deleted."))
                return Ok(new
                {
                    Message = "Member has been successfully deleted.",
                    StatusCode = StatusCodes.Status204NoContent
                });

            return Ok(new
            {
                Message = "Member has been successfully deleted.",
                StatusCode = StatusCodes.Status204NoContent
            });

        }

        [HttpPut]
        [Route("update/{id}")]
        public async Task<ActionResult> UpdateMember(UpdateMemberDto updatedMember)
        {

            string updateMessage = await _memberService.EditMemberAsync(updatedMember);

            if (updateMessage == string.Empty)
                return BadRequest(new
                {
                    Message = "Unable to update the member. You may try again after refreshing the page.",
                    StatusCode = StatusCodes.Status409Conflict
                });

            else if (updateMessage.Equals("Member has been successfully updated."))
                return Ok(new
                {
                    Message = "Member has been successfully updated.",
                    StatusCode = StatusCodes.Status204NoContent
                });

            return Ok(new
            {
                Message = "Member has been successfully updated.",
                StatusCode = StatusCodes.Status204NoContent
            });

        }
    }
}
