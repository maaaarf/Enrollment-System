using System;

namespace Enrollment_System;

public class AdminPanel
{
    public static AccountManager accmanager; // might not be used
    public static PetitionSystem petition;
    public static List<Student> students;

    public AdminPanel(List<Student> students, PetitionSystem petition)
    {
        AdminPanel.students = students;
        AdminPanel.petition = petition;
    }


    public static string DisplayAllStudents()
    {
        if (students.Count == 0)
        {
            return "No students registered yet.";
        }

        string lines = "";

        foreach (Student s in students)
        {
            lines += $"{s.Name} - {s.ID} - {s.Program}\n";
        }
        return lines;
    }

    public static string RemoveAStudent(string studentName)
    {
        Student s = FindStudent(studentName);

        if (s == null)
        {
            return "This student does not exist.";
        }
        
        Console.Write($"Would you like to remove {s.Name}? This will remove all their information. [Y/N]: ");
        string userDecision = Console.ReadLine().ToUpper();

        if (userDecision == "Y")
        {
            students.Remove(s);
            return $"Successfully removed: {s.Name}.";

        }
        return "Removal cancelled.";
    }

    static Student FindStudent(string fullName)
    {
        foreach (Student s in students)
        {
            if (s.Name.Equals(fullName, StringComparison.OrdinalIgnoreCase))
            {
                return s;
            }
        }
        return null;
    }

    

    public static string GetPetition()
    {
        return petition.GetPetitionLines();
    }

    public static string PeekNextPetition()
    {
        if (petition.pending.IsEmpty())
        {
            return null; 
        }

        Petition p = petition.pending.Peek();
        return $"{p.CourseCode} - {p.StudentId} - {p.Reason}";
    }

    public static string Process(bool accept)
    {
        return petition.ProcessNextPetition(accept);
    }
}
