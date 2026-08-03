//new LoggingDecorator(new OrderService()).CreateOrder();
new CacheDecorator(new CurrencyService()).GetDollarPrice();

Console.ReadLine();
public interface IOrderService
{
    public void CreateOrder();
}
public class OrderService : IOrderService
{
    public void CreateOrder() => Console.WriteLine("Order Created");
}
public class LoggingDecorator : IOrderService
{
    private readonly IOrderService _orderService;
    public LoggingDecorator(IOrderService orderService) => _orderService = orderService;
    public void CreateOrder()
    {
        Console.WriteLine("Start Log...");
        _orderService.CreateOrder();
        Console.WriteLine("End Log...");
    }

}
public interface ICurrencyService
{
    decimal GetDollarPrice();
}
public class CurrencyService : ICurrencyService
{
    public decimal GetDollarPrice()
    {
        Console.WriteLine("Calling API ...");
        return 98000;
    }
}
public class CacheDecorator : ICurrencyService
{
    private decimal? _cache;
    private readonly ICurrencyService _currencyService;
    public CacheDecorator(ICurrencyService currencyService) => _currencyService = currencyService;
    public decimal GetDollarPrice()
    {
        if (_cache.HasValue)
        {
            return _cache.Value;
        }

        _cache = _currencyService.GetDollarPrice();
        return _cache.Value;
    }
}