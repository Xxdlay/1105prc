using System;
using System.Collections.Generic;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            Console.WriteLine($"Max of (10, 25, 7): {MaxOfThree(10, 25, 7)}");
            Console.WriteLine($"Max of (3.5, 9.2, 4.1): {MaxOfThree(3.5, 9.2, 4.1)}");

            Console.WriteLine("==========");

            // Task 2
            Console.WriteLine($"Min of (10, 25, 7): {MinOfThree(10, 25, 7)}");
            Console.WriteLine($"Min of (3.5, 9.2, 4.1): {MinOfThree(3.5, 9.2, 4.1)}");

            Console.WriteLine("==========");

            // Task 3
            int[] intArr = { 1, 2, 3, 4, 5 };
            double[] doubleArr = { 1.5, 2.5, 3.0 };
            Console.WriteLine($"Sum of intArr: {SumArray(intArr)}");
            Console.WriteLine($"Sum of doubleArr: {SumArray(doubleArr)}");

            Console.WriteLine("==========");

            // Task 4
            MyStack<string> stack = new MyStack<string>();
            stack.Push("First");
            stack.Push("Second");
            stack.Push("Third");
            Console.WriteLine($"Stack Count: {stack.Count}, Peek: {stack.Peek()}");
            Console.WriteLine($"Pop: {stack.Pop()}");
            Console.WriteLine($"Pop: {stack.Pop()}");
            Console.WriteLine($"Stack Count after pops: {stack.Count}");

            Console.WriteLine("==========");

            // Task 5
            MyQueue<int> queue = new MyQueue<int>();
            queue.Enqueue(10);
            queue.Enqueue(20);
            queue.Enqueue(30);
            Console.WriteLine($"Queue Count: {queue.Count}, Peek: {queue.Peek()}");
            Console.WriteLine($"Dequeue: {queue.Dequeue()}");
            Console.WriteLine($"Dequeue: {queue.Dequeue()}");
            Console.WriteLine($"Queue Count after dequeues: {queue.Count}");

            Console.WriteLine("==========");

            // Task 6
            List<int> nums = new List<int> { 2, 5, 12, 18, 25, 30, 7 };
            List<int> filteredNums = FilterByTwoCriteria(
                nums,
                n => n % 2 == 0,
                n => n > 10
            );
            Console.Write("Even and > 10: ");
            foreach (int n in filteredNums)
            {
                Console.Write(n + " ");
            }
            Console.WriteLine();

            List<string> words = new List<string> { "cat", "apple", "banana", "avocado", "dog" };
            List<string> filteredWords = FilterByTwoCriteria(
                words,
                w => w.Length >= 5,
                w => w.StartsWith("a")
            );
            Console.Write("Length >= 5 and starts with 'a': ");
            foreach (string w in filteredWords)
            {
                Console.Write(w + " ");
            }
            Console.WriteLine();
        }

        static T MaxOfThree<T>(T a, T b, T c) where T : IComparable<T>
        {
            T max = a;
            if (b.CompareTo(max) > 0)
            {
                max = b;
            }
            if (c.CompareTo(max) > 0)
            {
                max = c;
            }
            return max;
        }

        static T MinOfThree<T>(T a, T b, T c) where T : IComparable<T>
        {
            T min = a;
            if (b.CompareTo(min) < 0)
            {
                min = b;
            }
            if (c.CompareTo(min) < 0)
            {
                min = c;
            }
            return min;
        }

        static T SumArray<T>(T[] arr)
        {
            dynamic sum = default(T);
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            return (T)sum;
        }

        static List<T> FilterByTwoCriteria<T>(List<T> items, Predicate<T> firstPredicate, Predicate<T> secondPredicate)
        {
            List<T> result = new List<T>();
            foreach (T item in items)
            {
                if (firstPredicate(item) && secondPredicate(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }
    }
}