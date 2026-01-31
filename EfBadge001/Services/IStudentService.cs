using EfBadge001.Models;

namespace EfBadge001.Services
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAll();
        Student GetById(int id);
        Student Add(Student student);
        Student Update(Student student);
        Student Delete(int id);

    }
}
