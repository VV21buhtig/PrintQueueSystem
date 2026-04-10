using PrintQueueSystem.Models;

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