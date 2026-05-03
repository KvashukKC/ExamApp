// Файл: Logger.cs
using System;
using System.IO;

namespace ExamApp
{
    public class Logger
    {
        // 1. Статическая переменная для хранения ЕДИНСТВЕННОГО экземпляра
        private static Logger _instance;

        // 2. Объект-заглушка для синхронизации потоков (чтобы программа не зависла)
        private static readonly object _lock = new object();

        // 3. ПРИВАТНЫЙ КОНСТРУКТОР
        // Это главная фишка Синглтона. Никто не сможет написать: new Logger()
        private Logger()
        {
            // Здесь можно было бы создать файл, если его нет, 
            // но метод File.AppendAllText делает это автоматически.
        }

        // 4. Глобальная точка доступа к нашему логгеру
        public static Logger Instance
        {
            get
            {
                // Блокируем доступ для других окон/потоков, пока одно работает
                lock (_lock)
                {
                    // Если логгера еще нет - создаем его. Если есть - отдаем существующий.
                    if (_instance == null)
                    {
                        _instance = new Logger();
                    }
                    return _instance;
                }
            }
        }

        // 5. Обычный метод для записи текста в файл
        public void Log(string message)
        {
            string time = DateTime.Now.ToString("HH:mm:ss");
            string formattedMessage = $"[{time}] {message}\n";

            // AppendAllText открывает файл, дописывает текст и сразу закрывает его
            File.AppendAllText("application_log.txt", formattedMessage);
        }
    }
}
//