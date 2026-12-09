using System;
using System.IO.Compression;

namespace Enrollment_System
{

    public class Display
    {
        #region Initialization Stuff
        public static string userInput;
        public static StackADT<Action> stack;
        public static AccountManager accmanager;
        public static List<Student> students;
        public static CourseManager courses;
        public static EnrollmentSelection enrollment;
        public static PetitionSystem petitionSystem;

        public static AdminPanel Admin;



        public Display(
                        StackADT<Action> stacks,
                        AccountManager accountManager,
                        List<Student> student,
                        CourseManager course,
                        EnrollmentSelection enroll,
                        PetitionSystem petition,
                        AdminPanel admin
                      )
        {
            stack = stacks;
            accmanager = accountManager;
            students = student;
            courses = course;
            enrollment = enroll;
            petitionSystem = petition;
            Admin = admin;
        }
        #endregion

        #region Login and Registration Pages 


        public void LoginMain()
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

                //Register Function
                if (choice == "1")
                {
                    keepRunning = false;
                    Console.WriteLine("\n--- Register ---");

                    string answer = IsStudent();

                    if (answer == "student")
                    {
                        Console.Write("Username (3+ chars, no spaces): ");
                        string username = Console.ReadLine();

                        Console.Write("Password (6+ chars, with uppercase, lowercase, digit, and special character): ");
                        string password = Console.ReadLine();

                        accmanager.RegisterUser(username, password, out string message);
                        Console.WriteLine(message);

                        ShowStudentInfoReqs(username);
                    }
                    else if (answer == "admin")
                    {
                        Console.WriteLine("Please login with the admin credentials.");
                    }
                    else
                    {
                        Console.WriteLine("Error: Invalid option.");
                    }
                }

