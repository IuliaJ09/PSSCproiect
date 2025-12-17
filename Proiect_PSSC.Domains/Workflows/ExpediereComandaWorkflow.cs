using Proiect_PSSC.Domains.Models;
using Proiect_PSSC.Domains.Operations;
using Proiect_PSSC.Domains.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Proiect_PSSC.Domains.Workflows
{
    public class ExpediereComandaWorkflow
    {
        private readonly ILogger<ExpediereComandaWorkflow> logger;
        private readonly IOrdersRepository ordersRepository; 

        public ExpediereComandaWorkflow(ILogger<ExpediereComandaWorkflow> logger, IOrdersRepository ordersRepository)
        {
            this.logger = logger;
            this.ordersRepository = ordersRepository;
        }

        /// <summary>
        /// Execută logica de expediere a comenzii facturate.
        /// </summary>
        /// <param name="command">Conține starea InvoicedOrder.</param>
        /// <returns>Starea finală: ShippedOrder sau InvalidOrder.</returns>
        public async Task<IOrder> ExecuteAsync(ShipOrderCommand command)
        {
            Order baseOrder = command.InvoicedOrder.Order;
            try
            {
                // 1. Input: Folosim starea InvoicedOrder primită în comandă
                IOrder orderState = command.InvoicedOrder;
                
                // 2. Execută Logica Pură de Business: InvoicedOrder -> ShippedOrder | InvalidOrder
                IOrder shippedState = new ShipOrderOperation().Transform(orderState);
                
                // 3. Salvare Stare Nouă (Starea finală de succes)
                if (shippedState is ShippedOrder sOrder)
                {
                    // Asigură persistența stării după expediere (starea finală)
                    await ordersRepository.SaveOrderStateAsync(sOrder); 
                    logger.LogInformation($"Comanda ID {sOrder.Order.Id} expediată cu succes. Flux finalizat.");
                }
                else if (shippedState is InvalidOrder iOrder)
                {
                    logger.LogWarning($"Comanda ID {iOrder.Order.Id} a eșuat la expediere: {iOrder.Reason}");
                }

                // 4. Returnează starea finală
                return shippedState;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Eroare neașteptată în workflow-ul ExpediereComanda: ID {baseOrder.Id}");
                
                // Tratează excepțiile neașteptate
                return new InvalidOrder(baseOrder, $"Eroare neașteptată de sistem în Expediere: {ex.Message}");
            }
        }
    }
}