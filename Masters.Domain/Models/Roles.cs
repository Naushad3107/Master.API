using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Domain.Models
{
    public class Roles
    {
        [Key]
        public int RoleId { get; set; }

        public string RoleName { get; set; }

        public string Description { get; set; }

        public Byte IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public List<UserRoles> userRoles { get; set; }
    }
}
