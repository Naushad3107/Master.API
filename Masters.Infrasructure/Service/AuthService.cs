using Masters.Application.Interface;
using Masters.Infrasructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Infrasructure.Service
{
    public class AuthService : IAuth
    {
        private readonly ApplicationDbContext db;
        private readonly UserService userService;
        private readonly IToken token;
        public AuthService(ApplicationDbContext db, UserService userService, IToken token)
        {
            this.db = db;
            this.userService = userService;
            this.token = token;
        }

        public async Task<string?> Login(string Email, string password)
        {
            var user = await userService.GetByEmailWithRolesAsync(Email);
            if (user == null)
            {
                return null;
            }

            if (user.PasswordHash != password)
            {
                return "Invalid Password";
            }
            else
            {
                var JwtToken = token.GenerateToken(user);
                return JwtToken;
            }
        }


    }
}
