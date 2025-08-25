using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Application.Interface
{
    public interface IAuth
    {
        Task<string?> Login(string Email, string password);
    }
}
