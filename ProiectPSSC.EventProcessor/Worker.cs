using ProiectPSSC.Events;
using Microsoft.Extensions.Hosting;

namespace ProiectPSSC.Accommodation.EventProcessor
{
  internal class Worker : IHostedService
  {
    private readonly IEventListener eventListener;

    public Worker(IEventListener eventListener)
    {
      this.eventListener = eventListener;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
      Console.WriteLine("Worker started...");
      return eventListener.StartAsync("orders", "orderprocessing", cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
      Console.WriteLine("Worker stopped!");
      return eventListener.StopAsync(cancellationToken);
    }
  }
}