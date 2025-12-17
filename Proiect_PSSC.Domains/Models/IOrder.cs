namespace Proiect_PSSC.Domains.Models;

// Interfața de bază pentru transformările de stare
public interface IOrder { }

// Stările specifice ale entității Order
public record UnvalidatedOrder(Order Order) : IOrder;
public record ValidatedOrder(Order Order) : IOrder;
public record InvoicedOrder(Order Order) : IOrder;
public record ShippedOrder(Order Order) : IOrder;
    
// Putem adăuga și o stare de eroare, similar cu InvalidExam
public record InvalidOrder(Order Order, string Reason) : IOrder;

// Command-ul care inițiază fluxul (similar cu PublishExamCommand)
public record ProcessOrderCommand(Order Order);
    
// Command-urile care continuă fluxul (declanșate de Events)
public record InvoiceOrderCommand(ValidatedOrder ValidatedOrder);
public record ShipOrderCommand(InvoicedOrder InvoicedOrder);