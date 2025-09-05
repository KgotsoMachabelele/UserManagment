using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UserManagmentAPI.Application.DTOs.Groups;

namespace UserManagmentAPI.Application.Interfaces
{
    public interface IGroupService : IBaseService<Group, GroupReadDto, GroupCreateDto, GroupUpdateDto>
    {
       
    }
}
