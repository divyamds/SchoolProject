using SchoolProject.Utilities;
using SchoolProject.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Services
{
    public interface IGradeService
    {
        Task Add(CreateGradeViewModel vm);
        int AddGradewithStudent(GradeViewModel grade, int sessionId, List<int> studentlist);
        PagedResult<GradeViewModel> GetAll(int PageNumber, int PageSize);
        IEnumerable<GradeViewModel> GetAll();
        GradeViewModel GetById(int gradeId);

    }
}
