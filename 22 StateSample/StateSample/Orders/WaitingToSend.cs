namespace StateSample.Orders
{
    public class WaitingToSend : IOrderState
    {
        public OrderStatus Status => OrderStatus.WaitingToSend;

        public bool CanCancel(Order order) => true;

        public void Cancel(Order order)
        { 
            Console.WriteLine("Order Is CANCELED");
            order.ChangeState(new CanceledState());
        }

        public bool CanDelivered(Order order) => false;

        public bool Cansend(Order order) => true;

        public void Delivered(Order order)
        {
            Console.WriteLine("Not ready for delivery yet.");
        }

        public void Sent(Order order)
        {
            Console.WriteLine("Sent");
            order.ChangeState(new SentState());
        }
    }
}
