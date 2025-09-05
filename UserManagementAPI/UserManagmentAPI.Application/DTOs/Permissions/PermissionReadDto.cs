using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagmentAPI.Application.DTOs.Permissions
{
    public class PermissionReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
