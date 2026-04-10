using PrintQueueSystem.Models;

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