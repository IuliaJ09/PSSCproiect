namespace ProiectPSSC.Dto.Models
{
  public record OrderDto
  {
    public string OrderName { get; init; }
    public int OrderId { get; init; }
    public System.DateTime PlacementDate { get; init; }
  }
}
