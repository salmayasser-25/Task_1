using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

                
            int X = 10000;
            int Y = 5000;
            Console.WriteLine($"Equation: {X} + {Y} = {X + Y:N}");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
//_________________________________________________________________
                
                 double pricePerSmall = 25;
                 double pricePerLarge = 35;
               double taxRate = 0.06;
                Console.Write("Enter number of small carpets: ");
                int numSmall = int.Parse(Console.ReadLine());
                Console.Write("Enter number of large carpets: ");
                int numLarge = int.Parse(Console.ReadLine());
                double cost = (numSmall * pricePerSmall) + (numLarge * pricePerLarge);
                double tax = cost * taxRate;
                double total = cost + tax;
                Console.WriteLine("\nEstimate for carpet cleaning service");
                Console.WriteLine($"Number of small carpets: {numSmall}");
                Console.WriteLine($"Number of large carpets: {numLarge}");
                Console.WriteLine($"Price per small carpet: ${pricePerSmall}");
                Console.WriteLine($"Price per large carpet: ${pricePerLarge}");
                Console.WriteLine($"Cost: ${cost}");
                Console.WriteLine($"Tax: ${tax}");
                Console.WriteLine($"Total estimate: ${total}");
 

                Console.ReadKey();
            }
        }


    }

