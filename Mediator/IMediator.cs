using PrintQueueSystem.Models;

namespace PrintQueueSystem.Mediator
{
    public interface IMediator
    {
        void Notify(Colleague sender, string ev, Document document = null);
    }
}