using System;

namespace Enrollment_System;

public class Student
{
    public string Username;

    public string Name;
    public int ID;
    public string Program;

    public string[] EnrolledCourses;
    public string CurrentTerm;
    public string CompletedTerms;

    public Student(string name, int id, string program)
    {
        Name = name;
        ID = id;
        Program = program;
    }
}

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
