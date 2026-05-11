using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string text = "Національний університет Полтавська політехніка імені Юрія Кондратюка";

        Console.WriteLine("Початковий рядок:");
        Console.WriteLine(text);

        text = text.Replace(" ", "");

        Console.WriteLine("Рядок без пробілів:");
        Console.WriteLine(text);
    }
}
