using ProiectPSSC.Domain.Models;
using System;
using System.Collections.Generic;
using static ProiectPSSC.Domain.Models.Order;

namespace ProiectPSSC.Domain.Operations
{
  internal sealed class InvoiceOrderOperation : OrderOperation
  {
    protected override IOrder OnValidated(ValidatedOrder validatedOrder)
    {
      (bool isValid, IEnumerable<string> invoicingErrors) = PerformInvoicing(validatedOrder);

      if (!isValid)
      {
        return new InvalidOrder(validatedOrder.OrderName, validatedOrder.OrderId, validatedOrder.PlacementDate, invoicingErrors);
      }
      else
      {
        return new InvoicedOrder(validatedOrder.OrderName, validatedOrder.OrderId, validatedOrder.PlacementDate, validatedOrder.ValidationDate, DateTime.UtcNow);
      }
    }

    private (bool, IEnumerable<string>) PerformInvoicing(ValidatedOrder validatedOrder)
    {
      List<string> invoicingErrors = [];

      // Check customer credit limit (simplified business logic)
      if (validatedOrder.OrderId > 1000)
      {
        invoicingErrors.Add("Customer credit limit exceeded for this order.");
      }

      // Check order amount (simplified)
      if (validatedOrder.OrderName.Length < 3)
      {
        invoicingErrors.Add("Order name must be at least 3 characters for invoicing.");
      }

      return (invoicingErrors.Count == 0, invoicingErrors);
    }
  }
}

