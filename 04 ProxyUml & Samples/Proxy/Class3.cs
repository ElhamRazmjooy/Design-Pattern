namespace Proxy
{
    public interface IUserService
    {
        void DeleteUser(int id);
    }
    public class UserService : IUserService
    {
        public void DeleteUser(int id) => Console.WriteLine($"User {id} deleted.");
    }
    public class UserServiceProxy : IUserService
    {
        private readonly bool _isAdmin;
        private readonly IUserService _service;

        public UserServiceProxy(bool isAdmin, IUserService service)
        {
            _isAdmin=isAdmin;
            _service=service;
        }

        public void DeleteUser(int id)
        {
            if (!_isAdmin)
            {
                Console.WriteLine("Access Denied!");
                return;
            }
            _service.DeleteUser(id);
        }
    }
}
