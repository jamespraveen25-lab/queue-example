using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace queueex
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue queue = new Queue();

            queue.Enqueue("A");
            queue.Enqueue("B");
            queue.Enqueue("C");
            queue.Enqueue("D");
            queue.Enqueue("E");

            Console.WriteLine("QUEUE elements are:");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("Remove an element: " + queue.Dequeue());
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("Peek element: " + queue.Peek());
            Console.WriteLine("Total number of elements: " + queue.Count);
        }
    }
}



