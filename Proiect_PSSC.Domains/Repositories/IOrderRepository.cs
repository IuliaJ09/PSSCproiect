using Proiect_PSSC.Domains.Models;
using System.Threading.Tasks;

namespace Proiect_PSSC.Domains.Repositories
{
    // IOrdersRepository definește contractul de persistență pentru entitatea Order.
    // Metodele returnează Task<...> pentru a suporta operațiile asincrone (IO).
    public interface IOrdersRepository
    {
        /// <summary>
        /// Salvează starea finală sau intermediară a agregatului Order.
        /// În DDD, se salvează de obicei întregul agregat, nu doar starea (IOrder).
        /// </summary>
        /// <param name="orderState">Starea agregatului Order (ex: ValidatedOrder, InvoicedOrder).</param>
        Task SaveOrderStateAsync(IOrder orderState);

        /// <summary>
        /// Întoarce obiectul de bază Order din baza de date după ID.
        /// </summary>
        /// <param name="orderId">ID-ul comenzii.</param>
        /// <returns>Obiectul Order de bază, sau null.</returns>
        Task<Order?> GetOrderByIdAsync(int orderId);

        // Pot fi adăugate și alte metode necesare pentru a verifica starea comenzilor,
        // de exemplu, pentru a preveni re-procesarea:
        // Task<bool> IsOrderProcessedAsync(int orderId);
    }
}