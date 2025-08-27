using System;
using System.IO; // Needed for file handling

namespace Enums_Heath_Karter
{
    // Global enum for Months (starts at 1 instead of 0)
    enum Months
    {
        Jan = 1,
        Feb,
        Mar,
        Apr,
        May,
        Jun,
        Jul,
        Aug,
        Sep,
        Oct,
        Nov,
        Dec
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Create and assign birthday values
            int myBirthMonth = (int)Months.Apr;   // Example: April
            int myBirthDay = 15;                  // Example: 15th
            int myBirthYear = 1990;               // Example: 1990

            // Create birth date string
            string myBirthDate = $"My birthday is on {myBirthMonth}/{myBirthDay}/{myBirthYear}.";

            // File paths
            string filePath = "myFile.txt";
            string newFilePath = "newFile.txt";

            // Step 1: Create "myFile.txt" and add some text using WriteAllText
            File.WriteAllText(filePath, "This is the first line of my file.\n");

            // Read the file and display contents
            Console.WriteLine("Contents of myFile.txt after writing:");
            Console.WriteLine(File.ReadAllText(filePath));

            // Step 2: Append text to the file using AppendAllText
            File.AppendAllText(filePath, "This is an appended line.\n");

            // Read the file again and display updated contents
            Console.WriteLine("Contents of myFile.txt after appending:");
            Console.WriteLine(File.ReadAllText(filePath));

            // Step 3: Copy "myFile.txt" to "newFile.txt"
            File.Copy(filePath, newFilePath, true); // true = overwrite if exists

            // Step 4: Append myBirthDate to "newFile.txt"
            File.AppendAllText(newFilePath, myBirthDate + "\n");

            // Read and display the contents of "newFile.txt"
            Console.WriteLine("Contents of newFile.txt after appending birth date:");
            Console.WriteLine(File.ReadAllText(newFilePath));
        }
    }
}
