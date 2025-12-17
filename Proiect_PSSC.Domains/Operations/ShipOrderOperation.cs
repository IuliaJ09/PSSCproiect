using Proiect_PSSC.Domains.Models;
using System.Collections.Generic;
using System.Linq;

namespace Proiect_PSSC.Domains.Operations
{
    // Clasa este sealed și moștenește din OrderOperation (pură)
    internal sealed class ShipOrderOperation : OrderOperation
    {
        // Această metodă se execută doar când starea curentă este InvoicedOrder
        protected override IOrder OnInvoiced(InvoicedOrder invoicedOrder)
        {
            (Order? shippedOrder, IEnumerable<string> shippingErrors) = ExecuteShippingChecks(invoicedOrder.Order);

            if (shippingErrors.Any())
            {
                // Similar cu InvalidExam(..., validationErrors)
                return new InvalidOrder(invoicedOrder.Order, string.Join("; ", shippingErrors));
            }
            else
            {
                // Transformăm starea în ShippedOrder
                return new ShippedOrder(invoicedOrder.Order);
            }
        }

        private static (Order?, IEnumerable<string>) ExecuteShippingChecks(Order order)
        {
            List<string> shippingErrors = new List<string>();
            
            // Verificări Granulare de Expediere
            CheckShippingAddress(order, shippingErrors);
            CheckLogisticsAvailability(order, shippingErrors);
            
            if (shippingErrors.Any())
            {
                return (null, shippingErrors);
            }
            else
            {
                // Presupunem că Order-ul este gata de expediere
                return (order, shippingErrors);
            }
        }

        // --- Metode Granulare de Expediere ---

        private static void CheckShippingAddress(Order order, List<string> errors)
        {
            // Simulare: Adresa invalidă dacă numele conține 'PO Box'.
            if (order.Name.Contains("PO Box", System.StringComparison.OrdinalIgnoreCase))
            {
                errors.Add($"Expediere eșuată: Adresa invalidă (PO Box) pentru comanda '{order.Name}'.");
            }
        }

        private static void CheckLogisticsAvailability(Order order, List<string> errors)
        {
            // Simulare: Expedierea eșuează pentru comenzile plasate în weekend (dacă data e sâmbătă sau duminică).
            if (order.PlacementDate.DayOfWeek == System.DayOfWeek.Saturday || order.PlacementDate.DayOfWeek == System.DayOfWeek.Sunday)
            {
                errors.Add($"Expediere eșuată: Logistica nu este disponibilă în weekend ({order.PlacementDate.DayOfWeek}).");
            }
        }
    }
}