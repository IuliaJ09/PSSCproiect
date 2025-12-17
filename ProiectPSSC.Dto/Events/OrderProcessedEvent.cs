using ProiectPSSC.Dto.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProiectPSSC.Dto.Events
{
  public record OrderProcessedEvent
  {
    public string OrderName { get; init; }
    public int OrderId { get; init; }
    public DateTime PlacementDate { get; init; }
    public DateTime InvoiceDate { get; init; }
    public DateTime ShipmentDate { get; init; }

    public override string ToString()
    {
      StringBuilder stringBuilder = new();
      Console.WriteLine();
      Console.WriteLine("-----Processed Order-------");
      stringBuilder.AppendLine($"Order Name: {OrderName}");
      stringBuilder.AppendLine($"Order ID: {OrderId}");
      stringBuilder.AppendLine($"Placement Date: {PlacementDate:yyyy-MM-dd HH:mm}");
      stringBuilder.AppendLine($"Invoice Date: {InvoiceDate:yyyy-MM-dd HH:mm}");
      stringBuilder.AppendLine($"Shipment Date: {ShipmentDate:yyyy-MM-dd HH:mm}");
      stringBuilder.AppendLine();

      return stringBuilder.ToString();
    }
  }
}
