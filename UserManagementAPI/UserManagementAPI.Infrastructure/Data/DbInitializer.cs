using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UserManagmentAPI.Domain.Entities;

namespace UserManagementAPI.Infrastructure.Data
{
    public class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            if (await db.Permissions.AnyAsync()) return; // already seeded

            var p1 = new Permission { Name = "Level 1" };
            var p2 = new Permission { Name = "Level 2" };
            var p3 = new Permission { Name = "Level 3" };

            var g1 = new _Group { Name = "Admins" };
            var g2 = new _Group { Name = "Editors" };
            var g3 = new _Group { Name = "Viewers" };

            db.Permissions.AddRange(p1, p2, p3);
            db.Groups.AddRange(g1, g2, g3);
            await db.SaveChangesAsync();

            db.GroupPermissions.AddRange(
                new GroupPermission { GroupId = g1.Id, PermissionId = p1.Id },
                new GroupPermission { GroupId = g1.Id, PermissionId = p2.Id },
                new GroupPermission { GroupId = g1.Id, PermissionId = p3.Id },
                new GroupPermission { GroupId = g2.Id, PermissionId = p1.Id },
                new GroupPermission { GroupId = g2.Id, PermissionId = p2.Id },
                new GroupPermission { GroupId = g3.Id, PermissionId = p1.Id }
            );

            var u1 = new User { FirstName = "Bruce", LastName = "Wayne", Email = "bruce@example.com" };
            var u2 = new User { FirstName = "Diana", LastName = "Prince", Email = "diana@example.com" };
            var u3 = new User { FirstName = "Clark", LastName = "Kent", Email = "clark@example.com" };

            db.Users.AddRange(u1, u2, u3);
            await db.SaveChangesAsync();

            db.UserGroups.AddRange(
                new UserGroup { UserId = u1.Id, GroupId = g1.Id },
                new UserGroup { UserId = u2.Id, GroupId = g2.Id },
                new UserGroup { UserId = u3.Id, GroupId = g3.Id },
                new UserGroup { UserId = u3.Id, GroupId = g2.Id }
            );

            await db.SaveChangesAsync();
        }
    }
}

