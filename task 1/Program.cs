using System;

namespace Lab2_Adapter
{

    public class Logger
    {
        public void Log(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[LOG]: {message}");
            Console.ResetColor();
        }

        public void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR]: {message}");
            Console.ResetColor();
        }

        public void Warn(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[WARN]: {message}");
            Console.ResetColor();
        }
    }

    public class FileWriter
    {
        public void Write(string text)
        {
            Console.Write(text);
        }

        public void WriteLine(string text)
        {
            Console.WriteLine($">> Запис у файл: {text}");
        }
    }

    public interface ILogger
    {
        void Log(string message);
        void Error(string message);
        void Warn(string message);
    }

    public class FileLoggerAdapter : ILogger
    {
        private readonly FileWriter _fileWriter;

        public FileLoggerAdapter(FileWriter fileWriter)
        {
            _fileWriter = fileWriter;
        }

        public void Log(string message)
        {
            _fileWriter.WriteLine($"[INFO] {message}");
        }

        public void Error(string message)
        {
            _fileWriter.WriteLine($"[CRITICAL ERROR] {message}");
        }

        public void Warn(string message)
        {
            _fileWriter.WriteLine($"[WARNING] {message}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Робота стандартного Logger (Консоль) ===");
            Logger consoleLogger = new Logger();
            consoleLogger.Log("Система запущена.");
            consoleLogger.Warn("Мало пам'яті.");
            consoleLogger.Error("Критичний збій!");

            Console.WriteLine();
            Console.WriteLine("=== Робота FileLoggerAdapter (через FileWriter) ===");
            FileWriter fileWriter = new FileWriter();
            ILogger fileLogger = new FileLoggerAdapter(fileWriter);

            fileLogger.Log("Користувач увійшов у систему.");
            fileLogger.Warn("Несприятливий вхід.");
            fileLogger.Error("Доступ заборонено.");

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}
