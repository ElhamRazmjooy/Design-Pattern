namespace Proxy
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();
    }
    public class ProductService : IProductService
    {
        public async Task<List<Product>> GetAllAsync()
        {
            Console.WriteLine("Reading from SQL Server...");
            await Task.Delay(3000);
            return new List<Product>();
        }
    }
    public class ProductCacheProxy : IProductService
    {
        private List<Product> _cache;

        public ProductCacheProxy(IProductService service) => _service=service;

        private readonly IProductService _service;
        public async Task<List<Product>> GetAllAsync()
        {
            if (_cache != null)
            {
                Console.WriteLine("Reading from Cache...");
                return _cache;
            }
            Console.WriteLine("Reading from Database...");
            _cache = await _service.GetAllAsync();
            return _cache;
        }
    }

    public class Product
    {
    }
}
