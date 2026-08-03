namespace StateSample.Orders
{
    public class Order
    {
        private IOrderState orderState;
        public Order(IOrderState orderState) => this.orderState=orderState;
        public int Id { get; set; }
        public string Customer { get; set; }
        public DateTime CreateDate { get; set; }
        public void ChangeState(IOrderState state) => orderState = state;
        public void Send() => orderState.Sent(this);
        public void Delivery() => orderState.Delivered(this);
        public void Cancel() => orderState.Cancel(this);
    }
}
