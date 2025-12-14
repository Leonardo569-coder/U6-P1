using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U6_P1
{
    class SearchMethods
    {
        // -------- LINEAR SEARCH --------
        static int LinearSearch(int[] arr, int target)
        {
            for (int i = 0; i < arr.Length; i++)
                if (arr[i] == target)
                    return i;
            return -1;
        }

        // -------- BINARY SEARCH --------
        static int BinarySearch(int[] arr, int target)
        {
            int left = 0, right = arr.Length - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (arr[mid] == target)
                    return mid;
                else if (arr[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }

        // -------- MAIN --------
        static void Main()
        {
            Random rnd = new Random();
            int[] data = new int[10];

            // Generate random data
            for (int i = 0; i < data.Length; i++)
                data[i] = rnd.Next(1, 100);

            Console.WriteLine("Generated random data:");
            PrintArray(data);

            Console.Write("\nEnter a number to search: ");
            int target = int.Parse(Console.ReadLine());

            // Linear Search
            int linearResult = LinearSearch(data, target);
            Console.WriteLine(linearResult != -1
                ? $"Linear Search: Found at position {linearResult}"
                : "Linear Search: Not found");

            // Sort data for Binary Search
            Array.Sort(data);
            Console.WriteLine("\nSorted data for Binary Search:");
            PrintArray(data);

            // Binary Search
            int binaryResult = BinarySearch(data, target);
            Console.WriteLine(binaryResult != -1
                ? $"Binary Search: Found at position {binaryResult}"
                : "Binary Search: Not found");

            Console.ReadKey();
        }

        static void PrintArray(int[] arr)
        {
            foreach (int n in arr)
                Console.Write(n + " ");
            Console.WriteLine();
        }
    }
}
