using StateSample.Orders;

Order order = new(new WaitingToSend());
order.Cancel();
order.Send();
order.Delivery();

Console.WriteLine();
