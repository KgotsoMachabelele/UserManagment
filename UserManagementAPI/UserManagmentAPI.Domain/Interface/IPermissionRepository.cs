using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using UserManagmentAPI.Domain.Entities;

namespace UserManagmentAPI.Domain.Interface
{
    public interface IPermissionRepository : IBaseRepository<Permission>
    {
    }
}
