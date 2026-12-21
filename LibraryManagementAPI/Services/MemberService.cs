
using LibraryManagementAPI.Data;
using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using LibraryManagementAPI.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LibraryManagementAPI.Services
{
    public class MemberService : IMemberService
    {
        private readonly DbConnection _dbConnection;

        public MemberService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        // POST - Add Member
        public Member AddMember(Member member)
        {
            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Members (Name, Email, Phone)
                    VALUES (@Name, @Email, @Phone);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Name", SqlDbType.NVarChar, 100)
                        .Value = member.Name;

                    command.Parameters.Add("@Email", SqlDbType.NVarChar, 100)
                        .Value = member.Email;

                    command.Parameters.Add("@Phone", SqlDbType.NVarChar, 15)
                        .Value = (object?)member.Phone ?? DBNull.Value;

                    member.Id = Convert.ToInt32(command.ExecuteScalar());

                    return member;
                }
            }
        }

        // GET - Search Members + Pagination
        public PagedResult<Member> GetMembers(
            string? search,
            int pageNumber,
            int pageSize)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            PagedResult<Member> result = new PagedResult<Member>
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                // Count matching records
                string countQuery = @"
                    SELECT COUNT(*)
                    FROM Members
                    WHERE (@Search IS NULL
                    OR Name LIKE '%' + @Search + '%')";

                using (SqlCommand countCommand =
                    new SqlCommand(countQuery, connection))
                {
                    countCommand.Parameters.Add(
                        "@Search", SqlDbType.NVarChar, 100).Value =
                        (object?)search ?? DBNull.Value;

                    result.TotalRecords =
                        Convert.ToInt32(countCommand.ExecuteScalar());
                }

                // Get records for current page
                string query = @"
                    SELECT Id, Name, Email, Phone
                    FROM Members
                    WHERE (@Search IS NULL
                    OR Name LIKE '%' + @Search + '%')
                    ORDER BY Id
                    OFFSET @Offset ROWS
                    FETCH NEXT @PageSize ROWS ONLY";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@Search", SqlDbType.NVarChar, 100).Value =
                        (object?)search ?? DBNull.Value;

                    command.Parameters.Add("@Offset", SqlDbType.Int).Value =
                        (pageNumber - 1) * pageSize;

                    command.Parameters.Add("@PageSize", SqlDbType.Int).Value =
                        pageSize;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Items.Add(new Member
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString()!,
                                Email = reader["Email"].ToString()!,
                                Phone = reader["Phone"] == DBNull.Value
                                    ? null
                                    : reader["Phone"].ToString()
                            });
                        }
                    }
                }
            }

            return result;
        }

        // GET - Member By Id
        public Member? GetMemberById(int id)
        {
            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT Id, Name, Email, Phone
                    FROM Members
                    WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Member
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString()!,
                                Email = reader["Email"].ToString()!,
                                Phone = reader["Phone"] == DBNull.Value
                                    ? null
                                    : reader["Phone"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }

        // PUT - Update Member
        public Member? UpdateMember(int id, Member member)
        {
            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE Members
                    SET Name = @Name,
                        Email = @Email,
                        Phone = @Phone
                    WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                    command.Parameters.Add("@Name", SqlDbType.NVarChar, 100)
                        .Value = member.Name;

                    command.Parameters.Add("@Email", SqlDbType.NVarChar, 100)
                        .Value = member.Email;

                    command.Parameters.Add("@Phone", SqlDbType.NVarChar, 15)
                        .Value = (object?)member.Phone ?? DBNull.Value;

                    int rows = command.ExecuteNonQuery();

                    if (rows == 0)
                        return null;

                    member.Id = id;

                    return member;
                }
            }
        }

        // DELETE - Member
        public bool DeleteMember(int id)
        {
            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM Members WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                    int rows = command.ExecuteNonQuery();

                    return rows > 0;
                }
            }
        }
    }
}
