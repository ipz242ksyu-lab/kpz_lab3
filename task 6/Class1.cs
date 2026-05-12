using System;
using System.Collections.Generic;
using System.Text;

namespace task_6
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            string bookText = @"ACT V
Scene I. Mantua. A Street.
Scene II. Friar Lawrence's Cell.
 Dramatis Personae
ESCALUS, Prince of Verona.
MERCUTIO, kinsman to the Prince, and friend to Romeo.";

            long memoryBefore = GC.GetTotalMemory(true);

            HtmlBookParser parser = new HtmlBookParser();
            var root = parser.Parse(bookText);

            long memoryAfter = GC.GetTotalMemory(true);

            Console.WriteLine("=== Результат HTML верстки ===");
            Console.WriteLine(root.OuterHTML());

            Console.WriteLine("\n=== Оптимізація пам'яті ===");
            Console.WriteLine($"Пам'ять, зайнята деревом: {memoryAfter - memoryBefore} байт");

        }
    }
}
