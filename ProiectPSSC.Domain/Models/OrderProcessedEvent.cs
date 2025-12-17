using System;
using System.Collections.Generic;
using static ProiectPSSC.Domain.Models.Order;

namespace ProiectPSSC.Domain.Models
{
  public static class OrderProcessedEvent
  {
    public interface IOrderProcessedEvent { }

    public record OrderProcessedSucceededEvent : IOrderProcessedEvent
    {
      public string OrderName { get; }
      public int OrderId { get; }
      public DateTime PlacementDate { get; }
      public DateTime InvoiceDate { get; }
      public DateTime ShipmentDate { get; }

      internal OrderProcessedSucceededEvent(string orderName, int orderId, DateTime placementDate, DateTime invoiceDate, DateTime shipmentDate)
      {
        OrderName = orderName;
        OrderId = orderId;
        PlacementDate = placementDate;
        InvoiceDate = invoiceDate;
        ShipmentDate = shipmentDate;
      }
    }

    public record OrderProcessedFailedEvent : IOrderProcessedEvent
    {
      public IEnumerable<string> Reasons { get; }

      internal OrderProcessedFailedEvent(string reason)
      {
        Reasons = [reason];
      }

      internal OrderProcessedFailedEvent(IEnumerable<string> reasons)
      {
        Reasons = reasons;
      }
    }

    public static IOrderProcessedEvent ToEvent(this IOrder order) =>
      order switch
      {
        UnvalidatedOrder _ => new OrderProcessedFailedEvent("Unexpected unvalidated state"),
        ValidatedOrder validatedOrder => new OrderProcessedFailedEvent("Unexpected validated state"),
        InvoicedOrder invoicedOrder => new OrderProcessedFailedEvent("Unexpected invoiced state"),
        InvalidOrder invalidOrder => new OrderProcessedFailedEvent(invalidOrder.Reasons),
        ShippedOrder shippedOrder => new OrderProcessedSucceededEvent(
          shippedOrder.OrderName, 
          shippedOrder.OrderId, 
          shippedOrder.PlacementDate, 
          shippedOrder.InvoiceDate, 
          shippedOrder.ShipmentDate),
        _ => throw new NotImplementedException()
      };
  }
}
