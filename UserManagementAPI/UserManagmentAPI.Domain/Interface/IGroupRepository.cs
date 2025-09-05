using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UserManagmentAPI.Domain.Entities;

namespace UserManagmentAPI.Domain.Interface
{
    public interface IGroupRepository : IBaseRepository<_Group>
    {
        Task<_Group?> GetGroupWithPermissionsAsync(int id);
        Task<IEnumerable<_Group>> GetAllGroupsWithPermissionsAsync();
    }
}