                //Login Function
                else if (choice == "2")
                {
                    Console.WriteLine("\n--- Login ---");
                    Console.Write("Username: ");
                    string username = Console.ReadLine();

                    Console.Write("Password: ");
                    string password = Console.ReadLine();

                    bool Status = accmanager.LoginUser(username, password, out string message);
                    Console.WriteLine(message);

                    if (Status == true && username != "admin")
                    {
                        stack.Push(MainMenu);
                        keepRunning = false;
                    }
                    else if (Status == true && username == "admin")
                    {
                        stack.Push(AdminPanelMenu);
                        keepRunning = false;
                    }

                    else if (choice == "3")
                    {
                        accmanager.LogoutUser(out string logoutMessage);
                        Console.WriteLine(logoutMessage);
                    }

                    else if (choice == "4")
                    {
                        Console.WriteLine("Program ended.");
                        stack.Pop();
                        keepRunning = false;
                    }

                    else
                    {
                        Console.WriteLine("Invalid input: Please choose 1, 2, 3, or 4.");
                    }
                }
            }
        }

        #endregion

        public void MainMenu()
        {
            bool status = true;
            while (status)
            {
                Console.WriteLine("\n=== Enrollment System ===");
                Console.Write(
                              "[1] View Enrolled Courses\n" +
                              "[2] Enroll Courses\n" +
                              "[3] View All Available Courses\n" +
                              "[4] Search Course\n" +
                              "[5] View Student Information\n" +
                              "[6] Course Petitions\n" +
                              "[7] Log out\n" +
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
                        stack.Push(SearchSpecificCourse);
                        status = false;
                        break;

                    case "5":
                        stack.Push(ShowStudent);
                        status = false;
                        break;
                    case "6":
                        stack.Push(StudentPetitionMenu);
                        status = false;
                        break;
                    case "7":
                        Console.WriteLine("Logging out of account. . .");
                        stack.Pop();
                        status = false;
                        break;

                }
            }
        }

        public void AdminPanelMenu()
        {
            bool status = true;
            while (status)
            {
                Console.WriteLine("\n=== Admin Panel ===");
                Console.Write(
                              "[1] View All Students\n" +
                              "[2] Remove a Student\n" +
                              "[3] View All Petitions - DOES NOT WORK. WILL CRASH SYSTEM\n" +
                              "[4] Log out\n" +
                              ">>> "
                             );

                object userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        stack.Push(ViewStudents);
                        status = false;
                        break;
                    case "2":
                        stack.Push(RemoveStudent);
                        status = false;
                        break;
                    case "3":
                        stack.Push(ViewAllPetitions);
                        status = false;
                        break;
                    case "4":
                        Console.WriteLine("Logging out of account. . .");
                        stack.Pop();
                        status = false;
                        break;

                }
            }
        }

        public void ViewStudents()
        {
            Console.WriteLine(AdminPanel.DisplayAllStudents());
            stack.Pop();
        }

        public void RemoveStudent()
        {
            Console.Write("Please enter the student's full name\n>>> ");
            string studentToBeRemoved = Console.ReadLine().Trim();
            Console.WriteLine(AdminPanel.RemoveAStudent(studentToBeRemoved));
            stack.Pop();
        }

        public void ViewAllPetitions()
        {
            Console.WriteLine(AdminPanel.GetPetition());
            stack.Pop();
        }



        public void EnrolledCourses()
        {
            Student current = FindStudent(accmanager.ActiveUser);

            if (current != null && current.index != 0)
            {
                Console.WriteLine("\n=== Enrolled Courses ===");
                Console.WriteLine($"Name: {current.Name}");
                Console.WriteLine($"Courses");

                for (int i = 0; i < current.index; i++)
                {
                    Console.WriteLine($"\t{i + 1}. {current.EnrolledCourses[i]}");
                }
            }
            else
            {
                Console.WriteLine("You have not enrolled into any courses.");
            }

            stack.Pop();
        }

        public static void EnrollToCourses()
        {
            // Console.WriteLine($"Current user: {accmanager.ActiveUser}");

            enrollment.Enroll();
            stack.Pop();
        }

        public static void SearchSpecificCourse()
        {
            Console.WriteLine("=== Course Search ===");
            Console.Write("Enter Course Code to search: ");
            string userCourseSearch = Console.ReadLine();

            if (CourseManager.SearchCourse(userCourseSearch) != null)
            {
                Console.WriteLine(CourseManager.SearchCourse(userCourseSearch));
            }
            else
            {
                Console.WriteLine("That course does not exist!");
            }
            stack.Pop();
        }

        public static void ViewCourses()
        {
            courses.DisplayAllCourses();
            stack.Pop();
        }

        #region Student Information Stuff
        void ShowStudentInfoReqs(string username)
        {
            Console.WriteLine("=== Student Information ===");
            string name = Inputs.AskName();

            int id = DisplayHelperFunctions.ForceCorrectID();

            string program = Inputs.AskProgram();

            Student s = new Student(name, id, program);
            s.Username = username;
            Console.WriteLine(s.Username);
            students.Add(s);
        }

        string IsStudent() // asks user if they r student. True yes false no and becomes admin registration
        {
            Console.Write("Are you a student? [Y/N]: ");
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

        void ShowStudent()
        {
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

        Student FindStudent(string username)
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
        #endregion

        #region Student Petition Stuff


        // public void StudentPetitionMenu()
        // {
        //     Console.WriteLine("\n=== Course Petitions ===");
        //     Console.Write(
        //                         "[1] View Courses Open for Petition\n" +
        //                         "[2] Submit Petition\n" +
        //                         "[3] Back to Main Menu\n" +
        //                         ">>> "
        //                     );
        //     string userInput = Console.ReadLine() ?? "";

        //     switch (userInput)
        //     {
        //         case "1":
        //             stack.Push(ViewPetitions);
        //             break;
        //         case "2":
        //             stack.Push(SubmitPetitionMenu);
        //             break;
        //         case "3":
        //             stack.Pop();
        //             break;
        //         default:
        //             Console.WriteLine("Invalid input. Please choose 1, 2, or 3.");
        //             break;
        //     }
        // }

        // public void ViewPetitions()
        // {
        //     Console.WriteLine("\n=== View Petitions ===");
        //     if (petitionSystem.petitionCount == 0)
        //     {
        //         Console.WriteLine("No petitions submitted yet.");
        //     }
        //     else
        //     {
        //         for (int i = 0; i < petitionSystem.courseCount; i++)
        //         {
        //             if (petitionSystem.courses[i].IsFull() && petitionSystem.courses[i].IsMajor)
        //             {
        //                 Console.WriteLine($"  {petitionSystem.courses[i].Code} - {petitionSystem.courses[i].Title}");
        //             }
        //         }
        //     }
        //     stack.Pop();
        // }

        // public void SubmitPetitionMenu()
        // {
        //     Console.WriteLine("\n=== Submit Petition ===");
        //     Console.Write("Course code: ");
        //     string courseCode = Console.ReadLine() ?? "";

        //     Console.Write("ID number: ");
        //     string studentId = Console.ReadLine() ?? "";

        //     Console.Write("Reason: ");
        //     string reason = Console.ReadLine() ?? "";

        //     Console.WriteLine("\nSubmit Petition? [Y/N]: ");
        //     string confirm = Console.ReadLine() ?? "";

        //     if (confirm.Trim().ToUpper() == "Y")
        //     {
        //         string result = petitionSystem.SubmitPetition(studentId, courseCode, reason);
        //         Console.WriteLine(result);
        //     }
        //     else
        //     {
        //         Console.WriteLine("Petition cancelled.");
        //     }
        //     stack.Pop();
        // }

        void StudentPetitionMenu()
        {
            Console.WriteLine("\n=== Course Petition Menu ===");

            Student current = FindStudent(accmanager.ActiveUser);

            if (current == null)
            {
                Console.WriteLine("Only students can submit a petition.");
                stack.Pop();
                return;
            }

            bool found = false;
            foreach (Course c in CourseManager.courseList)
            {
                if (c.IsFull() && c.IsMajor)
                {
                    Console.WriteLine($"    {c.Code} - {c.CourseName}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("   None right now.");
            }
            else
            {
                Console.Write("Course code: ");
                string code = Console.ReadLine() ?? "";

                Console.Write("Reason: ");
                string reason = Console.ReadLine() ?? "";

                Console.Write("Submit petition? [Y/N]: ");
                string confirm = (Console.ReadLine() ?? "").Trim().ToUpper();

                if (confirm == "Y")
                {
                    Console.WriteLine(petitionSystem.SubmitPetition(current.ID.ToString(), code, reason));
                }
                else
                {
                    Console.WriteLine("Petition cancelled.");
                }
            }

            stack.Pop();
        }

        #endregion
    }

    public class DisplayHelperFunctions
    {
        public static int ForceCorrectID()
        {
            while (true)
            {
                int id = Inputs.AskID();
                if (HelperFunctions.CheckIDLength(id))
                {
                    return id;
                }
                Console.WriteLine("ID must be 8 digits. Try again.");
            }
        }
    }

}