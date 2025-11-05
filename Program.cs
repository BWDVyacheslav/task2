using System;

class Program
{
    static void Main()
    {
        string str1 = "Hello World";
        string str2 = "hello world";
        string str3 = "Hello World";
        string str4 = "HELLO WORLD";
        string str5 = "Hello";
        string text = "The quick brown fox jumps over the lazy dog";

        Console.WriteLine("Compare():");
        Console.WriteLine(string.Compare(str1, str2));
        Console.WriteLine(string.Compare(str1, str3));
        Console.WriteLine(string.Compare(str1, str4, true));

        Console.WriteLine("\nEquals():");
        Console.WriteLine(str1.Equals(str2));
        Console.WriteLine(str1.Equals(str3));
        Console.WriteLine(str1.Equals(str4, StringComparison.OrdinalIgnoreCase));

        Console.WriteLine("\nCompareOrdinal():");
        Console.WriteLine(string.CompareOrdinal(str1, str2));
        Console.WriteLine(string.CompareOrdinal(str1, str3));
        Console.WriteLine(string.CompareOrdinal("a", "A"));

        Console.WriteLine("\nIndexOf():");
        Console.WriteLine(text.IndexOf("fox"));
        Console.WriteLine(text.IndexOf("cat"));
        Console.WriteLine(text.IndexOf("o"));

        Console.WriteLine("\nContains():");
        Console.WriteLine(text.Contains("brown"));
        Console.WriteLine(text.Contains("red"));
        Console.WriteLine(text.Contains("fox jumps"));

        Console.WriteLine("\nОператор ==:");
        Console.WriteLine(str1 == str2);
        Console.WriteLine(str1 == str3);
        Console.WriteLine(str1 == str4);

        Console.WriteLine("\nОператор !=:");
        Console.WriteLine(str1 != str2);
        Console.WriteLine(str1 != str3);
        Console.WriteLine(str1 != str4);
    }
}