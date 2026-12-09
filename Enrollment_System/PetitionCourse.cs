using System;
using System.Linq;
using System.Collections;
using System.Text;

namespace Enrollment_System;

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

    // public PetitionCourse[] courses = new PetitionCourse[50];
    // public int courseCount = 0;

    public QueueADT<Petition> pending = new QueueADT<Petition>();

    public Petition[] petitions = new Petition[200];
    public int petitionCount = 0;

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

        Course course = CourseManager.FindCourse(courseCode);

        // CourseManager.FindCourse(courseCode);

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

        // petitions[petitionCount] = new Petition(studentId, course.Code, reason);
        // IncreaseCourseSize(petitions[petitionCount]);
        // petitionCount++;
        // return "Petition submitted successfully!";
        
        Petition newPetition = new Petition(studentId, course.Code, reason);

        if (!pending.Enqueue(newPetition))
        {
            return "The petition queue is full. Please try again later.";
        }

        petitions[petitionCount] = newPetition;
        petitionCount++;
        return "Petition submitted successfully!";
    }
    

    // Returns all petitions as one-liners ("code - Id - reason"), one per line, without printing.
    // Pass in the petition list and how many are stored.
    public string GetPetitionLines()
    {
        if (pending.IsEmpty())
        {
            return "No petitions submitted yet.";
        }

        string lines = "";

        for (int i = 0; i < pending.Count(); i++)
        {
            Petition p = pending.GetAt(i);
            lines += $"{p.CourseCode} - {p.StudentId} - {p.Reason}\n";
        }

        return lines;
    }

    public string ProcessNextPetition(bool accept)
    {
        if (pending.IsEmpty())
        {
            return "No pending petitions.";
        }

        Petition p = pending.Dequeue();

        if (accept)
        {
            IncreaseCourseSize(p);
            return $"Accepted: {p.CourseCode} - {p.StudentId}. Added 10 slots.";
        }

        return $"Declined: {p.CourseCode} - {p.StudentId}.";
    }

    

    // Adds 10 slots to the course of the submitted petition.
    public void IncreaseCourseSize(Petition petition)
    {
        Course course = CourseManager.FindCourse(petition.CourseCode);

        if (course != null)
        {
            course.Capacity += 10;
        }
    }
}
