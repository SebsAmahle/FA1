using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FA1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ask user to enter student name
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();

            // Call method to get marks for each subject
            double mark1 = GetMark("Subject 1");
            double mark2 = GetMark("Subject 2");
            double mark3 = GetMark("Subject 3");

            // Add all marks together
            double total = mark1 + mark2 + mark3;

            // Calculate average
            double average = total / 3;

            // Variable to store PASS or FAIL
            string result;

            // Check if average is 50 or more
            if (average >= 50)
            {
                result = "PASS";
            }
            else
            {
                result = "FAIL";
            }

            // Display student results
            Console.WriteLine("\n----- Student Results -----");

            // Show student name
            Console.WriteLine("Name: " + name);

            // Show total marks
            Console.WriteLine("Total Marks: " + total);

            // Show average
            Console.WriteLine("Average Marks: " + average);

            // Show final result
            Console.WriteLine("Result: " + result);

            // Display current date and time
            Console.WriteLine("Results issued at: " + DateTime.Now);

            // Keeps console open until user presses Enter
            Console.ReadLine();
        }

        // Method used to validate marks input
        static double GetMark(string subject)
        {
            // Variable to store the mark
            double mark;

            // Loop runs until correct input is entered
            while (true)
            {
                // Ask user to enter mark
                Console.Write("Enter marks for " + subject + ": ");

                // Store user input
                string input = Console.ReadLine();

                // Check if input is numeric
                if (double.TryParse(input, out mark))
                {
                    // Return valid mark
                    return mark;
                }
                else
                {
                    // Error message for invalid input
                    Console.WriteLine("Invalid input! Please enter a numeric value.");
                }
            }
        }
    }
}