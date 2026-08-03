namespace StateSample.Orders
{
    public interface IOrderState
    {
        bool Cansend(Order order);
        void Sent(Order order);
        bool CanCancel(Order order);
        void Cancel(Order order);
        bool CanDelivered(Order order);
        void Delivered(Order order);
        OrderStatus Status { get; }
    }
}
