using ProiectPSSC.Domain.Models;
using ProiectPSSC.Domain.Operations;
using ProiectPSSC.Domain.Repositories;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using static ProiectPSSC.Domain.Models.Order;
namespace ProiectPSSC.Domain.Workflows
{
  public class ShipOrderWorkflow
  {
    private readonly ILogger<ShipOrderWorkflow> logger;
    private readonly IOrderRepository orderRepository;
    public ShipOrderWorkflow(ILogger<ShipOrderWorkflow> logger, IOrderRepository orderRepository)
    {
      this.logger = logger;
      this.orderRepository = orderRepository;
    }
    public async Task<IOrder> ExecuteAsync(InvoicedOrder invoicedOrder)
    {
      logger.LogInformation("Starting order shipping for OrderId: {OrderId}", invoicedOrder.OrderId);
      IOrder result = new ShipOrderOperation().Transform(invoicedOrder);
      if (result is ShippedOrder shippedOrder)
      {
        logger.LogInformation("Order {OrderId} shipped successfully", invoicedOrder.OrderId);
        await orderRepository.SaveOrderAsync(shippedOrder);
        logger.LogInformation("Order {OrderId} saved to database", shippedOrder.OrderId);
      }
      else if (result is InvalidOrder invalidOrder)
      {
        logger.LogWarning("Order {OrderId} shipping failed: {Reasons}", 
          invoicedOrder.OrderId, string.Join(", ", invalidOrder.Reasons));
      }
      return result;
    }
  }
}
