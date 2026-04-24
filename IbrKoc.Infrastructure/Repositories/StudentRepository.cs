using IbrKoc.Domain;
using Dapper;

namespace IbrKoc.Infrastructure.Repositories
{
    public class StudentRepository : Repository
    {
        public StudentRepository() : base()
        {
        }
        public IEnumerable<Student> GetAll()
        {
            using var connection = CreateConnection();
            string sql = @"
                SELECT
                    Id, FirstName, LastName
                FROM IbrKocTable;
            ";
            return connection.Query<Student>(sql).ToList();
        }
        public void Add(Student student)
        {
            using var connection = CreateConnection();
            string sql = @"INSERT INTO IbrKocTable (FirstName, LastName) VALUES
                (@FirstName, @LastName);";
            connection.Execute(sql, new
            {
                FirstName = student.FirstName,
                LastName = student.LastName
            });
        }
        public void Remove(int id)
        {
            using var connection = CreateConnection();

            string sql = "DELETE FROM IbrKocTable WHERE Id = @Id";

            connection.Execute(sql, new { Id = id });
        }
    }
}