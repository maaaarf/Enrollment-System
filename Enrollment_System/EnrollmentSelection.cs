using System;
using System.Runtime.InteropServices.Marshalling;

namespace Enrollment_System;

public class EnrollmentSelection
{
    public string CourseCode;
    public int StudentCount;
    public bool IsFull;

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

        if (current == null)
        {
            Console.WriteLine("Only students can enroll.");
            return;
        }

        Console.Write("Please type in the COURSE CODE you want to enroll in: ");
        string userCourseCode = (Console.ReadLine() ?? "").Trim();

        Course chosen = CourseManager.FindCourse(userCourseCode);

        if (chosen == null)
        {
            Console.WriteLine("That course does not exist.");
            return;
        }

        if (chosen.IsFull())
        {
            Console.WriteLine($"{chosen.Code} is full. You can submit a petition instead.");
            return;
        }

        if (!current.CourseCountCheck())
        {
            Console.WriteLine("You can't enroll in more courses.");
            return;
        }

        current.AddEnrolledCourse(chosen.Code);
        chosen.StudentCount++;
        Console.WriteLine($"Successfully enrolled in: {chosen.Code}");

    }

    public void Drop()
    {
        Student current = FindStudent(accmanager.ActiveUser);

        if (current == null)
        {
            Console.WriteLine("Only students can drop courses.");
            return;
        }

        if (current.index == 0)
        {
            Console.WriteLine("You're not enrolled in any courses.");
            return;
        }

        Console.WriteLine("Your courses:");
        for (int i = 0; i < current.index; i++)
        {
            Console.WriteLine($"  {current.EnrolledCourses[i]}");
        }

        Console.Write("Type the COURSE CODE to drop: ");
        string code = (Console.ReadLine() ?? "").Trim();

        Course chosen = CourseManager.FindCourse(code);

        if (chosen == null)
        {
            Console.WriteLine("That course does not exist.");
            return;
        }

        if (current.RemoveEnrolledCourse(chosen.Code))
        {
            chosen.StudentCount--;   // frees a slot, only after removal worked
            Console.WriteLine($"Dropped: {chosen.Code}");
        }
        else
        {
            Console.WriteLine("You're not enrolled in that course.");
        }
    }

    public bool IsEnrollable()
    {
        if (CourseManager.IsAnyCourseFull())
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
