using ProiectPSSC.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace ProiectPSSC.Api.Models
{
  public class InputOrder
  {
    public string OrderName { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public System.DateTime PlacementDate { get; set; }
  }
}
