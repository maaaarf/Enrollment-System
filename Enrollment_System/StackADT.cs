using System;

namespace Enrollment_System;

public class StackADT
{
    private string[] placeholder;
    private int index, top;

    public StackADT()
    {
        placeholder = new string[5]; // the size is temporary
        top = -1;
    }
    public void Push(string itemInStack)
    {
        if (IsFull())
        {
            Console.WriteLine("Error: Stack is Full!");
        }
        else
        {
            placeholder[++top] = itemInStack;
        }
    }

    public string Pop()
    {
        if (IsEmpty())
        {
            return "Error: Stack is empty!";
        }
        else
        {
            string poppedItem = placeholder[top--];
            return poppedItem;
        }
    }

    public string Peek()
    {
        if (IsEmpty())
        {
            return "Error: Stack is empty!";
        }
        else
        {
            return placeholder[top];        
        }
    }

    public bool IsEmpty()
    {
        if (top == -1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool IsFull()
    {
        if (top == placeholder.Length - 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

