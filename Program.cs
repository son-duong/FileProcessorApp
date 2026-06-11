using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string inputPath = "../../../data/input.txt";
        string outputPath = "../../../out/output.txt";

        if (!File.Exists(inputPath))
        {
            Console.WriteLine("input.txt not found.");
            return;
        }

        // Read content from input.txt
        string content = File.ReadAllText(inputPath);

        // Use generic method to capitalize
        string result = CapitalizeWords(content);

        // Write result to output.txt
        File.WriteAllText(outputPath, result);

        Console.WriteLine("File processed successfully!");
    }

    // ✅ Generic method
    public static string CapitalizeWords<T>(T input) where T : IEnumerable<char>
    {
        string text = new string(input.ToArray());
        StringBuilder sb = new StringBuilder();

        bool isNewWord = true;

        foreach (char c in text)
        {
            if (char.IsWhiteSpace(c))
            {
                sb.Append(c);
                isNewWord = true;
            }
            else
            {
                if (isNewWord)
                {
                    sb.Append(char.ToUpper(c));
                    isNewWord = false;
                }
                else
                {
                    sb.Append(char.ToLower(c));
                }
            }
        }

        return sb.ToString();
    }
}