using phierma_homes.Models;

namespace phierma_homes.Services
{
    public interface IAccountService
    {
        UserProfile validateUser(LoginViewModel product);
    }
}
