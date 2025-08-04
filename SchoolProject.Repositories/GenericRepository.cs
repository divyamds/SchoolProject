using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Repositories
{
    public class GenericRepository<T> : IDisposable, IgenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        internal DbSet<T> dbset;
        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            dbset = _context.Set<T>();
        }
        private bool disposed = false;
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);

        }
        private void Dispose(bool disposing)
        {
            if(!this.disposed)
            {
                if(disposing)
                {
                    _context.Dispose();

                }
                this.disposed = true;
            }
        }
        public void Add(T entity)

        {
            dbset.Add(entity);
        }
        public bool Exists(Expression<Func<T, bool>>? filter = null)
        {
            return dbset.Any(filter);
        }
        public async Task<T> AddAsync(T entity)
        {
            dbset.Add(entity);
            return entity;
        }
        public void Delete(T entity)
        {
if(_context.Entry(entity).State == EntityState.Detached)
                {
                dbset.Attach(entity);
            }
            dbset.Remove(entity);

        }
      public async  Task<T> DeleteAsync(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                dbset.Attach(entity);
            }
            dbset.Remove(entity);
            return entity;
        }
        public void DeleteRange(List<T> entitylist)
        {
            dbset.RemoveRange(entitylist);
        }
        public IEnumerable<T> GetAll(
          Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderby = null,
          Func<IQueryable<T>, IIncludableQueryable<T, Object>> include = null,
              bool disabledTracking = true)
        {
            IQueryable<T> query = dbset;
            if (disabledTracking)
            {
                query = query.AsNoTracking();
            }
            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (include != null)
            {
                query = include(query);
            }
            if (orderby != null)
            {
                return orderby(query).ToList();
            }
            else
            {
                return query.ToList();
            }

        }

        public T GetById(object Id)
        {
            return dbset.Find(Id);
        }
        public T GetByIdAsync(Expression<Func<T, bool>> filter = null,
        Func<IQueryable<T>, IIncludableQueryable<T, object>> include = null,
            bool disabledTracking = true)
        {
            IQueryable<T> query = dbset;
            if (disabledTracking)
            {
                query = query.AsNoTracking();
            }
            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (include != null)
            {

                query = include(query);
            }  
                return query.FirstOrDefault();
            
        }
   public void Update(T entity)
            {
                dbset.Attach(entity);
                _context.Entry(entity).State = EntityState.Modified;
            }

        public async Task<T> UpdateAsync(T entity)
        {
            dbset.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
             return entity;
        }

        public void AddRange(List<T> entity)
        {
            dbset.AddRange(entity);
        }


    }
}
