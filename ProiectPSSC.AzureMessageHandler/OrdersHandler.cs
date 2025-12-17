using Azure.Messaging.ServiceBus;
using ProiectPSSC.Dto.Events;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;

namespace ProiectPSSC.AzureMessageHandler
{
  public class OrdersHandler
  {
    private readonly ILogger<OrdersHandler> _logger;

    public OrdersHandler(ILogger<OrdersHandler> log)
    {
      _logger = log;
    }

    [FunctionName("OrdersHandler")]
    public void Run([ServiceBusTrigger("orders", "processing")] ServiceBusReceivedMessage mySbMsg)
    {
      _logger.LogInformation($"C# ServiceBus topic trigger function processed message: {mySbMsg}");

      // Message needs to be firstly deserialized as a CloudEvent because that's how it was sent.
      // ProiectPSSC.Event.ServiceBus => ServiceBusTopicEventSender => SendAsync

      Azure.Messaging.CloudEvent orderEvent = mySbMsg.Body.ToObjectFromJson<Azure.Messaging.CloudEvent>();
      // Afterwards, the body of the event can be deserialised to an OrderProcessedEvent.
      OrderProcessedEvent order = orderEvent.Data.ToObjectFromJson<OrderProcessedEvent>();

      _logger.LogInformation($"Received message:");
      _logger.LogInformation(order.ToString());
    }
  }
}
