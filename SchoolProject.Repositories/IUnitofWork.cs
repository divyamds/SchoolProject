using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Repositories
{
    public interface IUnitofWork
    {
IgenericRepository<T> GenericRepository<T>() where T : class;
        void Save();
    }

}
