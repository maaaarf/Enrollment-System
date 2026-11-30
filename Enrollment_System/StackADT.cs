using System;

namespace Enrollment_System;

public class StackADT
{
    private string[] placeholder;
    private int index, top;
    public void Push()
    {
        Console.WriteLine("I pushed an item to the stack");
    }

    public void Pop()
    {
        Console.WriteLine("I popped an item from the stack");
    }

    public void Peek()
    {
        Console.WriteLine("I peeked an item on top of the stack");
    }
}
