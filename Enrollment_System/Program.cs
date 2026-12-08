using System;

namespace Enrollment_System
{
    class Program
    {
        public static void Main(string[] args)
        {
            List<Student> students = new List<Student>();

            StackADT<Action> stack = new StackADT<Action>();

            AccountManager manager = new AccountManager(startCapacity: 2);

            CourseManager courses = new CourseManager();

            EnrollmentSelection enrollment = new EnrollmentSelection();

            Display display = new Display(stack, manager, students, courses, enrollment);

            CourseManager.CourseLoader();


            

            stack.Push(Display.LoginMain);

            while (!stack.IsEmpty())
            {
                stack.Peek().Invoke();
                Console.WriteLine("Press any key to continue..." + stack.Count());
                Console.ReadKey();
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