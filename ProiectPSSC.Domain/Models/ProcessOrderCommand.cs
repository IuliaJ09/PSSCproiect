using System;

namespace ProiectPSSC.Domain.Models
{
  public record ProcessOrderCommand
  {
    public ProcessOrderCommand(string orderName, int orderId, DateTime placementDate)
    {
      OrderName = orderName;
      OrderId = orderId;
      PlacementDate = placementDate;
    }

    public string OrderName { get; }
    public int OrderId { get; }
    public DateTime PlacementDate { get; }
  }
}
