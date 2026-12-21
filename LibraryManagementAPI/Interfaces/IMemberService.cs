
using LibraryManagementAPI.Models;
using LibraryManagementAPI.DTOs;

namespace LibraryManagementAPI.Interfaces
{
    public interface IMemberService
    {
        Member AddMember(Member member);

        PagedResult<Member> GetMembers(
            string? search,
            int pageNumber,
            int pageSize);

        Member? GetMemberById(int id);

        Member? UpdateMember(int id, Member member);

        bool DeleteMember(int id);
    }
}
