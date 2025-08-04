using Microsoft.VisualBasic;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System;
using System.Collections.Generic;

namespace task2
{
    internal class Program
    {
        static void Main()
        {
            List<int> values = new List<int>();

            while (true)
            {
                Console.WriteLine("\nChoose an option:");
                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add numbers");
                Console.WriteLine("M - Display mean of numbers");
                Console.WriteLine("S - Display smallest number");
                Console.WriteLine("L - Display largest number");
                Console.WriteLine("F - Find a number");
                Console.WriteLine("C - Clear list");
                Console.WriteLine("Q - Quit");

                char choose = Convert.ToChar(Console.ReadLine().ToUpper());

                if (choose == 'Q')
                    break;

                switch (choose)
                {
                    case 'P':
                        if (values.Count == 0)
                            Console.WriteLine("Empty list");
                        else
                            for (int i = 0; i < values.Count; i++)
                                Console.WriteLine(values[i]);
                        break;

                    case 'A':
                        Console.WriteLine("Enter numbers separated by space:");
                        string[] input = Console.ReadLine().Split(" ");
                        for (int i = 0; i < input.Length; i++)
                        {
                            int number = int.Parse(input[i]);
                            values.Add(number);
                        }
                        Console.WriteLine("Numbers added successfully.");
                        break;

                    case 'M':
                        if (values.Count == 0)
                        {
                            Console.WriteLine("No numbers added");
                            break;
                        }

                        int sum = 0;
                        for (int i = 0; i < values.Count; i++)
                            sum += values[i];

                        double mean = (double)sum / values.Count;
                        Console.WriteLine($"Mean = {mean}");
                        break;

                    case 'S':
                        if (values.Count == 0)
                        {
                            Console.WriteLine("No numbers added");
                            break;
                        }

                        int smallest = values[0];
                        for (int i = 1; i < values.Count; i++)
                        {
                            int current = values[i];
                            if (current < smallest)
                                smallest = current;
                        }
                        Console.WriteLine($"Smallest number = {smallest}");
                        break;

                    case 'L':
                        if (values.Count == 0)
                        {
                            Console.WriteLine("No numbers added");
                            break;
                        }
                        int largest = values[0];
                        for (int i = 0; i < values.Count; i++)
                        {

                            int current = (values[i]);
                            if (largest < current)
                            {
                                largest = current;
                            }
                        }
                            Console.WriteLine($"largest number = {largest}");
                            break;
                    case 'F':
                        if (values.Count == 0)
                        {
                            Console.WriteLine("No numbers added");
                            break;
                        }
                        Console.WriteLine("enter number:");
                        int find =Convert.ToInt32( Console.ReadLine());
                       
                        for(int i = 0; i < values.Count; i++)
                        {
                            int num = values[i];
                            if (find == num)
                            {
                                Console.WriteLine($"your number at index:{i}");
                            }
                        }
                        break;
                    case 'C':
                        /* int[] intValues = new int[values.Length];

                         for (int i = 0; i < values.Length; i++)
                         {
                             intValues[i] = int.Parse(values[i]);
                         }
                         List<int> temp = new List<int>(intValues);
                         temp.Clear();

                         intValues = new int[100];
                         Console.WriteLine("numbers clear");
                         break;*/
                        values.Clear();
                        Console.WriteLine("List cleared.");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;


                }
            }

        }
    }
}
