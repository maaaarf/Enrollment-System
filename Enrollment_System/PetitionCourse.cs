using System;

namespace Enrollment_System;

// placeholder for the course class
public class PetitionCourse
{
    public string Code;
    public string Title;
    public bool IsMajor;   // true = major subject, false = anything else
    public int Capacity;
    public int Enrolled;

    public PetitionCourse(string code, string title, bool isMajor, int capacity, int enrolled)
    {
        Code = code;
        Title = title;
        IsMajor = isMajor;
        Capacity = capacity;
        Enrolled = enrolled;
    }

    public bool IsFull()
    {
        return Enrolled >= Capacity;
    }
}

// for submitted petitions
public class Petition
{
    public string StudentId;
    public string CourseCode;
    public string Reason;

    public Petition(string studentId, string courseCode, string reason)
    {
        StudentId = studentId;
        CourseCode = courseCode;
        Reason = reason;
    }
}

// Ruling for petition activation.
public class PetitionSystem
{
    private PetitionCourse[] courses = new PetitionCourse[50];
    private int courseCount = 0;

    private Petition[] petitions = new Petition[200];
    private int petitionCount = 0;

    private StackADT<Action>? navigation;

    public PetitionSystem(StackADT<Action>? navigationStack = null)
    {
        navigation = navigationStack;
    }

    // Main program should integrate with this to add courses.
    public void AddCourse(PetitionCourse course)
    {
        courses[courseCount] = course;
        courseCount++;
    }

    // SAMPLE DATA. REMOVE OR EDIT WHEN INTEGRATING WITH MAIN.
    public void LoadSampleCourses()
    {
        AddCourse(new PetitionCourse("CS101", "Intro to Programming", true, 40, 40));
        AddCourse(new PetitionCourse("CS201", "Data Structures", true, 35, 35));
        AddCourse(new PetitionCourse("CS301", "Algorithms", true, 30, 12));
        AddCourse(new PetitionCourse("GE101", "Understanding the Self", false, 50, 50));
    }

    // MAIN DISPLAY, TAKE NOTE OF THIS WHEN INTEGRATING WITH MAIN.
    public void StudentPetitionMenu()
    {
        Console.WriteLine("\n=== Course Petition ===");
        Console.WriteLine("Courses open for petition (full major subjects only):");

        // Show only courses that are full AND major
        bool found = false;
        for (int i = 0; i < courseCount; i++)
        {
            if (courses[i].IsFull() && courses[i].IsMajor)
            {
                Console.WriteLine($"  {courses[i].Code} - {courses[i].Title}");
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("  None right now.");
        }
        else
        {
            Console.Write("Course code: ");
            string code = Console.ReadLine() ?? "";

            Console.Write("ID number: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Reason: ");
            string reason = Console.ReadLine() ?? "";

            Console.Write("Submit petition? (Y/N): ");
            string confirm = Console.ReadLine() ?? "";

            if (confirm.Trim().ToUpper() == "Y")
            {
                Console.WriteLine(SubmitPetition(id, code, reason));
            }
            else
            {
                Console.WriteLine("Petition cancelled.");
            }
        }

        // Go back to the previous screen
        if (navigation != null && !navigation.IsEmpty())
        {
            navigation.Pop();
        }
    }

    // Checks the rules, saves the petition, and returns a message to show.
    public string SubmitPetition(string studentId, string courseCode, string reason)
    {
        studentId = studentId.Trim();
        courseCode = courseCode.Trim();
        reason = reason.Trim();

        // ID must be numbers only/Input handling
        if (studentId.Length < 4 || !studentId.All(char.IsDigit))
        {
            return "Invalid ID number: use numbers only (at least 4 digits).";
        }

        // Course finder 
        PetitionCourse? course = null;
        for (int i = 0; i < courseCount; i++)
        {
            if (courses[i].Code.Equals(courseCode, StringComparison.OrdinalIgnoreCase))
            {
                course = courses[i];
            }
        }

        if (course == null)
        {
            return "Course not found.";
        }

        // Rule 1: major subjects only
        if (!course.IsMajor)
        {
            return "Petition denied: petitions are for major subjects only.";
        }

        // Rule 2: the course must be full
        if (!course.IsFull())
        {
            return "This course still has open slots. Enroll normally instead.";
        }

        if (reason.Length < 5)
        {
            return "Please give a reason (at least 5 characters).";
        }

        // Rule 3: one petition per student per course
        for (int i = 0; i < petitionCount; i++)
        {
            if (petitions[i].StudentId == studentId && petitions[i].CourseCode == course.Code)
            {
                return "You already submitted a petition for this course.";
            }
        }

        if (petitionCount == petitions.Length)
        {
            return "The petition list is full. Please try again later.";
        }

        petitions[petitionCount] = new Petition(studentId, course.Code, reason);
        petitionCount++;
        return "Petition submitted successfully!";
    }
}
