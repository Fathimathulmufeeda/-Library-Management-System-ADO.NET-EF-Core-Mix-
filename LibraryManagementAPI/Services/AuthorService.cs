
using LibraryManagementAPI.Data;
using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LibraryManagementAPI.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly DbConnection _dbConnection;

        public AuthorService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        // POST - Add Author
        public Author AddAuthor(Author author)
        {
            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                string query = @"INSERT INTO Authors (Name)
                                 VALUES (@Name);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Name", SqlDbType.NVarChar, 100)
                        .Value = author.Name;

                    author.Id = Convert.ToInt32(command.ExecuteScalar());

                    return author;
                }
            }
        }

        // GET - All Authors
        public List<Author> GetAuthors()
        {
            List<Author> authors = new List<Author>();

            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                string query = "SELECT Id, Name FROM Authors";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        authors.Add(new Author
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }

            return authors;
        }

        // GET - Author By Id
        public Author GetAuthorById(int id)
        {
            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                string query = "SELECT Id, Name FROM Authors WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Author
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }

        // PUT - Update Author
        public Author UpdateAuthor(int id, Author author)
        {
            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                string query = @"UPDATE Authors
                                 SET Name = @Name
                                 WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                    command.Parameters.Add("@Name", SqlDbType.NVarChar, 100)
                        .Value = author.Name;

                    int rows = command.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        return null;
                    }

                    author.Id = id;
                    return author;
                }
            }
        }

        // DELETE - Author
        public bool DeleteAuthor(int id)
        {
            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM Authors WHERE Id = @Id";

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
