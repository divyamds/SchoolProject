using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Repositories
{
    public interface IgenericRepository<T> : IDisposable where T : class
    {
IEnumerable<T> GetAll(
  Expression<Func<T,bool>> filter = null,Func<IQueryable<T>,IOrderedQueryable<T>> orderby = null, 
  Func<IQueryable<T>,IIncludableQueryable<T,Object>>include = null,
      bool disabledTracking = true
    );
        T GetById(object Id);
        T GetByIdAsync(Expression<Func<T, bool>> filter = null,
Func<IQueryable<T>,IIncludableQueryable<T,object>> include = null,
    bool disabledTracking = true
            );
        void Add(T entity);
        Task<T> AddAsync(T entity);
        void AddRange(List<T> entity);
        void Update(T entity);
        Task<T> UpdateAsync(T entity);
        void Delete(T entity);
        Task<T> DeleteAsync(T entity);
        void DeleteRange(List<T> entitylist);
        bool Exists(Expression<Func<T, bool>> filter = null);
    }
}