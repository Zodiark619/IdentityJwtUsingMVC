using blablazorModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blablazorBusiness.Services.IServices
{
    public interface IAccountServices
    {

        Task<AuthResponse> Register(AuthRequest request);
        Task<AuthResponse> Login(AuthRequest request);
        Task<AuthResponse> Logout();

    }
}
