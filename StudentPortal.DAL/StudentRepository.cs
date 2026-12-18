using Microsoft.Data.SqlClient;
using StudentPortal.Entities;

namespace StudentPortal.DAL;

public class StudentRepository
{
    public List<Student> GetAll(string? search = null)
    {
        const string sql = @"
            SELECT StudentId, StudentNumber, FirstName, LastName, Course, YearLevel, Email
            FROM dbo.Students
            WHERE (@Search = '' OR StudentNumber LIKE @LikeSearch
                   OR FirstName LIKE @LikeSearch OR LastName LIKE @LikeSearch
                   OR Course LIKE @LikeSearch)
            ORDER BY LastName, FirstName;";
        var students = new List<Student>();
        using var connection = DbConnectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        string term = search?.Trim() ?? "";
        command.Parameters.AddWithValue("@Search", term);
        command.Parameters.AddWithValue("@LikeSearch", "%" + term + "%");
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            students.Add(new Student
            {
                StudentId = reader.GetInt32(0),
                StudentNumber = reader.GetString(1),
                FirstName = reader.GetString(2),
                LastName = reader.GetString(3),
                Course = reader.GetString(4),
                YearLevel = reader.GetString(5),
                Email = reader.GetString(6)
            });
        }
        return students;
    }

    public void Add(Student student)
    {
        const string sql = @"INSERT INTO dbo.Students
            (StudentNumber, FirstName, LastName, Course, YearLevel, Email)
            VALUES (@StudentNumber, @FirstName, @LastName, @Course, @YearLevel, @Email)";
        using var connection = DbConnectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@StudentNumber", student.StudentNumber);
        command.Parameters.AddWithValue("@FirstName", student.FirstName);
        command.Parameters.AddWithValue("@LastName", student.LastName);
        command.Parameters.AddWithValue("@Course", student.Course);
        command.Parameters.AddWithValue("@YearLevel", student.YearLevel);
        command.Parameters.AddWithValue("@Email", student.Email);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(int studentId)
    {
        using var connection = DbConnectionFactory.CreateConnection();
        using var command = new SqlCommand("DELETE FROM dbo.Students WHERE StudentId = @Id", connection);
        command.Parameters.AddWithValue("@Id", studentId);
        connection.Open();
        command.ExecuteNonQuery();
    }
}
