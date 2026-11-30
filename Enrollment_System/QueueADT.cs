using System;

namespace Enrollment_System;

public class QueueADT // this is a circular queue
{
    private string[] placeholder;
    private int rear, front, count;
    

    public QueueADT()
    {
        placeholder = new string[5];
        rear = -1;
        front = 0; 
        count = 0;
    }
    public void Enqueue(string itemInQueue)
    {
        if (IsFull())
        {
            Console.WriteLine("Queue is full!");
        }
        else
        {
            placeholder[++rear] = itemInQueue;
            count++;
        }
        
    }

    public void Dequeue()
    {
        
    }

    public void Peek() //returns only what the rear is pointing at
    {
        if (IsEmpty())
        {
            Console.WriteLine("Error: Queue is empty!");
        }
        else if (IsFull())
        {
            Console.WriteLine($"Queue is full. Most recent item in queue: {placeholder[rear]}");
        }
        // else
        // {
        //     Console.WriteLine($"Rear pointer: {placeholder[rear]}");
        // }
    }

    private bool IsEmpty()
    {
        if (count == 0) { return true;} else { return false;}
    }

    private bool IsFull()
    {
        if (count == placeholder.Length) { return true;} else { return false;}
    }


}
