using System;
using System.Diagnostics.Contracts;
using System.IO.Compression;

namespace Enrollment_System;

public class Student
{
    public string Username;

    public string Name;
    public int ID;
    public string Program;

    public string[] EnrolledCourses;
    public int index;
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

    public bool RemoveEnrolledCourse(string code)
    {
        for (int i = 0; i < index; i++)
        {
            if (EnrolledCourses[i].Equals(code, StringComparison.OrdinalIgnoreCase))
            {
                // slide everything after it one slot left
                for (int j = i; j < index - 1; j++)
                {
                    EnrolledCourses[j] = EnrolledCourses[j + 1];
                }

                EnrolledCourses[index - 1] = null;   // clear the last slot
                index--;
                return true;   // removed
            }
        }

        return false;   // wasn't enrolled in it
    }

    public bool HasEnrolled(string code)
    {
        for (int i = 0; i < index; i++)
        {
            if (EnrolledCourses[i].Equals(code, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    public bool CourseCountCheck()
    {
        if (index == EnrolledCourses.Length)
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
        int id;
        Console.Write("Enter Student ID: ");

        while (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.Write("Numbers only. Enter Student ID: ");
        }

        return id;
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