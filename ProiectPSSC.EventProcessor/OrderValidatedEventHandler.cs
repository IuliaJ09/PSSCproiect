using ProiectPSSC.Dto.Events;
using ProiectPSSC.Events;
using ProiectPSSC.Events.Models;
using ProiectPSSC.Domain.Workflows;
using Microsoft.Extensions.Logging;
using static ProiectPSSC.Domain.Models.Order;

namespace ProiectPSSC.EventProcessor
{
  /// <summary>
  /// Handles OrderValidatedEvent and triggers invoicing (Step 2)
  /// </summary>
  internal class OrderValidatedEventHandler : AbstractEventHandler<OrderValidatedEvent>
  {
    private readonly ILogger<OrderValidatedEventHandler> logger;
    private readonly InvoiceOrderWorkflow invoiceWorkflow;
    private readonly IEventSender eventSender;

    public OrderValidatedEventHandler(
      ILogger<OrderValidatedEventHandler> logger,
      InvoiceOrderWorkflow invoiceWorkflow,
      IEventSender eventSender)
    {
      this.logger = logger;
      this.invoiceWorkflow = invoiceWorkflow;
      this.eventSender = eventSender;
    }

    public override string[] EventTypes => new[] { typeof(OrderValidatedEvent).Name };

    protected override async Task<EventProcessingResult> OnHandleAsync(OrderValidatedEvent eventData)
    {
      logger.LogInformation("Received OrderValidatedEvent for OrderId: {OrderId}", eventData.OrderId);

      var validatedOrder = new ValidatedOrder(
        eventData.OrderName,
        eventData.OrderId,
        eventData.PlacementDate,
        eventData.ValidationDate);

      var result = await invoiceWorkflow.ExecuteAsync(validatedOrder);

      if (result is InvoicedOrder invoicedOrder)
      {
        // Publish OrderInvoicedEvent to trigger shipping
        await eventSender.SendAsync("orders", new OrderInvoicedEvent
        {
          OrderName = invoicedOrder.OrderName,
          OrderId = invoicedOrder.OrderId,
          PlacementDate = invoicedOrder.PlacementDate,
          ValidationDate = invoicedOrder.ValidationDate,
          InvoiceDate = invoicedOrder.InvoiceDate
        });

        logger.LogInformation("Published OrderInvoicedEvent for OrderId: {OrderId}", invoicedOrder.OrderId);
        return EventProcessingResult.Completed;
      }
      else if (result is InvalidOrder invalidOrder)
      {
        logger.LogError("Order invoicing failed for OrderId: {OrderId}. Reasons: {Reasons}",
          invalidOrder.OrderId, string.Join(", ", invalidOrder.Reasons));
        return EventProcessingResult.Failed;
      }

      logger.LogError("Unexpected order state after invoicing");
      return EventProcessingResult.Failed;
    }
  }
}

