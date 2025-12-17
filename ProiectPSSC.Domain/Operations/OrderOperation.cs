using ProiectPSSC.Domain.Exceptions;
using static ProiectPSSC.Domain.Models.Order;

namespace ProiectPSSC.Domain.Operations
{
  internal abstract class OrderOperation<TState> : DomainOperation<IOrder, TState, IOrder>
    where TState : class
  {
    public override IOrder Transform(IOrder order, TState? state) => order switch
    {
      UnvalidatedOrder unvalidatedOrder => OnUnvalidated(unvalidatedOrder, state),
      ValidatedOrder validatedOrder => OnValidated(validatedOrder, state),
      InvalidOrder invalidOrder => OnInvalid(invalidOrder, state),
      InvoicedOrder invoicedOrder => OnInvoiced(invoicedOrder, state),
      ShippedOrder shippedOrder => OnShipped(shippedOrder, state),
      _ => throw new InvalidOrderStateException(order.GetType().Name)
    };

    protected virtual IOrder OnUnvalidated(UnvalidatedOrder unvalidatedOrder, TState? state) => unvalidatedOrder;

    protected virtual IOrder OnValidated(ValidatedOrder validatedOrder, TState? state) => validatedOrder;

    protected virtual IOrder OnInvoiced(InvoicedOrder invoicedOrder, TState? state) => invoicedOrder;

    protected virtual IOrder OnShipped(ShippedOrder shippedOrder, TState? state) => shippedOrder;

    protected virtual IOrder OnInvalid(InvalidOrder invalidOrder, TState? state) => invalidOrder;
  }

  internal abstract class OrderOperation : OrderOperation<object>
  {
    internal IOrder Transform(IOrder order) => Transform(order, null);

    protected sealed override IOrder OnUnvalidated(UnvalidatedOrder unvalidatedOrder, object? state) => OnUnvalidated(unvalidatedOrder);

    protected virtual IOrder OnUnvalidated(UnvalidatedOrder unvalidatedOrder) => unvalidatedOrder;

    protected sealed override IOrder OnValidated(ValidatedOrder validatedOrder, object? state) => OnValidated(validatedOrder);

    protected virtual IOrder OnValidated(ValidatedOrder validatedOrder) => validatedOrder;

    protected sealed override IOrder OnInvoiced(InvoicedOrder invoicedOrder, object? state) => OnInvoiced(invoicedOrder);

    protected virtual IOrder OnInvoiced(InvoicedOrder invoicedOrder) => invoicedOrder;

    protected sealed override IOrder OnShipped(ShippedOrder shippedOrder, object? state) => OnShipped(shippedOrder);

    protected virtual IOrder OnShipped(ShippedOrder shippedOrder) => shippedOrder;

    protected sealed override IOrder OnInvalid(InvalidOrder invalidOrder, object? state) => OnInvalid(invalidOrder);

    protected virtual IOrder OnInvalid(InvalidOrder invalidOrder) => invalidOrder;
  }
}

