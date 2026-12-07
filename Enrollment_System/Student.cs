using System;

namespace Enrollment_System;

public class Student
{
    public string Name;
    public int ID;
    public string Program;
    public string IsScholar; // maybe we can omit this

    public string[] EnrolledCourses;
    public string CurrentTerm;
    public string CompletedTerms;

    public Student(string name, int id, string program, string scholarStatus)
    {
        Name = name;
        ID = id;
        Program = program;
        IsScholar = scholarStatus;
    }
}


// class Program
// {
//     public static void Main(string[] args)
//     {
//         List<Student> students = new List<Student>();

//         students.Add(new Student(Inputs.AskName(), Inputs.AskID(), Inputs.AskProgram(), Inputs.AskScholarshipStatus()));

//         foreach (Student s in students)
//         {
//             Console.WriteLine($"{s.ID} - {s.Name} - {s.Program} - {s.IsScholar}");
//         }
//     }
// }

class Inputs
{
    // ask for student name 
    public static string AskName()
    {
        Console.Write("Enter Student Name: ");
        return Console.ReadLine();
    }

    public static int AskID()
    {
        Console.Write("Enter Student ID: ");
        return int.Parse(Console.ReadLine());
    }

    public static string AskProgram()
    {
        Console.Write("Enter Student Program: ");
        return Console.ReadLine();
    }

    public static string AskScholarshipStatus()
    {
        Console.Write("Enter Scholarship Status [Y/N]: ");
        string scholStatusInput = Console.ReadLine();

        if (scholStatusInput == "Y")
        {
            return "Scholar";
        }
        else
        {
            return "Not a scholar.";
        }
    }


}




// class Display
// {
//     public static void MainDisplay()
//     {
//         Console.WriteLine("=== Student Information ===");
//         Console.WriteLine();
//     }
// }

// class InputValidation
// {
//     public static bool StringInputMatch(object something)
//     {

//         if (something is string)
//         {
//             return true;
//         }
//         else
//         {
//             return false;
//         }
//     }

//     // public static bool StringInputMatch(string a, string b)
//     // {
//     //     if 
//     // }
// }
