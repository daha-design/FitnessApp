using System.Collections.Generic;
using System.Linq;
using FitnessApp.Core.Interfaces;
using FitnessApp.DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.DataAccessLayer.EF
{
    /// <summary>
    /// Реализует CRUD-операции с помощью Entity Framework.
    /// </summary>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly FitnessDbContext _context;
        private readonly DbSet<T> _set;

        public EntityRepository(FitnessDbContext context)
        {
            _context = context;
            _set = context.Set<T>();
        }

        public void Add(T entity)
        {
            _set.Add(entity);
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
            T? existing = _set.Find(entity.ID);
            if (existing == null)
            {
                return;
            }

            _set.Remove(existing);
            _context.SaveChanges();
        }

        public IEnumerable<T> ReadAll()
        {
            return _set.AsNoTracking().ToList();
        }

        public T? ReadById(int id)
        {
            return _set.AsNoTracking().FirstOrDefault(e => e.ID == id);
        }

        public void Update(T entity)
        {
            T? tracked = _set.Local.FirstOrDefault(e => e.ID == entity.ID);
            if (tracked != null)
            {
                _context.Entry(tracked).State = EntityState.Detached;
            }

            _set.Update(entity);
            _context.SaveChanges();
        }
    }
}