using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagmentAPI.Domain.Entities;


namespace UserManagmentAPI.Domain.Interface
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<User?> GetUserWithGroupsAsync(int id);
        Task<IEnumerable<User>> GetAllUsersWithGroupsAsync();
        Task<bool> EmailExistsAsync(string email, int? excludeUserId = null);

        

    }
}
