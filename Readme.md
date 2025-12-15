# Student Record Manager


 Features
- Add Student: Add new student records with validation for duplicate IDs
- View All Students: Display all student records in a readable format
- Search by ID: Find and display a specific student using their ID
- Calculate Average: Automatically calculate average marks for each student
- View Topper: Identify and display the student with the highest average marks
- Error Handling: Graceful handling of invalid inputs without application crashes

 Student Model
Each student record contains:
- Id (integer) - Unique identifier
- Name (string) - Student's full name
- Age (integer) - Student's age
- Department (string) - Academic department
- Marks (list of integers) - List of marks/grades

Technology Stack
- Language: C# (.NET 8.0)
- Application Type: Console Application
- Data Storage: In-memory (List<Student>)

Project Structure
```
StudentManagement/
├── Program.cs              # Main application with menu and user interactions
├── Student.cs              # Student model with properties and methods
├── StudentService.cs       # Business logic for student operations
├── StudentManagement.csproj # Project configuration file
└── README.md              # This file
```

Prerequisites
- .NET 8.0 SDK or higher
- Any text editor or IDE (Visual Studio, VS Code, Rider)

 Installation & Setup

 Step 1: Install .NET SDK
Download and install .NET 8.0 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0

Verify installation:
```bash
dotnet --version
```

Step 2: Create Project
```bash
mkdir StudentManagement
cd StudentManagement
dotnet new console
```

Step 3: Add Files
Copy the following files into the project directory:
- `Student.cs`
- `StudentService.cs`
- `Program.cs`

 Step 4: Update Project File
Replace the content of `StudentManagement.csproj` with:
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

How to Run

 Method 1: Using Command Line
```bash
cd StudentManagement
dotnet run
```

 Method 2: Using Visual Studio
1. Open `StudentManagement.csproj`
2. Press F5 or click "Run"

 Method 3: Build and Run Executable
```bash
dotnet build
dotnet run
```

 Usage Instructions

 Main Menu
```
--- Student Management System ---
1. Add Student
2. View All Students
3. Search Student by ID
4. View Topper
5. Exit
Choose an option:
```

 Sample Operations

 1. Adding a Student
```
Choose an option: 1
Enter ID: 101
Enter Name: John Doe
Enter Age: 20
Enter Department: Computer Science
Enter marks (comma-separated): 85,90,88,92
Student added successfully.
```

 2. Viewing All Students
```
Choose an option: 2

ID: 101, Name: John Doe, Age: 20, Dept: Computer Science, Avg Marks: 88.75
ID: 102, Name: Jane Smith, Age: 21, Dept: Electrical Engineering, Avg Marks: 82.50
ID: 103, Name: Bob Johnson, Age: 19, Dept: Mechanical, Avg Marks: 91.00
```

3. Searching by ID
```
Choose an option: 3
Enter Student ID: 101

ID: 101, Name: John Doe, Age: 20, Dept: Computer Science, Avg Marks: 88.75
```

 4. Viewing Topper
```
Choose an option: 4

Topper: ID: 103, Name: Bob Johnson, Age: 19, Dept: Mechanical, Avg Marks: 91.00
```

 Sample Input/Output

 Complete Session Example
```
--- Student Management System ---
1. Add Student
2. View All Students
3. Search Student by ID
4. View Topper
5. Exit
Choose an option: 1

Enter ID: 1
Enter Name: Alice Johnson
Enter Age: 20
Enter Department: CS
Enter marks (comma-separated): 85,90,88
Student added successfully.

--- Student Management System ---
1. Add Student
2. View All Students
3. Search Student by ID
4. View Topper
5. Exit
Choose an option: 1

Enter ID: 2
Enter Name: Bob Smith
Enter Age: 21
Enter Department: EE
Enter marks (comma-separated): 75,80,82
Student added successfully.

--- Student Management System ---
1. Add Student
2. View All Students
3. Search Student by ID
4. View Topper
5. Exit
Choose an option: 2

ID: 1, Name: Alice Johnson, Age: 20, Dept: CS, Avg Marks: 87.67
ID: 2, Name: Bob Smith, Age: 21, Dept: EE, Avg Marks: 79.00

--- Student Management System ---
1. Add Student
2. View All Students
3. Search Student by ID
4. View Topper
5. Exit
Choose an option: 4

Topper: ID: 1, Name: Alice Johnson, Age: 20, Dept: CS, Avg Marks: 87.67

--- Student Management System ---
1. Add Student
2. View All Students
3. Search Student by ID
4. View Topper
5. Exit
Choose an option: 5
```

 Error Handling

 Invalid Input Examples

Empty Name:
```
Enter Name: 
Error: Name cannot be empty.
```

**Negative Age:**
```
Enter Age: -5
Error: Age must be positive.
```

Invalid Marks:
```
Enter marks (comma-separated): 85,abc,90
Error: Input string was not in a correct format.
```

**Duplicate Student ID:**
```
Enter ID: 101
...
Student ID already exists.
```

Non-existent Student Search:
```
Enter Student ID: 999
Student not found.
```


 


