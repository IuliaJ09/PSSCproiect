using ProiectPSSC.Domain.Models;
using System.Threading.Tasks;

namespace ProiectPSSC.Domain.Repositories
{
  public interface IOrderRepository
  {
    Task SaveOrderAsync(Order.ShippedOrder order);
  }
}

