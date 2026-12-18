using StudentPortal.DAL;
using StudentPortal.Entities;

namespace StudentPortal.BLL;

public class StudentService
{
    private readonly StudentRepository _repository = new();

    public List<Student> GetStudents(string? search = null) => _repository.GetAll(search);

    public void AddStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.StudentNumber) ||
            string.IsNullOrWhiteSpace(student.FirstName) ||
            string.IsNullOrWhiteSpace(student.LastName) ||
            string.IsNullOrWhiteSpace(student.Course) ||
            string.IsNullOrWhiteSpace(student.YearLevel) ||
            string.IsNullOrWhiteSpace(student.Email))
            throw new ArgumentException("Please complete all student fields.");

        if (!student.Email.Contains('@'))
            throw new ArgumentException("Please enter a valid email address.");

        _repository.Add(student);
    }

    public void DeleteStudent(int id)
    {
        if (id <= 0) throw new ArgumentException("Select a student first.");
        _repository.Delete(id);
    }
}
