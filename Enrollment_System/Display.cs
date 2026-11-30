using System;

namespace Enrollment_System
{

    public class Display
    {
        //private StackADT Placeholder = new StackADT;   (ts a placeholder for when enzo finishes the StackADT file)


        public static void LoginMenu()
        {
            while (true)
            {
                Console.WriteLine("=== Better BeSTAR System ===");
                Console.WriteLine(
                                  "[1] - Log In\n" + 
                                  "[2] - Create new account\n" + 
                                  "[3] - Exit\n"
                                 );
                string userInput = Console.ReadLine();
                
                if (userInput == "1")
                {
                    //Login
                    if (true)
                    {
                        //(Insert Stack).Push(MainMenu());
                        Console.WriteLine("Logged in as: Student");
                        break;
                    }
                }
                else if (userInput == "2")
                {
                    //Make new acc
                }
                else if (userInput == "3")
                {
                    Console.Write("Exiting application...");
                    break;
                }
                else
                {
                    Console.WriteLine("\nPlease input a valid option.\n");
                    continue;
                }
            }
        }

        public static void MainMenu()
        {
            Console.WriteLine("=== Enrollment System ===");
            Console.WriteLine(
                              "[1] View Enrolled Courses\n" +
                              "[2] Enroll Courses\n" + 
                              "[3] View All Available Courses\n" + 
                              "[4] Log out\n" +
                              "[x] Exit Program"
                             );//adding some bullshit soon yea
            string userInput = Console.ReadLine();




        }


    }

}