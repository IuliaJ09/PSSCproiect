using Proiect_PSSC.Domains.Models;
using Proiect_PSSC.Domains.Operations;
using Microsoft.Extensions.Logging;
using Proiect_PSSC.Domains.Repositories;
using System;
using System.Threading.Tasks;

namespace Proiect_PSSC.Domains.Workflows
{
    public class ProcesareComandaWorkflow
    {
        private readonly ILogger<ProcesareComandaWorkflow> logger;
        private readonly IOrdersRepository ordersRepository; 

        // Adăugăm OrdersRepository, chiar dacă îl folosim minimal
        public ProcesareComandaWorkflow(ILogger<ProcesareComandaWorkflow> logger, IOrdersRepository ordersRepository)
        {
            this.logger = logger;
            this.ordersRepository = ordersRepository;
        }

        // Returnează IOrder, care va fi ValidatedOrder sau InvalidOrder
        public async Task<IOrder> ExecuteAsync(ProcessOrderCommand command)
        {
            try
            {
                // 1. Încărcare Stare (Input)
                IOrder orderState = new UnvalidatedOrder(command.Order);

                // 2. Execută Logica Pură de Business (Transformări)
                IOrder validatedState = new ValidateOrderOperation().Transform(orderState);

                // 3. Salvare Stare Nouă (Dacă este necesar, deși prima etapă nu salvează de obicei)
                // Exemplu: await ordersRepository.SaveOrderStateAsync(validatedState); 

                // 4. Returnează starea finală
                if (validatedState is ValidatedOrder vOrder)
                {
                    logger.LogInformation($"Comanda ID {vOrder.Order.Id} validată cu succes.");
                }
                else if (validatedState is InvalidOrder iOrder)
                {
                    logger.LogWarning($"Comanda ID {iOrder.Order.Id} a eșuat la validare: {iOrder.Reason}");
                }

                return validatedState;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Eroare neașteptată în workflow-ul ProcesareComanda: ID {command.Order.Id}");
                
                // În caz de excepție neașteptată, returnăm o stare de eșec
                return new InvalidOrder(command.Order, $"Eroare neașteptată de sistem: {ex.Message}");
            }
        }
    }
}