using System;

namespace Enrollment_System
{
    class Program
    {
        public static void Main(string[] args)
        {
            List<Student> students = new List<Student>();

            StackADT<Action> stack = new StackADT<Action>();

            AccountManager accmanager = new AccountManager(startCapacity: 2);

            CourseManager courses = new CourseManager();

            EnrollmentSelection enrollment = new EnrollmentSelection(students, accmanager, courses);

            PetitionSystem petition = new PetitionSystem();

            AdminPanel admin = new AdminPanel(students, petition);
            
            Display display = new Display(stack, accmanager, students, courses, enrollment, petition, admin);

            CourseManager.CourseLoader();

            stack.Push(() => display.LoginMain());
            Console.WriteLine("Initial stack count: " + stack.Count());

            while (stack.IsEmpty() == false)
            {
                stack.Peek().Invoke();
            }

            // CourseManager newobj = new CourseManager();
            // newobj.DisplayAllCourses();

            // EnrollmentSelection newobj = new EnrollmentSelection();
            // newobj.Enroll();

            // EXPERIMENTS EXPERIMENTS EXPERIMENTS EXPERIMENTS EXPERIMENTS 

            // FrontEnd app = new FrontEnd();

            // app.Stack.Push(Display.LoginMain);

            // while (!app.Stack.IsEmpty())
            // {
            //     app.Stack.Peek().Invoke();
            // }



        }
    }
}