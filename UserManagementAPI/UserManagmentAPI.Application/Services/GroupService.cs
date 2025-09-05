using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserManagmentAPI.Application.DTOs.Groups;
using UserManagmentAPI.Application.Interfaces;
using UserManagmentAPI.Domain.Entities;
using UserManagmentAPI.Domain.Interface;

namespace UserManagmentAPI.Application.Services
{
    public class GroupService : BaseService<_Group, GroupReadDto, GroupCreateDto, GroupUpdateDto>, IGroupService
    {
        private readonly IGroupRepository _groupRepository;
        private readonly IMapper _mapper;

        public GroupService(IGroupRepository groupRepository, IMapper mapper)
            : base(groupRepository, mapper) 
        {
            _groupRepository = groupRepository ?? throw new ArgumentNullException(nameof(groupRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public override async Task<GroupReadDto> CreateAsync(GroupCreateDto dto)
        {
            try
            {
                var group = new _Group { Name = dto.Name };

                if (dto.PermissionIds?.Any() == true)
                {
                    group.GroupPermissions = dto.PermissionIds.Distinct()
                        .Select(pid => new GroupPermission { PermissionId = pid })
                        .ToList();
                }

                await _groupRepository.AddAsync(group);
                await _groupRepository.SaveAsync();

                var createdGroup = await _groupRepository.GetGroupWithPermissionsAsync(group.Id);
                return _mapper.Map<GroupReadDto>(createdGroup);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error creating group", ex);
            }
        }

        public override async Task<GroupReadDto?> UpdateAsync(int id, GroupUpdateDto dto)
        {
            try
            {
                var group = await _groupRepository.GetGroupWithPermissionsAsync(id);
                if (group == null) return null;

                group.Name = dto.Name;

                group.GroupPermissions.Clear();
                if (dto.PermissionIds?.Any() == true)
                {
                    group.GroupPermissions = dto.PermissionIds.Distinct()
                        .Select(pid => new GroupPermission { GroupId = group.Id, PermissionId = pid })
                        .ToList();
                }

                await _groupRepository.SaveAsync();

                var updatedGroup = await _groupRepository.GetGroupWithPermissionsAsync(id);
                return _mapper.Map<GroupReadDto>(updatedGroup);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error updating group {id}", ex);
            }
        }
    }
}