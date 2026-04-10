using PrintQueueSystem.Mediator;
using PrintQueueSystem.Models;

namespace PrintQueueSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лабораторная работа 7. Паттерны State и Mediator\n");

            var printer = new Printer();
            var queue = new PrintQueue();
            var logger = new Logger();
            var mediator = new PrintSystemMediator(printer, queue, logger);

            var dispatcher = new Dispatcher();
            dispatcher.SetMediator(mediator);

            var doc1 = new Document("Отчёт", "Содержание отчёта...");
            var doc2 = new Document("План_развития", "Стратегия на год...");
            var doc3 = new Document("Бюджет", "Финансовые данные...");

            doc1.SetMediator(mediator);
            doc2.SetMediator(mediator);
            doc3.SetMediator(mediator);

            Console.WriteLine("СЦЕНАРИЙ 1: Успешная печать\n");
            dispatcher.CommandAddToQueue(doc1);
            dispatcher.CommandAddToQueue(doc2);
            dispatcher.CommandProcessQueue();
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\nСЦЕНАРИЙ 2: Ошибка принтера и восстановление\n");
            printer.SimulateFailure = true;
            dispatcher.CommandAddToQueue(doc3);
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n[Восстановление] Сброс документа после ошибки:");
            doc3.Reset();
            dispatcher.CommandAddToQueue(doc3);
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\nСЦЕНАРИЙ 3: Проверка финального состояния\n");
            Console.WriteLine($"Состояние doc1: {doc1.State.GetType().Name}");
            Console.WriteLine($"Состояние doc2: {doc2.State.GetType().Name}");
            Console.WriteLine($"Состояние doc3: {doc3.State.GetType().Name}");

            Console.WriteLine("\n[Попытка повторно напечатать готовый документ]:");
            doc1.Print();

            Console.WriteLine("\nЖурнал событий");
            foreach (var log in logger.GetLogs())
            {
                Console.WriteLine(log);
            }


        }
    }
}