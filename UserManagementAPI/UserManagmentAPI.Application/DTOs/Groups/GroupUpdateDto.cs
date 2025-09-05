using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagmentAPI.Application.DTOs.Groups
{
    public class GroupUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public List<int>? PermissionIds { get; set; }
    }
}
