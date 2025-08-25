using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Domain.DTOs.UserRoleDTOs
{
    public  class AddUserRoleDTO
    {
        public string RoleName { get; set; }


        public int UserId { get; set; }


        public int RoleId { get; set; }

        public DateTime AssignedAt { get; set; }

        public Byte IsActive { get; set; }

    }
}
