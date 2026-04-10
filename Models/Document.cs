using PrintQueueSystem.Mediator;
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