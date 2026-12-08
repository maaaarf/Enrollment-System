using System;
using System.Runtime.InteropServices.Marshalling;

namespace Enrollment_System;

public class EnrollmentSelection
{
    public string CourseCode;
    public int StudentCount;
    public bool IsCourseFull;

    public static List<Student> students;
    public static AccountManager accmanager;
    public static CourseManager courses;

    public EnrollmentSelection(List<Student> students, AccountManager accmanager, CourseManager courses)
    {
        EnrollmentSelection.students = students;
        EnrollmentSelection.accmanager = accmanager;
        EnrollmentSelection.courses = courses;
    }
    public void Enroll()
    {
        Student current = FindStudent(accmanager.ActiveUser);

        // Console.WriteLine($"Hello, {current.Name}");
        Console.Write("Please type in the COURSE CODE you want to enroll in: ");
        string userCourseCode = Console.ReadLine();

        
        if (CourseManager.FindCourse(userCourseCode) != null && current.CourseCountCheck())
        {
            current.AddEnrolledCourse(userCourseCode);
            Console.WriteLine($"Successfully enrolled in: {userCourseCode}");
            
            CourseManager.FindCourse(userCourseCode).StudentCount++;
        }
        else
        {
            Console.WriteLine("That course does not exist.");
        }

    }

    public bool IsEnrollable()
    {
        if (CourseManager.IsCourseFull())
        {
            return false; // means not enrollable
        }
        else
        {
            return true; // means its enrollable
        }
    }

    Student FindStudent(string username)
    {
        foreach (Student s in students)
        {
            if (s.Username == username)
            {
                return s;
            }
        }

        return null;
    }
}


