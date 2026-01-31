using EfBadge001.Data;
using EfBadge001.Models;

namespace EfBadge001.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _context;

        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Student> GetAll()
        {
            return _context.Students.ToList();
        }
        public Student GetById(int id)
        {
            return _context.Students.Find(id);
        }
        public Student Add(Student student)
        {

            _context.Students.Add(student);
            _context.SaveChanges();
            return student;
        }
        public Student Update(Student student)
        {

            _context.Students.Update(student);
            _context.SaveChanges();
            return student;
        }
        public Student Delete(int id)
        {
            var stud = _context.Students.Find(id);
            if (stud == null)
                return null;
            _context.Students.Remove(stud);
            _context.SaveChanges();
            return stud;
        }
    }
}