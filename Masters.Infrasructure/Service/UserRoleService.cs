using AutoMapper;
using Masters.Application.Interface;
using Masters.Domain.DTOs.UserRoleDTOs;
using Masters.Domain.Models;
using Masters.Infrasructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Infrastructure.Service
{
    public class UserRoleService : IUserRole
    {

        ApplicationDbContext db;
        IMapper mapper;

        public UserRoleService(ApplicationDbContext db, IMapper mapper)
        {
            this.mapper = mapper;
            this.db = db;
        }


        public void AddUserRole(AddUserRoleDTO role)
        {
            if (role == null)
            {
                throw new ArgumentNullException(nameof(role), "Role cannot be null");
            }
            else
            {
                var map = mapper.Map<UserRoles>(role);
                db.UserRoles.Add(map);
                db.SaveChanges();
            }
        }



        public List<FetchUserRole> FetchUserRoles()
        {
            var data = db.UserRoles.Include(ur => ur.User).Include(ur => ur.Role ).ToList();
            var map = mapper.Map<List<FetchUserRole>>(data);

            return map;
        }
    }
}
