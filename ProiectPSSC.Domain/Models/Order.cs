using System;
using System.Collections.Generic;

namespace ProiectPSSC.Domain.Models
{
  public static class Order
  {
    public interface IOrder { }

    public record UnvalidatedOrder : IOrder
    {
      public UnvalidatedOrder(string orderName, int orderId, DateTime placementDate)
      {
        OrderName = orderName;
        OrderId = orderId;
        PlacementDate = placementDate;
      }

      public string OrderName { get; }
      public int OrderId { get; }
      public DateTime PlacementDate { get; }
    }

    public record InvalidOrder : IOrder
    {
      internal InvalidOrder(string orderName, int orderId, DateTime placementDate, IEnumerable<string> reasons)
      {
        OrderName = orderName;
        OrderId = orderId;
        PlacementDate = placementDate;
        Reasons = reasons;
      }

      public string OrderName { get; }
      public int OrderId { get; }
      public DateTime PlacementDate { get; }
      public IEnumerable<string> Reasons { get; }
    }

    public record ValidatedOrder : IOrder
    {
      public ValidatedOrder(string orderName, int orderId, DateTime placementDate, DateTime validationDate)
      {
        OrderName = orderName;
        OrderId = orderId;
        PlacementDate = placementDate;
        ValidationDate = validationDate;
      }

      public string OrderName { get; }
      public int OrderId { get; }
      public DateTime PlacementDate { get; }
      public DateTime ValidationDate { get; }
    }

    public record InvoicedOrder : IOrder
    {
      public InvoicedOrder(string orderName, int orderId, DateTime placementDate, DateTime validationDate, DateTime invoiceDate)
      {
        OrderName = orderName;
        OrderId = orderId;
        PlacementDate = placementDate;
        ValidationDate = validationDate;
        InvoiceDate = invoiceDate;
      }

      public string OrderName { get; }
      public int OrderId { get; }
      public DateTime PlacementDate { get; }
      public DateTime ValidationDate { get; }
      public DateTime InvoiceDate { get; }
    }

    public record ShippedOrder : IOrder
    {
      internal ShippedOrder(string orderName, int orderId, DateTime placementDate, DateTime validationDate, DateTime invoiceDate, DateTime shipmentDate)
      {
        OrderName = orderName;
        OrderId = orderId;
        PlacementDate = placementDate;
        ValidationDate = validationDate;
        InvoiceDate = invoiceDate;
        ShipmentDate = shipmentDate;
      }

      public string OrderName { get; }
      public int OrderId { get; }
      public DateTime PlacementDate { get; }
      public DateTime ValidationDate { get; }
      public DateTime InvoiceDate { get; }
      public DateTime ShipmentDate { get; }
    }
  }
}
