using Proiect_PSSC.Domains.Models;
using Proiect_PSSC.Domains.Exceptions;
using System.Collections.Generic;
using System.Linq;
namespace Proiect_PSSC.Domains.Operations
{
    // Clasa este "sealed" și moștenește din OrderOperation, la fel ca în exemplul dumneavoastră.
    internal sealed class ValidateOrderOperation : OrderOperation
    {
        // Deoarece Order-ul are deja validare intrinsecă (IsValidId, IsValidName, IsValidPlacementDate),
        // nu avem nevoie de un 'Func' extern ca 'checkStudentExists' în acest exemplu simplificat.

        protected override IOrder OnUnvalidated(UnvalidatedOrder unvalidatedOrder)
        {
            (Order? validatedOrder, IEnumerable<string> validationErrors) = ValidateOrderProperties(unvalidatedOrder.Order);

            if (validationErrors.Any())
            {
                // Similar cu InvalidExam(..., validationErrors)
                return new InvalidOrder(unvalidatedOrder.Order, string.Join("; ", validationErrors));
            }
            else
            {
                // Similar cu ValidatedExam(...)
                return new ValidatedOrder(validatedOrder!);
            }
        }

        // Metodă similară cu ValidateListOfGrades
        private (Order?, IEnumerable<string>) ValidateOrderProperties(Order order)
        {
            List<string> validationErrors = [];
            
            // Reutilizăm logica de validare a proprietăților din Order.cs

            // 1. Validare Nume (Logica de business suplimentară)
            ValidateNameLength(order, validationErrors);
            
            // 2. Validare ID (Logica bazată pe constructorul Order)
            ValidateIdProperty(order, validationErrors);

            // 3. Validare Dată (Logica bazată pe constructorul Order)
            ValidatePlacementDateProperty(order, validationErrors);


            if (validationErrors.Any())
            {
                return (null, validationErrors);
            }
            else
            {
                // Dacă toate validările sunt OK, returnăm Order-ul original (care este imuabil)
                return (order, validationErrors); 
            }
        }
        
        // --- Metode Granulare de Validare (Similar cu ValidateAndParse...) ---
        
        private static void ValidateNameLength(Order order, List<string> validationErrors)
        {
            // Verificare specifică de business: Numele trebuie să fie cel puțin 6 caractere
            if (order.Name.Length <= 5)
            {
                validationErrors.Add($"Numele comenzii ('{order.Name}') este prea scurt (min 6 caractere).");
            }
        }

        private static void ValidateIdProperty(Order order, List<string> validationErrors)
        {
            // Aici ar trebui să folosim o metodă statică din clasa Order, dacă este disponibilă.
            // Dacă nu, recreăm logică de bază (ID-ul trebuie să fie pozitiv).
            if (order.Id <= 0)
            {
                 // Nota: În clasa Order.cs, constructorul ar arunca deja InvalidOrderException. 
                 // Aici, o colectăm ca eroare de validare.
                validationErrors.Add($"ID-ul comenzii ({order.Id}) trebuie să fie pozitiv.");
            }
        }

        private static void ValidatePlacementDateProperty(Order order, List<string> validationErrors)
        {
            // Verificăm dacă data este în viitor (folosind logica din Order.cs)
            if (order.PlacementDate > System.DateTime.Now)
            {
                validationErrors.Add($"Data plasării ({order.PlacementDate}) nu poate fi în viitor.");
            }
        }
    }
}

