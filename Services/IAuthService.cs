using PurchasingSystemAPI.Models;

namespace PurchasingSystemAPI.Services
{
   
    //[لازم نضيف] service [هي المسؤوله عن عملية] registration and login {or get token} from user

    public interface IAuthService
    {

        Task<AuthModel> RegisterAsync(RegisterModel model);
        Task<AuthModel> GetTokenAsync(TokenRequestModel model);

        Task<string> AddRoleAsync(AddRoleModel model);

    }
}
