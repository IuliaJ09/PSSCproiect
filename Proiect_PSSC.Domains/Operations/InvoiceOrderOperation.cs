using Proiect_PSSC.Domains.Models;
using System.Collections.Generic;
using System.Linq;

namespace Proiect_PSSC.Domains.Operations
{
    internal sealed class InvoiceOrderOperation : OrderOperation
    {
        // Această metodă se execută doar când starea curentă este ValidatedOrder
        protected override IOrder OnValidated(ValidatedOrder validatedOrder)
        {
            (Order? invoicedOrder, IEnumerable<string> invoicingErrors) = ExecuteInvoicingChecks(validatedOrder.Order);

            if (invoicingErrors.Any())
            {
                // Similar cu InvalidExam(..., validationErrors)
                return new InvalidOrder(validatedOrder.Order, string.Join("; ", invoicingErrors));
            }
            else
            {
                // Transformăm starea în InvoicedOrder
                return new InvoicedOrder(validatedOrder.Order);
            }
        }

        private static (Order?, IEnumerable<string>) ExecuteInvoicingChecks(Order order)
        {
            List<string> invoicingErrors = new List<string>();
            
            // Verificări Granulare de Facturare
            CheckCustomerCreditLimit(order, invoicingErrors);
            CheckTaxCalculation(order, invoicingErrors); // Acum apelul funcționează

            if (invoicingErrors.Any())
            {
                return (null, invoicingErrors);
            }
            else
            {
                // Presupunem că dacă nu sunt erori, Order-ul poate fi facturat
                return (order, invoicingErrors);
            }
        }

        // --- Metode Granulare de Facturare ---

        private static void CheckCustomerCreditLimit(Order order, List<string> errors)
        {
            // Simulare: Comanda eșuează facturarea dacă ID-ul (simulând CustomerID) este un număr par mare.
            if (order.Id % 100 == 0 && order.Id > 500)
            {
                errors.Add($"Facturare eșuată: Limita de credit depășită pentru ID {order.Id}.");
            }
        }

        // CORECTAT: A fost eliminat 'void' duplicat
        private static void CheckTaxCalculation(Order order, List<string> errors)
        {
            // Simulare: Verificarea fiscală eșuează dacă numele conține 'TaxFree'.
            if (order.Name.Contains("TaxFree"))
            {
                errors.Add($"Facturare eșuată: Verificare fiscală necesară pentru comanda '{order.Name}'.");
            }
        }
    }
}