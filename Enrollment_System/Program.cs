using System;

namespace Enrollment_System
{
    class Program
    {
        public static void Main(string[] args)
        {
            Display.LoginMenu();
            Console.WriteLine("should now be in the 'dashboard'");
            
            QueueADT newobj = new QueueADT();

            newobj.Enqueue("Student001");
            newobj.Peek();

        }
    }
}