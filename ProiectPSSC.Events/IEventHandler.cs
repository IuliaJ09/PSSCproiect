using System.Threading.Tasks;
using CloudNative.CloudEvents;
using ProiectPSSC.Events.Models;

namespace ProiectPSSC.Events
{
    public interface IEventHandler
    {
        string[] EventTypes { get; }

        Task<EventProcessingResult> HandleAsync(CloudEvent cloudEvent);
    }
}
