using System;
using System.IO;

namespace ModularWork1
{
    public class MessagePublisher
    {
        public event Action<string> OnMessageSent;
        public void Send(string message)
        {
            Console.WriteLine($"[Publisher] Надсилаю: {message}");
            OnMessageSent?.Invoke(message);
        }
    }

    public class FileLogger
    {
        private string _fileName;

        public FileLogger(string fileName)
        {
            _fileName = fileName;
        }

        public void HandleMessage(string message)
        {
            string logEntry = $"[{DateTime.Now:HH:mm:ss}] {message}";

            File.AppendAllLines(_fileName, new[] { logEntry });

            Console.WriteLine($"[Logger] Записано у файл: {logEntry}");
        }
    }

    class Program
    {
        static void Main()
        {
            string logFile = "C:\\Users\\Марина\\source\\repos\\завдання 2 кр 1\\завдання 2 кр 1\\Файл\\logPD22.txt";

            File.WriteAllText(logFile, string.Empty);

            MessagePublisher publisher = new MessagePublisher();
            FileLogger logger = new FileLogger(logFile);

            publisher.OnMessageSent += logger.HandleMessage;

            Console.WriteLine("Введіть 4 рядки тексту:");

            for (int i = 1; i <= 4; i++)
            {
                Console.Write($"{i} > ");
                string input = Console.ReadLine();
                publisher.Send(input);
            }

            Console.WriteLine("\nРоботу завершено.");
            Console.ReadKey();
        }
    }
}