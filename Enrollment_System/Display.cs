using System;

namespace Enrollment_System
{

    public class Display
    //I'll add more stuff here, just gimme a bit -enrico
    {
        public static string userInput;
        public static StackADT<Action> newobj;
        public Display(StackADT<Action> stack)
        {
            newobj = stack;
        }


        public void MainMenu()
        {
            bool pL = true;
            while (pL)
            {
                Console.WriteLine("\n=== Enrollment System ===");
                Console.Write(
                              "[1] View Enrolled Courses\n" +
                              "[2] Enroll Courses\n" +
                              "[3] View All Available Courses\n" +
                              "[4] Log out\n" +
                              ">>> " 
                             );
                
                userInput = Console.ReadLine();
                
                switch (userInput)
                {
                    case "1":
                        newobj.Push(EnrolledCourses);
                        pL = false;
                        break;
                    case "2":
                        newobj.Push(EnrollToCourses);
                        pL = false;
                        break;
                    case "3":
                        newobj.Push(ViewCourses);
                        pL = false;
                        break;
                    case "4":
                        Console.WriteLine("Logging out of account. . .");
                        newobj.Pop();
                        pL = false;
                        break;

                }
            }
        }

        public void EnrolledCourses()
        {
            Console.WriteLine("This WORKS!");
            newobj.Pop();
        }

        public void EnrollToCourses()
        {
            Console.WriteLine("WOW!");
            newobj.Pop();
        }

        public void ViewCourses()
        {
            Console.WriteLine("BALLS");
            newobj.Pop();
        }


    }


}