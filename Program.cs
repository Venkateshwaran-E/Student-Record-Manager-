using System;
using System.Collections.Generic;
using StudentManagement;

class Program
{
    static void Main()
    {
        var service = new StudentService();

        while (true)
        {
            Console.WriteLine("\n--- Student Management System ---");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. Search Student by ID");
            Console.WriteLine("4. View Topper");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    AddStudent(service);
                    break;
                case 2:
                    ViewAll(service);
                    break;
                case 3:
                    SearchStudent(service);
                    break;
                case 4:
                    ShowTopper(service);
                    break;
                case 5:
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void AddStudent(StudentService service)
    {
        try
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Name cannot be empty.");

            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine());
            if (age <= 0)
                throw new Exception("Age must be positive.");

            Console.Write("Enter Department: ");
            string dept = Console.ReadLine();

            Console.Write("Enter marks (comma-separated): ");
            string[] marksInput = Console.ReadLine().Split(',');
            var marks = new List<int>();

            foreach (var m in marksInput)
            {
                int mark = int.Parse(m.Trim());
                if (mark < 0)
                    throw new Exception("Marks cannot be negative.");
                marks.Add(mark);
            }

            var student = new Student(id, name, age, dept, marks);
            if (!service.AddStudent(student))
                Console.WriteLine("Student ID already exists.");
            else
                Console.WriteLine("Student added successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ViewAll(StudentService service)
    {
        var students = service.GetAllStudents();
        if (students.Count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }

        foreach (var student in students)
            Console.WriteLine(student);
    }

    static void SearchStudent(StudentService service)
    {
        Console.Write("Enter Student ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var student = service.GetStudentById(id);
        if (student == null)
            Console.WriteLine("Student not found.");
        else
            Console.WriteLine(student);
    }

    static void ShowTopper(StudentService service)
    {
        var topper = service.GetTopper();
        if (topper == null)
            Console.WriteLine("No students available.");
        else
            Console.WriteLine($"Topper: {topper}");
    }
}
