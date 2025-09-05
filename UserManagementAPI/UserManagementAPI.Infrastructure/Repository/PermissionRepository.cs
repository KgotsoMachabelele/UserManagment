using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagementAPI.Infrastructure.Data;
using UserManagmentAPI.Domain.Entities;
using UserManagmentAPI.Domain.Interface;

namespace UserManagementAPI.Infrastructure.Repository
{
    public class PermissionRepository : BaseRepository<Permission>, IPermissionRepository
    {
        public PermissionRepository(AppDbContext context) : base(context)
        {
        }
    
    }
}
