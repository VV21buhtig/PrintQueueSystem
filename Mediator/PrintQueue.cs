using PrintQueueSystem.Models;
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