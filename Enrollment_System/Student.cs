using System;
using System.Diagnostics.Contracts;
using System.IO.Compression;

namespace Enrollment_System;

public class Student
{
    public static CourseManager courses;
    public string Username;

    public string Name;
    public int ID;
    public string Program;

    public string[] EnrolledCourses;
    public int index;
    public string CurrentTerm;
    public string CompletedTerms;

    public Student(string name, int id, string program)
    {
        Name = name;
        ID = id;
        Program = program;
        EnrolledCourses = new string[6];
        index = 0;
    }

    public void AddEnrolledCourse(string course)
    {
        EnrolledCourses[index++] = course;
    }

    public bool CourseCountCheck()
    {
        if (index == EnrolledCourses.Length - 1)
        {
            return false;
        }
        else
        {
            return true;
        }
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

class HelperFunctions
{
    public static bool CheckIDLength(int id)
    {
        if (id.ToString().Length != 8)
        {
            return false;
        }
        return true;
        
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
