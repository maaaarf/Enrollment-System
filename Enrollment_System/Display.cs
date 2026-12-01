using System;

namespace Enrollment_System
{

    public class Display
    {
        public static bool pL = true;
        public static string userInput;


        public static void MainMenu(StackADT<Action> newobj)
        {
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
                        newobj.Push(() => EnrolledCourses(newobj));
                        pL = false;
                        break;
                    case "2":
                        newobj.Push(() => EnrollToCourses(newobj));
                        pL = false;
                        break;
                    case "3":
                        newobj.Push(() => ViewCourses(newobj));
                        pL = false;
                        break;
                    case "4":
                        Console.WriteLine("Logging out of account. . .");
                        pL = false;
                        break;

                }
            }
        }

        public static void MainMenu()
        {
            Console.WriteLine("This WORKS!");
        }

        public static void EnrollToCourses(StackADT<Action> newobj)
        {
            Console.WriteLine("WOW!");
        }

        public static void ViewCourses(StackADT<Action> newobj)
        {
            Console.WriteLine("BALLS");
        }


    }


}