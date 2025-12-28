
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circle_Queue
{
    class Program
    {
        public class Queue<T>
        {
            private int rear;
            private int front;
            private T[] queue;

            public Queue(int size = 50)
            {
                rear = front = 0;
                if (size > 0)
                    queue = new T[size];
                else
                    queue = new T[50];
            }

            public void Add(T x)
            {
                if ((rear + 1) % queue.Length == front)
                    throw new InvalidOperationException("Queue is full");
                queue[rear] = x;
                rear = (rear + 1) % queue.Length;
            }
            public T Remove()
            {
                if (rear == front)
                    throw new InvalidOperationException("Queue is empty");
                T x = queue[front];
                front = (front + 1) % queue.Length;
                return x;
            }

            public int Search(T x)
            {
                int number = 0;
                for (int i = front; i != rear; i = (i + 1) % queue.Length)
                {
                    if (queue[i].Equals(x))
                        return number; ;
                    number++;
                }
                return -1;
            }

            public void Print()
            {
                for (int i = front; i != rear; i = (i + 1) % queue.Length)
                    Console.WriteLine(queue[i]);
            }

            public bool IsEmpty => rear == front;
            public T Front
            {
                get
                {
                    if (rear == front)
                        throw new InvalidOperationException("Queue i empty");
                    return queue[front];
                }
            }
        }
        static void Main(string[] args)
        {
            Queue<int> queue = new Queue<int>(5);
            queue.Add(25);
            queue.Add(257);
            queue.Add(285);
            queue.Add(285);
            queue.Print();
        }
    }
}
