using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Repositories
{
    public class UnitofWork:IUnitofWork,IDisposable
    {
        private readonly ApplicationDbContext _context;
        public UnitofWork(ApplicationDbContext context)
        {
            _context = context;
        }
        private bool disposed = false;
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        private void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();

                }
                this.disposed = true;
            }
        }
public IgenericRepository<T> GenericRepository<T>() where T : class
        {
            IgenericRepository<T> repo = new GenericRepository<T>(_context);
            return repo;
        }
        public void Save()
        {
            _context.SaveChanges();
        }

    }
}
