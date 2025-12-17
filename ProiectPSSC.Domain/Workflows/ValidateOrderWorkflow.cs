using ProiectPSSC.Domain.Models;
using ProiectPSSC.Domain.Operations;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using static ProiectPSSC.Domain.Models.Order;
namespace ProiectPSSC.Domain.Workflows
{
  public class ValidateOrderWorkflow
  {
    private readonly ILogger<ValidateOrderWorkflow> logger;
    public ValidateOrderWorkflow(ILogger<ValidateOrderWorkflow> logger)
    {
      this.logger = logger;
    }
    public Task<IOrder> ExecuteAsync(UnvalidatedOrder unvalidatedOrder)
    {
      logger.LogInformation("Starting order validation for OrderId: {OrderId}", unvalidatedOrder.OrderId);
      IOrder result = new ValidateOrderOperation().Transform(unvalidatedOrder);
      if (result is ValidatedOrder)
      {
        logger.LogInformation("Order {OrderId} validated successfully", unvalidatedOrder.OrderId);
      }
      else if (result is InvalidOrder invalidOrder)
      {
        logger.LogWarning("Order {OrderId} validation failed: {Reasons}", 
          unvalidatedOrder.OrderId, string.Join(", ", invalidOrder.Reasons));
      }
      return Task.FromResult(result);
    }
  }
}
