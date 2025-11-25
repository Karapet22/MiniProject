
using System;

class Student
{
    public string Name{get; set;}
    public int Age{get; set;}
    public int Grade{get;set;}

    public void PrintInfo()
    {
        Console.WriteLine($"Name: {Name}, \nAge: {Age}, \nGrade: {Grade}");
    }
}

class Program
{
    static List<Student> students = new List<Student>();
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- Student Management System ---");
            Console.WriteLine("1. Add student");
            Console.WriteLine("2. Show all students");
            Console.WriteLine("3. Best student");
            Console.WriteLine("4. Search by name");
            Console.WriteLine("5. Average grade");
            Console.WriteLine("6. Exit");

            Console.Write("Choose: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: AddStudents();
                    break;
                case 2: ShowStudents();
                    break;
                case 3: BestStudent();
                    break;
                case 4: SearchStudent();
                    break;
                case 5: AverageGrade();
                    break;
                case 6: return;
            
                    default:
                    Console.WriteLine("invalid Input");
                    break;
            }

        }   
    }

    static void AddStudents()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();
        Console.Write("Age: ");
        int age = int.Parse(Console.ReadLine());
        Console.Write("Grade: ");
        int grade = int.Parse(Console.ReadLine());

        students.Add(new Student{Name = name, Age = age, Grade = grade});

        Console.WriteLine("Student Added: ");
    }
    static void ShowStudents()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No Students: ");
            return ;
        }
        foreach (var i in students)
        {
            i.PrintInfo();
        }
    }
    static void BestStudent()
    {
        if(students.Count == 0)
        {
            Console.WriteLine("No Students: ");
            return;
        }

        Student best = students[0];
        foreach(var i in students)
        {
            if(i.Grade > best.Grade)
            {
                best = i;
            }
        }
        Console.WriteLine("Best Student");
        best.PrintInfo();
    }
    static void SearchStudent()
    {
        Console.WriteLine("Enter Name to search: ");
        string name = Console.ReadLine();

        foreach(var i in students)
        {
            if(i.Name.ToLower() == name.ToLower())
            {
                i.PrintInfo();
                return;
            }
        }
        Console.WriteLine("student not found");
    }
    static void AverageGrade()
    {
        if(students.Count == 0)
        {
            Console.WriteLine("No Student: ");
            return;
        }
        int sum = 0;

        foreach(var i in students)
        {
            sum += i.Grade;
        }
        Console.WriteLine("Average grade: " + (sum / students.Count));
    }
}