using System;

namespace Enrollment_System;

public class QueueADT<T> // this is a circular queue
{
    private T[] items;
    private int front, rear, count;
    
    public QueueADT()
    {
        items = new T[50];
        rear = -1;
        front = 0; 
        count = 0;
    }
    public bool Enqueue(T itemInQueue)
    {
        if (IsFull())
        {
            return false;
        }
        
        rear = (rear + 1) % items.Length;
        items[rear] = itemInQueue;
        count++;
        return true;
    }

    public T Dequeue()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Error: Queue is empty!");
        }

        T itemDequeue = items[front];
        front = (front + 1) % items.Length;
        count--;
        return itemDequeue;

    }

    public T Peek() //returns only what the rear is pointing at
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Error: Queue is empty!");   
        }
        
        return items[front];
    }

    public T GetAt(int position)
    {
        return items[(front + position) % items.Length];
    }

    public int Count()
    {
        return count;
    }

    public bool IsEmpty()
    {
        if (count == 0) { return true;} else { return false;}
    }

    public bool IsFull()
    {
        if (count == items.Length) { return true;} else { return false;}
    }


}
