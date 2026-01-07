using System;

namespace BooleanComparisonApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // WHILE LOOP EXAMPLE
            bool keepRunning = true;
            int counter = 0;

            while (keepRunning)
            {
                Console.WriteLine("While loop iteration: " + counter);
                counter++;
                if (counter >= 5)
                {
                    keepRunning = false;
                }
            }

            // DO-WHILE LOOP EXAMPLE
            counter = 0;
            bool continueLoop = true;

            do
            {
                Console.WriteLine("Do-while loop iteration: " + counter);
                counter++;
                if (counter >= 3)
                {
                    continueLoop = false;
                }
            } while (continueLoop);

            Console.WriteLine("All loops are finished!");
            Console.ReadLine();
        }
    }
}

