using AutoMapper;
using UserManagmentAPI.Domain.Entities;
using System.Linq;
using UserManagmentAPI.Application.DTOs.Users;
using UserManagmentAPI.Application.DTOs.Groups;
using UserManagmentAPI.Application.DTOs.Permissions;

namespace UserManagmentAPI.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entity → DTO
            CreateMap<User, UserReadDto>()
                .ForMember(d => d.Groups, opt => opt.MapFrom(s => s.UserGroups.Select(ug => new GroupMiniDto
                {
                    Id = ug.GroupId,
                    Name = ug.Group.Name
                })));

            CreateMap<_Group, GroupReadDto>()
                .ForMember(d => d.Permissions, opt => opt.MapFrom(s => s.GroupPermissions.Select(gp => new PermissionReadDto
                {
                    Id = gp.PermissionId,
                    Name = gp.Permission.Name
                })));

            CreateMap<Permission, PermissionReadDto>();


            // DTO → Entity
            CreateMap<UserCreateDto, User>()
                .ForMember(dest => dest.UserGroups, opt => opt.Ignore());

            CreateMap<UserUpdateDto, User>()   
                .ForMember(dest => dest.UserGroups, opt => opt.Ignore());

            CreateMap<GroupCreateDto, _Group>()
                .ForMember(dest => dest.GroupPermissions, opt => opt.Ignore());
        }
    }
}
