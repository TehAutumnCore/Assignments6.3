using System;
using System.Collections.Generic;

namespace Assignment6._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Assignment 6.3: Call Queue using LinkedList ===");

            CallQueue queue = new CallQueue();

            // Enqueue some callers
            queue.Enqueue("Alice");
            queue.Enqueue("Bob");
            queue.Enqueue("Charlie");
            queue.Enqueue("Diana");

            Console.WriteLine("\nCurrent Call Queue:");
            queue.Display();

            // Dequeue a caller
            Console.WriteLine("\nServing next caller...");
            string served = queue.Dequeue();
            Console.WriteLine($"Served: {served}");

            Console.WriteLine("\nQueue after serving one caller:");
            queue.Display();

            Console.WriteLine("\nServing all remaining callers:");
            while (!queue.IsEmpty())
            {
                Console.WriteLine($"Served: {queue.Dequeue()}");
            }

            Console.WriteLine("\nQueue is now empty.");
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }

    public class CallQueue
    {
        private LinkedList<string> callers = new LinkedList<string>();

        public void Enqueue(string caller)
        {
            callers.AddLast(caller); // add to back
            Console.WriteLine($"Enqueued: {caller}");
        }

        public string Dequeue()
        {
            if (callers.Count == 0)
            {
                Console.WriteLine("Queue is empty!");
                return string.Empty;
            }

            string first = callers.First.Value;
            callers.RemoveFirst(); // remove from front
            return first;
        }

        public void Display()
        {
            if (callers.Count == 0)
            {
                Console.WriteLine("Queue is empty.");
                return;
            }

            foreach (var caller in callers)
            {
                Console.WriteLine(caller);
            }
        }

        public bool IsEmpty()
        {
            return callers.Count == 0;
        }
    }
}
