using System;

namespace Enrollment_System
{
    class Program
    {
        public static void Main(string[] args)
        {
            // StackADT<Action> newobj = new StackADT<Action>();
            // Display display = new Display(newobj);
            // newobj.Push(display.MainMenu);


            // while (!newobj.IsEmpty())
            // {
            //     newobj.Peek().Invoke();
            //     Console.WriteLine("Press any key to continue..." + newobj.Count());
            //     Console.ReadKey();
            // }

            // CourseManager newobj = new CourseManager();
            // newobj.DisplayAllCourses();

            EnrollmentSelection newobj = new EnrollmentSelection();
            newobj.Enroll();           


            // bool loopthing = true;
            // object output = "";

            // while (loopthing)
            // {
            //     Console.WriteLine("Stack ADT Tester");
            //     Console.Write("[1] Push\n" + "[2] Pop\n" + "[3] Peek\n" + "[x] Exit\n");
            //     string userDecision = Console.ReadLine();

            //     switch (userDecision)
            //     {
            //         case "1":
            //             Console.Write("Enter an item to push: ");
            //             string itemToBePushed = Console.ReadLine();
            //             newobj.Push(itemToBePushed);
            //             break;
            //         case "2":
            //             output = newobj.Pop();
            //             break;
            //         case "3":
            //             output = newobj.Peek();
            //             break;
            //         case "x":
            //             loopthing = false;
            //             break;
            //     }
            //     Console.WriteLine($"Output: {output}");
            // };
            // //experiments ni marf
        }
    }
}