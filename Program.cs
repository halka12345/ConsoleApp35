using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Read the first line of input
        string[] firstLine = Console.ReadLine().Split(' ');
        int N = int.Parse(firstLine[0]); // Number of elements to push
        int S = int.Parse(firstLine[1]); // Number of elements to pop
        int X = int.Parse(firstLine[2]); // The element to check for

        // Read the second line of input
        string[] numbers = Console.ReadLine().Split(' ');

        // Initialize stack
        Stack<int> stack = new Stack<int>();

        // Push N elements onto the stack
        for (int i = 0; i < N; i++)
        {
            stack.Push(int.Parse(numbers[i]));
        }

        // Pop S elements from the stack
        for (int i = 0; i < S; i++)
        {
            if (stack.Count > 0)
            {
                stack.Pop();
            }
        }

        // Check if element X is in the stack
        if (stack.Contains(X))
        {
            Console.WriteLine("true");
        }
        else
        {
            // If stack is not empty, print the smallest element
            if (stack.Count > 0)
            {
                Console.WriteLine(stack.Min()); // Min is an extension method to find the smallest
            }
            else
            {
                // If stack is empty
                Console.WriteLine(0);
            }
        }
    }
}

