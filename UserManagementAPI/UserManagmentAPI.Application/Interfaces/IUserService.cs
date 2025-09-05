using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagmentAPI.Application.DTOs.Users;
using UserManagmentAPI.Domain.Entities;

namespace UserManagmentAPI.Application.Interfaces
{
    public interface IUserService : IBaseService<User, UserReadDto, UserCreateDto, UserUpdateDto>
    {
    }
}
