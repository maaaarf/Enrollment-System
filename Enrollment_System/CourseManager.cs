using System;

namespace Enrollment_System;


public class Course
{
    public string Code;
    public string CourseName;
    public int Units;
    public int StudentCount;

    public int Capacity = 30;
    public bool IsMajor;


    public Course(string code, string coursename, int units, int studentCount, bool isMajor)
    {
        Code = code;
        CourseName = coursename;
        Units = units;
        StudentCount = studentCount;
        IsMajor = isMajor;
    }

    public bool IsFull()
    {
        return StudentCount >= Capacity;
    }
}

public class CourseManager
{
    public static List<Course> courseList = new List<Course>();
    private static Random rand = new Random(); // for simulation purposes, randomizing the number of students per class
    public static void CourseLoader()
    {
        courseList.Add(new Course("DSTALGO", "Discrete Structures and Algorithms", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("COMSEC1", "Computer Component Security", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("INCOMPU", "Introduction to Computing", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("INFCSEC", "Cyberspace Information Security", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("COMSEC2", "Cyber Incident Analysis and Response", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("CONSEC1", "Network Security Design and Architecture", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("ISPRGG1", "Computer Programming 1", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("CONSEC2", "Web and Network Security", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("ISPRGG2", "Computer Programming 2", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("HUMSECU", "Human Security: Governance, Risk, Compliance, and Privacy", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("SOCSECU", "Societal Security: Legal Aspects of Information Security", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("APPDAET", "Application Development and Emerging Technologies", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("CONSEC3", "Network and System Defense", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("DATSEC1", "Cryptography Theory and Practice", 3, rand.Next(0, 31), true));
        courseList.Add(new Course("ASEANST", "ASEAN Studies", 3, rand.Next(0, 31), false));
        courseList.Add(new Course("ARTAPRI", "Art Appreciation", 3, rand.Next(0, 31), false));
    }

    public void DisplayAllCourses()
    {

        foreach (Course c in courseList)
        {
            Console.WriteLine($"{c.Code} - {c.CourseName} - Units: {c.Units} - Students: {c.StudentCount}");
        }
    }

    public static List<string> GetCourseCodes()
    {
        List<string> codes = new List<string>();

        foreach (Course c in courseList)
        {
            codes.Add(c.Code);
        }

        return codes;
    }

    public static bool IsAnyCourseFull()
    {
        foreach (Course c in courseList)
        {
            if(c.StudentCount >= 30)
            {
                return true;
            }
        }

        return false;
    }

    public static int StudentCount()
    {
        foreach (Course c in courseList)
        {
            return c.StudentCount;
        }

        return -1;
    }

    public static Course FindCourse(string course)
    {
        foreach (Course c in courseList)
        {
            if (c.Code.Equals(course, StringComparison.OrdinalIgnoreCase))
            {
                return c;
            }
        }

        return null;
    }

    public static string SearchCourse(string course)
    {
        foreach (Course c in courseList)
        {
            if (course == c.Code)
            {
                string message = $"==========================\n" + 
                                 $"Course: {c.Code}\n" + 
                                 $"Course Name: {c.CourseName}\n" +
                                 $"Units: {c.Units}\n" +
                                 $"Students Enrolled: {c.StudentCount}";

                return message;
            }
        }
        return null;
    }
}
