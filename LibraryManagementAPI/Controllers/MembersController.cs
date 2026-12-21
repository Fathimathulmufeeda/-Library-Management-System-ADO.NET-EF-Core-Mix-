
using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LibraryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        // POST
        [HttpPost]
        public IActionResult AddMember(Member member)
        {
            try
            {
                var result = _memberService.AddMember(member);
                return Ok(result);
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict("This email address is already registered.");
            }
        }

        // GET - Search + Pagination
        [HttpGet]
        public IActionResult GetMembers(
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = _memberService.GetMembers(
                search, pageNumber, pageSize);

            return Ok(result);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetMemberById(int id)
        {
            var result = _memberService.GetMemberById(id);

            if (result == null)
                return NotFound("Member not found.");

            return Ok(result);
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult UpdateMember(int id, Member member)
        {
            try
            {
                var result = _memberService.UpdateMember(id, member);

                if (result == null)
                    return NotFound("Member not found.");

                return Ok(result);
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict("This email address is already registered.");
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteMember(int id)
        {
            try
            {
                bool result = _memberService.DeleteMember(id);

                if (!result)
                    return NotFound("Member not found.");

                return Ok("Member deleted successfully.");
            }
            catch (SqlException)
            {
                return Conflict(
                    "Cannot delete this member because borrowing records exist.");
            }
        }
    }
}
