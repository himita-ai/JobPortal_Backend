using Job.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Services.Interface
{
    public interface IAuthService
    {
        bool Register(RegisterDto dto);
        object Login(LoginDto dto);
    }
}
