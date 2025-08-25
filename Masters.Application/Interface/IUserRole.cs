using Masters.Domain.DTOs.UserRoleDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Application.Interface
{
    public  interface IUserRole
    {
        void AddUserRole(AddUserRoleDTO role);

        List<FetchUserRole> FetchUserRoles();
    }
}
