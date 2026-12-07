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
        
    }

    public void IsEnrollable()
    {
        CourseManager.GetCourseCodes();
        if (CourseManager.IsCourseFull())
        {
            Console.WriteLine("Full");
        }
        else
        {
            Console.WriteLine("Available");
        }
    }
}


