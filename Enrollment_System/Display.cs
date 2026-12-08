using System;

namespace Enrollment_System
{

    public class Display
    //I'll add more stuff here, just gimme a bit -enrico
    {
        public static string userInput;
        public static StackADT<Action> stack;
        public static AccountManager accmanager;
        private static List<Student> students;
        public static CourseManager courses;
        public static EnrollmentSelection enrollment;

        public Display(StackADT<Action> stack, AccountManager accountManager, List<Student> students, CourseManager courses, EnrollmentSelection enrollment)
        {
            Display.stack = stack;
            Display.accmanager = accountManager;
            Display.students = students;
            Display.courses = courses;
            Display.enrollment = enrollment;
        }


        public static void MainMenu()
        {
            bool status = true;
            while (status)
            {
                Console.WriteLine("\n=== Enrollment System ===");
                Console.Write(
                              "[1] View Enrolled Courses\n" +
                              "[2] Enroll Courses\n" +
                              "[3] View All Available Courses\n" +
                              "[4] View Student Information\n" +
                              "[5] Log out\n" +
                              ">>> "
                             );

                object userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        stack.Push(EnrolledCourses);
                        status = false;
                        break;
                    case "2":
                        stack.Push(EnrollToCourses);
                        status = false;
                        break;
                    case "3":
                        stack.Push(ViewCourses);
                        status = false;
                        break;

                    case "4":
                        stack.Push(ShowStudent);
                        status = false;
                        break;
                    case "5":
                        Console.WriteLine("Logging out of account. . .");
                        stack.Pop();
                        status = false;
                        break;

                }
            }
        }

        public static void EnrolledCourses()
        {
            Console.WriteLine("This WORKS!");
            stack.Pop();
        }

        public static void EnrollToCourses()
        {
            Console.WriteLine("WOW!");

            Console.WriteLine($"Current user: {accmanager.ActiveUser}");
            enrollment.Enroll();

            stack.Pop();
        }

        public static void ViewCourses()
        {
            Console.WriteLine("HELLOOOOOO");
            courses.DisplayAllCourses();
            stack.Pop();
        }

        public static void LoginMain()
        {
            bool keepRunning = true;

            while (keepRunning)
            {
                Console.WriteLine("\n=== Account System ===");
                string status = accmanager.ActiveUser ?? "Guest";
                Console.WriteLine($"Current User: {status}");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Logout");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option (1-4): ");

                string choice = (Console.ReadLine() ?? "").Trim();

                if (choice == "1")
                {
                    keepRunning = false;
                    ShowRegisterScreen(accmanager);
                }
                else if (choice == "2")
                {
                    if (status != "Guest")
                    {
                        stack.Push(MainMenu);
                        keepRunning = false;
                        break;
                    }
                    ShowLoginScreen(accmanager);
                }
                else if (choice == "3")
                {
                    accmanager.LogoutUser(out string logoutMessage);
                    Console.WriteLine(logoutMessage);
                }
                else if (choice == "4")
                {
                    keepRunning = false;
                    Console.WriteLine("Program closed.");
                }
                else
                {
                    Console.WriteLine("Invalid input: Please choose 1, 2, 3, or 4.");
                }
            }
        }

        static void ShowRegisterScreen(AccountManager manager)
        {
            Console.WriteLine("\n--- Register ---");
            Console.Write("Username (3+ chars, no spaces): ");
            string username = Console.ReadLine();

            Console.Write("Password (6+ chars, with uppercase, lowercase, digit, and special character): ");
            string password = Console.ReadLine();

            bool status = manager.RegisterUser(username, password, out string message);
            Console.WriteLine(message);

            if (!status)
            {
                return; // only if the registration fails. Stops student generation
            }

            else
            {
                string answer = IsStudent();
                if (answer == "student")
                {
                    ShowStudentInfoReqs(username);
                }
                else if (answer == "admin")
                {
                    Console.WriteLine("Hello admin works");
                }
                else
                {
                    Console.WriteLine("register failed something");
                }
            }
        }

        static void ShowLoginScreen(AccountManager manager)
        {
            Console.WriteLine("\n--- Login ---");
            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            bool Status = manager.LoginUser(username, password, out string message);
            Console.WriteLine(message);
        }

        static void ShowStudentInfoReqs(string username)
        {
            Console.WriteLine("=== Student Information ===");
            string name = Inputs.AskName();
            int id = Inputs.AskID();
            string program = Inputs.AskProgram();

            Student s = new Student(name, id, program);
            s.Username = username;
            Console.WriteLine(s.Username);
            students.Add(s);
            // string name = Inputs.AskName();
        }

        static string IsStudent() // asks user if they r student. True yes false no and becomes admin registration
        {
            Console.WriteLine("Are you a student? [Y/N]: ");
            string userDecision = Console.ReadLine();

            if (userDecision == "Y")
            {
                return "student";
            }
            else if (userDecision == "N")
            {
                return "admin";
            }
            else
            {
                return "reset";
            }
        }

        static void ShowStudent()
        {
            Console.WriteLine("ShowStudent got called");
            Student current = FindStudent(accmanager.ActiveUser);


            if (current != null)
            {
                Console.WriteLine("=== Student Information ===");
                Console.WriteLine($"Name: {current.Name}");
                Console.WriteLine($"ID: {current.ID}");
                Console.WriteLine($"Program: {current.Program}");
            }
            else
            {
                Console.WriteLine("No student record found for this account.");
            }

            stack.Pop();
        }

        static Student FindStudent(string username)
        {
            foreach (Student s in students)
            {
                if (s.Username == username)
                {
                    return s;
                }
            }

            return null;
        }

    }

}