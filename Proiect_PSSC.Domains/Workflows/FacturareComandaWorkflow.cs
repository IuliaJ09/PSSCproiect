using Proiect_PSSC.Domains.Models;
using Proiect_PSSC.Domains.Operations;
using Proiect_PSSC.Domains.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Proiect_PSSC.Domains.Workflows
{
    public class FacturareComandaWorkflow
    {
        private readonly ILogger<FacturareComandaWorkflow> logger;
        private readonly IOrdersRepository ordersRepository; 

        public FacturareComandaWorkflow(ILogger<FacturareComandaWorkflow> logger, IOrdersRepository ordersRepository)
        {
            this.logger = logger;
            this.ordersRepository = ordersRepository;
        }

        /// <summary>
        /// Execută logica de facturare a comenzii validate.
        /// </summary>
        /// <param name="command">Conține starea ValidatedOrder.</param>
        /// <returns>Starea finală: InvoicedOrder sau InvalidOrder.</returns>
        public async Task<IOrder> ExecuteAsync(InvoiceOrderCommand command)
        {
            Order baseOrder = command.ValidatedOrder.Order;
            try
            {
                // 1. Input: Folosim starea ValidatedOrder primită în comandă
                IOrder orderState = command.ValidatedOrder; 
                
                // 2. Execută Logica Pură de Business: ValidatedOrder -> InvoicedOrder | InvalidOrder
                IOrder invoicedState = new InvoiceOrderOperation().Transform(orderState);
                
                // 3. Salvare Stare Nouă (Dacă este de succes)
                if (invoicedState is InvoicedOrder invOrder)
                {
                    // Asigură persistența stării după facturare
                    await ordersRepository.SaveOrderStateAsync(invOrder); 
                    logger.LogInformation($"Comanda ID {invOrder.Order.Id} facturată cu succes.");
                }
                else if (invoicedState is InvalidOrder iOrder)
                {
                    logger.LogWarning($"Comanda ID {iOrder.Order.Id} a eșuat la facturare: {iOrder.Reason}");
                }

                // 4. Returnează starea finală
                return invoicedState;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Eroare neașteptată în workflow-ul FacturareComanda: ID {baseOrder.Id}");
                
                // Tratează excepțiile neașteptate
                return new InvalidOrder(baseOrder, $"Eroare neașteptată de sistem în Facturare: {ex.Message}");
            }
        }
    }
}