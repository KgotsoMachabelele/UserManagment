using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagmentAPI.Application.DTOs.Permissions;

namespace UserManagmentAPI.Application.DTOs.Groups
{
    public class GroupReadDto
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public List<PermissionReadDto> Permissions { get; init; } = new();
    }
}
