namespace StateSample.Orders
{
    public class DeliveredState : IOrderState
    {
        public OrderStatus Status => OrderStatus.Delivered;

        public bool CanCancel(Order order) => false;

        public void Cancel(Order order) => Console.WriteLine("Cannot Cancel");

        public bool CanDelivered(Order order) => false;

        public bool Cansend(Order order) => false;

        public void Delivered(Order order) => Console.WriteLine("Delivered already");

        public void Sent(Order order) => Console.WriteLine("Order is Delivered Cannot Send Again");
    }
}