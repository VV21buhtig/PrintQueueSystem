# PrintQueueSystem - Документация по проекту

## Содержание
1. [PrintQueueSystem.csproj](#printqueuesystemcsproj)
2. [Program.cs](#programcs)
3. [Mediator](#mediator)
   1. [Colleague.cs](#colleaguecs)
   2. [Dispatcher.cs](#dispatchercs)
   3. [IMediator.cs](#imediatorcs)
   4. [Logger.cs](#loggercs)
   5. [PrintQueue.cs](#printqueuecs)
   6. [PrintSystemMediator.cs](#printsystemmediatorcs)
   7. [Printer.cs](#printercs)
4. [Models](#models)
   1. [Document.cs](#documentcs)
5. [States](#states)
   1. [DoneState.cs](#donestatecs)
   2. [ErrorState.cs](#errorstatecs)
   3. [IDocumentState.cs](#idocumentstatecs)
   4. [NewState.cs](#newstatecs)
   5. [PrintingState.cs](#printingstatecs)

## FILE 1: Colleague.cs

<a id='colleaguecs'></a>

```csharp
﻿namespace PrintQueueSystem.Mediator
{
    public abstract class Colleague
    {
        public IMediator Mediator { get; protected set; }

        public void SetMediator(IMediator mediator)
        {
            Mediator = mediator;
        }
    }
}
```

---

## FILE 2: Dispatcher.cs

<a id='dispatchercs'></a>

```csharp
﻿using PrintQueueSystem.Models;

namespace PrintQueueSystem.Mediator
{
    public class Dispatcher : Colleague
    {
        public void CommandAddToQueue(Document document)
        {
            document.AddToQueue();
        }

        public void CommandProcessQueue()
        {
            Mediator?.Notify(this, "ProcessQueue");
        }
    }
}
```

---

## FILE 3: IMediator.cs

<a id='imediatorcs'></a>

```csharp
﻿using PrintQueueSystem.Models;

namespace PrintQueueSystem.Mediator
{
    public interface IMediator
    {
        void Notify(Colleague sender, string ev, Document document = null);
    }
}
```

---

## FILE 4: Logger.cs

<a id='loggercs'></a>

```csharp
﻿using System;
using System.Collections.Generic;

namespace PrintQueueSystem.Mediator
{
    public class Logger : Colleague
    {
        private List<string> _logs = new List<string>();

        public void WriteMessage(string message)
        {
            var logEntry = $"[{DateTime.Now:HH:mm:ss}] {message}";
            _logs.Add(logEntry);
            Console.WriteLine($"[Logger] {message}");
        }

        public List<string> GetLogs() => _logs;
    }
}
```

---

## FILE 5: PrintQueue.cs

<a id='printqueuecs'></a>

```csharp
﻿using PrintQueueSystem.Models;
using System.Collections.Generic;

namespace PrintQueueSystem.Mediator
{
    public class PrintQueue : Colleague
    {
        private Queue<Document> _queue = new Queue<Document>();

        public void EnqueueItem(Document document)
        {
            _queue.Enqueue(document);
            Mediator?.Notify(this, "Enqueued", document);
        }

        public Document DequeueItem()
        {
            return _queue.Count > 0 ? _queue.Dequeue() : null;
        }

        public bool IsEmpty => _queue.Count == 0;
    }
}
```

---

## FILE 6: PrintSystemMediator.cs

<a id='printsystemmediatorcs'></a>

```csharp
﻿using PrintQueueSystem.Models;
using PrintQueueSystem.States;

namespace PrintQueueSystem.Mediator
{
    public class PrintSystemMediator : IMediator
    {
        private readonly Printer _printer;
        private readonly PrintQueue _queue;
        private readonly Logger _logger;

        public PrintSystemMediator(Printer printer, PrintQueue queue, Logger logger)
        {
            _printer = printer;
            _queue = queue;
            _logger = logger;

            _printer.SetMediator(this);
            _queue.SetMediator(this);
            _logger.SetMediator(this);
        }

        public void Notify(Colleague sender, string ev, Document document = null)
        {
            switch (ev)
            {
                case "AddToQueue":
                    _queue.EnqueueItem(document);
                    break;

                case "Enqueued":
                    _logger.WriteMessage($"Документ '{document.Title}' помещен в очередь.");
                    break;

                case "RequestPrint":
                    document.SetState(new PrintingState());
                    var docToPrint = document;
                    _printer.StartPrint(docToPrint);
                    break;

                case "ProcessQueue":
                    if (_queue.IsEmpty)
                    {
                        _logger.WriteMessage("Очередь пуста.");
                        return;
                    }
                    var nextDoc = _queue.DequeueItem();
                    nextDoc.SetMediator(this);
                    nextDoc.Print();
                    break;

                case "PrintSuccess":
                    document.CompletePrinting();
                    _logger.WriteMessage($"Успешно напечатан '{document.Title}'.");
                    break;

                case "PrintFailed":
                    document.FailPrinting();
                    _logger.WriteMessage($"ОШИБКА печати '{document.Title}'.");
                    break;
            }
        }
    }
}
```

---

## FILE 7: Printer.cs

<a id='printercs'></a>

```csharp
﻿using PrintQueueSystem.Models;

namespace PrintQueueSystem.Mediator
{
    public class Printer : Colleague
    {
        public bool SimulateFailure { get; set; } = false;

        public void StartPrint(Document document)
        {
            Console.WriteLine($"[Принтер] Физическая печать '{document.Title}'...");

            if (SimulateFailure)
            {
                SimulateFailure = false;
                Mediator?.Notify(this, "PrintFailed", document);
            }
            else
            {
                Mediator?.Notify(this, "PrintSuccess", document);
            }
        }
    }
}
```

---

## FILE 8: Document.cs

<a id='documentcs'></a>

```csharp
﻿using PrintQueueSystem.Mediator;
using PrintQueueSystem.States;

namespace PrintQueueSystem.Models
{
    public class Document : Colleague
    {
        public string Title { get; }
        public string Content { get; }
        public IDocumentState State { get; private set; }

        public Document(string title, string content)
        {
            Title = title ?? throw new ArgumentNullException(nameof(title));
            Content = content ?? string.Empty;
            State = new NewState();
        }

        public void SetState(IDocumentState state) => State = state;

        public void Print() => State.Print(this);
        public void AddToQueue() => State.AddToQueue(this);
        public void CompletePrinting() => State.CompletePrinting(this);
        public void FailPrinting() => State.FailPrinting(this);
        public void Reset() => State.Reset(this);

        public override string ToString() => $"Document: {Title}";
    }
}
```

---

## FILE 9: PrintQueueSystem.csproj

<a id='printqueuesystemcsproj'></a>

```xml
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

---

## FILE 10: Program.cs

<a id='programcs'></a>

```csharp
﻿using PrintQueueSystem.Mediator;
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
```

---

## FILE 11: DoneState.cs

<a id='donestatecs'></a>

```csharp
﻿using PrintQueueSystem.Models;

namespace PrintQueueSystem.States
{
    public class DoneState : IDocumentState
    {
        public void Print(Document document)
        {
            Console.WriteLine("[FSM: Done] Документ уже напечатан.");
        }

        public void AddToQueue(Document document)
        {
            Console.WriteLine("[FSM: Done] Напечатанный документ нельзя добавить в очередь.");
        }

        public void CompletePrinting(Document document)
        {
            Console.WriteLine("[FSM: Done] Документ уже в финальном состоянии.");
        }

        public void FailPrinting(Document document)
        {
            Console.WriteLine("[FSM: Done] Ошибка невозможна для напечатанного документа.");
        }

        public void Reset(Document document)
        {
            document.SetState(new NewState());
            Console.WriteLine("[FSM: Done->New] Документ сброшен и готов к повторной печати.");
        }
    }
}
```

---

## FILE 12: ErrorState.cs

<a id='errorstatecs'></a>

```csharp
﻿using PrintQueueSystem.Models;

namespace PrintQueueSystem.States
{
    public class ErrorState : IDocumentState
    {
        public void Print(Document document)
        {
            Console.WriteLine("[FSM: Error] Печать невозможна из-за ошибки. Сначала сбросьте документ.");
        }

        public void AddToQueue(Document document)
        {
            Console.WriteLine("[FSM: Error] Нельзя добавить в очередь из-за ошибки. Сначала сбросьте документ.");
        }

        public void CompletePrinting(Document document)
        {
            Console.WriteLine("[FSM: Error] Ошибка не устранена.");
        }

        public void FailPrinting(Document document)
        {
            Console.WriteLine("[FSM: Error] Документ уже в состоянии ошибки.");
        }

        public void Reset(Document document)
        {
            document.SetState(new NewState());
            Console.WriteLine("[FSM: Error->New] Документ сброшен и готов к повторной печати.");
        }
    }
}
```

---

## FILE 13: IDocumentState.cs

<a id='idocumentstatecs'></a>

```csharp
﻿using PrintQueueSystem.Models;

namespace PrintQueueSystem.States
{
    public interface IDocumentState
    {
        void Print(Document document);
        void AddToQueue(Document document);
        void CompletePrinting(Document document);
        void FailPrinting(Document document);
        void Reset(Document document);
    }
}
```

---

## FILE 14: NewState.cs

<a id='newstatecs'></a>

```csharp
﻿using PrintQueueSystem.Models;

namespace PrintQueueSystem.States
{
    public class NewState : IDocumentState
    {
        public void Print(Document document)
        {
            document.Mediator?.Notify(document, "RequestPrint", document);
        }

        public void AddToQueue(Document document)
        {
            document.Mediator?.Notify(document, "AddToQueue", document);
        }

        public void CompletePrinting(Document document)
        {
            Console.WriteLine("[FSM: New] Документ ещё не печатается.");
        }

        public void FailPrinting(Document document)
        {
            Console.WriteLine("[FSM: New] Ошибка невозможна, документ не печатается.");
        }

        public void Reset(Document document)
        {
            Console.WriteLine("[FSM: New] Документ уже в состоянии New.");
        }
    }
}
```

---

## FILE 15: PrintingState.cs

<a id='printingstatecs'></a>

```csharp
﻿using PrintQueueSystem.Models;

namespace PrintQueueSystem.States
{
    public class PrintingState : IDocumentState
    {
        public void Print(Document document)
        {
            Console.WriteLine("[FSM: Printing] Документ уже печатается.");
        }

        public void AddToQueue(Document document)
        {
            Console.WriteLine("[FSM: Printing] Нельзя добавить в очередь — документ печатается.");
        }

        public void CompletePrinting(Document document)
        {
            document.SetState(new DoneState());
            Console.WriteLine("[FSM: Printing->Done] Печать завершена.");
        }

        public void FailPrinting(Document document)
        {
            document.SetState(new ErrorState());
            Console.WriteLine("[FSM: Printing->Error] Произошла ошибка печати.");
        }

        public void Reset(Document document)
        {
            Console.WriteLine("[FSM: Printing] Сброс невозможен во время печати.");
        }
    }
}
```

---

