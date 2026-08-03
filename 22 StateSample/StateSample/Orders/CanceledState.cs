namespace StateSample.Orders
{
    public class CanceledState : IOrderState
    {
        public OrderStatus Status => OrderStatus.Canceled;
        public bool CanCancel(Order order) => false;

        public void Cancel(Order order) => throw new NotImplementedException("Canceled State");

        public bool CanDelivered(Order order) => false;

        public bool Cansend(Order order) => false;

        public void Delivered(Order order) => throw new NotImplementedException("Order is Canceled Cannot Delivery");

        public void Sent(Order order) => throw new NotImplementedException("Order is Canceled Cannot Send");
    }
}