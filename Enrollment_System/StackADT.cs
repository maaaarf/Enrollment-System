using System;

namespace Enrollment_System;

public class StackADT<T>
{
    private static T[] StackContainer;
    private static int index, top;


    public StackADT()
    {
        StackContainer = new T[5]; // the size is temporary
        top = -1;
    }



    public void Push(T itemInStack)
    {
        if (IsFull())
        {
            throw new InvalidOperationException("Error: Stack is Full!");
        }
        else
        {
            StackContainer[++top] = itemInStack;
        }
    }

    public T Pop()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Error: Stack is empty!");
        }
        else
        {
            T poppedItem = StackContainer[top--];
            return poppedItem;
        }
    }

    public T Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Error: Stack is empty!");
        }
        else
        {
            return StackContainer[top];        
        }
    }

        private void ResizeArray()
    {
        int newCapacity = StackContainer.Length * 2;
        T[] biggerArray = new T[newCapacity];

        for (int i = 0; i < top + 1; i++)
        {
            biggerArray[i] = StackContainer[i];
        }

        StackContainer = biggerArray;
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
        if (top == StackContainer.Length - 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public int Count()
    {
        return top + 1;
    }
}

