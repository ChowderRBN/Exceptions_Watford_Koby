using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float myFloat = 65.4f;       // First float value
            float myOtherFloat = 0.0f;   // Second float value (initially 0, will cause divide by zero)
            float result = 0f;           // Variable to store result

            Random rand = new Random();  // Random number generator
            int myInt = rand.Next(2, 30); // Random integer between 2 and 29

            try
            {
                // Try dividing (will throw if denominator is 0)
                result = Divide(myFloat, myOtherFloat);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message); // Print exception message
                Console.WriteLine("Please enter a number other than zero.");

                // Ask user to enter a new denominator
                myOtherFloat = (float)Convert.ToDouble(Console.ReadLine());

                try
                {
                    // Try division again with new input
                    result = Divide(myFloat, myOtherFloat);
                }
                catch (Exception e2)
                {
                    // If it still fails, print error
                    Console.WriteLine(e2.Message);
                }
                finally
                {
                    // Always prints result, whether success or fail
                    Console.WriteLine("calculations completed with a result of " + result);
                }

                try
                {
                    // Check if random age is old enough
                    CheckAge(myInt);
                }
                catch
                {
                    // If underage, show error message
                    Console.WriteLine($"You are {myInt}, you are not old enough!");
                }
            }
        }

        // Divides two floats, throws if denominator is zero
        static float Divide(float x, float y)
        {
            if (y == 0)
            {
                throw new DivideByZeroException();
            }
            else
            {
                return x / y;
            }
        }

        // Checks if age is 17 or older, else throws
        static void CheckAge(int age)
        {
            if (age >= 17)
            {
                Console.WriteLine($"You are {age}, you can play mature games!");
            }
            else
            {
                throw new ArgumentException();
            }
        }
    }
}
