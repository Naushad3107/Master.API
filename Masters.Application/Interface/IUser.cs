using Masters.Domain.DTOs.UserDTOs;
using Masters.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Application.Interface
{
    public interface IUser
    {
        Task<Users?> GetByEmailWithRolesAsync(string email);

        bool VerifyPasswordAsync(Users user, string password);

        void AddUser(AddUserDTO u);

        List<Users> FetchUser();

        Users FetchUserById(int UserId);
        bool UpdateUserDetails(UpdateUserDTO u, int id);

        void DeleteUser(int userId);
    }
}
