namespace StateSample.Orders
{
    public class SentState : IOrderState
    {
        public OrderStatus Status => OrderStatus.Sent;
        public bool CanCancel(Order order) => true;
        public void Cancel(Order order)
        {
            Console.WriteLine("Order Is CANCELED");
            order.ChangeState(new CanceledState());
        }
        public bool CanDelivered(Order order) => true;
        public bool Cansend(Order order) => false;
        public void Delivered(Order order)
        {
            Console.WriteLine("Delivered");
            order.ChangeState(new DeliveredState());
        }
        public void Sent(Order order) => throw new NotImplementedException("Sending...");
    }
}