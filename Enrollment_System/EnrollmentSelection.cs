using System;
using System.Runtime.InteropServices.Marshalling;

namespace Enrollment_System;

public class EnrollmentSelection
{
    public string CourseCode;
    public int StudentCount;
    public bool IsCourseFull;

    public void Enroll()
    {
        // if (CourseManager.CourseCapacityChecker())
        // {
        //     Console.WriteLine($"{CourseManager.GetCourseCodes()} is full");
        // }
        // else if (!CourseManager.CourseCapacityChecker())
        // {
        //     Console.WriteLine($"{CourseManager.GetCourseCodes()} is available. Capacity: {CourseManager.StudentCount()}");
        // }
        Console.WriteLine("I am enrolling");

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
}


