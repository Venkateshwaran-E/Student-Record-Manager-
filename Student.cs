using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagement
{
    public class Student
    {
        public int Id { get; }
        public string Name { get; }
        public int Age { get; }
        public string Department { get; }
        public List<int> Marks { get; }

        public Student(int id, string name, int age, string department, List<int> marks)
        {
            Id = id;
            Name = name;
            Age = age;
            Department = department;
            Marks = marks;
        }

        public double GetAverageMarks()
        {
            return Marks.Count == 0 ? 0 : Marks.Average();
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Age: {Age}, Dept: {Department}, Avg Marks: {GetAverageMarks():F2}";
        }
    }
}
