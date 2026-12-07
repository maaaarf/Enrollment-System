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
            Display display = new Display(stack, manager);
            stack.Push(Display.LoginMain);

            while (!stack.IsEmpty())
            {
                stack.Peek().Invoke();
                Console.WriteLine("Press any key to continue..." + stack.Count());
                Console.ReadKey();
            }

            // CourseManager newobj = new CourseManager();
            // newobj.DisplayAllCourses();

            EnrollmentSelection newobj = new EnrollmentSelection();
            newobj.Enroll();
        }
    }
}