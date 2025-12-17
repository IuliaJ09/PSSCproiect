using ProiectPSSC.Domain.Models;
using ProiectPSSC.Domain.Operations;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using static ProiectPSSC.Domain.Models.Order;
namespace ProiectPSSC.Domain.Workflows
{
  public class InvoiceOrderWorkflow
  {
    private readonly ILogger<InvoiceOrderWorkflow> logger;
    public InvoiceOrderWorkflow(ILogger<InvoiceOrderWorkflow> logger)
    {
      this.logger = logger;
    }
    public Task<IOrder> ExecuteAsync(ValidatedOrder validatedOrder)
    {
      logger.LogInformation("Starting order invoicing for OrderId: {OrderId}", validatedOrder.OrderId);
      IOrder result = new InvoiceOrderOperation().Transform(validatedOrder);
      if (result is InvoicedOrder)
      {
        logger.LogInformation("Order {OrderId} invoiced successfully", validatedOrder.OrderId);
      }
      else if (result is InvalidOrder invalidOrder)
      {
        logger.LogWarning("Order {OrderId} invoicing failed: {Reasons}", 
          validatedOrder.OrderId, string.Join(", ", invalidOrder.Reasons));
      }
      return Task.FromResult(result);
    }
  }
}
