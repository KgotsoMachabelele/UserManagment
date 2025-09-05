using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagementAPI.Infrastructure.Data;
using UserManagmentAPI.Domain.Interface;

namespace UserManagementAPI.Infrastructure.Repository
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        protected readonly AppDbContext _db;

        public BaseRepository(AppDbContext db) => _db = db;

        public async Task<TEntity?> GetByIdAsync(int id) => await _db.Set<TEntity>().FindAsync(id);

        public async Task<IEnumerable<TEntity>> GetAllAsync() => await _db.Set<TEntity>().ToListAsync();

        public async Task AddAsync(TEntity entity) => await _db.Set<TEntity>().AddAsync(entity);

        public void Update(TEntity entity) => _db.Set<TEntity>().Update(entity);

        public void Remove(TEntity entity) => _db.Set<TEntity>().Remove(entity);

        public async Task SaveAsync() => await _db.SaveChangesAsync();
    }
}
