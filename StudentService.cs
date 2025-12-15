using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagement
{
    public class StudentService
    {
        private readonly List<Student> _students = new List<Student>();

        public bool AddStudent(Student student)
        {
            if (_students.Any(s => s.Id == student.Id))
                return false;

            _students.Add(student);
            return true;
        }

        public List<Student> GetAllStudents()
        {
            return _students;
        }

        public Student GetStudentById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public Student GetTopper()
        {
            return _students
                .OrderByDescending(s => s.GetAverageMarks())
                .FirstOrDefault();
        }
    }
}
