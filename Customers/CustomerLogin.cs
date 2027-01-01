using System.Security.Cryptography;
using System.Text;

namespace BookshopApi.Customers;

public class CustomerLogin(ILogger<CustomerLogin> logger)
{
    public bool IsCorrect(string email, string password, string savedHash)
    {
        var hash = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(password)));
        if (hash == savedHash)
        {
            return true;
        }

        logger.LogWarning("Login failed for {Email} with password {Password}", email, password);
        return false;
    }
}
