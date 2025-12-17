using ProiectPSSC.Domain.Models;
using ProiectPSSC.Domain.Operations;
using ProiectPSSC.Domain.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using static ProiectPSSC.Domain.Models.Order;
using static ProiectPSSC.Domain.Models.OrderProcessedEvent;

namespace ProiectPSSC.Domain.Workflows
{
  public class ProcessOrderWorkflow
  {
    private readonly ILogger<ProcessOrderWorkflow> logger;
    private readonly IOrderRepository orderRepository;

    public ProcessOrderWorkflow(ILogger<ProcessOrderWorkflow> logger, IOrderRepository orderRepository)
    {
      this.logger = logger;
      this.orderRepository = orderRepository;
    }

    public async Task<IOrderProcessedEvent> ExecuteAsync(ProcessOrderCommand command)
    {
      try
      {
        // Execute pure business logic
        IOrder order = ExecuteBusinessLogic(command);

        // Save the order state to database if successfully shipped
        if (order is ShippedOrder shippedOrder)
        {
          await orderRepository.SaveOrderAsync(shippedOrder);
          logger.LogInformation("Order {OrderId} saved to database successfully", shippedOrder.OrderId);
        }

        // Evaluate the state of the entity and generate the appropriate event
        return order.ToEvent();
      }
      catch (Exception ex)
      {
        logger.LogError(ex, "An error occurred while processing order: {Message}", ex.Message);
        return new OrderProcessedFailedEvent($"Error: {ex.Message} - {ex.InnerException?.Message}");
      }
    }

    private static IOrder ExecuteBusinessLogic(ProcessOrderCommand command)
    {
      UnvalidatedOrder unvalidatedOrder = new(command.OrderName, command.OrderId, command.PlacementDate);

      // Chain operations: Validate -> Invoice -> Ship
      IOrder order = new ValidateOrderOperation().Transform(unvalidatedOrder);
      order = new InvoiceOrderOperation().Transform(order);
      order = new ShipOrderOperation().Transform(order);
      
      return order;
    }
  }
}
