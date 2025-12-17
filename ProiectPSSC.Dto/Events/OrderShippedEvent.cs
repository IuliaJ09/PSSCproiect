using System;
namespace ProiectPSSC.Dto.Events
{
  public record OrderShippedEvent
  {
    public string OrderName { get; init; }
    public int OrderId { get; init; }
    public DateTime PlacementDate { get; init; }
    public DateTime ValidationDate { get; init; }
    public DateTime InvoiceDate { get; init; }
    public DateTime ShipmentDate { get; init; }
  }
}
