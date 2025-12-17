using ProiectPSSC.Events;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace ProiectPSSC.Api.Services
{
  /// <summary>
  /// Null implementation of IEventSender - used when Service Bus is not configured
  /// Events are logged but not sent anywhere
  /// This is used because the workflow is SYNCHRONOUS (Validate → Invoice → Ship)
  /// and does not need asynchronous message passing
  /// </summary>
  public class NullEventSender : IEventSender
  {
    private readonly ILogger<NullEventSender> logger;

    public NullEventSender(ILogger<NullEventSender> logger)
    {
      this.logger = logger;
    }

    public Task SendAsync<T>(string topicName, T @event)
    {
      logger.LogInformation(
        "Service Bus not configured - Event NOT sent to topic '{TopicName}': {@Event}",
        topicName, @event);
      
      return Task.CompletedTask;
    }
  }
}
