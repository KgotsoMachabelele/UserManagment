using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagementAPI.Infrastructure.Data;
using UserManagmentAPI.Application.DTOs.Users;
using UserManagmentAPI.Domain.Entities;
using UserManagmentAPI.Domain.Interface;

namespace UserManagementAPI.Infrastructure.Repository
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<User?> GetUserWithGroupsAsync(int id)
        {
            return await _db.Users
                .Include(u => u.UserGroups)
                    .ThenInclude(ug => ug.Group)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<IEnumerable<User>> GetAllUsersWithGroupsAsync()
        {
            return await _db.Users
                .Include(u => u.UserGroups)
                    .ThenInclude(ug => ug.Group)
                .OrderBy(u => u.Id)
                .ToListAsync();
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeUserId = null)
        {
            return await _db.Users
                .AnyAsync(u => u.Email == email && (!excludeUserId.HasValue || u.Id != excludeUserId.Value));
        }
        public async Task<User?> UpdateUserWithGroupsAsync(int id, UserUpdateDto dto)
        {
            var user = await _db.Users
                .Include(u => u.UserGroups)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return null;

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;

            // Replace groups
            user.UserGroups.Clear();
            if (dto.GroupIds?.Any() == true)
            {
                var groups = await _db.Groups
                    .Where(g => dto.GroupIds.Contains(g.Id))
                    .ToListAsync();

                foreach (var g in groups)
                {
                    user.UserGroups.Add(new UserGroup { GroupId = g.Id, UserId = id });
                }
            }

            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return user;

        }
    }
}
