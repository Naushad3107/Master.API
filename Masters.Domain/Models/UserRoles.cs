using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Domain.Models
{
    public class UserRoles
    {
        [Key]
        public int UserRoleId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [ForeignKey("Role")]
        public int RoleId { get; set; }

        public byte IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime AssignedAt { get; set; }

        // navigation properties
        public Users User { get; set; }
        public Roles Role { get; set; }


    }
}
