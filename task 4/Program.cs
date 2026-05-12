using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Lab2_Proxy
{
    public interface ITextReader
    {
        char[][] ReadText(string filePath);
    }

    public class SmartTextReader : ITextReader
    {
        public char[][] ReadText(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            char[][] result = new char[lines.Length][];

            for (int i = 0; i < lines.Length; i++)
            {
                result[i] = lines[i].ToCharArray();
            }

            return result;
        }
    }

    public class SmartTextChecker : ITextReader
    {
        private readonly SmartTextReader _realReader;

        public SmartTextChecker(SmartTextReader reader)
        {
            _realReader = reader;
        }

        public char[][] ReadText(string filePath)
        {
            Console.WriteLine($"[LOG]: Спроба відкриття файлу: {filePath}");

            char[][] content = _realReader.ReadText(filePath);

            Console.WriteLine($"[LOG]: Файл '{filePath}' успішно прочитано.");

            int totalChars = content.Sum(row => row.Length);
            Console.WriteLine($"[LOG]: Кількість рядків: {content.Length}");
            Console.WriteLine($"[LOG]: Загальна кількість символів: {totalChars}");

            Console.WriteLine($"[LOG]: Закриття файлу: {filePath}");
            return content;
        }
    }

    public class SmartTextReaderLocker : ITextReader
    {
        private readonly ITextReader _reader;
        private readonly Regex _lockPattern;

        public SmartTextReaderLocker(ITextReader reader, string pattern)
        {
            _reader = reader;
            _lockPattern = new Regex(pattern);
        }

        public char[][] ReadText(string filePath)
        {
            if (_lockPattern.IsMatch(filePath))
            {
                Console.WriteLine($"[SECURITY]: Access denied to file '{filePath}'!");
                return null;
            }

            return _reader.ReadText(filePath);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string publicFile = "public.txt";
            string secretFile = "secret_data.txt";
            File.WriteAllText(publicFile, "Hello\nWorld");
            File.WriteAllText(secretFile, "Top secret information");

            Console.WriteLine("=== Демонстрація шаблону Проксі ===\n");

            SmartTextReader realReader = new SmartTextReader();
            ITextReader checker = new SmartTextChecker(realReader);

            ITextReader locker = new SmartTextReaderLocker(checker, "secret");

            Console.WriteLine("--- Тест 1: Публічний файл ---");
            var content1 = locker.ReadText(publicFile);

            Console.WriteLine("\n--- Тест 2: Секретний файл ---");
            var content2 = locker.ReadText(secretFile);

            File.Delete(publicFile);
            File.Delete(secretFile);

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}