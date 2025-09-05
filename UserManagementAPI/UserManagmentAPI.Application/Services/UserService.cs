using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserManagmentAPI.Application.DTOs.Users;
using UserManagmentAPI.Application.HelperMethods;
using UserManagmentAPI.Application.Interfaces;
using UserManagmentAPI.Domain.Entities;
using UserManagmentAPI.Domain.Interface;

namespace UserManagmentAPI.Application.Services
{
    public class UserService : BaseService<User, UserReadDto, UserCreateDto, UserUpdateDto>, IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository, IMapper mapper)
            : base(userRepository, mapper)
        {
            _userRepository = userRepository;
        }
        public override async Task<UserReadDto?> GetAsync(int id)
        {
            try
            {
                var user = await _userRepository.GetUserWithGroupsAsync(id);
                return user == null ? null : _mapper.Map<UserReadDto>(user);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error fetching user {id}", ex);
            }
        }

        public override async Task<IEnumerable<UserReadDto>> GetAllAsync()
        {
            try
            {
                var users = await _userRepository.GetAllUsersWithGroupsAsync();
                return _mapper.Map<IEnumerable<UserReadDto>>(users);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error fetching users", ex);
            }
        }



        public override async Task<UserReadDto?> UpdateAsync(int id, UserUpdateDto dto)
        {
            try
            {
              
                var user = await _userRepository.GetUserWithGroupsAsync(id);
                if (user == null) return null;

            
                _mapper.Map(dto, user);

                
                user.UserGroups.Clear();
                if (dto.GroupIds?.Any() == true)
                {
                    foreach (var groupId in dto.GroupIds)
                        user.UserGroups.Add(new UserGroup { UserId = id, GroupId = groupId });
                }

                user.UpdatedAt = DateTime.UtcNow;

                await _userRepository.SaveAsync();

                return _mapper.Map<UserReadDto>(user);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error updating user {id}", ex);
            }
        }
    }

}