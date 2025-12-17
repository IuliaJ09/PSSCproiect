using System.Collections.Generic;
using ProiectPSSC.Domain.Models;
using static ProiectPSSC.Domain.Models.Order;

namespace ProiectPSSC.Domain.Operations
{
  internal sealed class ShipOrderOperation : OrderOperation
  {
    protected override IOrder OnInvoiced(InvoicedOrder invoicedOrder)
    {
      (bool isValid, IEnumerable<string> shippingErrors) = PerformShipping(invoicedOrder);

      if (!isValid)
      {
        return new InvalidOrder(invoicedOrder.OrderName, invoicedOrder.OrderId, invoicedOrder.PlacementDate, shippingErrors);
      }
      else
      {
        return new ShippedOrder(invoicedOrder.OrderName, invoicedOrder.OrderId, invoicedOrder.PlacementDate, invoicedOrder.ValidationDate, invoicedOrder.InvoiceDate, System.DateTime.UtcNow);
      }
    }

    private (bool, IEnumerable<string>) PerformShipping(InvoicedOrder invoicedOrder)
    {
      List<string> shippingErrors = [];

      // Check shipping address validity
      if (invoicedOrder.OrderName.Contains("PO Box", System.StringComparison.OrdinalIgnoreCase))
      {
        shippingErrors.Add("Cannot ship to PO Box addresses.");
      }

      // Check logistics availability (simplified)
      if (invoicedOrder.PlacementDate.DayOfWeek == System.DayOfWeek.Sunday)
      {
        shippingErrors.Add("No logistics available on Sundays.");
      }

      return (shippingErrors.Count == 0, shippingErrors);
    }
  }
}

