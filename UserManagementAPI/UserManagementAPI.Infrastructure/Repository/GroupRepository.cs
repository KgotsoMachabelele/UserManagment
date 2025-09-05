using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UserManagementAPI.Infrastructure.Data;
using UserManagmentAPI.Domain.Entities;
using UserManagmentAPI.Domain.Interface;

namespace UserManagementAPI.Infrastructure.Repository
{
    public class GroupRepository : BaseRepository<_Group>, IGroupRepository
    {
        private readonly AppDbContext _db;

        public GroupRepository(AppDbContext db) : base(db) => _db = db;

        public async Task<_Group?> GetGroupWithPermissionsAsync(int id) =>
            await _db.Groups
                .Include(g => g.GroupPermissions)
                    .ThenInclude(gp => gp.Permission)
                .FirstOrDefaultAsync(g => g.Id == id);

        public async Task<IEnumerable<_Group>> GetAllGroupsWithPermissionsAsync() =>
            await _db.Groups
                .Include(g => g.GroupPermissions)
                    .ThenInclude(gp => gp.Permission)
                .OrderBy(g => g.Id)
                .ToListAsync();
    }

}
