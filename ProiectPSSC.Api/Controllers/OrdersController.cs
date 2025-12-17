using ProiectPSSC.Api.Models;
using ProiectPSSC.Dto.Events;
using ProiectPSSC.Events;
using ProiectPSSC.Domain.Models;
using ProiectPSSC.Domain.Workflows;
using Microsoft.AspNetCore.Mvc;
using static ProiectPSSC.Domain.Models.OrderProcessedEvent;

namespace ProiectPSSC.Api.Controllers
{
  [ApiController]
  [Route("[controller]")]
  public class OrdersController : ControllerBase
  {
    private readonly ILogger<OrdersController> logger;
    private readonly ProcessOrderWorkflow processOrderWorkflow;
    private readonly IEventSender eventSender;

    public OrdersController(
      ILogger<OrdersController> logger,
      ProcessOrderWorkflow processOrderWorkflow,
      IEventSender eventSender)
    {
      this.logger = logger;
      this.processOrderWorkflow = processOrderWorkflow;
      this.eventSender = eventSender;
    }

    [HttpPost("process")]
    public async Task<IActionResult> ProcessOrder([FromBody] InputOrder order)
    {
      ProcessOrderCommand command = new(order.OrderName, order.OrderId, order.PlacementDate);
      IOrderProcessedEvent workflowResult = await processOrderWorkflow.ExecuteAsync(command);

      IActionResult response = workflowResult switch
      {
        OrderProcessedSucceededEvent @event => await PublishOrderEvent(@event),
        OrderProcessedFailedEvent @event => BadRequest(@event.Reasons),
        _ => throw new NotImplementedException()
      };

      return response;
    }

    private Task<IActionResult> PublishOrderEvent(OrderProcessedSucceededEvent successEvent)
    {
      // Service Bus disabled for testing - uncomment below to enable event publishing
      /*
      await eventSender.SendAsync("orders", new Example.Dto.Events.OrderProcessedEvent()
      {
        OrderName = successEvent.OrderName,
        OrderId = successEvent.OrderId,
        PlacementDate = successEvent.PlacementDate,
        InvoiceDate = successEvent.InvoiceDate,
        ShipmentDate = successEvent.ShipmentDate
      });
      */

      return Task.FromResult<IActionResult>(Ok(new
      {
        message = "Order processed successfully",
        orderName = successEvent.OrderName,
        orderId = successEvent.OrderId,
        placementDate = successEvent.PlacementDate,
        invoiceDate = successEvent.InvoiceDate,
        shipmentDate = successEvent.ShipmentDate
      }));
    }
  }
}
