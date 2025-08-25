using Masters.Domain.DTOs.UserDTOs;
using Masters.Domain.DTOs.UserRoleDTOs;
using Masters.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace Masters.Infrastructure.Mapper
{
    public class MappingData : Profile
    {
        public MappingData()
        {
            CreateMap<AddUserDTO, Users>();
            CreateMap<UpdateUserDTO, Users>();
            CreateMap<AddUserRoleDTO, UserRoles>();

            CreateMap<UserRoles, AddUserRoleDTO>();
            CreateMap<UserRoles, FetchUserRole>()
                         .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName))
                         .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.RoleName));
        }
    }
}
