using ProiectPSSC.Dto.Events;
using ProiectPSSC.Events;
using ProiectPSSC.Events.Models;

namespace ProiectPSSC.Accommodation.EventProcessor
{
  internal class OrderProcessedEventHandler : AbstractEventHandler<OrderProcessedEvent>
  {
    public override string[] EventTypes => new string[] { typeof(OrderProcessedEvent).Name };

    protected override Task<EventProcessingResult> OnHandleAsync(OrderProcessedEvent eventData)
    {
      Console.WriteLine(eventData.ToString());
      return Task.FromResult(EventProcessingResult.Completed);
    }
  }
}
