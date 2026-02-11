
    using System;

namespace ConsoleAppAlgorithms
{
        internal class Program
        {
            static void Main(string[] args)
            {
                
                // PROBLEM 1: Flowerbed
                
                Console.WriteLine("FLOWERBED PROBLEM");

                int[] flowerbed = { 1, 0, 0, 0, 1 };

                Console.Write("Enter number of flowers to plant: ");
                int n = int.Parse(Console.ReadLine());

                bool result1 = CanPlaceFlowers(flowerbed, n);
                Console.WriteLine("Can plant flowers? " + result1);

                Console.WriteLine();

                
                // PROBLEM 2: Climbing Stairs
               
                Console.Write("Enter number of steps: ");
                int steps = int.Parse(Console.ReadLine());

                int result2 = ClimbStairs(steps);
                Console.WriteLine("Number of ways to climb: " + result2);
            }

            
            // Problem 1 Method
            static bool CanPlaceFlowers(int[] flowerbed, int n)
            {
                for (int i = 0; i < flowerbed.Length; i++)
                {
                    if (flowerbed[i] == 0)
                    {
                        bool leftEmpty = (i == 0) || flowerbed[i - 1] == 0;
                        bool rightEmpty = (i == flowerbed.Length - 1) || flowerbed[i + 1] == 0;

                        if (leftEmpty && rightEmpty)
                        {
                            flowerbed[i] = 1;
                            n--;

                            if (n == 0)
                                return true;
                        }
                    }
                }

                return n <= 0;
            }

            
            // Problem 2 Method
            static int ClimbStairs(int n)
            {
                if (n <= 2)
                    return n;

                int first = 1;
                int second = 2;

                for (int i = 3; i <= n; i++)
                {
                    int third = first + second;
                    first = second;
                    second = third;
                }

                return second;
            }
        }
    }
