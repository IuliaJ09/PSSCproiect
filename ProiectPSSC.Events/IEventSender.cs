using System.Threading.Tasks;

namespace ProiectPSSC.Events
{
  public interface IEventSender
  {
    Task SendAsync<T>(string topicName, T @event);
  }
}
