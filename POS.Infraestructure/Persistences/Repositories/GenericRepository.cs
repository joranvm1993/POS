using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using POS.Domain.Entities;
using POS.Infraestructure.Persistences.Contexts;
using POS.Infraestructure.Persistences.Interfaces;

namespace POS.Infraestructure.Persistences.Repositories
{
    public class GenericRepository<T> : IGenericRespository<T> where T : BaseEntity
    {
        private readonly PosContext _context;
        private readonly DbSet<T> _entity;

        public GenericRepository(PosContext context)
        {
            _context = context;
            _entity = context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var getAll = await _entity.Where(x => x.State.Equals(1) && x.AuditDeleteUser == null && x.AuditDeleteDate == null).AsNoTracking().ToListAsync();

            return getAll;
        }
        public async Task<T> GetByIdAsync(int id)
        {
            var getById = await _entity.AsNoTracking().FirstOrDefaultAsync(x => x.Equals(id));
            return getById;
        }
        public async Task<bool> RegisterAsync(T entity)
        {
            entity.AuditCreateDate = DateTime.Now;
            entity.AuditCreateUser = 1;

            await _context.AddAsync(entity);

            var recordsAffected = await _context.SaveChangesAsync();

            return recordsAffected > 0;
        }
        public async Task<bool> EditAsync(T entity)
        {
            entity.AuditUpdateDate = DateTime.Now;
            entity.AuditUpdateUser = 1;

            _context.Update(entity);

            _context.Entry(entity).Property(x => x.AuditCreateUser).IsModified = false;
            _context.Entry(entity).Property(x => x.AuditCreateDate ).IsModified = false;

            var recordsAffected = await _context.SaveChangesAsync();

            return recordsAffected > 0;
        }
        public async Task<bool> RemoveAsync(int id)
        {
            T entity = await GetByIdAsync(id);

            entity.AuditDeleteDate = DateTime.Now;
            entity.AuditDeleteUser = 1;
            entity.State = 0;

            _context.Update(entity);

            var recordsAffected = await _context.SaveChangesAsync();
            return recordsAffected > 0;
        }
        public IQueryable<T> GetEntityQuery(Expression<Func<T, bool>>? filters = null)
        {
            IQueryable<T> query = _entity;

            if (filters != null) query = query.Where(filters);

            return query;
        }
        public IQueryable<T> GetAllQueryable()
        {
            var getAllQueryable = GetEntityQuery(x => x.AuditDeleteUser == null && x.AuditDeleteDate == null);
            return getAllQueryable;
        }
    }
}
