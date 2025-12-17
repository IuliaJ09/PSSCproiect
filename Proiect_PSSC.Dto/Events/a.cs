using Proiect_PSSC.Dto.Models;

namespace Proiect_PSSC.Dto.Events
{
    // Eveniment declanșat de ProcesareComandaWorkflow
    public record OrderValidatedDtoEvent(OrderDto Order);
    public record OrderValidationFailedDtoEvent(OrderDto Order, string Reason);

    // Eveniment declanșat de FacturareComandaWorkflow
    public record OrderInvoicedDtoEvent(OrderDto Order);
    public record OrderInvoicingFailedDtoEvent(OrderDto Order, string Reason);

    // Eveniment declanșat de ExpediereComandaWorkflow
    public record OrderShippedDtoEvent(OrderDto Order);
    public record OrderShippingFailedDtoEvent(OrderDto Order, string Reason);
}