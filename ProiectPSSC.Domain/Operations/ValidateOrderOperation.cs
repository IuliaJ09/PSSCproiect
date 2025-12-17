using ProiectPSSC.Domain.Models;
using System;
using System.Collections.Generic;
using static ProiectPSSC.Domain.Models.Order;

namespace ProiectPSSC.Domain.Operations
{
  internal sealed class ValidateOrderOperation : OrderOperation
  {
    protected override IOrder OnUnvalidated(UnvalidatedOrder unvalidatedOrder)
    {
      (bool isValid, IEnumerable<string> validationErrors) = ValidateOrder(unvalidatedOrder);

      if (!isValid)
      {
        return new InvalidOrder(unvalidatedOrder.OrderName, unvalidatedOrder.OrderId, unvalidatedOrder.PlacementDate, validationErrors);
      }
      else
      {
        return new ValidatedOrder(unvalidatedOrder.OrderName, unvalidatedOrder.OrderId, unvalidatedOrder.PlacementDate, DateTime.UtcNow);
      }
    }

    private (bool, IEnumerable<string>) ValidateOrder(UnvalidatedOrder unvalidatedOrder)
    {
      List<string> validationErrors = [];

      // Validate order name
      if (string.IsNullOrWhiteSpace(unvalidatedOrder.OrderName))
      {
        validationErrors.Add("Order name cannot be empty.");
      }

      // Validate order ID
      if (unvalidatedOrder.OrderId <= 0)
      {
        validationErrors.Add("Order ID must be positive.");
      }

      // Validate placement date
      if (unvalidatedOrder.PlacementDate > DateTime.Now)
      {
        validationErrors.Add("Placement date cannot be in the future.");
      }

      return (validationErrors.Count == 0, validationErrors);
    }
  }
}

